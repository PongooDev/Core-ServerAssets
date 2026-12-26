using System.Collections.Concurrent;
using CUE4Parse.FileProvider.Objects;
using CUE4Parse.FileProvider.Vfs;
using CUE4Parse.MappingsProvider;
using CUE4Parse.UE4.Assets;
using CUE4Parse.UE4.IO.Objects;
using CUE4Parse.UE4.Versions;
using CUE4Parse.UE4.VirtualFileSystem;

namespace ServerAssetsExtractor;

/// <summary>A provider over exactly the pak and container (.utoc) files given (so Core's own installed pak is never read).</summary>
public sealed class PakListProvider(IEnumerable<FileInfo> paks, VersionContainer versions)
    : AbstractVfsFileProvider(versions, StringComparer.OrdinalIgnoreCase)
{
    private readonly List<FileInfo> _paks = paks.ToList();

    /// <summary>
    /// No mappings: CUE4Parse refuses to open a package with unversioned properties (Chapter 2's) without any, though
    /// they are only needed to read property values, which this tool never does.
    /// </summary>
    private sealed class NoMappings : ITypeMappingsProvider
    {
        public TypeMappings? MappingsForGame { get; } = new();
        public void Load(string path, StringComparer? pathComparer = null) { }
        public void Load(byte[] bytes, StringComparer? pathComparer = null) { }
        public void Reload() { }
    }

    public override void Initialize()
    {
        MappingsContainer = new NoMappings();
        foreach (var pak in _paks) RegisterVfs(pak);
    }
}

/// <summary>A navigation export; Tiles is the number of built Recast tiles in it (counted for navmesh exports in levels).</summary>
public sealed record NavExport(string ExportName, string Class, long SerialSize, int Tiles = 0);

public sealed class PackageInfo
{
    public required string Path;          // pak path without extension, e.g. FortniteGame/Content/Athena/Maps/Athena_Terrain
    public required GameFile Main;        // the .uasset or .umap
    public GameFile? Uexp;
    public List<GameFile> Bulk = [];      // .ubulk / .uptnl
    public string Class = "";
    public string? Error;
    public bool IsMap => Main.Extension.Equals("umap", StringComparison.OrdinalIgnoreCase);
    public List<NavExport> Nav = [];
    /// <summary>The class of every export in the package (levels and Blueprints hold many).</summary>
    public HashSet<string> ExportClasses = new(StringComparer.OrdinalIgnoreCase);
    public bool Keep;
    public string Why = "";
    public int GameplayExports;           // exports of gameplay classes (for levels)
    public string? GameplayExample;       // one of them, for the report
    public string? HlodImport;            // the first imported package path that marks the package as HLOD content

    /// <summary>
    /// True for a package in an IoStore container (.ucas, UE 4.26: 14.40 on). Its header isn't a .uasset's, so its bytes
    /// can't go in a pak: the old loader can't read them, and the container loader reads no pak.
    /// </summary>
    public bool InContainer => Main is FIoStoreEntry;

    /// <summary>
    /// A navmesh export: a navmesh actor (RecastNavMesh or a subclass such as FortNavMesh or AthenaNavMesh), whose
    /// export holds the tile data, or a navmesh data chunk (RecastNavMeshDataChunk, a streamed sublevel's tiles).
    /// </summary>
    public bool HasNavMesh => Nav.Any(n => IsNavMeshClass(n.Class) && !n.ExportName.StartsWith("Default__"));

    /// <summary>The built Recast tiles in the package's navmesh exports (0 for a navmesh actor nothing was built into).</summary>
    public int NavMeshTiles => Nav.Where(n => IsNavMeshClass(n.Class) && !n.ExportName.StartsWith("Default__")).Sum(n => n.Tiles);

    // The suffix is matched with its case, so a behavior tree task such as FortBTTask_TakerMoveToNavmesh isn't one.
    public static bool IsNavMeshClass(string cls) =>
        cls.Contains("RecastNavMesh", StringComparison.OrdinalIgnoreCase)
        || cls.EndsWith("NavMesh", StringComparison.Ordinal)
        || cls.EndsWith("NavMesh_C", StringComparison.Ordinal);

    /// <summary>
    /// Counts the built Recast tiles in a navmesh export's data: each tile is serialized with a dtMeshHeader, which
    /// starts with DT_NAVMESH_MAGIC ('DNAV') and DT_NAVMESH_VERSION (7 in UE 4.19 to 4.21).
    /// </summary>
    public static int CountRecastTiles(ReadOnlySpan<byte> data)
    {
        ReadOnlySpan<byte> header = [(byte) 'V', (byte) 'A', (byte) 'N', (byte) 'D', 7, 0, 0, 0];
        var tiles = 0;
        for (var at = 0; ;)
        {
            var i = data[at..].IndexOf(header);
            if (i < 0) return tiles;
            tiles++;
            at += i + header.Length;
        }
    }

