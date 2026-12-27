using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class TypeSet
{
    const string penFace = "Pangolin-Regular";
    // Only lift the ink. Sample the surrounding paper on the user's own copy
    // so that grain, colour gradients and ruled lines survive under the type.
    static void unletter(Graphics g, Bitmap b, Rectangle r, Func<int, int, bool> area, Func<Color, bool> paper, int jitter)
    {
        var rng = new Random(51);
        using (var patch = new Bitmap(r.Width, r.Height))
        {
            for (int y = r.Top; y < r.Bottom; y++) for (int x = r.Left; x < r.Right; x++)
            {
                if (!area(x, y)) continue;
                if (paper(b.GetPixel(x, y))) continue;
                int a = 0, red = 0, green = 0, blue = 0;
                for (int k = 1; k <= 140 && a < 6; k++)
                {
                    int d = k / 4 + 2;
                    Color c = b.GetPixel(x + rng.Next(-d, d + 1), y + rng.Next(-d, d + 1));
                    if (!paper(c)) continue;
                    red += c.R; green += c.G; blue += c.B; a++;
                }
                if (a == 0) throw new InvalidOperationException("Не найден фон бумаги в точке " + x + "," + y);
                int h = rng.Next(-jitter, jitter + 1);
                patch.SetPixel(x - r.Left, y - r.Top, Color.FromArgb(Math.Min(255, red / a + h), Math.Min(255, green / a + h), Math.Min(255, blue / a + h)));
            }
            g.DrawImageUnscaled(patch, r.X, r.Y);
        }
    }
    static void ruled(Graphics g, Bitmap b, Rectangle r, Func<int, int, bool> area)
    {
        using (var patch = new Bitmap(r.Width, r.Height))
        {
            for (int y = r.Top; y < r.Bottom; y++) for (int x = r.Left; x < r.Right; x++)
            {
                if (!area(x, y)) continue;
                if (b.GetPixel(x, y).R >= 228)
                {
                    bool fringe = false;
                    for (int u = -1; u <= 1 && !fringe; u++) for (int v = -1; v <= 1; v++) if (b.GetPixel(x + u, y + v).R < 205) { fringe = true; break; }
                    if (!fringe) continue;
                }
                double slope = x > 915 ? -.28 + .00064 * (x - 1080 - .33 * (y - 330)) : -.315 + .00152 * (x - 695 - .28 * (y - 430));
                double red = 0, green = 0, blue = 0, total = 0;
                foreach (int side in new int[] { -1, 1 }) for (int d = 2; d <= 36; d++)
                {
                    double py = y + slope * d * side;
                    int px = x + d * side;
                    Color a = b.GetPixel(px, (int)py), c = b.GetPixel(px, (int)py + 1);
                    if (a.R < 232 || c.R < 232) continue;
                    double w = (py - (int)py) / d, z = 1.0 / d - w;
                    red += a.R * z + c.R * w; green += a.G * z + c.G * w; blue += a.B * z + c.B * w; total += z + w;
                    break;
                }
                if (total > 0) patch.SetPixel(x - r.Left, y - r.Top, Color.FromArgb((int)(red / total + .5), (int)(green / total + .5), (int)(blue / total + .5)));
            }
            g.DrawImageUnscaled(patch, r.X, r.Y);
        }
    }
    // Bend each line with the page. Coordinates are in the full 1920x1080 scene.
    static void penLine(Graphics g, string s, float x, float y, float size, float maxWidth, float slope, float bend, float shear,
                        Color color, float weight = 0, bool gilt = false)
    {
        using (var p = glyphs(penFace, s, size))
        {
            var r = p.GetBounds();
            float scale = Math.Min(1, maxWidth / r.Width);
            var pts = p.PathPoints;
            for (int k = 0; k < pts.Length; k++)
            {
                double u = (pts[k].X - r.X - r.Width * .5) * scale, v = pts[k].Y - r.Y - r.Height * .5;
                v += (gilt ? 1.7 : .64) * Math.Sin(u * .142) + (gilt ? 1.3 : .52) * Math.Cos(u * .087);
                pts[k] = new PointF((float)(x + u + v * shear), (float)(y + v + slope * u + bend * u * u));
            }
            using (var letters = new GraphicsPath(pts, p.PathTypes, FillMode.Winding))
            using (var brush = new SolidBrush(color))
            {
                if (gilt) glow(g, letters, alpha(hex("e7a960"), 74), 5.5f);
                stroke(g, letters, color, weight);
                g.FillPath(brush, letters);
            }
        }
    }
    static void volume(Graphics g, int x, int y, float a, float b, float c, float d, bool second)
    {
        var status = g.Save();
        using (var m = new Matrix(a, b, c, d, x, y)) g.Transform = m;
        type(g, "Хроника гор и морей Торисиро" + (second ? " · II" : ""), book, 26, alpha(hex("262120"), second ? 228 : 199), 0, 0, 369, 26);
        g.Restore(status);
    }
    static void props()
    {
        // Keep the calligraphy, including the almost worn-away character.
        emit("cg_pt09_0101", delegate (Graphics g, Bitmap b, int i)
        {
            volume(g, 894, 424, -.300f, .954f, -1, -.163f, false);
        });
        emit("cg_pt09_0102", delegate (Graphics g, Bitmap b, int i)
        {
            volume(g, 780, 413, -.231f, .978f, -1, -.09f, false);
            volume(g, 1047, 375, -.56f, .835f, -.932f, -.423f, true);
        });
        emit("cg_pt04_0101", delegate (Graphics g, Bitmap b, int i)
        {
            unletter(g, b, new Rectangle(1160, 68, 208, 96),
             (x, y) => Math.Abs(y - 116 - .305 * (x - 1265)) < 19, c => c.R >= 206, 10);
            unletter(g, b, new Rectangle(1080, 668, 191, 115),
             (x, y) => Math.Abs(y - 726 + .462 * (x - 1170)) < 19, c => c.R >= 222, 5);
            unletter(g, b, new Rectangle(450, 653, 190, 133),
             (x, y) => Math.Abs(y - 730 + .485 * (x - 550)) < 40, c => c.R >= 204, 9);
            var sepia = alpha(hex("482b20"), 224);
            penLine(g, "ТОРИСИРОДЗИМА", 1265, 116, 24, 202, .30f, .00043f, -.31f, sepia, .2f);
            penLine(g, "УСАТЫЕ КОТЫ", 1170, 726, 25, 170, -.47f, .00011f, .40f, sepia, .26f);
            penLine(g, "Держи путь", 539, 711, 23, 147, -.488f, .0003f, .41f, sepia, .27f);
            penLine(g, "к часу полдника", 554, 737, 23, 173, -.49f, .0003f, .40f, sepia, .27f);
        });
        var lead = hex("4b4542");
        emit("cg_pt01_0102", delegate (Graphics g, Bitmap b, int i)
        {
            ruled(g, b, new Rectangle(942, 264, 370, 365),
             (x, y) => x > 884 + .151 * y && x < 1135 + .36 * y);
            string[] note ={"Чтобы через десять лет","мы снова собрались","все вместе…",
    "мы спрячем в этом","сундуке с сокровищами","тайну острова, которую","сегодня открыли."};
            for (int n = 0; n < note.Length; n++)
            {
                int step = n + (n > 2 ? 1 : 0);
                penLine(g, note[n], 1073 + step * 13, 303 + step * 39, 26, 302, -.281f, .00039f, .294f, lead);
            }
        });
        emit("cg_pt01_0103", delegate (Graphics g, Bitmap b, int i)
        {
            ruled(g, b, new Rectangle(548, 364, 378, 329), delegate (int x, int y)
            {
                x -= 314; y -= 36;
                return x >= 239 && x < 510 + .28 * (y - 205) && (x > 291 || y < 548 || y > 600);
            });
            ruled(g, b, new Rectangle(943, 264, 380, 336), delegate (int x, int y)
            {
                x -= 314; y -= 36;
                return x > 630 && x < 842 + .36 * y && y > 310 - .21 * (x - 630) - 49 && (x > 680 || y < 465 || y > 519);
            });
            penLine(g, "В небесном замке,", 697, 421, 26, 273, -.32f, .0007f, .28f, lead);
            penLine(g, "где живёт могучий орёл", 711, 461, 26, 305, -.32f, .0007f, .28f, lead);
            penLine(g, "У врат подземного царства,", 750, 552, 25, 275, -.31f, .00083f, .28f, lead);
            penLine(g, "где спит сторожевой пёс", 744, 596, 25, 325, -.315f, .00073f, .28f, lead);
            penLine(g, "Там, где кайдзин", 1054, 329, 26, 265, -.292f, .0003f, .30f, lead);
            penLine(g, "стережёт кайтэй", 1083, 362, 26, 292, -.289f, .0003f, .30f, lead);
            penLine(g, "В пустыне,", 1081, 504, 26, 277, -.263f, .00031f, .31f, lead);
            penLine(g, "где теснятся василиски", 1141, 529, 26, 312, -.271f, .00031f, .31f, lead);
        });
        emit("cg_pt06_0101", delegate (Graphics g, Bitmap b, int i)
        {
            unletter(g, b, new Rectangle(772, 100, 612, 260),
             (x, y) => y > 106 + .18 * (x - 820) && y < 248 + .183 * (x - 820) && x > 818 - .49 * (y - 115) && x < 1450 - .19 * y,
             c => c.B - c.G >= 14 && c.R > 130, 2);
            var gold = hex("d1aa6d");
            penLine(g, "Приключения", 1104, 191, 82, 508, .182f, 0, -.345f, gold, 1.25f, true);
            penLine(g, "Усатых котов", 1081, 258, 82, 543, .184f, 0, -.365f, gold, 1.25f, true);
        });
    }
}
