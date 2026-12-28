using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;

namespace SummerRU
{
    class Make
    {
        static int Slot(byte[] d, int i, int bits)
        {
            uint a = (uint)(d[i] | d[i + 1] << 8 | d[i + 2] << 16 | d[i + 3] << 24);
            uint b = (uint)(d[i + 4] | d[i + 5] << 8 | d[i + 6] << 16 | d[i + 7] << 24);
            return (int)(unchecked((a * 0x9E3779B1u ^ b) * 0x85EBCA77u) >> (32 - bits));
        }
        static void Changes(BinaryWriter w, byte[] basis, byte[] dst, int start, int end)
        {
            if (start == end) return;
            w.Write(end - start);
            if (basis == null) { w.Write(dst, start, end - start); return; }
            byte[] changes = new byte[end - start];
            for (int i = start; i < end; i++)
                changes[i - start] = unchecked((byte)(dst[i] - basis[i % basis.Length]));
            w.Write(changes);
        }
        static byte[] Build(byte[] a, byte[] b, bool g00)
        {
            if (g00) { a = Delta.Expand(a); b = Delta.Expand(b); }
            // Copies refer to the installed file. Even unmatched bytes in
            // images and archives are adjustments against the original.
            byte[] basis = a.Length == 0 ? null : a;
            using (var ms = new MemoryStream())
            {
                using (var wr = new BinaryWriter(new DeflateStream(ms, CompressionLevel.Optimal, true)))
                {
                    wr.Write(b.Length);
                    int bits = 10;
                    while (bits < 24 && (1 << bits) < a.Length) bits++;
                    var last = new int[1 << bits];
                    const int step = 3;
                    for (int p = 0; p <= a.Length - 8; p += step)
                        last[Slot(a, p, bits)] = p + 1;
                    int i = 0, pending = 0;
                    while (i <= b.Length - 8 && a.Length >= 8)
                    {
                        int old = last[Slot(b, i, bits)] - 1;
                        if (old < 0) { i++; continue; }
                        int n = 0, max = Math.Min(b.Length - i, a.Length - old);
                        while (n < max && a[old + n] == b[i + n]) n++;
                        if (n < 11) { i++; continue; }
                        while (old > 0 && i > pending && b[i - 1] == a[old - 1]) { old--; i--; n++; }
                        Changes(wr, basis, b, pending, i);
                        wr.Write(-n); wr.Write(old);
                        pending = i += n;
                    }
                    Changes(wr, basis, b, pending, b.Length);
                }
                return ms.ToArray();
            }
        }
        public static void Main(string[] args)
        {
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), new System.Text.UTF8Encoding(false)) { AutoFlush = true });
            string root = Path.GetFullPath(args[0]), stage = Path.GetFullPath(args[1]);
            var files = Directory.GetFiles(stage, "*", SearchOption.AllDirectories)
                .Select(s => s.Substring(stage.Length + 1)).OrderBy(s => s, StringComparer.Ordinal).ToList();
            var blobs = new List<byte[]>();
            using (var w = new BinaryWriter(File.Create(args[2])))
            {
                w.Write("SPRB-RU/4");
                w.Write(Delta.Digest(Path.Combine(root, "SiglusEngine.exe")));
                // A portable installation may already omit reg.ini.
                w.Write(args[3].ToUpperInvariant());
                w.Write(files.Count);
                // One extra delta after the regular manifest, from the same original.
                files.Add("Scene.pck");
                foreach (string rel in files)
                {
                    bool add = rel.StartsWith("SummerRU\\") || rel.StartsWith("manual\\") || rel.EndsWith(".ttf");
                    string source = Path.Combine(root, rel);
                    if (add && File.Exists(source)) throw new InvalidDataException(source);
                    string target = blobs.Count == files.Count - 1 ? args[4] : Path.Combine(stage, rel);
                    byte[] a = add ? new byte[0] : File.ReadAllBytes(source), b = File.ReadAllBytes(target);
                    string before = add ? "" : Delta.Digest(a), after = Delta.Digest(b);
                    bool img = rel.EndsWith(".g00", StringComparison.OrdinalIgnoreCase);
                    if (before == after) throw new InvalidDataException("Файл остался без изменений — " + rel);
                    byte[] diff = Build(a, b, img);
                    using (var input = new BinaryReader(new DeflateStream(new MemoryStream(diff), CompressionMode.Decompress)))
                    {
                        byte[] fresh = Delta.Apply(input, a, img);
                        if (img)
                        {
                            if (!Delta.Expand(fresh).SequenceEqual(Delta.Expand(b))) throw new InvalidDataException(rel);
                            after = Delta.Digest(fresh);
                        }
                        else if (!fresh.SequenceEqual(b)) throw new InvalidDataException(rel);
                    }
                    w.Write(rel); w.Write(before); w.Write(after); w.Write(img); w.Write(diff.Length);
                    blobs.Add(diff);
                    if (blobs.Count % 100 == 0) Console.WriteLine("Готово файлов — {0} из {1}", blobs.Count, files.Count);
                }
                foreach (byte[] blob in blobs) w.Write(blob);
                w.Write("END");
                Console.WriteLine("Собран патч из {0} файлов, размер {1:N0} байт", files.Count - 1, w.BaseStream.Length);
            }
        }
    }
}