    public long HeaderSize => Main.Size + (Uexp?.Size ?? 0);
    public long BulkSize => Bulk.Sum(b => b.Size);

    /// <summary>/Game/... style name, as in manifest.json's contents.</summary>
    public string GamePath => ToGamePath(Path);

    public static string ToGamePath(string pakPath)
    {
        var i = pakPath.IndexOf("/Content/", StringComparison.OrdinalIgnoreCase);
        if (i < 0) return "/" + pakPath;
        var root = pakPath[..i];
        var rest = pakPath[(i + "/Content/".Length)..];
        if (root.Equals("Engine", StringComparison.OrdinalIgnoreCase)) return "/Engine/" + rest;
        if (root.EndsWith("Game", StringComparison.OrdinalIgnoreCase) && !root.Contains('/')) return "/Game/" + rest;
        // Plugins: .../Plugins/<...>/<Name>/Content/x -> /<Name>/x
        var name = root[(root.LastIndexOf('/') + 1)..];
        return "/" + name + "/" + rest;
    }
}

public static class Scanner
{
    /// <summary>
    /// The loose files (everything but packages and their payloads), one per path. A path can be in more than one
    /// mounted pak: Season 10's pakchunkearly carries copies of the config files pakchunk0 has, and writing both puts
    /// the same name in the pak twice. CUE4Parse then sees one file for the path while the index lists two, which is
    /// the failure verify reports ("CUE4Parse sees 1000 files, the index has 1001").
    /// </summary>
    public static List<GameFile> LooseFiles(AbstractVfsFileProvider provider, out int duplicates)
    {
        var kept = new Dictionary<string, GameFile>(provider.PathComparer);
        duplicates = 0;
        foreach (var file in provider.Files.Values)
        {
            if (file.IsUePackage || file.IsUePackagePayload) continue;
            if (!kept.TryGetValue(file.Path, out var current)) kept[file.Path] = file;
            else
            {
                duplicates++;
                if (MountsFirst(file, current)) kept[file.Path] = file;
            }
        }
        return kept.Values.OrderBy(f => f.Path, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>
    /// True if a running game loads <paramref name="candidate"/> rather than <paramref name="current"/> for their path:
    /// the higher read order wins, and on a tie the pak mounted first, because FPakPlatformFile::Mount adds a pak to
    /// PakFiles and stable-sorts it by read order, so the pak mounted first keeps its place, and FindFileInPakFiles
    /// returns the first pak with the file. MountAllPakFiles mounts one folder's paks in descending path order.
    /// </summary>
    private static bool MountsFirst(GameFile candidate, GameFile current)
    {
        var (candidateOrder, currentOrder) = (ReadOrder(candidate), ReadOrder(current));
        if (candidateOrder != currentOrder) return candidateOrder > currentOrder;
        return string.Compare(PakPath(candidate), PakPath(current), StringComparison.OrdinalIgnoreCase) > 0;
    }

    private static long ReadOrder(GameFile file) => file is VfsEntry { Vfs: { } vfs } ? vfs.ReadOrder : 0;

    private static string PakPath(GameFile file) => file is VfsEntry { Vfs: { } vfs } ? vfs.Path : "";

    /// <summary>Groups the mounted files into packages and reads each package's header to find its main class.</summary>
    public static List<PackageInfo> Scan(AbstractVfsFileProvider provider, Rules rules, Action<int, int> progress)
    {
        var byPath = new Dictionary<string, PackageInfo>(StringComparer.OrdinalIgnoreCase);
        var payloads = new List<GameFile>();
        foreach (var file in provider.Files.Values)
        {
            if (file.IsUePackage)
            {
                byPath[file.PathWithoutExtension] = new PackageInfo { Path = file.PathWithoutExtension, Main = file };
            }
            else if (file.IsUePackagePayload)
            {
                payloads.Add(file);
            }
        }

        foreach (var p in payloads)
        {
            if (!byPath.TryGetValue(p.PathWithoutExtension, out var pkg)) continue;
            if (p.Extension.Equals("uexp", StringComparison.OrdinalIgnoreCase)) pkg.Uexp = p;
            else pkg.Bulk.Add(p);
        }

        var list = byPath.Values.OrderBy(p => p.Path, StringComparer.OrdinalIgnoreCase).ToList();
        var done = 0;
        var containerClasses = new ContainerClasses();
        Parallel.ForEach(list, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) }, pkg =>
        {
            if (pkg.InContainer) ClassifyContainerPackage(provider, rules, pkg, containerClasses);
            else Classify(provider, rules, pkg);
            var n = Interlocked.Increment(ref done);
            if (n % 500 == 0 || n == list.Count) progress(n, list.Count);
        });
        containerClasses.Resolve(rules);
        return list;
    }

