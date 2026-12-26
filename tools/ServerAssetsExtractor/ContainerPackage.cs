using System.Buffers.Binary;
using System.Text;
using CUE4Parse.FileProvider.Vfs;
using CUE4Parse.UE4.Assets;
using CUE4Parse.UE4.Objects.UObject;
using CUE4Parse.Utils;

namespace ServerAssetsExtractor;

/// <summary>
/// A package in the form UE 4.26's container loader (AsyncLoading2) reads, made from the .uasset/.umap and .uexp of an
/// old-style one. Such a game looks a package up in its containers only, so an old-style package in a pak is never
/// found ("The package to load does not exist on disk or in the loader"). The format is that of UnrealPak's
/// IoStoreUtilities.cpp: package summary, names, name hashes, import map, export map, one export bundle, the arcs to
/// the imported packages' bundles, then the exports' data in the bundle's order.
/// </summary>
public sealed record ContainerPackage
{
    public required string Name;            // /Game/...
    public required ulong Id;               // FPackageId
    public required byte[] Data;
    public required long ExportBundlesSize; // the whole package: header and exports
    public required int ExportCount;
    public required ulong[] ImportedPackages;
    public int BundleCount = 1;

    private const uint PublicFlag = 1;      // RF_Public
    private const ulong Null = ulong.MaxValue;
    private const ulong ScriptImport = 1ul << 62, PackageImport = 2ul << 62, IndexMask = (1ul << 62) - 1;
    private const int SummarySize = 64, ExportEntrySize = 72;

    /// <summary>FPackageId::FromName: CityHash64 of the lower-case UTF-16 package name.</summary>
    public static ulong PackageIdOf(string packageName) => CityHash.CityHash64(Encoding.Unicode.GetBytes(packageName.ToLowerInvariant()));

    /// <summary>The import hash of an object path, with '/' between the package and each object (GenerateImportHashFromObjectPath).</summary>
    public static ulong ImportHashOf(string objectPath) =>
        CityHash.CityHash64(Encoding.Unicode.GetBytes(objectPath.Replace('.', '/').Replace(':', '/').ToLowerInvariant())) & IndexMask;

    /// <summary>The bundles of other packages this one waits for.</summary>
    public IEnumerable<(ulong package, int bundle)> WaitsFor()
    {
        foreach (var at in GraphPackages(Data))
            for (var a = 0; a < BitConverter.ToInt32(Data, at + 8); a++) yield return (BitConverter.ToUInt64(Data, at), BitConverter.ToInt32(Data, at + 12 + a * 8));
    }

    /// <summary>Where a package's graph data names each package it waits for: its id, the number of arcs, then from and to of each.</summary>
    public static IEnumerable<int> GraphPackages(byte[] data)
    {
        var at = BitConverter.ToInt32(data, 52);
        var count = BitConverter.ToInt32(data, at);
        at += 4;
        for (var i = 0; i < count; i++)
        {
            yield return at;
            at += 12 + BitConverter.ToInt32(data, at + 8) * 8;
        }
    }

    /// <param name="bundlesOf">How many export bundles an imported package has where it is loaded from: 1 for all but a few.</param>
    public static ContainerPackage FromPak(PackageInfo info, AbstractVfsFileProvider provider, Func<ulong, int>? bundlesOf = null)
    {
        var header = info.Main.Read();
        var package = new Package(new CUE4Parse.UE4.Readers.FByteArchive(info.Main.Path, header, provider.Versions), null,
            (CUE4Parse.UE4.Readers.FArchive?) null, null, provider, true);
        return Build(info.GamePath, package, header, info.Uexp?.Read() ?? [], bundlesOf ?? (_ => 1));
    }

