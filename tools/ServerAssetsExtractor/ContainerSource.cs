using System.Security.Cryptography;
using CUE4Parse.UE4.IO;
using CUE4Parse.UE4.IO.Objects;
using CUE4Parse.UE4.Versions;

namespace ServerAssetsExtractor;

/// <summary>A container whose packages are copied as they are, each checked against the hash its table of contents has for it.</summary>
public sealed class ContainerSource : IDisposable
{
    private const byte ExportBundleData = 2, ContainerHeader = 10; // EIoChunkType
    private const int MetaSize = 33;
    private readonly IoStoreReader _reader;
    private readonly Dictionary<ulong, FFilePackageStoreEntry> _entries = [];
    private readonly Dictionary<ulong, byte[]> _hashes = [];
    private readonly HashSet<ulong> _bulk = [];
    private readonly Dictionary<ulong, ulong> _redirectedFrom;

    public ContainerSource(FileInfo utoc, EGame engine)
    {
        _reader = new IoStoreReader(utoc, EIoStoreTocReadOptions.ReadDirectoryIndex, new VersionContainer(engine));
        _reader.Mount(StringComparer.OrdinalIgnoreCase);
        var header = _reader.ContainerHeader ?? throw new InvalidDataException($"{utoc.Name} has no container header");
        for (var i = 0; i < header.PackageIds.Length; i++) _entries[header.PackageIds[i].id] = header.StoreEntries[i];
        var toc = _reader.TocResource;
        _redirectedFrom = Redirects(_reader.Read(toc.ChunkIds.First(c => c.ChunkType == ContainerHeader)));
        // The table ends with each chunk's FIoStoreTocEntryMeta: a 32-byte hash (SHA1 and zeros) and flags. CUE4Parse reads
        // them at the directory index's place, which comes before them.
        using var table = utoc.OpenRead();
        var metas = new byte[toc.ChunkIds.Length * MetaSize];
        table.Seek(-metas.Length, SeekOrigin.End);
        table.ReadExactly(metas);
        for (var i = 0; i < toc.ChunkIds.Length; i++)
        {
            if (toc.ChunkIds[i].ChunkType == ExportBundleData) _hashes[toc.ChunkIds[i].ChunkId] = metas.AsSpan(i * MetaSize, SHA1.HashSizeInBytes).ToArray();
            else _bulk.Add(toc.ChunkIds[i].ChunkId);
        }
    }

    /// <summary>Bulk chunks carry their package's id, and no path of their own.</summary>
    public bool HasBulk(PackageInfo info) => _bulk.Contains(((FIoStoreEntry) info.Main).ChunkId.ChunkId);

    /// <summary>
    /// The header's package redirects, new id to old: a container made as a mod gives its packages ids of their own and
    /// redirects the game's to them, and its packages import each other by the new ones. A package copied alone goes back
    /// to the game's ids, so nothing has to be redirected. CUE4Parse doesn't read the redirects.
    /// The header: id, package count, names, name hashes, package ids, store entries, localized packages, redirects.
    /// </summary>
    public static Dictionary<ulong, ulong> Redirects(byte[] header)
    {
        using var r = new BinaryReader(new MemoryStream(header));
        void Skip(long bytes) => r.BaseStream.Position += bytes;
        Skip(12);
        Skip(r.ReadUInt32());
        Skip(r.ReadUInt32());
        Skip(r.ReadUInt32() * 8L);
        Skip(r.ReadUInt32());
        if (r.ReadUInt32() != 0) throw new InvalidDataException("the container has localized packages, which this command doesn't copy");
        var redirects = new Dictionary<ulong, ulong>();
        for (var count = r.ReadUInt32(); count > 0; count--) { var from = r.ReadUInt64(); redirects[r.ReadUInt64()] = from; }
        return redirects;
    }

    /// <summary>
    /// The package under the game's own id for it, naming the packages it imports by theirs. <paramref name="other"/> is
    /// a changed copy to take in its place: for a build whose classes have other members than the container's own.
    /// </summary>
    public ContainerPackage Read(PackageInfo info, byte[]? other = null)
    {
        var id = ((FIoStoreEntry) info.Main).ChunkId;
        var gameId = GameId(id.ChunkId);
        if (gameId != ContainerPackage.PackageIdOf(info.GamePath)) throw new InvalidDataException("its id isn't its name's, and no redirect leads to it");
        var data = _reader.Read(id);
        if (!SHA1.HashData(data).AsSpan().SequenceEqual(_hashes[id.ChunkId])) throw new InvalidDataException("its hash is wrong");
        // The graph data names the imported packages by their ids too.
        foreach (var at in ContainerPackage.GraphPackages(data))
            BitConverter.TryWriteBytes(data.AsSpan(at), GameId(BitConverter.ToUInt64(data, at)));
        if (other != null)
        {
            // The container's header describes the original: only what the exports hold may differ, not what the package is made of.
            if (!Shape(other).SequenceEqual(Shape(data))) throw new InvalidDataException("the copy to take in its place has other exports, bundles or imported packages");
            data = other;
        }
        var entry = _entries[id.ChunkId];
        return new ContainerPackage
        {
            Name = info.GamePath, Id = gameId, Data = data, ExportBundlesSize = data.Length, ExportCount = entry.ExportCount,
            BundleCount = entry.ExportBundleCount, ImportedPackages = entry.ImportedPackages.Select(p => GameId(p.id)).ToArray(),
        };
    }

    /// <summary>The offsets of the package's tables, its export bundles and the packages it waits for.</summary>
    private static ReadOnlySpan<byte> Shape(byte[] data)
    {
        int bundles = BitConverter.ToInt32(data, 48), end = BitConverter.ToInt32(data, 52) + BitConverter.ToInt32(data, 56);
        return end >= bundles && bundles >= 60 && end <= data.Length ? (byte[]) [.. data.AsSpan(24, 36), .. data.AsSpan(bundles, end - bundles)]
            : throw new InvalidDataException("the copy to take in its place is no container package");
    }

    private ulong GameId(ulong id) => _redirectedFrom.GetValueOrDefault(id, id);

    public void Dispose() => _reader.Dispose();
}
