using CUE4Parse.FileProvider.Objects;
using CUE4Parse.UE4.Versions;
using ServerAssetsExtractor;

namespace ServerAssetsExtractor.Tests;

/// <summary>
/// A level kept for its navmesh overrides a host's own PC level too. 10.40's PS4 Athena_Crucible held landscape
/// components and landscape material instances, and the PC client stopped on The Combine with "FShaderResource::InitRHI
/// got platform SF_PS4 but it is not compatible with PCD3D_SM5" (CoreV2 #829). Rules version 5 doesn't keep such a level.
/// </summary>
public sealed class NavMeshLevelTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "sae-tests-" + Guid.NewGuid().ToString("N"));

    public NavMeshLevelTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        try { Directory.Delete(_root, true); } catch { }
    }

    private PackageInfo Level(string name, params string[] exportClasses)
    {
        var file = new FileInfo(Path.Combine(_root, name + ".umap"));
        File.WriteAllBytes(file.FullName, []);
        var pkg = new PackageInfo
        {
            Path = "FortniteGame/Content/Athena/Maps/" + name,
            Main = new OsGameFile(new DirectoryInfo(_root), file, "FortniteGame/Content/Athena/Maps/", new VersionContainer(EGame.GAME_UE4_23)),
            Class = "World",
        };
        pkg.Nav.Add(new NavExport("AthenaNavMesh-Athena", "AthenaNavMesh", 1000, 4646));
        pkg.ExportClasses.Add("World");
        pkg.ExportClasses.Add("AthenaNavMesh");
        foreach (var c in exportClasses) pkg.ExportClasses.Add(c);
        return pkg;
    }

    [Fact]
    public void LeavesOutANavMeshLevelWithConsoleLandscape()
    {
        var rules = Rules.Load(null);
        var crucible = Level("Athena_Crucible", "Landscape", "LandscapeComponent", "LandscapeMaterialInstanceConstant", "MapBuildDataRegistry");

        Assert.False(rules.IsNavMeshLevel(crucible));
        var (keep, why) = rules.Decide(crucible);
        Assert.False(keep);
        Assert.Contains("navMeshLevelRefuseExportClasses", why);
    }

    [Fact]
    public void StillKeepsANavMeshLevelWithOnlyConsoleLightingOrPhysX()
    {
        var rules = Rules.Load(null);
        Assert.True(rules.Decide(Level("Deimos_Gameplay")).keep);

        var lit = Level("Zone_Lit", "MapBuildDataRegistry", "PhysicsSerializer");
        Assert.True(rules.IsNavMeshLevel(lit));
        Assert.True(rules.Decide(lit).keep);
    }
}