    /// <summary>
    /// <paramref name="package"/> is the package's parsed header, <paramref name="header"/> the .uasset/.umap itself and
    /// <paramref name="exportData"/> the .uexp.
    /// </summary>
    private static ContainerPackage Build(string gamePath, Package package, byte[] header, byte[] exportData, Func<ulong, int> bundlesOf)
    {
        var names = package.NameMap.Select(n => n.Name ?? "").ToList();
        var exports = package.ExportMap;
        var imports = package.ImportMap;

        // The package's own name as an FName: an index of the package's names, and a trailing _12 as the number 13.
        var (plainName, nameNumber) = SplitName(gamePath);
        var nameIndex = names.FindIndex(n => n.Equals(plainName, StringComparison.OrdinalIgnoreCase));
        if (nameIndex < 0) { nameIndex = names.Count; names.Add(plainName); }

        // Imports: a script object or another package's object by the hash of its path; a package itself is a null
        // entry and goes in the imported packages.
        var importPaths = new string?[imports.Length];
        string ImportPath(int i, int depth = 0)
        {
            if (importPaths[i] is { } known) return known;
            if (depth > imports.Length) throw new InvalidDataException("its imports are inside each other in a circle");
            var outer = imports[i].OuterIndex;
            var own = NameOf(imports[i].ObjectName);
            return importPaths[i] = outer == null || outer.IsNull ? own
                : outer.IsImport ? ImportPath(-outer.Index - 1, depth + 1) + "/" + own
                : throw new InvalidDataException($"import {own} is inside an export");
        }

        var importMap = new ulong[imports.Length];
        var importedPackages = new List<ulong>();
        for (var i = 0; i < imports.Length; i++)
        {
            var path = ImportPath(i);
            var isPackage = imports[i].OuterIndex is not { IsNull: false };
            if (path.StartsWith("/Script/", StringComparison.OrdinalIgnoreCase)) importMap[i] = ScriptImport | ImportHashOf(path);
            else if (!isPackage) importMap[i] = PackageImport | ImportHashOf(path);
            else
            {
                importMap[i] = Null;
                var id = PackageIdOf(path);
                if (!importedPackages.Contains(id)) importedPackages.Add(id);
            }
        }

        ulong ObjectIndex(FPackageIndex? index) => index == null || index.IsNull ? Null
            : index.IsImport ? importMap[-index.Index - 1] : (ulong) (index.Index - 1);

        var exportPaths = new string?[exports.Length];
        string ExportPath(int i, int depth = 0)
        {
            if (exportPaths[i] is { } known) return known;
            if (depth > exports.Length) throw new InvalidDataException("its exports are inside each other in a circle");
            var outer = exports[i].OuterIndex;
            var own = NameOf(exports[i].ObjectName);
            return exportPaths[i] = (outer == null || outer.IsNull ? gamePath : outer.IsExport ? ExportPath(outer.Index - 1, depth + 1) : ImportPath(-outer.Index - 1)) + "/" + own;
        }

        var order = BundleOrder(package, header);

        // Sizes, then the pieces in the order the loader expects them.
        var nameBlob = NameBlob(names, out var nameHashes);
        var importMapOffset = Align(SummarySize + nameBlob.Length, 8) + nameHashes.Length;
        var exportMapOffset = importMapOffset + imports.Length * 8;
        var bundlesOffset = exportMapOffset + exports.Length * ExportEntrySize;
        var graphOffset = bundlesOffset + 8 + order.Count * 8;
        var graphSize = 4 + importedPackages.Sum(id => 8 + 4 + 8 * bundlesOf(id));
        var headerSize = graphOffset + graphSize;

        using var output = new MemoryStream();
        using var w = new BinaryWriter(output);
        w.Write(nameIndex); w.Write(nameNumber);                                  // Name
        w.Write(nameIndex); w.Write(nameNumber);                                  // SourceName
        w.Write((uint) package.Summary.PackageFlags);
        w.Write((uint) package.Summary.TotalHeaderSize);                 // CookedHeaderSize
        w.Write(SummarySize); w.Write(nameBlob.Length);
        w.Write(importMapOffset - nameHashes.Length); w.Write(nameHashes.Length);
        w.Write(importMapOffset);
        w.Write(exportMapOffset);
        w.Write(bundlesOffset);
        w.Write(graphOffset); w.Write(graphSize);
        w.Write(0);
        w.Write(nameBlob);
        while (output.Position % 8 != 0) w.Write((byte) 0);
        w.Write(nameHashes);
        foreach (var i in importMap) w.Write(i);
        for (var i = 0; i < exports.Length; i++)
        {
            var e = exports[i];
            w.Write((ulong) e.SerialOffset);
            w.Write((ulong) e.SerialSize);
            w.Write(e.ObjectName.Index); w.Write(e.ObjectName.Number);
            w.Write(ObjectIndex(e.OuterIndex));
            w.Write(ObjectIndex(e.ClassIndex));
            w.Write(ObjectIndex(e.SuperIndex));
            w.Write(ObjectIndex(e.TemplateIndex));
            w.Write((e.ObjectFlags & PublicFlag) != 0 ? PackageImport | ImportHashOf(ExportPath(i)) : Null);
            w.Write(e.ObjectFlags);
            w.Write((byte) (e.NotForClient ? 1 : e.NotForServer ? 2 : 0)); // EExportFilterFlags
            w.Write((byte) 0); w.Write((ushort) 0);
        }
        w.Write(0); w.Write(order.Count);                                // FExportBundleHeader
        foreach (var (export, serialize) in order) { w.Write(export); w.Write(serialize ? 1 : 0); }
        w.Write(importedPackages.Count);
        foreach (var id in importedPackages.Order())                     // UnrealPak lists them by id here
        {
            // An arc for each of the package's bundles: ours, bundle 0, waits for all of it.
            w.Write(id); w.Write(bundlesOf(id));
            for (var from = 0; from < bundlesOf(id); from++) { w.Write(from); w.Write(0); }
        }
        if (output.Position != headerSize) throw new InvalidDataException($"{gamePath}: header is {output.Position} bytes, not {headerSize}");

        var total = package.Summary.TotalHeaderSize;
        foreach (var (export, serialize) in order)
        {
            if (!serialize) continue;
            var (offset, size) = (exports[export].SerialOffset, exports[export].SerialSize);
            if (offset >= total) w.Write(exportData, checked((int) (offset - total)), checked((int) size));
            else w.Write(header, checked((int) offset), checked((int) size));
        }
        w.Flush();
        return new ContainerPackage
        {
            Name = gamePath, Id = PackageIdOf(gamePath), Data = output.ToArray(), ExportBundlesSize = output.Length, ExportCount = exports.Length,
            ImportedPackages = importedPackages.ToArray(),
        };
    }

