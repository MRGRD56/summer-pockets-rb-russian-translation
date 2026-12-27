using System;
using System.IO;
using System.Security.Cryptography;

namespace SummerRU
{
    internal static class Delta
    {
        public static string Digest(byte[] bytes)
        {
            using (var h = SHA256.Create())
                return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-", "");
        }
        public static string Digest(string file)
        {
            using (var h = SHA256.Create())
            using (var f = File.OpenRead(file))
                return BitConverter.ToString(h.ComputeHash(f)).Replace("-", "");
        }

        // G00 images are stored as LZSS. Compare pixels rather than compressed
        // tokens so only localised areas and changed layer tables enter the patch.
        static int DataStart(byte[] a)
        {
            return a[0] == 2 ? checked(9 + 24 * BitConverter.ToInt32(a, 5)) : 5;
        }
        public static byte[] Expand(byte[] src)
        {
            int header = DataStart(src), size = BitConverter.ToInt32(src, header + 4);
            bool rgb = src[0] == 0;
            int i = header + 8, j = header;
            var dst = new byte[header + size];
            Buffer.BlockCopy(src, 0, dst, 0, header);
            while (j < dst.Length)
            {
                int flags = src[i++];
                for (int bit = 1; bit < 256 && j < dst.Length; bit <<= 1)
                {
                    if ((flags & bit) != 0)
                    {
                        dst[j++] = src[i++];
                        if (rgb) { dst[j++] = src[i++]; dst[j++] = src[i++]; dst[j++] = 255; }
                    }
                    else
                    {
                        int token = src[i++] | (src[i++] << 8);
                        int at = j - (token >> 4) * (rgb ? 4 : 1);
                        int n = (token & 15) + (rgb ? 1 : 2);
                        if (rgb) n *= 4;
                        while (n-- > 0 && j < dst.Length) dst[j++] = dst[at++];
                    }
                }
            }
            if (src[0] != 1) return dst;
            int first = header + 2 + 4 * BitConverter.ToUInt16(dst, header);
            var pixels = new byte[4 * (dst.Length - first)];
            for (int q = first; q < dst.Length; q++)
                Buffer.BlockCopy(dst, header + 2 + 4 * dst[q], pixels, 4 * (q - first), 4);
            return pixels;
        }
        static int Key(byte[] a, int i)
        {
            uint x = (uint)(a[i] | a[i + 1] << 8 | a[i + 2] << 16);
            return (int)(unchecked(x * 0x85ebca77u) >> 16);
        }
        public static byte[] Pack(byte[] src)
        {
            int header = DataStart(src), p = header, d = header + 8;
            bool rgb = src[0] == 0;
            int unit = rgb ? 4 : 1, limit = rgb ? 64 : 17;
            int[] latest = new int[65536], chain = new int[4096];
            var dst = new byte[src.Length + src.Length / 8 + 32];
            Buffer.BlockCopy(src, 0, dst, 0, header);
            while (p < src.Length)
            {
                int control = d++;
                for (int bit = 1; bit < 256 && p < src.Length; bit <<= 1)
                {
                    int best = 0, dist = 0, max = Math.Min(limit, src.Length - p);
                    if (max >= 3)
                    {
                        int old = latest[Key(src, p)], budget = 24;
                        while (old > 0 && p - old < 4096 * unit && budget-- > 0)
                        {
                            if (src[old + best] == src[p + best])
                            {
                                int count = 0;
                                while (count < max && src[old + count] == src[p + count]) count++;
                                if (count > best)
                                {
                                    dist = (p - old) / unit; best = count;
                                    if (count == max) break;
                                }
                            }
                            old = chain[(old / unit) & 4095];
                        }
                    }
                    int len = best / unit;
                    if (len < (rgb ? 1 : 2))
                    {
                        dst[control] |= (byte)bit;
                        dst[d++] = src[p];
                        if (rgb) { dst[d++] = src[p + 1]; dst[d++] = src[p + 2]; }
                        len = 1;
                    }
                    else
                    {
                        int tok = (dist << 4) | (len - (rgb ? 1 : 2));
                        dst[d++] = (byte)tok; dst[d++] = (byte)(tok >> 8);
                    }
                    for (; len > 0; len--, p += unit)
                    {
                        if (p + 2 >= src.Length) continue;
                        int k = Key(src, p);
                        chain[(p / unit) & 4095] = latest[k];
                        latest[k] = p;
                    }
                }
            }
            Array.Resize(ref dst, d);
            Buffer.BlockCopy(BitConverter.GetBytes(d - header), 0, dst, header, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(src.Length - header), 0, dst, header + 4, 4);
            return dst;
        }
        public static byte[] Apply(BinaryReader input, byte[] original, bool graphics)
        {
            if (graphics) original = Expand(original);
            int len = input.ReadInt32();
            if (len < 0 || len > 128 * 1024 * 1024) throw new InvalidDataException();
            byte[] data = new byte[len];
            int pos = 0;
            while (pos < len)
            {
                int n = input.ReadInt32();
                if (n == 0 || n > len - pos || n < pos - len) throw new InvalidDataException();
                if (n < 0)
                {
                    n = -n;
                    Buffer.BlockCopy(original, input.ReadInt32(), data, pos, n);
                }
                else
                {
                    int done = 0;
                    while (done < n)
                    {
                        int r = input.Read(data, pos + done, n - done);
                        if (r == 0) throw new EndOfStreamException();
                        done += r;
                    }
                    if (original.Length != 0)
                        for (int i = pos; i < pos + n; i++)
                            data[i] = unchecked((byte)(data[i] + original[i % original.Length]));
                }
                pos += n;
            }
            return graphics ? Pack(data) : data;
        }
    }
}
