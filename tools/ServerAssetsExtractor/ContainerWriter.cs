using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace ServerAssetsExtractor;

/// <summary>
/// Writes an IoStore container (.ucas) and its table of contents (.utoc) as UE 4.26 reads them: uncompressed, not
/// encrypted, not signed, with a directory index so tools can list it. FPakPlatformFile::Mount mounts the container of
/// the same name beside a pak, with the pak's order, so it goes beside the server-assets pak.
/// </summary>
public sealed class ContainerWriter : IDisposable
{
    private const int BlockSize = 64 * 1024;
    private const byte ExportBundleData = 2, ContainerHeader = 10;        // EIoChunkType
    private const byte TocVersionDirectoryIndex = 2, IndexedFlag = 8;
    private const uint None = uint.MaxValue;

    private readonly FileStream _ucas;
    private readonly string _utocPath;
    private readonly ulong _containerId;
    private readonly List<(byte[] id, long offset, long length, byte[] hash, string? path)> _chunks = [];
    private readonly List<(long offset, int size)> _blocks = [];
    private readonly List<ContainerPackage> _packages = [];
    private readonly IReadOnlySet<ulong> _redirected;
    private readonly List<(ulong from, ulong to)> _redirects = [];

    /// <summary>
    /// The container's id is made from its name, as UnrealPak does: no two mounted containers may share one.
    /// The packages in <paramref name="redirected"/> (by the game's ids) get ids of their own, and the header redirects the game's to
    /// them, as Epic's patches do. Under the game's id, a package that is in two containers gets its data from the one mounted with the
    /// higher order but its store entry (how many exports it has) from the one whose header is read first, in any order: when that's
    /// the game's, a package with more exports than the game's crashes the loader (14.40 to 15.10, FPackageStore::LoadContainers).
    /// </summary>
    public ContainerWriter(string ucasPath, IReadOnlySet<ulong>? redirected = null)
    {
        _redirected = redirected ?? new HashSet<ulong>();
        _ucas = new FileStream(ucasPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 20);
        _utocPath = Path.ChangeExtension(ucasPath, ".utoc");
        _containerId = ContainerPackage.PackageIdOf(Path.GetFileNameWithoutExtension(ucasPath));
    }

    public int Count => _packages.Count;

    /// <summary>The SHA-256 of the last package added, as it was written.</summary>
    public byte[] LastHash { get; private set; } = [];

    /// <summary>Adds a package; <paramref name="path"/> is its pak path with the extension, for the directory index.</summary>
    public void Add(string path, ContainerPackage package)
    {
        if (_redirected.Contains(package.Id)) _redirects.Add((package.Id, IdFor(package.Id)));
        // The graph data names the imported packages by their ids, as the store entry does.
        var data = (byte[]) package.Data.Clone();
        if (_redirected.Count > 0)
            foreach (var at in ContainerPackage.GraphPackages(data)) BitConverter.TryWriteBytes(data.AsSpan(at), IdFor(BitConverter.ToUInt64(data, at)));
        LoadOnClients(data);
        AddChunk(IdFor(package.Id), ExportBundleData, data, path);
        LastHash = SHA256.HashData(data);
        _packages.Add(package with { Id = IdFor(package.Id), Data = [], ImportedPackages = package.ImportedPackages.Select(IdFor).ToArray() });
    }

    /// <summary>
    /// Clears EExportFilterFlags::NotForClient. Core's servers run the client's executable, whose loader leaves such an export out
    /// without a word, and in 15.10's console build every server-only object has it (the location volumes, the prefabs' actors, the
    /// AI director); none had it up to 14.60.
    /// </summary>
    private static void LoadOnClients(byte[] data)
    {
        const int exportSize = 72, filterFlagsAt = 68; // FExportMapEntry; FPackageSummary's ExportMapOffset at 44, ExportBundlesOffset at 48
        const byte notForClient = 1;
        for (var at = BitConverter.ToInt32(data, 44); at < BitConverter.ToInt32(data, 48); at += exportSize)
            if (data[at + filterFlagsAt] == notForClient) data[at + filterFlagsAt] = 0;
    }

    /// <summary>The id a package has in this container.</summary>
    public ulong IdFor(ulong id) => _redirected.Contains(id) ? ContainerPackage.PackageIdOf($"/CoreServerAssets/{id:x16}") : id;

    private void AddChunk(ulong id, byte type, byte[] data, string? path)
    {
        var chunkId = new byte[12];
        BinaryPrimitives.WriteUInt64LittleEndian(chunkId, id);
        chunkId[11] = type;
        // A chunk's offset is where it starts in the blocks laid end to end, each a full 64 KiB there.
        _chunks.Add((chunkId, (long) _blocks.Count * BlockSize, data.LongLength, SHA1.HashData(data), path));
        for (var at = 0; at < data.Length; at += BlockSize)
        {
            var size = Math.Min(BlockSize, data.Length - at);
            _blocks.Add((_ucas.Position, size));
            _ucas.Write(data, at, size);
            while (_ucas.Position % 16 != 0) _ucas.WriteByte(0);
        }
    }

