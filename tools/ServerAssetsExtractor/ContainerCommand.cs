using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CUE4Parse.UE4.IO;
using CUE4Parse.UE4.IO.Objects;
using CUE4Parse.UE4.Versions;

namespace ServerAssetsExtractor;

public static partial class Program
{
    /// <summary>
    /// container: writes a pak's packages as an IoStore container, for the builds that look packages up in containers
    /// only (14.40 on). The packages can come from an older build of the same engine generation. The
    /// output is a pak with the other files, its sig, and the .utoc and .ucas the game mounts with that pak.
    /// </summary>
    private static int RunContainer(string[] args)
    {
        string? pak = null, outDir = null, game = null;
        EGame? ue = null;
        var only = new List<Regex>();
        var named = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < args.Length; i++)
        {
            var a = args[i];
            string Next() => i + 1 < args.Length ? args[++i] : throw new UserError($"{a} needs a value");
            switch (a)
            {
                case "--out": outDir = Next(); break;
                case "--game": game = Next(); break;
                case "--ue": ue = ParseUeOrThrow(Next()); break;
                case "--list":
                    var list = Next();
                    if (!File.Exists(list)) throw new UserError($"{list} does not exist");
                    foreach (var line in File.ReadLines(list).Select(l => l.Trim()).Where(l => l.Length > 0)) named.Add(line);
                    break;
                case "--package": only.Add(new Regex("^" + Regex.Escape(Next()).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase)); break;
                default:
                    if (a.StartsWith('-')) throw new UserError($"unknown option {a}");
                    if (pak != null) throw new UserError("container takes one pak");
                    pak = a;
                    break;
            }
        }
        if (pak == null || outDir == null || game == null) throw new UserError("container needs a pak, --game <the PC build> and --out <folder>");
        var all = only.Count == 0 && named.Count == 0;
        pak = Path.GetFullPath(pak);
        if (!File.Exists(pak)) throw new UserError($"{pak} does not exist");
        var engine = ue ?? UeFromPakName(pak) ?? EGame.GAME_UE4_26;
        if (engine != EGame.GAME_UE4_26) throw new UserError($"only UE 4.26's containers can be written, not {BuildInfo.UeName(engine)}'s");

        BuildInfo.FindPaks(Path.GetFullPath(game), out var gamePaks);
        var gameContainers = BuildInfo.FindContainers(gamePaks);
        if (gameContainers.Count == 0) throw new UserError($"{game} has no IoStore containers: it loads packages from paks, so it takes the pak itself");
        outDir = PrepareOut(outDir, game, allowExisting: false);

        Header($"Writing the packages of {Path.GetFileName(pak)} as a container");
        using var gameProvider = new PakListProvider(gameContainers, new VersionContainer(engine));
        gameProvider.Initialize();
        gameProvider.Mount();
        gameProvider.PostMount();
        var bundles = new Dictionary<ulong, int>();
        foreach (var header in gameProvider.MountedVfs.OfType<IoStoreReader>().Select(r => r.ContainerHeader).OfType<FIoContainerHeader>())
            for (var i = 0; i < header.PackageIds.Length; i++) bundles[header.PackageIds[i].id] = header.StoreEntries[i].ExportBundleCount;
        Info($"The game: {gameContainers.Count} containers, {bundles.Count:N0} packages");

        using var provider = new PakListProvider([new FileInfo(pak)], new VersionContainer(engine));
        provider.Initialize();
        if (provider.Mount() != 1) throw new UserError("the pak can't be mounted (is it encrypted, or not a pak?)");
        var packages = PackagesOf(provider).Where(p => all || named.Contains(p.GamePath) || only.Any(o => o.IsMatch(p.GamePath))).ToList();
        if (packages.Count == 0) throw new UserError("no package to write");
        if (packages.FirstOrDefault(p => p.Bulk.Count > 0) is { } bulky)
            throw new UserError($"{bulky.GamePath} has bulk data (.ubulk/.uptnl), which this command doesn't write");
        var ours = packages.Select(p => ContainerPackage.PackageIdOf(p.GamePath)).ToHashSet();

