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
    /// Given containers (.utoc) of one build instead of a pak, it copies the packages asked for as they are.
    /// </summary>
    private static int RunContainer(string[] args)
    {
        string? pak = null, outDir = null, game = null, replace = null, name = null;
        var more = new List<string>();
        EGame? ue = null;
        var patterns = new List<string>();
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
                case "--package": patterns.Add(Next()); break;
                case "--name": name = Next(); break;
                case "--replace": replace = Path.GetFullPath(Next()); break;
                default:
                    if (a.StartsWith('-')) throw new UserError($"unknown option {a}");
                    if (pak == null) pak = a;
                    else more.Add(Path.GetFullPath(a));
                    break;
            }
        }
        if (pak == null || outDir == null || game == null) throw new UserError("container needs a pak or a container's .utoc, --game <the PC build> and --out <folder>");
        var all = patterns.Count == 0 && named.Count == 0;
        var only = patterns.Select(p => new Regex("^" + Regex.Escape(p).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase)).ToList();
        pak = Path.GetFullPath(pak);
        foreach (var file in more.Prepend(pak))
            if (!File.Exists(file)) throw new UserError($"{file} does not exist");
        if (more.Count > 0 && more.Prepend(pak).Any(f => !f.EndsWith(".utoc", StringComparison.OrdinalIgnoreCase))) throw new UserError("container takes one pak, or one or more .utoc of one build");
        if (more.Prepend(pak).Select(Path.GetFileName).Distinct(StringComparer.OrdinalIgnoreCase).Count() != more.Count + 1) throw new UserError("two of the containers have the same name");
        var engine = ue ?? UeFromPakName(pak) ?? EGame.GAME_UE4_26;
        if (engine != EGame.GAME_UE4_26) throw new UserError($"only UE 4.26's containers can be written, not {BuildInfo.UeName(engine)}'s");

        BuildInfo.FindPaks(Path.GetFullPath(game), out var gamePaks);
        var gameContainers = BuildInfo.FindContainers(gamePaks);
        if (gameContainers.Count == 0) throw new UserError($"{game} has no IoStore containers: it loads packages from paks, so it takes the pak itself");
        var fromContainer = pak.EndsWith(".utoc", StringComparison.OrdinalIgnoreCase);
        if (fromContainer && all) throw new UserError("say which of the container's packages to take, with --package or --list");
        if (replace != null && (!fromContainer || !Directory.Exists(replace))) throw new UserError("--replace takes a folder, and works with a container's .utoc only");
        if (!fromContainer && Verifier.Damage(pak) is { } damage) throw new UserError($"{pak} is damaged: {damage}. Get it again.");
        outDir = PrepareOut(outDir, game, allowExisting: false);
        var baseName = name ?? Path.GetFileNameWithoutExtension(pak);
        if (baseName.Length == 0 || baseName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) throw new UserError($"{baseName} is no file name");
        try
        {
            return WriteContainer(pak, more, gameContainers, outDir, baseName, engine, named, patterns, only, all, replace);
        }
        catch
        {
            // Nothing half-written stays that could be taken for a container.
            foreach (var file in new[] { baseName + ".ucas", baseName + ".utoc", baseName + ".pak", baseName + ".sig", "contents.txt" }) File.Delete(Path.Combine(outDir, file));
            throw;
        }
    }

    private static int WriteContainer(string pak, List<string> more, List<FileInfo> gameContainers, string outDir, string baseName, EGame engine,
        HashSet<string> named, List<string> patterns, List<Regex> only, bool all, string? replace)
    {
        var sources = more.Prepend(pak).Select(f => new FileInfo(f)).ToList();
        Header($"Writing the packages of {string.Join(", ", sources.Select(f => f.Name))} as a container");
        using var gameProvider = new PakListProvider(gameContainers, new VersionContainer(engine));
        gameProvider.Initialize();
        gameProvider.Mount();
        gameProvider.PostMount();
        var bundles = new Dictionary<ulong, int>();
        var exports = new Dictionary<ulong, int>();
        var gameImports = new Dictionary<ulong, FPackageId[]>();
        foreach (var header in gameProvider.MountedVfs.OfType<IoStoreReader>().Select(r => r.ContainerHeader).OfType<FIoContainerHeader>())
            for (var i = 0; i < header.PackageIds.Length; i++)
            {
                bundles[header.PackageIds[i].id] = header.StoreEntries[i].ExportBundleCount;
                exports[header.PackageIds[i].id] = header.StoreEntries[i].ExportCount;
                gameImports[header.PackageIds[i].id] = header.StoreEntries[i].ImportedPackages;
            }
        // global.utoc holds the script classes, no packages, and is never listed as mounted.
        var closed = gameProvider.UnloadedVfs.Select(u => u.Name).Concat(gameProvider.MountedVfs.OfType<IoStoreReader>().Where(r => r.ContainerHeader == null).Select(r => r.Name))
            .Concat(gameContainers.Select(c => c.Name).Except(gameProvider.UnloadedVfs.Concat(gameProvider.MountedVfs).Select(r => r.Name), StringComparer.OrdinalIgnoreCase))
            .Where(n => !n.Equals("global.utoc", StringComparison.OrdinalIgnoreCase)).Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToList();
        Info($"The game: {gameContainers.Count} containers, {bundles.Count:N0} packages");
        if (closed.Count > 0) Warn($"{closed.Count} of the game's containers can't be read (encrypted or damaged), so nothing is known of their packages: {string.Join(", ", closed)}");

        // A container needs the game's global.utoc beside it, for the names of the script classes.
        var fromContainer = pak.EndsWith(".utoc", StringComparison.OrdinalIgnoreCase);
        using var provider = new PakListProvider([.. sources, .. gameContainers.Where(c => fromContainer && c.Name.Equals("global.utoc", StringComparison.OrdinalIgnoreCase))], new VersionContainer(engine));
        provider.Initialize();
        provider.Mount();
        if (sources.FirstOrDefault(f => !provider.MountedVfs.Any(v => v.Name.Equals(f.Name, StringComparison.OrdinalIgnoreCase))) is { } unread) throw new UserError($"{unread.Name} can't be mounted (is it encrypted, or damaged?)");
        provider.PostMount();
        var packages = (fromContainer ? AllowedPackagesOf(provider) : PackagesOf(provider)).Where(p => all || named.Contains(p.GamePath) || only.Any(o => o.IsMatch(p.GamePath))).ToList();
        if (packages.Count == 0) throw new UserError(all ? "the pak holds no packages" : "the pak holds none of the packages asked for (--package and --list take names like /Game/Folder/Name)");
        var absent = named.Except(packages.Select(p => p.GamePath), StringComparer.OrdinalIgnoreCase)
            .Concat(patterns.Where((_, i) => !packages.Any(p => only[i].IsMatch(p.GamePath)))).ToList();
        if (absent.Count > 0) Warn($"{absent.Count:N0} of the names asked for aren't in the pak, e.g. {absent[0]}");
        foreach (var p in packages.Where(p => p.InContainer && !p.Keep).Take(50)) Warn($"{p.GamePath} is left out: {p.Why}");
        if (packages.FirstOrDefault(p => p.InContainer && !p.Keep) is { } refused)
            throw new UserError($"{packages.Count(p => !p.Keep):N0} of the packages asked for are ones the rules leave out, e.g. {refused.GamePath}: {refused.Why}");
        var containers = new Dictionary<string, ContainerSource>(StringComparer.OrdinalIgnoreCase);
        using var closing = new Closing(containers.Values);
        ContainerSource? SourceOf(PackageInfo p)
        {
            if (!fromContainer) return null;
            var from = ((FIoStoreEntry) p.Main).Vfs.Name;
            if (!containers.TryGetValue(from, out var source)) containers[from] = source = new ContainerSource(sources.First(f => f.Name.Equals(from, StringComparison.OrdinalIgnoreCase)), engine);
            return source;
        }
        if (packages.FirstOrDefault(p => p.Bulk.Count > 0 || SourceOf(p)?.HasBulk(p) == true) is { } bulky)
            throw new UserError($"{bulky.GamePath} has bulk data (.ubulk/.uptnl), which this command doesn't write");
        var ours = packages.Select(p => ContainerPackage.PackageIdOf(p.GamePath)).ToHashSet();
        var other = replace == null ? [] : Directory.GetFiles(replace).ToDictionary(f => Path.GetFileName(f).Replace('~', '/'), StringComparer.OrdinalIgnoreCase);
        if (other.Keys.Except(packages.Select(p => p.Main.Path), StringComparer.OrdinalIgnoreCase).FirstOrDefault() is { } stray)
            throw new UserError($"--replace has a file for {stray}, which isn't one of the packages asked for");

        var ucas = Path.Combine(outDir, baseName + ".ucas");
        var hashes = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        var imports = new Dictionary<ulong, ulong[]>();
        var nameOf = new Dictionary<ulong, string>();
        var ownBundles = new Dictionary<ulong, int>();
        var waits = new List<(ulong package, ulong import, int bundle)>();
        var replaced = 0;
        ContainerPackage Convert(PackageInfo p)
        {
            try { return SourceOf(p)?.Read(p, other.TryGetValue(p.Main.Path, out var file) ? File.ReadAllBytes(file) : null) ?? ContainerPackage.FromPak(p, provider, id => ours.Contains(id) ? 1 : bundles.GetValueOrDefault(id, 1)); }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                throw new UserError($"{p.GamePath} can't be {(fromContainer ? "copied" : "converted")}: it is damaged, or not cooked for {BuildInfo.UeName(engine)} ({e.Message})");
            }
        }
        // The game's packages that aren't here name what they wait for by the game's ids in their graph data, which the loader doesn't
        // redirect: they would be made before the package they import (15.10's Papaya_GameMode before its parent class
        // Playspace_GameMode_C, so Party Royale had no game mode). One of the game's own size needs no id of its own (ContainerWriter).
        var waitedFor = gameImports.Where(g => !ours.Contains(g.Key)).SelectMany(g => g.Value).Select(i => i.id).Where(ours.Contains).ToHashSet();
        var keepsId = new HashSet<ulong>();
        foreach (var p in packages.Where(p => waitedFor.Contains(ContainerPackage.PackageIdOf(p.GamePath))))
        {
            var c = Convert(p);
            if (!exports.TryGetValue(c.Id, out var had)) continue;
            if (c.ExportCount == had && c.BundleCount == bundles[c.Id]) keepsId.Add(c.Id);
            else Warn($"{p.GamePath} has {c.ExportCount} exports, the game's has {had}: the game's packages that import it don't wait for it");
        }
        if (keepsId.Count > 0) Info($"{keepsId.Count:N0} packages keep the game's id, for the game's packages that wait for them");
        using (var w = new ContainerWriter(ucas, ours.Except(keepsId).ToHashSet()))
        {
            foreach (var p in packages)
            {
                var c = Convert(p);
                w.Add(p.Main.Path, c);
                hashes[p.Main.Path] = w.LastHash;
                ownBundles[c.Id] = c.BundleCount;
                foreach (var (from, bundle) in c.WaitsFor()) waits.Add((c.Id, from, bundle));
                imports[c.Id] = c.ImportedPackages;
                nameOf[c.Id] = c.Name;
                if (bundles.TryGetValue(c.Id, out var had))
                {
                    replaced++;
                    if (had > c.BundleCount) Warn($"{c.Name} replaces a package of {had} export bundles with one of {c.BundleCount}: the game's packages that wait for its others would fail");
                }
                Progress($"  {w.Count:N0} / {packages.Count:N0} packages");
            }
            w.Finish();
        }
        EndProgress();

        var missing = imports.SelectMany(i => i.Value.Where(id => !ours.Contains(id) && !bundles.ContainsKey(id)).Select(id => (i.Key, id))).ToList();
        if (missing.Count > 0)
            Warn($"{missing.Count:N0} imported packages of {missing.Select(m => m.Key).Distinct().Count():N0} packages are neither here nor in the game{(closed.Count > 0 ? "'s containers that can be read" : "")}, e.g. one of {nameOf[missing[0].Key]}'s: what they hold will be empty");
        // A copied package waits for bundles by their number, as they were where it was cooked.
        var never = waits.Where(x => (ownBundles.TryGetValue(x.import, out var n) || bundles.TryGetValue(x.import, out n)) && x.bundle >= n).ToList();
        if (never.Count > 0)
            Warn($"{never.Select(x => x.package).Distinct().Count():N0} packages wait for an export bundle their import doesn't have here, e.g. {nameOf[never[0].package]}: they would never load. Leave them out.");
        var circle = CircleIn(imports);
        if (circle != null)
            Warn($"{string.Join(", ", circle.Take(4).Select(id => nameOf[id]))} import each other in a circle ({circle.Count} packages): each would wait for the other for ever. Leave one of them out.");
        if (ImportedBack(imports, gameImports) is { Count: > 0 } back)
            Warn($"{back.Count:N0} packages import packages of the game that import them back, e.g. {nameOf[back[0]]}: if those wait for it, both wait for ever. Try them on a server.");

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
        if (other.Count > 0) Info($"{other.Count:N0} of them from {replace}: {string.Join(", ", other.Keys.Order(StringComparer.OrdinalIgnoreCase))}");
        Info($"{packages.Count:N0} packages ({replaced:N0} of them replace one of the game's), {Size(new FileInfo(ucas).Length)}");

        Header("Checking the container");
        using var check = new PakListProvider([new FileInfo(Path.ChangeExtension(ucas, ".utoc"))], new VersionContainer(engine));
        check.Initialize();
        check.Mount();
        check.PostMount();
        var good = hashes.Count(h => check.Files.TryGetValue(h.Key, out var f) && f is FIoStoreEntry && SHA256.HashData(f.Read()).AsSpan().SequenceEqual(h.Value));
        var ok = good == packages.Count && check.Files.Count == packages.Count;
        Console.WriteLine(ok ? $"  ok    CUE4Parse mounts it and reads all {good:N0} packages back" : $"  FAIL  {good:N0} of {packages.Count:N0} packages read back, {check.Files.Count:N0} listed");
        return ok && missing.Count == 0 && circle == null && never.Count == 0 ? 0 : 3;
    }

    private sealed class Closing(IEnumerable<IDisposable> all) : IDisposable
    {
        public void Dispose()
        {
            foreach (var one in all) one.Dispose();
        }
    }

    /// <summary>The packages of a mounted container, each with what the rules say of it.</summary>
    private static List<PackageInfo> AllowedPackagesOf(PakListProvider provider)
    {
        var rules = Rules.Load(null);
        var packages = Scanner.Scan(provider, rules, (n, total) => Progress($"  {n:N0} / {total:N0} packages read"));
        EndProgress();
        foreach (var p in packages) (p.Keep, p.Why) = p.Error is { } error ? (false, "can't be read: " + error) : rules.Decide(p);
        return packages;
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

    /// <summary>
    /// Our packages that import a package of the game that imports them back. The store entries don't tell whether that
    /// package waits for ours, so this is a warning only.
    /// </summary>
    private static List<ulong> ImportedBack(Dictionary<ulong, ulong[]> imports, Dictionary<ulong, FPackageId[]> gameImports) =>
        imports.Where(own => own.Value.Any(i => !imports.ContainsKey(i) && gameImports.TryGetValue(i, out var back) && back.Any(b => b.id == own.Key)))
            .Select(own => own.Key).ToList();
}