    private static void Classify(AbstractVfsFileProvider provider, Rules rules, PackageInfo pkg)
    {
        try
        {
            // Only the .uasset/.umap header is read: the export table says each export's class. Exports themselves
            // (and the .uexp) are not loaded.
            var package = new Package(pkg.Main.CreateReader(), null, (CUE4Parse.UE4.Readers.FArchive?) null, null, provider, true);
            var name = pkg.Main.NameWithoutExtension;
            var exports = package.ExportMap;

            CUE4Parse.UE4.Objects.UObject.FObjectExport? main =
                exports.FirstOrDefault(e => e.ObjectName.Text.Equals(name, StringComparison.OrdinalIgnoreCase))
                ?? exports.FirstOrDefault(e => e.ObjectName.Text.Equals(name + "_C", StringComparison.OrdinalIgnoreCase))
                ?? exports.FirstOrDefault(e => e.IsAsset)
                ?? exports.FirstOrDefault(e => (e.OuterIndex == null || e.OuterIndex.IsNull) && !e.ObjectName.Text.StartsWith("Default__"))
                ?? exports.FirstOrDefault();
            pkg.Class = main == null ? "<no exports>" : ClassOf(package, main);

            var hasNavMeshExport = pkg.IsMap && pkg.Uexp != null && exports.Any(e => PackageInfo.IsNavMeshClass(ClassOf(package, e)));
            using var uexp = hasNavMeshExport ? pkg.Uexp!.CreateReader() : null;
            foreach (var e in exports)
            {
                var cls = ClassOf(package, e);
                pkg.ExportClasses.Add(cls);
                if (rules.IsNavigationClass(cls))
                {
                    // A level's navmesh export is read to count its built tiles: an actor with none holds no navmesh.
                    var tiles = 0;
                    if (uexp != null && PackageInfo.IsNavMeshClass(cls) && !e.ObjectName.Text.StartsWith("Default__"))
                    {
                        uexp.Position = e.SerialOffset - package.Summary.TotalHeaderSize;
                        tiles = PackageInfo.CountRecastTiles(uexp.ReadBytes((int) e.SerialSize));
                    }
                    pkg.Nav.Add(new NavExport(e.ObjectName.Text, cls, e.SerialSize, tiles));
                }
                if (pkg.IsMap && rules.IsGameplayLevelClass(cls)) { pkg.GameplayExports++; pkg.GameplayExample ??= cls; }
            }

            // Imported packages (outermost imports) that mark this one as HLOD content.
            foreach (var imp in package.ImportMap)
            {
                if (imp.OuterIndex is { IsNull: false }) continue;
                if (rules.ImportExclusion(imp.ObjectName.Text) is { } hit) { pkg.HlodImport = imp.ObjectName.Text + " (" + hit + ")"; break; }
            }
        }
        catch (Exception ex)
        {
            pkg.Class = "<unreadable>";
            pkg.Error = ex.GetType().Name + ": " + ex.Message;
        }
    }

    /// <summary>
    /// A container package names a class of another package (a Blueprint's) only by the hash of its path. The hashes of
    /// every scanned package's own public exports are collected here, and such classes get their names after the scan.
    /// </summary>
    private sealed class ContainerClasses
    {
        private readonly ConcurrentDictionary<ulong, string> _names = new();
        private readonly ConcurrentBag<(PackageInfo pkg, ulong main, ulong[] others)> _waiting = [];

        public void AddExport(ulong hash, string name) => _names.TryAdd(hash, name);
        public void Wait(PackageInfo pkg, ulong main, ulong[] others) => _waiting.Add((pkg, main, others));

        public void Resolve(Rules rules)
        {
            foreach (var (pkg, main, others) in _waiting)
            {
                if (main != 0) pkg.Class = NameOf(main);
                foreach (var hash in others)
                {
                    var cls = NameOf(hash);
                    pkg.ExportClasses.Add(cls);
                    if (pkg.IsMap && rules.IsGameplayLevelClass(cls)) { pkg.GameplayExports++; pkg.GameplayExample ??= cls; }
                }
            }
        }

        private string NameOf(ulong hash) => _names.TryGetValue(hash, out var name) ? name : $"<class {hash:X16}>";
    }