        var baseName = Path.GetFileNameWithoutExtension(pak);
        var ucas = Path.Combine(outDir, baseName + ".ucas");
        var hashes = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        var imports = new Dictionary<ulong, ulong[]>();
        var nameOf = new Dictionary<ulong, string>();
        var replaced = 0;
        using (var w = new ContainerWriter(ucas))
        {
            foreach (var p in packages)
            {
                var c = ContainerPackage.FromPak(p, provider, id => ours.Contains(id) ? 1 : bundles.GetValueOrDefault(id, 1));
                w.Add(p.Main.Path, c);
                hashes[p.Main.Path] = SHA256.HashData(c.Data);
                imports[c.Id] = c.ImportedPackages;
                nameOf[c.Id] = c.Name;
                if (bundles.TryGetValue(c.Id, out var had))
                {
                    replaced++;
                    if (had > 1) Warn($"{c.Name} replaces a package of {had} export bundles with one of 1: the game's packages that wait for its others would fail");
                }
                Progress($"  {w.Count:N0} / {packages.Count:N0} packages");
            }
            w.Finish();
        }
        EndProgress();

        var missing = imports.SelectMany(i => i.Value.Where(id => !ours.Contains(id) && !bundles.ContainsKey(id)).Select(id => (i.Key, id))).ToList();
        if (missing.Count > 0)
            Warn($"{missing.Count:N0} imported packages of {missing.Select(m => m.Key).Distinct().Count():N0} packages are neither here nor in the game, e.g. one of {nameOf[missing[0].Key]}'s: what they hold will be empty");
        if (CircleIn(imports) is { } circle)
            Warn($"{string.Join(", ", circle.Take(4).Select(id => nameOf[id]))} import each other in a circle ({circle.Count} packages): each would wait for the other for ever. Leave one of them out.");

        // The other files, and at least one: Mount refuses an empty pak.
        var pakPath = Path.Combine(outDir, baseName + ".pak");
        using (var w = new PakWriter(pakPath))
        {
            foreach (var f in Scanner.LooseFiles(provider, out _).Where(_ => all)) w.Add(f.Path, f.Read());
            if (w.Count == 0) w.Add("FortniteGame/Content/CoreServerAssets.txt", "The packages are in the container beside this pak."u8.ToArray());
            w.Finish();
        }
        PakWriter.WriteSig(pakPath, Path.ChangeExtension(pakPath, ".sig"));
        File.WriteAllLines(Path.Combine(outDir, "contents.txt"), packages.Select(p => p.GamePath));
        Info($"{packages.Count:N0} packages ({replaced:N0} of them replace one of the game's), {Size(new FileInfo(ucas).Length)}");

        Header("Checking the container");
        using var check = new PakListProvider([new FileInfo(Path.ChangeExtension(ucas, ".utoc"))], new VersionContainer(engine));
        check.Initialize();
        check.Mount();
        check.PostMount();
        var good = hashes.Count(h => check.Files.TryGetValue(h.Key, out var f) && f is FIoStoreEntry && SHA256.HashData(f.Read()).AsSpan().SequenceEqual(h.Value));
        var ok = good == packages.Count && check.Files.Count == packages.Count;
        Console.WriteLine(ok ? $"  ok    CUE4Parse mounts it and reads all {good:N0} packages back" : $"  FAIL  {good:N0} of {packages.Count:N0} packages read back, {check.Files.Count:N0} listed");
        return ok && missing.Count == 0 ? 0 : 3;
    }

    /// <summary>The packages of a mounted pak with their .uexp and bulk files, headers unread.</summary>
    private static List<PackageInfo> PackagesOf(PakListProvider provider)
    {
        var byPath = provider.Files.Values.Where(f => f.IsUePackage)
            .ToDictionary(f => f.PathWithoutExtension, f => new PackageInfo { Path = f.PathWithoutExtension, Main = f }, StringComparer.OrdinalIgnoreCase);
        foreach (var f in provider.Files.Values.Where(f => f.IsUePackagePayload))
        {
            if (!byPath.TryGetValue(f.PathWithoutExtension, out var p)) continue;
            if (f.Extension.Equals("uexp", StringComparison.OrdinalIgnoreCase)) p.Uexp = f;
            else p.Bulk.Add(f);
        }
        return byPath.Values.OrderBy(p => p.Path, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Packages that import each other in a circle, or null: with one bundle each, none of them could start.</summary>
    private static List<ulong>? CircleIn(Dictionary<ulong, ulong[]> imports)
    {
        // Packages that import nothing left are taken away until only circles, and what imports them, are left.
        var left = imports.Keys.ToHashSet();
        while (left.RemoveWhere(id => !imports[id].Any(i => i != id && left.Contains(i))) > 0) { }
        while (left.RemoveWhere(id => !left.Any(o => o != id && imports[o].Contains(id))) > 0) { }
        return left.Count > 0 ? left.ToList() : null;
    }
}
