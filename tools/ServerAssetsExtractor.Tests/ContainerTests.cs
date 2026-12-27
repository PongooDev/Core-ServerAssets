using System.Text;
using CUE4Parse.UE4.IO;
using CUE4Parse.UE4.IO.Objects;
using CUE4Parse.UE4.Versions;
using ServerAssetsExtractor;

namespace ServerAssetsExtractor.Tests;

/// <summary>
/// 14.40 looks packages up in IoStore containers only, so a server-assets pak's packages reach it as a container. The
/// package here is written by hand as UE 4.26 cooks one: a Blueprint-like object in /Game/Test/Thing_12 whose class is
/// a script class, with an inner object that has to be serialized before it.
/// </summary>
public sealed class ContainerTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "sae-tests-" + Guid.NewGuid().ToString("N"));
    private static readonly VersionContainer Versions = new(EGame.GAME_UE4_26);

    public ContainerTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        try { Directory.Delete(_root, true); } catch { }
    }

    [Fact]
    public void WritesAPaksPackagesAsAContainer()
    {
        var pak = Path.Combine(_root, "ServerAssets-CL-14550713.pak");
        WritePackagePak(pak);
        // The "game": a container with the package the test's package imports.
        var game = Path.Combine(_root, "game");
        Directory.CreateDirectory(game);
        using (var w = new PakWriter(Path.Combine(game, "pakchunk0.pak"))) { w.Add("a.txt", [1]); w.Finish(); }
        WriteContainer(Path.Combine(game, "pakchunk0.ucas"), "/Game/Other/Base");

        var outDir = Path.Combine(_root, "out");
        Assert.Equal(0, Program.Main(["container", pak, "--game", game, "--ue", "4.26", "--out", outDir]));

        using var provider = new PakListProvider([new FileInfo(Path.Combine(outDir, "ServerAssets-CL-14550713.utoc"))], Versions);
        provider.Initialize();
        Assert.Equal(1, provider.Mount());
        provider.PostMount();
        var file = Assert.IsType<FIoStoreEntry>(Assert.Single(provider.Files.Values));
        Assert.Equal("FortniteGame/Content/Test/Thing_12.uasset", file.Path);
        // An id of its own, which the header redirects the game's to.
        Assert.Equal(new Dictionary<ulong, ulong> { [file.ChunkId.ChunkId] = FPackageId.FromName("/Game/Test/Thing_12").id }, RedirectsOf(Path.Combine(outDir, "ServerAssets-CL-14550713.utoc")));
        Assert.NotEqual(FPackageId.FromName("/Game/Test/Thing_12").id, file.ChunkId.ChunkId);

        var data = file.Read();
        // CUE4Parse opens a container package only with a game's global.utoc, so the export map is read here.
        var exports = BitConverter.ToInt32(data, 44);
        ulong Field(int export, int offset) => BitConverter.ToUInt64(data, exports + export * 72 + offset);
        const int number = 20, outer = 24, cls = 32, template = 48, global = 56;
        Assert.Equal(exports + 2 * 72, BitConverter.ToInt32(data, 48));
        Assert.Equal(13, BitConverter.ToInt32(data, exports + number));
        Assert.Equal(1ul << 62 | ContainerPackage.ImportHashOf("/Script/Engine.DataAsset"), Field(0, cls));
        Assert.Equal(2ul << 62 | ContainerPackage.ImportHashOf("/Game/Other/Base.Base"), Field(0, template));
        Assert.Equal(2ul << 62 | ContainerPackage.ImportHashOf("/Game/Test/Thing_12.Thing_12"), Field(0, global));
        Assert.Equal(0ul, Field(1, outer));
        Assert.Equal(ulong.MaxValue, Field(1, global));                        // not a public object
        // The name of the package itself is split as an FName is: /Game/Test/Thing and 12 + 1.
        Assert.Equal(13, BitConverter.ToInt32(data, 4));
        // The inner object is serialized first, so its data comes first.
        Assert.Equal("innerOUTER", Encoding.ASCII.GetString(data[^10..]));

        var entry = provider.TryFindStoreEntry(file.ChunkId.AsPackageId());
        Assert.NotNull(entry);
        Assert.Equal(2, entry.ExportCount);
        Assert.Equal([FPackageId.FromName("/Game/Other/Base").id], entry.ImportedPackages.Select(p => p.id));
        Assert.True(File.Exists(Path.Combine(outDir, "ServerAssets-CL-14550713.pak")));
        Assert.True(File.Exists(Path.Combine(outDir, "ServerAssets-CL-14550713.sig")));
    }

    [Fact]
    public void FailsWhenAnImportedPackageIsNowhere()
    {
        var pak = Path.Combine(_root, "ServerAssets-CL-14550713.pak");
        WritePackagePak(pak);
        var game = Path.Combine(_root, "game");
        Directory.CreateDirectory(game);
        using (var w = new PakWriter(Path.Combine(game, "pakchunk0.pak"))) { w.Add("a.txt", [1]); w.Finish(); }
        WriteContainer(Path.Combine(game, "pakchunk0.ucas"), "/Game/Other/SomethingElse");
        Assert.Equal(3, Program.Main(["container", pak, "--game", game, "--ue", "4.26", "--out", Path.Combine(_root, "out")]));
    }

    /// <summary>The pak of WritePackagePak, a game with the package it imports, and the output folder.</summary>
    private (string pak, string game, string outDir) Setup(string imported = "/Game/Other/Base", ulong[]? importsBack = null, int outer = 0, bool shortData = false)
    {
        var pak = Path.Combine(_root, "ServerAssets-CL-14550713.pak");
        WritePackagePak(pak, outer, shortData);
        var game = Path.Combine(_root, "game");
        Directory.CreateDirectory(game);
        using (var w = new PakWriter(Path.Combine(game, "pakchunk0.pak"))) { w.Add("a.txt", [1]); w.Finish(); }
        WriteContainer(Path.Combine(game, "pakchunk0.ucas"), imported, importsBack);
        return (pak, game, Path.Combine(_root, "out"));
    }

    private static (int code, string output) Run(params string[] args)
    {
        var (stdout, stderr) = (Console.Out, Console.Error);
        var text = new StringWriter(); // not disposed: another test class may be writing to the console
        Console.SetOut(text);
        Console.SetError(text);
        try { return (Program.Main(args), text.ToString()); }
        finally { Console.SetOut(stdout); Console.SetError(stderr); }
    }

    [Theory]
    [InlineData(-3, false)] // an import inside itself
    [InlineData(0, true)]   // the .uexp ends too early
    public void ADamagedPackageLeavesNoContainer(int outer, bool shortData)
    {
        var (pak, game, outDir) = Setup(outer: outer, shortData: shortData);
        var (code, output) = Run("container", pak, "--game", game, "--ue", "4.26", "--out", outDir);
        Assert.Equal(2, code);
        Assert.Contains("/Game/Test/Thing_12 can't be converted", output);
        Assert.Empty(Directory.GetFiles(outDir));
    }

    [Fact]
    public void ADamagedOrCutPakIsRefused()
    {
        var (pak, game, outDir) = Setup();
        var good = File.ReadAllBytes(pak);
        // One changed byte in the first file's data: the pak still mounts.
        var bytes = good.ToArray();
        bytes[60] ^= 1;
        File.WriteAllBytes(pak, bytes);
        var (code, output) = Run("container", pak, "--game", game, "--ue", "4.26", "--out", outDir);
        Assert.Equal(2, code);
        Assert.Contains("is damaged", output);
        File.WriteAllBytes(pak, good[..^100]);
        Assert.Equal(2, Run("container", pak, "--game", game, "--ue", "4.26", "--out", outDir).code);
        File.WriteAllBytes(pak, good[..20]);
        Assert.Equal(2, Run("container", pak, "--game", game, "--ue", "4.26", "--out", outDir).code);
        Assert.False(Directory.Exists(outDir) && Directory.GetFiles(outDir).Length > 0);
    }

    [Fact]
    public void AContainerOfTheGameThatCantBeReadIsNamed()
    {
        var (pak, game, outDir) = Setup();
        File.WriteAllBytes(Path.Combine(game, "pakchunk1.utoc"), File.ReadAllBytes(Path.Combine(game, "pakchunk0.utoc"))[..100]);
        File.WriteAllBytes(Path.Combine(game, "pakchunk1.ucas"), []);
        Assert.Contains("pakchunk1.utoc", Run("container", pak, "--game", game, "--ue", "4.26", "--out", outDir).output);
    }

    [Fact]
    public void SaysWhichNamesArentInThePak()
    {
        var (pak, game, outDir) = Setup();
        var (code, output) = Run("container", pak, "--game", game, "--ue", "4.26", "--out", outDir, "--package", "/Game/Test/*", "--package", "/Game/Nowhere/*");
        Assert.Equal(0, code);
        Assert.Contains("/Game/Nowhere/*", output);
    }

    [Fact]
    public void WarnsOfAGamePackageThatImportsOursBack()
    {
        var (pak, game, outDir) = Setup(importsBack: [ContainerPackage.PackageIdOf("/Game/Test/Thing_12")]);
        Assert.Contains("import them back", Run("container", pak, "--game", game, "--ue", "4.26", "--out", outDir).output);
    }

    [Theory]
    [InlineData(2, true)]   // as many exports as ours: it keeps the game's id
    [InlineData(1, false)]
    public void APackageTheGameWaitsForKeepsTheGamesId(int gameExports, bool keeps)
    {
        var (pak, game, outDir) = Setup();
        var thing = ContainerPackage.PackageIdOf("/Game/Test/Thing_12");
        using (var w = new ContainerWriter(Path.Combine(game, "pakchunk1.ucas")))
        {
            w.Add("FortniteGame/Content/Test/Thing_12.uasset", Package("/Game/Test/Thing_12", new byte[64]) with { ExportCount = gameExports });
            w.Add("FortniteGame/Content/Test/Child.uasset", Package("/Game/Test/Child", new byte[64]) with { ImportedPackages = [thing] });
            w.Finish();
        }
        var (code, output) = Run("container", pak, "--game", game, "--ue", "4.26", "--out", outDir, "--name", "Kept");
        Assert.Equal(0, code);
        var redirects = RedirectsOf(Path.Combine(outDir, "Kept.utoc"));
        if (keeps) Assert.Empty(redirects); else Assert.Equal(thing, Assert.Single(redirects).Value);
        Assert.Equal(!keeps, output.Contains("don't wait for it"));
    }

    [Fact]
    public void NeverWritesIntoTheGame()
    {
        var (pak, game, _) = Setup();
        var before = Directory.GetFileSystemEntries(game);
        Assert.Equal(2, Run("container", pak, "--game", game, "--ue", "4.26", "--out", Path.Combine(game, "out")).code);
        Assert.Equal(before, Directory.GetFileSystemEntries(game));
    }

    [Fact]
    public void ReadsBackAContainerOfManyBlocksAndFolders()
    {
        var big = new byte[200_000];
        new Random(1).NextBytes(big.AsSpan(64)); // after a package summary without exports
        var ucas = Path.Combine(_root, "many.ucas");
        using (var w = new ContainerWriter(ucas))
        {
            for (var i = 0; i < 20; i++)
                w.Add($"FortniteGame/Content/F{i % 3}/G{i % 2}/P{i}.uasset", Package($"/Game/F{i % 3}/G{i % 2}/P{i}", big[..(i * 10_000 + 64)]));
            w.Finish();
        }
        using var provider = new PakListProvider([new FileInfo(Path.ChangeExtension(ucas, ".utoc"))], Versions);
        provider.Initialize();
        Assert.Equal(1, provider.Mount());
        Assert.Equal(20, provider.Files.Count);
        for (var i = 0; i < 20; i++)
            Assert.Equal(big[..(i * 10_000 + 64)], provider.Files[$"FortniteGame/Content/F{i % 3}/G{i % 2}/P{i}.uasset"].Read());
    }

    [Fact]
    public void RedirectedPackagesNameEachOtherByTheirNewIds()
    {
        ulong a = ContainerPackage.PackageIdOf("/Game/A"), b = ContainerPackage.PackageIdOf("/Game/B"), game = ContainerPackage.PackageIdOf("/Game/Other/Base");
        // Only the graph data: where it is, two packages waited for, no arcs.
        var data = new byte[88];
        BitConverter.TryWriteBytes(data.AsSpan(52), 60);
        BitConverter.TryWriteBytes(data.AsSpan(60), 2);
        BitConverter.TryWriteBytes(data.AsSpan(64), b);
        BitConverter.TryWriteBytes(data.AsSpan(76), game);
        var ucas = Path.Combine(_root, "own.ucas");
        ulong newA, newB;
        using (var w = new ContainerWriter(ucas, new HashSet<ulong> { a, b }))
        {
            w.Add("FortniteGame/Content/A.uasset", Package("/Game/A", data) with { ImportedPackages = [b, game] });
            w.Add("FortniteGame/Content/B.uasset", Package("/Game/B", new byte[64]));
            w.Finish();
            (newA, newB) = (w.IdFor(a), w.IdFor(b));
        }
        Assert.Equal(new Dictionary<ulong, ulong> { [newA] = a, [newB] = b }, RedirectsOf(Path.ChangeExtension(ucas, ".utoc")));
        using var provider = new PakListProvider([new FileInfo(Path.ChangeExtension(ucas, ".utoc"))], Versions);
        provider.Initialize();
        provider.Mount();
        var file = (FIoStoreEntry) provider.Files["FortniteGame/Content/A.uasset"];
        Assert.Equal(newA, file.ChunkId.ChunkId);
        var written = file.Read();
        Assert.Equal((newB, game), (BitConverter.ToUInt64(written, 64), BitConverter.ToUInt64(written, 76)));
        Assert.Equal([newB, game], provider.TryFindStoreEntry(file.ChunkId.AsPackageId())!.ImportedPackages.Select(i => i.id));
    }

    [Fact]
    public void ServerOnlyExportsLoadInTheClientsExecutable()
    {
        // Only the export map: three exports, for everyone, not for a client and not for a server.
        var data = new byte[60 + 3 * 72];
        BitConverter.TryWriteBytes(data.AsSpan(44), 60);
        BitConverter.TryWriteBytes(data.AsSpan(48), data.Length);
        BitConverter.TryWriteBytes(data.AsSpan(52), 60);
        (data[60 + 72 + 68], data[60 + 144 + 68]) = (1, 2);
        var ucas = Path.Combine(_root, "own.ucas");
        using (var w = new ContainerWriter(ucas))
        {
            w.Add("FortniteGame/Content/A.uasset", Package("/Game/A", data));
            w.Finish();
        }
        using var provider = new PakListProvider([new FileInfo(Path.ChangeExtension(ucas, ".utoc"))], Versions);
        provider.Initialize();
        provider.Mount();
        data[60 + 72 + 68] = 0;
        Assert.Equal(data, provider.Files["FortniteGame/Content/A.uasset"].Read());
    }

    private static Dictionary<ulong, ulong> RedirectsOf(string utoc)
    {
        using var reader = new IoStoreReader(new FileInfo(utoc), EIoStoreTocReadOptions.ReadDirectoryIndex, Versions);
        reader.Mount(StringComparer.OrdinalIgnoreCase);
        return ContainerSource.Redirects(reader.Read(reader.TocResource.ChunkIds.First(c => c.ChunkType == 10)));
    }

    [Fact]
    public void CopiesAPackageOfAContainerUnchanged()
    {
        var (pak, game, outDir) = Setup();
        Assert.Equal(0, Run("container", pak, "--game", game, "--ue", "4.26", "--out", outDir, "--name", "Other").code);
        var utoc = new FileInfo(Path.Combine(outDir, "Other.utoc"));
        using (var provider = new PakListProvider([utoc], Versions))
        using (var source = new ContainerSource(utoc, EGame.GAME_UE4_26))
        {
            provider.Initialize();
            provider.Mount();
            var file = Assert.IsType<FIoStoreEntry>(Assert.Single(provider.Files.Values));
            var package = source.Read(new PackageInfo { Path = file.PathWithoutExtension, Main = file });
            Assert.False(source.HasBulk(new PackageInfo { Path = file.PathWithoutExtension, Main = file }));
            Assert.Equal("/Game/Test/Thing_12", package.Name);
            Assert.Equal(file.Read(), package.Data);
            Assert.Equal((2, 1), (package.ExportCount, package.BundleCount));
            Assert.Equal([ContainerPackage.PackageIdOf("/Game/Other/Base")], package.ImportedPackages);
            Assert.Equal([(ContainerPackage.PackageIdOf("/Game/Other/Base"), 0)], package.WaitsFor());
        }
        // A changed copy in its place: the export data may differ, the header may not.
        using (var provider = new PakListProvider([utoc], Versions))
        using (var source = new ContainerSource(utoc, EGame.GAME_UE4_26))
        {
            provider.Initialize();
            provider.Mount();
            var info = new PackageInfo { Path = "FortniteGame/Content/Test/Thing_12", Main = provider.Files.Values.Single() };
            var copy = info.Main.Read();
            copy[^1] ^= 1;
            Assert.Equal(copy, source.Read(info, copy).Data);
            copy[BitConverter.ToInt32(copy, 52) + 4] ^= 1; // the id of the package it imports
            Assert.Throws<InvalidDataException>(() => source.Read(info, copy));
            Assert.Throws<InvalidDataException>(() => source.Read(info, new byte[80]));
        }
        // One changed byte: its hash no longer fits.
        var ucas = Path.ChangeExtension(utoc.FullName, ".ucas");
        var bytes = File.ReadAllBytes(ucas);
        bytes[70] ^= 1;
        File.WriteAllBytes(ucas, bytes);
        using (var provider = new PakListProvider([utoc], Versions))
        using (var source = new ContainerSource(utoc, EGame.GAME_UE4_26))
        {
            provider.Initialize();
            provider.Mount();
            Assert.Throws<InvalidDataException>(() => source.Read(new PackageInfo { Path = "FortniteGame/Content/Test/Thing_12", Main = provider.Files.Values.Single() }));
        }
    }

    [Fact]
    public void ReadsAContainersRedirects()
    {
        using var stream = new MemoryStream();
        using var w = new BinaryWriter(stream);
        w.Write(1ul); w.Write(1);                       // container id, packages
        w.Write(3); w.Write(new byte[3]);               // names
        w.Write(8); w.Write(new byte[8]);               // name hashes
        w.Write(1); w.Write(77ul);                      // package ids
        w.Write(32); w.Write(new byte[32]);             // store entries
        w.Write(0);                                     // localized packages
        w.Write(1); w.Write(5ul); w.Write(77ul);        // the game's 5 is 77 here
        Assert.Equal(new Dictionary<ulong, ulong> { [77] = 5 }, ContainerSource.Redirects(stream.ToArray()));
    }

    [Fact]
    public void AContainersPackagesHaveToBeNamed()
    {
        var (_, game, outDir) = Setup();
        Assert.Equal(2, Run("container", Path.Combine(game, "pakchunk0.utoc"), "--game", game, "--ue", "4.26", "--out", outDir).code);
    }

    [Fact]
    public void ABuildWithoutContainersHasNone()
    {
        using (var w = new PakWriter(Path.Combine(_root, "pakchunk0.pak"))) { w.Add("a.txt", [1]); w.Finish(); }
        Assert.Empty(BuildInfo.FindContainers(_root));
    }

    private static ContainerPackage Package(string name, byte[] data) => new()
    {
        Name = name, Id = ContainerPackage.PackageIdOf(name), Data = data, ExportBundlesSize = data.Length, ExportCount = 1, ImportedPackages = [],
    };

    private static void WriteContainer(string ucas, string package, ulong[]? imports = null)
    {
        using var w = new ContainerWriter(ucas);
        w.Add("FortniteGame/Content/" + package["/Game/".Length..] + ".uasset", Package(package, new byte[64]) with { ImportedPackages = imports ?? [] });
        w.Finish();
    }

    private static void WritePackagePak(string pak, int baseOuter = 0, bool shortData = false)
    {
        string[] names = ["None", "/Game/Test/Thing", "Thing", "Inner", "/Script/Engine", "DataAsset", "/Script/CoreUObject", "Package", "Class", "/Game/Other/Base", "Base"];
        int N(string s) => Array.IndexOf(names, s);
        byte[] Header(int total, int nameOffset, int importOffset, int exportOffset, int preloadOffset)
        {
            using var stream = new MemoryStream();
            using var w = new BinaryWriter(stream);
            void Str(string s) { if (s.Length == 0) { w.Write(0); return; } w.Write(s.Length + 1); w.Write(Encoding.ASCII.GetBytes(s + "\0")); }
            w.Write(0x9E2A83C1); w.Write(-7); w.Write(864); w.Write(0); w.Write(0); w.Write(0); // tag, versions (unversioned), custom versions
            w.Write(total); Str("None");
            w.Write(0x80000000);                                                // PKG_FilterEditorOnly
            w.Write(names.Length); w.Write(nameOffset);
            w.Write(0); w.Write(0);                                             // gatherable text
            w.Write(2); w.Write(exportOffset);
            w.Write(4); w.Write(importOffset);
            w.Write(0); w.Write(0); w.Write(0); w.Write(0); w.Write(0);         // depends, soft references, searchable names, thumbnails
            w.Write(new byte[16]);                                              // guid
            w.Write(1); w.Write(2); w.Write(names.Length);                      // generations
            for (var i = 0; i < 2; i++) { w.Write(new byte[10]); Str(""); }     // engine versions
            w.Write(0); w.Write(0); w.Write(0); w.Write(0);                     // compression, chunks, source, additional packages
            w.Write(0); w.Write((long) total); w.Write(0); w.Write(0);          // asset registry, bulk data, world tile, chunk ids
            w.Write(1); w.Write(preloadOffset);

            var at = (int) stream.Position;
            foreach (var n in names) { Str(n); w.Write(0); }
            var imports = (int) stream.Position;
            void Import(string classPackage, string cls, int outer, string name) { w.Write(N(classPackage)); w.Write(0); w.Write(N(cls)); w.Write(0); w.Write(outer); w.Write(N(name)); w.Write(0); }
            Import("/Script/CoreUObject", "Package", 0, "/Script/Engine");      // -1
            Import("/Script/CoreUObject", "Class", -1, "DataAsset");            // -2
            Import("/Script/CoreUObject", "Package", baseOuter, "/Game/Other/Base");    // -3
            Import("/Script/Engine", "DataAsset", -3, "Base");                  // -4
            var exports = (int) stream.Position;
            void Export(int cls, int template, int outer, string name, int number, uint flags, long offset, int firstDependency, int serializeFirst)
            {
                w.Write(cls); w.Write(0); w.Write(template); w.Write(outer);
                w.Write(N(name)); w.Write(number); w.Write(flags);
                w.Write(5L); w.Write(offset);
                w.Write(0); w.Write(0); w.Write(0);                             // forced, not for client, not for server
                w.Write(new byte[16]); w.Write(0); w.Write(0); w.Write(1);      // guid, package flags, not always loaded, is asset
                w.Write(firstDependency); w.Write(serializeFirst); w.Write(0); w.Write(0); w.Write(0);
            }
            Export(-2, -4, 0, "Thing", 13, 1, total, 0, 1);
            Export(-2, 0, 1, "Inner", 0, 0, total + 5, -1, 0);
            var preload = (int) stream.Position;
            w.Write(2);                                                         // Thing_12 waits for Inner's data
            w.Flush();
            return nameOffset == 0 ? Header((int) stream.Position, at, imports, exports, preload) : stream.ToArray();
        }
        using var writer = new PakWriter(pak);
        writer.Add("FortniteGame/Content/Test/Thing_12.uasset", Header(0, 0, 0, 0, 0));
        writer.Add("FortniteGame/Content/Test/Thing_12.uexp", shortData ? [.. "OUTER"u8] : [.. "OUTERinner"u8, 0xC1, 0x83, 0x2A, 0x9E]);
        writer.Finish();
    }
}