    /// <summary>FName's split of a name that ends in _ and a number (no leading zero, below 2^31) into text and number + 1.</summary>
    private static (string text, int number) SplitName(string name)
    {
        var digits = name.Length - name.AsSpan().TrimEnd("0123456789").Length;
        var start = name.Length - digits;
        return digits is > 0 and <= 10 && start > 1 && name[start - 1] == '_' && (digits == 1 || name[start] != '0')
               && int.TryParse(name.AsSpan(start), out var number) && number < int.MaxValue
            ? (name[..(start - 1)], number + 1) : (name, 0);
    }

    private static string NameOf(FName name) => name.Number == 0 ? name.PlainText : $"{name.PlainText}_{name.Number - 1}";

    /// <summary>
    /// The order the exports are created and serialized in: each step after the ones the package's preload dependencies
    /// name for it, the lowest export first.
    /// </summary>
    private static List<(int export, bool serialize)> BundleOrder(Package package, byte[] header)
    {
        // CUE4Parse doesn't read the preload dependencies of a cooked package: package indices, as in the import table.
        var dependencies = package.Summary.PreloadDependencyOffset;
        var exports = package.ExportMap;
        var before = new List<int>[exports.Length * 2];                  // node: export * 2, + 1 for its serialize step
        for (var i = 0; i < exports.Length; i++)
        {
            var create = before[i * 2] = [];
            var serialize = before[i * 2 + 1] = [i * 2];
            var run = exports[i].FirstExportDependency;
            if (run < 0) continue;
            void Take(int count, List<int> node, int step)
            {
                for (var n = 0; n < count; n++, run++)
                    if (BitConverter.ToInt32(header, dependencies + run * 4) is > 0 and var dep) node.Add((dep - 1) * 2 + step);
            }
            Take(exports[i].SerializationBeforeSerializationDependencies, serialize, 1);
            Take(exports[i].CreateBeforeSerializationDependencies, serialize, 0);
            Take(exports[i].SerializationBeforeCreateDependencies, create, 1);
            Take(exports[i].CreateBeforeCreateDependencies, create, 0);
        }

        var after = new List<int>[before.Length];
        var open = new int[before.Length];
        for (var n = 0; n < before.Length; n++) after[n] = [];
        for (var n = 0; n < before.Length; n++)
            foreach (var b in before[n]) { after[b].Add(n); open[n]++; }
        var ready = new PriorityQueue<int, int>();
        for (var n = 0; n < before.Length; n++) if (open[n] == 0) ready.Enqueue(n, n);
        var order = new List<(int, bool)>(before.Length);
        while (ready.TryDequeue(out var node, out _))
        {
            order.Add((node / 2, node % 2 == 1));
            foreach (var next in after[node]) if (--open[next] == 0) ready.Enqueue(next, next);
        }
        if (order.Count != before.Length) throw new InvalidDataException("the package's preload dependencies go in a circle");
        return order;
    }

    /// <summary>
    /// The names as SaveNameBatch writes them: a big-endian length (top bit: UTF-16) and the characters of each; the
    /// hashes are the algorithm's id, then each lower-case name's CityHash64.
    /// </summary>
    private static byte[] NameBlob(List<string> names, out byte[] hashes)
    {
        using var blob = new MemoryStream();
        hashes = new byte[8 + names.Count * 8];
        BinaryPrimitives.WriteUInt64LittleEndian(hashes, 0xC1640000);
        Span<byte> length = stackalloc byte[2];
        for (var i = 0; i < names.Count; i++)
        {
            var wide = names[i].Any(c => c >= 128);
            var encoding = wide ? Encoding.Unicode : Encoding.ASCII;
            BinaryPrimitives.WriteUInt16BigEndian(length, (ushort) (names[i].Length | (wide ? 0x8000 : 0)));
            blob.Write(length);
            if (wide && blob.Position % 2 != 0) blob.WriteByte(0);
            blob.Write(encoding.GetBytes(names[i]));
            BinaryPrimitives.WriteUInt64LittleEndian(hashes.AsSpan(8 + i * 8), CityHash.CityHash64(encoding.GetBytes(names[i].ToLowerInvariant())));
        }
        return blob.ToArray();
    }

    private static int Align(int value, int to) => (value + to - 1) / to * to;
}
