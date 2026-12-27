using System;
using System.IO;
using System.Drawing;
using System.Linq;
partial class TypeSet
{
    static string[] crewFile(string file) { return File.ReadAllLines(Path.Combine(root, "graphics", file)); }
    static void rollLine(Graphics g, Bitmap source, string item, int y, int mode)
    {
        if (item == "@" || item == "") return;
        bool main = mode == 0, side = mode == 1, umi = mode == 2, head = item.StartsWith("#");
        var edge = umi ? hex("233648") : white;
        Color fc = umi ? white : head ? (side ? hex("006b79") : hex("122c40")) : (side ? hex("004253") : hex("080f16"));
        float blur = main ? 0 : umi ? 5 : 12;
        int cx = side ? 643 : 960;
        int max = main ? 1200 : umi ? 1350 : side ? 770 : 906;
        float large = main ? 43 : umi ? 41 : 35;
        // A single bar pairs a role with a credit. A double bar separates peers.
        bool peers = item.Contains("||");
        string[] pieces = item.TrimStart('#').Replace("||", "|").Split('|');
        if (pieces[0] == "今城 智") cx -= main ? 87 : 65;
        for (int n = 0; n < pieces.Length; n++)
        {
            bool role = !peers && pieces.Length > 1 && n == 0;
            float size = head ? large * .79f : role ? large * .9f : large;
            string face = head ? sans : role ? regular : book;
            int gap = pieces.Length == 1 ? 0 : n == 0 ? -25 : 25;
            int limit = pieces.Length == 1 ? max : max / 2 - 34;
            // Preserve the two signatures whose readings remain unconfirmed.
            // Take only the name from this row of the player's original layer.
            if (pieces[n] == "彩無かなえ" || pieces[n] == "今城 智")
            {
                bool agency = pieces[n] == "今城 智";
                int left = agency ? (main ? 661 : 642) : main ? 730 : side ? 301 : 636;
                int width = agency ? (main ? 121 : 126) : 200;
                int x = cx + gap - (pieces.Length == 1 ? width / 2 : width - 10);
                var area = new Rectangle(left, y - 25, width, 50);
                using (var mark = source.Clone(area, source.PixelFormat))
                {
                    // Fade the halo at the crop edges where the next credit used to be.
                    if (!main)
                        for (int py = 0; py < mark.Height; py++)
                            for (int px = 0; px < mark.Width; px++)
                            {
                                int border = Math.Min(Math.Min(px, mark.Width - 1 - px), Math.Min(py, mark.Height - 1 - py));
                                if (border >= 10) continue;
                                Color c = mark.GetPixel(px, py);
                                mark.SetPixel(px, py, alpha(c, c.A * border / 10));
                            }
                    g.DrawImageUnscaled(mark, x, area.Y);
                }
                continue;
            }
            type(g, pieces[n], face, size, fc, cx + gap, y, limit, large + .5f, edge, main || umi ? 0 : 1.55f, edge, blur, role ? 1 : -Math.Sign(gap));
        }
    }
    static partial void credits()
    {
        foreach (string stem in new[] { "ef_staffroll", "ef_staffroll_s", "sfight_staffroll", "RB_table_tennis_staffroll" })
        {
            string[] txt = crewFile(stem + ".ru");
            int[] centers = crewFile(stem + ".rows").Select(int.Parse).ToArray();
            if (txt.Length != centers.Length) throw new InvalidDataException(stem);
            int mode = stem == "ef_staffroll" ? 0 : stem == "ef_staffroll_s" ? 1 : 3;
            emit(stem, delegate (Graphics g, Bitmap b, int i)
            {
                if (mode == 0 && i == 13) return;
                if (mode == 0 && i == 12) erase(g, 0, 0, b.Width, 1941);
                else if (mode == 3 && i == 7)
                {
                    g.Clear(none);
                    g.DrawImage(b, new Rectangle(885, 1418, 150, 108), new Rectangle(639, 1418, 150, 108), GraphicsUnit.Pixel);
                }
                else g.Clear(none);
                for (int row = 0; row < centers.Length; row++)
                {
                    int y = centers[row] - 2000 * i;
                    if (y >= -70 && y < 2070) rollLine(g, b, txt[row], y, mode);
                }
            });
        }
        var u = crewFile("staff-umi.ru");
        emit("ef_staffroll_u", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 10) return;
            g.Clear(none);
            string[] txt = u[i].Split('~');
            int start = txt.Length == 2 ? 501 : 295;
            for (int j = 0; j < txt.Length; j++) rollLine(g, b, txt[j], start + 60 * j + (j > 0 ? 18 : 0), 2);
        });
    }
}
