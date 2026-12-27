using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Text;
using System.Linq;

partial class TypeSet
{
    // Umi prints with a blunt crayon. Coordinate pairs are in a small grid,
    // one stroke per space-separated sequence. The last lowercase row is y=10.
    static readonly Dictionary<char, string> letters = new Dictionary<char, string>{
  {'а',"635344230507192a495869 64696a"},
  {'б',"7051211205081a49596755241305"},
  {'в',"131a 145363654717 4768795a1a"},
  {'г',"0a131363"},
  {'д',"0c0a9a9c 1a2733737a"},
  {'е',"0666553323040709294a69"},
  {'ё',"0666553323040709294a69 1011 5051"},
  {'ж',"434a 03365883 0a378a"},
  {'з',"0323636546374758694a2919"},
  {'и',"03091a3956636a"},
  {'й',"03091a3956636a 10214150"},
  {'к',"131a 63176a"},
  {'л',"0a1833466a"},
  {'м',"0a132537658a"},
  {'н',"131a 1767 636a"},
  {'о',"5333140608193a59685543"},
  {'п',"0a03636a"},
  {'р',"131e 146374765818"},
  {'с',"6433130608193a5969"},
  {'т',"0363 333a"},
  {'у',"0428385673 73794c2e0e"},
  {'ф',"403e 53230407193968867453"},
  {'х',"036a 630a"},
  {'ц',"03196963 6a8a8c"},
  {'ч',"0306376663 636a"},
  {'ш',"0309498983 4349"},
  {'щ',"0309498983 4349 89aaaaac"},
  {'ы',"131a57685617 838a"},
  {'ь',"131a4a69675617"},
  {'э',"03235365785a2a19 2666"},
  {'ю',"131a 1747 834446587aa89473"},
  {'я',"6a63632304162766 460a"},
  {'0',"40201306192a59686240"},
  {'1',"03303a 1a5a"},
  {'2',"021140627456480a7a"},
  {'3',"01205062533556786a3909"},
  {'5',"601005345565784a19"},
  {'6',"602205083a6977572405"},
  {'8',"401112244568594a1a082644625140"},
  {'.',"191a"}, {',',"291b"}, {'!',"1116 191a"}
 };
    static int digit(char c) { return c <= '9' ? c - '0' : c - 'a' + 10; }
    static float cells(char c)
    {
        if (c == ' ') return 5.5f;
        var glyph = letters[char.ToLowerInvariant(c)];
        int right = 0;
        foreach (string stroke in glyph.Split(' '))
            for (int i = 0; i < stroke.Length; i += 2) right = Math.Max(right, digit(stroke[i]));
        return right + 4f;
    }
    static void entry(Graphics g, string line, int row, int page)
    {
        var rng = new Random(page * 1349 + row * 97);
        Func<float> wobble = () => ((float)rng.NextDouble() - .5f) * 2;
        float x = 1360 + 4 * wobble(), y = 108 * row + 71;
        float sx = Math.Min(row < 2 ? 5 : 3.85f, 528 / line.Sum(c => cells(c)));
        float sy = Math.Min(row < 2 ? 5.3f : 4.85f, sx * 1.72f);
        foreach (char c in line)
        {
            if (c == ' ') { x += sx * cells(c); continue; }
            float height = sy * (1 + wobble() * .07f) * (char.IsUpper(c) ? 1.34f : 1);
            float slant = .13f * wobble() + .04f;
            float lift = y + wobble() * 4;
            string shape = letters[char.ToLowerInvariant(c)];
            if (c == 'А') shape = "0a337a 1757";
            if (c == 'У') shape = "034763 631a";
            if (c == 'Б') shape = "63131a5a78664717";
            if (c == 'В') shape = "1a1353644616 1667685a1a";
            foreach (string stroke in shape.Split(' '))
            {
                var pts = new PointF[stroke.Length / 2];
                for (int i = 0; i < pts.Length; i++)
                {
                    float dy = (digit(stroke[2 * i + 1]) - 10) * height;
                    pts[i] = new PointF(x + digit(stroke[2 * i]) * sx - dy * slant + wobble() * 1.25f, lift + dy + wobble() * 1.4f);
                }
                using (var p = new GraphicsPath())
                {
                    p.AddCurve(pts, .27f);
                    p.Flatten(null, .55f);
                    var a = p.PathPoints;
                    float width = Math.Min(sx * 2.15f, 7.3f) + wobble() * .55f;
                    using (var pen = new Pen(Color.FromArgb(245, 14, 13, 16), width))
                    {
                        pen.LineJoin = LineJoin.Round; pen.StartCap = pen.EndCap = LineCap.Round;
                        g.DrawLines(pen, a);
                    }
                    for (int q = 1; q < a.Length; q++)
                    {
                        var t = a[q - 1]; float dx = a[q].X - t.X, dy = a[q].Y - t.Y;
                        int count = (int)(2.6 * Math.Sqrt(dx * dx + dy * dy));
                        for (int k = 0; k < count; k++)
                        {
                            float cx = t.X + dx * k / count, cy = t.Y + dy * k / count;
                            float u = wobble() * width * .58f, v = wobble() * width * .58f;
                            using (var grain = new SolidBrush(Color.FromArgb(rng.Next(60, 185), 14, 13, 16)))
                                g.FillEllipse(grain, cx + u - 1, cy + v - 1, 2.4f, 2.3f);
                        }
                    }
                }
            }
            x += sx * cells(c);
        }
    }
    static void diary()
    {
        foreach (string line in File.ReadAllLines(Path.Combine(root, "graphics", "diary.ru"), Encoding.UTF8))
        {
            var a = line.Split('|');
            int page = int.Parse(a[0].Substring(0, 2));
            emit("cg_ed" + a[0], delegate (Graphics g, Bitmap b, int cut)
            {
                // Leave the left-hand drawing, ruled lines and pink underline intact.
                for (int row = 0; row < 10; row++)
                {
                    fill(g, white, 1346, 108 * row + 10, 574, 85);
                    if (row + 1 < a.Length) entry(g, a[row + 1], row, page);
                }
            });
        }
    }
}
