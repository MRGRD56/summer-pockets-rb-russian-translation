using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
class IconWriter
{
    static byte[] Draw(int size)
    {
        using (var b = new Bitmap(size, size, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(b))
        using (var stream = new MemoryStream())
        {
            g.ScaleTransform(size / 128f, size / 128f);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var sea = new LinearGradientBrush(new Rectangle(0, 0, 128, 128), Color.FromArgb(21, 193, 201), Color.FromArgb(16, 87, 165), 80f))
                g.FillEllipse(sea, 3, 3, 122, 122);
            g.FillEllipse(Brushes.Ivory, 27, 22, 32, 32);
            g.FillPolygon(Brushes.White, new[] { new Point(73, 51), new Point(89, 51), new Point(98, 92), new Point(64, 92) });
            g.FillRectangle(Brushes.White, 73, 36, 16, 13);
            using (var red = new SolidBrush(Color.FromArgb(251, 96, 63)))
            {
                g.FillPolygon(red, new[] { new Point(67, 36), new Point(81, 22), new Point(95, 36) });
                g.FillRectangle(red, 70, 62, 22, 8);
            }
            using (var ink = new SolidBrush(Color.FromArgb(9, 73, 115))) g.FillRectangle(ink, 68, 46, 26, 6);
            using (var p = new Pen(Color.White, 5))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawBezier(p, 20, 84, 46, 66, 57, 101, 108, 81);
                g.DrawBezier(p, 33, 96, 54, 92, 63, 109, 91, 99);
            }
            b.Save(stream, ImageFormat.Png);
            return stream.ToArray();
        }
    }
    static void Main(string[] args)
    {
        var sizes = new[] { 16, 24, 32, 48, 64, 128, 256 };
        using (var f = new BinaryWriter(File.Create(args[0])))
        {
            f.Write((short)0); f.Write((short)1); f.Write((short)sizes.Length);
            var contents = new List<byte[]>(); int offset = 6 + sizes.Length * 16;
            foreach (int s in sizes)
            {
                var png = Draw(s); contents.Add(png);
                f.Write((byte)s); f.Write((byte)s); f.Write((short)0); f.Write((short)1); f.Write((short)32);
                f.Write(png.Length); f.Write(offset); offset += png.Length;
            }
            foreach (var p in contents) f.Write(p);
        }
    }
}