    /// <summary>Classify for a package in an IoStore container: the same facts, from the container's package header.</summary>
    private static void ClassifyContainerPackage(AbstractVfsFileProvider provider, Rules rules, PackageInfo pkg, ContainerClasses classes)
    {
        try
        {
            var entry = (FIoStoreEntry) pkg.Main;
            var header = entry.IoStoreReader.ContainerHeader;
            var data = entry.Read();
            var package = new IoPackage(new CUE4Parse.UE4.Readers.FByteArchive(pkg.Main.Path, data, provider.Versions), header,
                (CUE4Parse.UE4.Readers.FArchive?) null, null, provider);
            var name = pkg.Main.NameWithoutExtension;
            var exports = package.ExportMap;
            var names = exports.Select(e => package.CreateFNameFromMappedName(e.ObjectName).Text).ToArray();

            for (var i = 0; i < exports.Length; i++)
                if (exports[i].GlobalImportIndex.IsPackageImport) classes.AddExport(exports[i].GlobalImportIndex.TypeAndId, names[i]);

            // Null for a class of another package, named after the scan.
            string? ClassAt(int i)
            {
                var idx = exports[i].ClassIndex;
                if (idx.IsNull) return "Class";
                if (idx.IsExport) return idx.AsExport < names.Length ? names[idx.AsExport] : "<unknown>";
                if (idx.IsScriptImport)
                    return provider.GlobalData is { } global && global.ScriptObjectEntriesMap.TryGetValue(idx, out var script)
                        ? global.GlobalNameMap[(int) script.ObjectName.NameIndex].Name ?? "<unknown>" : "<unknown>";
                return null;
            }

            int Find(Func<int, bool> f) { for (var i = 0; i < exports.Length; i++) if (f(i)) return i; return -1; }
            var main = Find(i => names[i].Equals(name, StringComparison.OrdinalIgnoreCase));
            if (main < 0) main = Find(i => names[i].Equals(name + "_C", StringComparison.OrdinalIgnoreCase));
            if (main < 0) main = Find(i => exports[i].OuterIndex.IsNull && !names[i].StartsWith("Default__"));
            if (main < 0 && exports.Length > 0) main = 0;
            var mainClass = main < 0 ? "<no exports>" : ClassAt(main);
            pkg.Class = mainClass ?? "<unknown>";

            var others = new List<ulong>();
            for (var i = 0; i < exports.Length; i++)
            {
                if (ClassAt(i) is not { } cls) { others.Add(exports[i].ClassIndex.TypeAndId); continue; }
                pkg.ExportClasses.Add(cls);
                if (rules.IsNavigationClass(cls))
                {
                    // The exports follow the header in bundle order, not at their cooked offsets: the package's tiles
                    // are counted once, for its first navmesh export.
                    var tiles = pkg.IsMap && PackageInfo.IsNavMeshClass(cls) && !names[i].StartsWith("Default__") && pkg.NavMeshTiles == 0
                        ? PackageInfo.CountRecastTiles(data) : 0;
                    pkg.Nav.Add(new NavExport(names[i], cls, (long) exports[i].CookedSerialSize, tiles));
                }
                if (pkg.IsMap && rules.IsGameplayLevelClass(cls)) { pkg.GameplayExports++; pkg.GameplayExample ??= cls; }
            }
            if (others.Count > 0 || mainClass == null)
                classes.Wait(pkg, mainClass == null ? exports[main].ClassIndex.TypeAndId : 0, others.ToArray());

            foreach (var id in provider.TryFindStoreEntry(entry.ChunkId.AsPackageId())?.ImportedPackages ?? [])
            {
                if (!provider.FilesById.TryGetValue(id, out var file)) continue;
                var import = PackageInfo.ToGamePath(file.PathWithoutExtension);
                if (rules.ImportExclusion(import) is { } hit) { pkg.HlodImport = import + " (" + hit + ")"; break; }
            }
        }
        catch (Exception ex)
        {
            pkg.Class = "<unreadable>";
            pkg.Error = ex.GetType().Name + ": " + ex.Message;
        }
    }

    /// <summary>The export's class name, read straight from the import/export tables (no other package is loaded).</summary>
    private static string ClassOf(Package package, CUE4Parse.UE4.Objects.UObject.FObjectExport e)
    {
        var idx = e.ClassIndex;
        if (idx == null || idx.IsNull) return "Class";
        if (idx.IsImport && -idx.Index - 1 < package.ImportMap.Length) return package.ImportMap[-idx.Index - 1].ObjectName.Text;
        if (idx.IsExport && idx.Index - 1 < package.ExportMap.Length) return package.ExportMap[idx.Index - 1].ObjectName.Text;
        return "<unknown>";
    }
}