using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

internal static class EcoBundleExtractor
{
    private static readonly byte[] Signature =
    {
        0x8b, 0x12, 0x02, 0xb9, 0x6a, 0x61, 0x20, 0x38,
        0x72, 0x7b, 0x93, 0x02, 0x14, 0xd7, 0xa0, 0x32,
        0x13, 0xf5, 0xb9, 0xe6, 0xef, 0xae, 0x33, 0x18,
        0xee, 0x3b, 0x2d, 0xce, 0x24, 0xb3, 0x6a, 0xae
    };

    public static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Error.WriteLine("Usage: EcoBundleExtractor <bundle> <output-dir>");
            return 2;
        }

        var wanted = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "C5.dll",
            "Eco.Core.dll",
            "Eco.Gameplay.dll",
            "Eco.Shared.dll",
            "Eco.Mods.dll",
            "Eco.Simulation.dll",
            "Eco.World.dll"
        };

        Directory.CreateDirectory(args[1]);
        using var file = File.OpenRead(args[0]);
        var signatureOffset = FindSignature(file);
        if (signatureOffset < 8)
            throw new InvalidDataException("Signature de bundle .NET introuvable.");

        file.Position = signatureOffset - 8;
        using var reader = new BinaryReader(file, System.Text.Encoding.UTF8, true);
        var headerOffset = reader.ReadInt64();
        file.Position = headerOffset;

        var major = reader.ReadUInt32();
        var minor = reader.ReadUInt32();
        var fileCount = reader.ReadInt32();
        var bundleId = reader.ReadString();
        if (major >= 2)
        {
            reader.ReadInt64();
            reader.ReadInt64();
            reader.ReadInt64();
            reader.ReadInt64();
            reader.ReadUInt64();
        }

        Console.WriteLine($"Bundle {major}.{minor}, id={bundleId}, files={fileCount}");
        var entries = new List<Entry>();
        for (var i = 0; i < fileCount; i++)
        {
            var entry = new Entry
            {
                Offset = reader.ReadInt64(),
                Size = reader.ReadInt64(),
                CompressedSize = major >= 6 ? reader.ReadInt64() : 0,
                Type = reader.ReadByte(),
                Name = reader.ReadString()
            };
            entries.Add(entry);
        }

        foreach (var entry in entries)
        {
            var leaf = Path.GetFileName(entry.Name);
            if (!leaf.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) && !leaf.EndsWith(".runtimeconfig.json", StringComparison.OrdinalIgnoreCase))
                continue;

            file.Position = entry.Offset;
            var output = Path.Combine(args[1], leaf);
            using var destination = File.Create(output);
            if (entry.CompressedSize > 0)
            {
                using var bounded = new BoundedStream(file, entry.CompressedSize);
                using var deflate = new DeflateStream(bounded, CompressionMode.Decompress, true);
                deflate.CopyTo(destination);
            }
            else
            {
                CopyBytes(file, destination, entry.Size);
            }

            if (destination.Length != entry.Size)
                throw new InvalidDataException($"Taille incorrecte pour {entry.Name}: {destination.Length} != {entry.Size}");
            Console.WriteLine($"Extracted {entry.Name} -> {output} ({destination.Length} bytes)");
        }

        return 0;
    }

    private static long FindSignature(Stream stream)
    {
        var buffer = new byte[1024 * 1024];
        var matched = 0;
        long absolute = 0;
        while (true)
        {
            var read = stream.Read(buffer, 0, buffer.Length);
            if (read == 0)
                return -1;
            for (var i = 0; i < read; i++, absolute++)
            {
                if (buffer[i] == Signature[matched])
                {
                    matched++;
                    if (matched == Signature.Length)
                        return absolute - Signature.Length + 1;
                }
                else
                {
                    matched = buffer[i] == Signature[0] ? 1 : 0;
                }
            }
        }
    }

    private static void CopyBytes(Stream source, Stream destination, long count)
    {
        var buffer = new byte[65536];
        while (count > 0)
        {
            var read = source.Read(buffer, 0, (int)Math.Min(buffer.Length, count));
            if (read == 0)
                throw new EndOfStreamException();
            destination.Write(buffer, 0, read);
            count -= read;
        }
    }

    private sealed class Entry
    {
        public long Offset;
        public long Size;
        public long CompressedSize;
        public byte Type;
        public string Name = string.Empty;
    }

    private sealed class BoundedStream : Stream
    {
        private readonly Stream inner;
        private long remaining;
        public BoundedStream(Stream inner, long remaining) { this.inner = inner; this.remaining = remaining; }
        public override int Read(byte[] buffer, int offset, int count)
        {
            if (remaining <= 0) return 0;
            var read = inner.Read(buffer, offset, (int)Math.Min(count, remaining));
            remaining -= read;
            return read;
        }
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
