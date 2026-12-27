using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.Text;
using System.Linq;
using System.Runtime.InteropServices;

// Build native-resolution, transparent Siglus text layers with private fonts.
partial class TypeSet
{
    static string root;
    static readonly string ui = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ui"), dst = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rendered");
    static readonly Dictionary<string, PrivateFontCollection> fonts = new Dictionary<string, PrivateFontCollection>();
    static readonly Color white = Color.White, none = Color.Transparent, blue = hex("126497"), teal = hex("007680"), cyan = hex("00b6c1"), orange = hex("f49037"), navy = hex("053849"), ink = hex("132231");
    const string sans = "Manrope-Bold", regular = "Nunito-SemiBold", round = "Nunito-ExtraBold", rb = "Nunito-Bold", book = "CormorantGaramond-Bold", italic = "CormorantGaramond-BoldItalic";
    static int saved;
    static Color hex(string s) { return Color.FromArgb(Convert.ToInt32(s.Substring(0, 2), 16), Convert.ToInt32(s.Substring(2, 2), 16), Convert.ToInt32(s.Substring(4, 2), 16)); }
    static Color alpha(Color c, int a) { return Color.FromArgb(a, c); }
    static GraphicsPath glyphs(string face, string str, float size)
    {
        if (!fonts.ContainsKey(face))
        {
            var p = new PrivateFontCollection();
            p.AddFontFile(Path.Combine(root, "fonts", face + ".ttf"));
            fonts[face] = p;
        }
        var path = new GraphicsPath(FillMode.Winding);
        using (var f = fonts[face].Families[0])
        {
            var style = face.EndsWith("Italic") ? FontStyle.Italic : FontStyle.Regular;
            if (!f.IsStyleAvailable(style)) style |= FontStyle.Bold;
            path.AddString(str, f, (int)style, size, new PointF(0, 0), StringFormat.GenericTypographic);
        }
        return path;
    }
    static void quality(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
    }
    static void stroke(Graphics g, GraphicsPath p, Color col, float r)
    {
        if (r <= 0 || col.A == 0) return;
        using (var pen = new Pen(col, 2 * r)) { pen.LineJoin = LineJoin.Round; pen.StartCap = pen.EndCap = LineCap.Round; g.DrawPath(pen, p); }
    }
    static void glow(Graphics g, GraphicsPath path, Color c, float radius)
    {
        if (radius <= 0 || c.A == 0) return;
        var b = path.GetBounds();
        int r = Math.Max(1, (int)Math.Round(radius * .43)), pad = 3 * r + 3;
        int left = (int)b.X - pad, top = (int)b.Y - pad, w = (int)b.Width + 2 * pad, h = (int)b.Height + 2 * pad;
        using (var tmp = new Bitmap(w, h, PixelFormat.Format32bppArgb))
        {
            using (var t = Graphics.FromImage(tmp))
            {
                quality(t); t.TranslateTransform(-left, -top); stroke(t, path, white, radius * .14f); t.FillPath(Brushes.White, path);
            }
            var data = tmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            var pixels = new int[w * h];
            Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
            int[] a = new int[pixels.Length], b2 = new int[pixels.Length];
            for (int i = 0; i < a.Length; i++) a[i] = (pixels[i] >> 24) & 255;
            for (int pass = 0; pass < 3; pass++)
            {
                box(a, b2, w, h, r); box(b2, a, h, w, r);
            }
            int rgb = c.ToArgb() & 0xffffff;
            for (int j = 0; j < a.Length; j++) pixels[j] = rgb | (Math.Min(c.A, (int)(a[j] * c.A / 112.0)) << 24);
            Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
            tmp.UnlockBits(data);
            g.DrawImageUnscaled(tmp, left, top);
        }
    }
    static void box(int[] a, int[] b, int w, int h, int r)
    {
        int diameter = 2 * r + 1;
        for (int y = 0; y < h; y++)
        {
            int sum = 0, p = y * w;
            for (int x = -r; x < w; x++)
            {
                if (x + r < w) sum += a[p + x + r];
                if (x > r) sum -= a[p + x - r - 1];
                if (x >= 0) b[x * h + y] = (sum + r) / diameter;
            }
        }
    }
    static void type(Graphics g, string s, string face, float size, Color c, float x, float y, float max, float high,
          Color edge = default(Color), float ew = 0, Color haze = default(Color), float blur = 0, int align = 0, float tracking = 0)
    {
        if (String.IsNullOrEmpty(s)) return;
        using (var p = new GraphicsPath(FillMode.Winding))
        {
            if (tracking == 0)
            {
                using (var line = glyphs(face, s, size)) p.AddPath(line, false);
            }
            else
            {
                float next = 0;
                foreach (char ch in s)
                {
                    if (ch == ' ') { next += size * .28f; continue; }
                    using (var piece = glyphs(face, ch.ToString(), size))
                    {
                        var bd = piece.GetBounds();
                        using (var m = new Matrix(1, 0, 0, 1, next - bd.X, 0)) piece.Transform(m);
                        p.AddPath(piece, false);
                        next += bd.Width + tracking;
                    }
                }
            }
            var b = p.GetBounds();
            if (b.Width <= 0 || b.Height <= 0) return;
            float sy = Math.Min(1, Math.Min(high / b.Height, max / (b.Width * .81f)));
            float sx = Math.Min(sy, max / b.Width);
            float ox = x - b.X * sx - (align < 0 ? 0 : align > 0 ? b.Width * sx : b.Width * sx / 2);
            float oy = y - (b.Y + b.Height / 2) * sy;
            using (var mat = new Matrix(sx, 0, 0, sy, ox, oy)) p.Transform(mat);
            glow(g, p, haze, blur);
            stroke(g, p, edge, ew);
            using (var fill = new SolidBrush(c)) g.FillPath(fill, p);
        }
    }
    static void fill(Graphics g, Color c, float x, float y, float w, float h)
    {
        using (var b = new SolidBrush(c)) g.FillRectangle(b, x, y, w, h);
    }
    static void strip(Graphics g, Bitmap b, int x, int y, int w, int h, int sample)
    {
        var status = g.Save();
        g.CompositingMode = CompositingMode.SourceCopy;
        for (int row = y; row < y + h; row++) fill(g, b.GetPixel(sample, row), x, row, w, 1);
        g.Restore(status);
    }
    static void erase(Graphics g, int x, int y, int w, int h)
    {
        g.CompositingMode = CompositingMode.SourceCopy;
        g.FillRectangle(Brushes.Transparent, x, y, w, h);
        g.CompositingMode = CompositingMode.SourceOver;
    }
    static void emit(string stem, Action<Graphics, Bitmap, int> fn, bool blank = false)
    {
        foreach (string src in Directory.GetFiles(ui, stem + "_cut???.png"))
        {
            string file = Path.GetFileName(src);
            int idx = int.Parse(Path.GetFileNameWithoutExtension(src).Substring(stem.Length + 4));
            using (var raw = new Bitmap(src))
            using (var bm = new Bitmap(raw.Width, raw.Height, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(bm))
                {
                    if (!blank) g.DrawImageUnscaled(raw, 0, 0);
                    quality(g);
                    fn(g, raw, idx);
                }
                bm.Save(Path.Combine(dst, file), ImageFormat.Png);
                saved++;
            }
        }
    }
    static void stories()
    {
        foreach (var file in Directory.GetFiles(Path.Combine(root, "graphics"), "ef_*.txt"))
        {
            string stem = Path.GetFileNameWithoutExtension(file);
            string[] captions = File.ReadAllLines(file, Encoding.UTF8);
            bool card = stem.StartsWith("ef_character"), casual = stem.EndsWith("ao02") || stem.EndsWith("ao04");
            emit(stem, delegate (Graphics g, Bitmap img, int i)
            {
                string[] lines = captions[i % captions.Length].Split('|');
                int k = 0;
                foreach (string row in lines)
                {
                    if (card)
                    {
                        float y = img.Height / 2f + (k++ - (lines.Length - 1) / 2f) * 71;
                        type(g, row, italic, 73, white, img.Width / 2f, y, 1630, 78, alpha(white, 190), .45f, hex("89bdff"), 24);
                    }
                    else
                    {
                        type(g, row, casual ? rb : book, casual ? 36 : 44, hex("101019"), img.Width / 2f, 25.5f, img.Width - 24, 42, white, i < captions.Length ? 2.45f : 0);
                    }
                }
            }, true);
        }
    }
    static partial void controls();
    static partial void settings();
    static partial void other();
    static partial void games();
    static void Main(string[] args)
    {
        Directory.CreateDirectory(dst);
        root = Path.GetFullPath(args[0]);
        stories(); diary(); props(); controls(); settings(); other(); games();
        Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true });
        Console.WriteLine("Отрисовано слоёв — " + saved);
    }
}