    /// <summary>Writes the container's header chunk (its package store entries) and the .utoc, and closes both.</summary>
    public void Finish()
    {
        AddChunk(_containerId, ContainerHeader, Header(), null);
        _ucas.Flush(true);
        _ucas.Dispose();

        var directory = DirectoryIndex();
        using var toc = new BinaryWriter(new FileStream(_utocPath, FileMode.CreateNew, FileAccess.Write));
        toc.Write("-==--==--==--==-"u8);
        toc.Write((int) TocVersionDirectoryIndex);
        toc.Write(144);                      // header size
        toc.Write(_chunks.Count);
        toc.Write(_blocks.Count);
        toc.Write(12);                       // block entry size
        toc.Write(0); toc.Write(32);         // compression method names
        toc.Write(BlockSize);
        toc.Write(directory.Length);
        toc.Write(0);
        toc.Write(_containerId);
        toc.Write(new byte[16]);             // encryption key guid
        toc.Write((int) IndexedFlag);
        toc.Write(new byte[60]);
        foreach (var c in _chunks) toc.Write(c.id);
        foreach (var c in _chunks) { WriteBigEndian40(toc, c.offset); WriteBigEndian40(toc, c.length); }
        foreach (var (offset, size) in _blocks)
        {
            toc.Write((uint) offset);
            toc.Write((uint) (offset >> 32) | (uint) size << 8);
            toc.Write((uint) size);          // 24 bits, then the compression method: 0, none
        }
        toc.Write(directory);
        foreach (var c in _chunks) { toc.Write(c.hash); toc.Write(new byte[12]); toc.Write((byte) 0); }
    }

    public void Dispose() => _ucas.Dispose();

    /// <summary>FContainerHeader: the id, the packages' ids and one FPackageStoreEntry each, its imported packages after them.</summary>
    private byte[] Header()
    {
        const int entrySize = 32;
        using var stream = new MemoryStream();
        using var w = new BinaryWriter(stream);
        w.Write(_containerId);
        w.Write(_packages.Count);
        w.Write(0);                          // names
        w.Write(8); w.Write(0xC1640000ul);   // name hashes: the algorithm's id only
        w.Write(_packages.Count);
        foreach (var p in _packages) w.Write(p.Id);
        w.Write(_packages.Count * entrySize + _packages.Sum(p => p.ImportedPackages.Length) * 8);
        long importsAt = _packages.Count * entrySize;
        for (var i = 0; i < _packages.Count; i++)
        {
            var p = _packages[i];
            w.Write(p.ExportBundlesSize);
            w.Write(p.ExportCount);
            w.Write(p.BundleCount);
            w.Write((uint) i);               // load order
            w.Write(0);
            // A TFilePackageStoreEntryCArrayView: the offset counts from the view itself.
            w.Write(p.ImportedPackages.Length);
            w.Write((uint) (p.ImportedPackages.Length == 0 ? 0 : importsAt - (i * entrySize + 24)));
            importsAt += p.ImportedPackages.Length * 8;
        }
        foreach (var p in _packages) foreach (var id in p.ImportedPackages) w.Write(id);
        w.Write(0);                          // localized packages
        w.Write(_redirects.Count);
        foreach (var (from, to) in _redirects) { w.Write(from); w.Write(to); }
        w.Flush();
        return stream.ToArray();
    }

    /// <summary>FIoDirectoryIndexResource: folders and files as linked lists of indices into a string table.</summary>
    private byte[] DirectoryIndex()
    {
        var strings = new List<string>();
        var known = new Dictionary<string, uint>();
        uint StringOf(string s)
        {
            if (known.TryGetValue(s, out var i)) return i;
            strings.Add(s);
            return known[s] = (uint) strings.Count - 1;
        }

        var folders = new List<uint[]> { new[] { None, None, None, None } }; // name, first child, next sibling, first file
        var folderOf = new Dictionary<string, int> { [""] = 0 };
        int FolderOf(string path)
        {
            if (folderOf.TryGetValue(path, out var known)) return known;
            var cut = path.LastIndexOf('/');
            var parent = FolderOf(cut < 0 ? "" : path[..cut]);
            folders.Add([StringOf(path[(cut + 1)..]), None, folders[parent][1], None]);
            folders[parent][1] = (uint) folders.Count - 1;
            return folderOf[path] = folders.Count - 1;
        }

        var files = new List<uint[]>();                                      // name, next file, chunk
        for (var c = 0; c < _chunks.Count; c++)
        {
            if (_chunks[c].path is not { } path) continue;
            var cut = path.LastIndexOf('/');
            var folder = folders[FolderOf(cut < 0 ? "" : path[..cut])];
            files.Add([StringOf(path[(cut + 1)..]), folder[3], (uint) c]);
            folder[3] = (uint) files.Count - 1;
        }

        using var stream = new MemoryStream();
        using var w = new BinaryWriter(stream);
        WriteString(w, PakWriter.MountPoint);
        w.Write(folders.Count);
        foreach (var f in folders) foreach (var v in f) w.Write(v);
        w.Write(files.Count);
        foreach (var f in files) foreach (var v in f) w.Write(v);
        w.Write(strings.Count);
        foreach (var s in strings) WriteString(w, s);
        w.Flush();
        return stream.ToArray();
    }

    private static void WriteString(BinaryWriter w, string s)
    {
        var wide = s.Any(c => c >= 128);
        w.Write(wide ? -(s.Length + 1) : s.Length + 1);
        w.Write((wide ? Encoding.Unicode : Encoding.ASCII).GetBytes(s + "\0"));
    }

    private static void WriteBigEndian40(BinaryWriter w, long value)
    {
        for (var shift = 32; shift >= 0; shift -= 8) w.Write((byte) (value >> shift));
    }
}
