using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
partial class TypeSet
{
    static readonly Color cocoa = hex("8e5c20"), cotton = hex("fef4d6"), sunshine = hex("fedb3c");
    static void candy()
    {
        sys("km_bg00", delegate (Graphics g, Bitmap b, int i)
        {
            var s = g.Save();
            g.TranslateTransform(625, 83); g.RotateTransform(-15f);
            fill(g, sunshine, -78, -31, 156, 62);
            using (var pn = new Pen(cocoa, 2)) g.DrawRectangle(pn, -76, -30, 152, 60);
            foreach (int x in new[] { -58, 58 })
            {
                using (var brush = new SolidBrush(cocoa)) g.FillPolygon(brush, new[] { new Point(x, -19), new Point(x + 2, -12), new Point(x + 9, -10), new Point(x + 2, -8), new Point(x, -1), new Point(x - 2, -8), new Point(x - 9, -10), new Point(x - 2, -12) });
            }
            type(g, "Лимит", round, 23, cocoa, 0, -13, 115, 26);
            type(g, "300 иен", round, 26, cocoa, 0, 12, 120, 26);
            g.Restore(s);
            fill(g, cotton, 776, 66, 353, 52);
            fill(g, hex("ffeda5"), 776, 100, 353, 15);
            type(g, "Лавка сладостей", "Nunito-BoldItalic", 39, cocoa, 952, 90, 339, 41);
            string[] food = { "«Уммайбо»", "Водоросли комбу", "Крошка-шоколадка", "Шоколадка", "Плитка шоколада", "Шоколад для богачей", "Пачка снеков", "Большая пачка снеков", "Сладость с подвохом" };
            int[] price = { 10, 20, 5, 50, 100, 250, 30, 60, 90 };
            int[] yy = { 153, 195, 236, 278, 320, 362, 406, 448, 490 };
            for (int n = 0; n < 9; n++)
            {
                int y = yy[n];
                fill(g, cotton, 652, y - 17, 395, n == 5 ? 37 : 33);
                type(g, food[n], "Nunito-BoldItalic", 28, cocoa, 657, y, 285, 30, none, 0, none, 0, -1);
                type(g, price[n] + " ¥", rb, 28, cocoa, 1041, y, 90, 30, none, 0, none, 0, 1);
            }
            fill(g, cotton, 1070, 513, 81, 35); fill(g, cotton, 1232, 513, 34, 35);
            type(g, "Итого", round, 27, cocoa, 1110, 531, 81, 30);
            type(g, "¥", round, 29, cocoa, 1248, 531, 32, 31);
        });
        sys("km_setbtn_bg00", delegate (Graphics g, Bitmap b, int i)
        {
            fill(g, cotton, 672, 238, 574, 56);
            type(g, "Берёшь всё, что выбрал?", "Nunito-BoldItalic", 37, cocoa, 960, 261, 534, 48);
        });
        foreach (var name in new[] { "km_btn03", "km_btn04", "km_setbtn01", "km_setbtn02" }) sys(name, delegate (Graphics g, Bitmap b, int i)
        {
            var text = name.EndsWith("03") ? "Готово" : name.EndsWith("04") ? "Сброс" : name.EndsWith("01") ? "Да" : "Нет";
            bool big = b.Width > 200;
            fill(g, b.GetPixel(big ? 16 : 9, b.Height / 2), big ? 25 : 16, big ? 8 : 6, b.Width - (big ? 50 : 32), b.Height - (big ? 16 : 12));
            type(g, text, round, big ? 42 : 27, i < 2 ? sunshine : name.EndsWith("04") ? hex("206b8e") : cocoa, b.Width / 2f, b.Height / 2f, b.Width - 32, b.Height - 15);
        });
    }
    static void popupTags()
    {
        string[] names = "Порт|Кафе|Школьный бассейн|Маяк|Святилище|Пруд|Главная улица|Гостиная|Амбар|Лавка сладостей|Окраина острова|Пляж|Горная тропа|Секретная база|Просёлок|Жилая улица|Битва симамонов|Управа|Турнир по симапонгу".Split('|');
        sys("map_spot00", delegate (Graphics g, Bitmap b, int i)
        {
            int more = i == 18 ? 81 : 0;
            fill(g, hex("f7e9d1"), 65, 20, 293 + more, 44);
            type(g, names[i], book, 36, hex("61381f"), 207 + more * .5f, 42, 283 + more, 38);
            if (i == 16)
            {
                int[] xx = { 156, 348, 429, 572, 552 }, yy = { 75, 80, 118, 84, 171 };
                string[] who = { "Дядька", "Тэндзэн", "Кот", "Пёс", "Черепаха" };
                int[] rank = { 33, 31, 32, 34, 35 };
                for (int k = 0; k < 5; k++)
                {
                    int x = xx[k] + 3, y = yy[k] + 3;
                    fill(g, hex("181c1d"), x, y + 3, 52, 9);
                    fill(g, hex("181c1d"), x, y + 12, 65, 16);
                    desc(g, "Место " + rank[k], x + 4, y + 6, 47, 8, -1);
                    desc(g, who[k], x + 4, y + 20, 61, 9, -1);
                }
                int[] cx = { 139, 222, 307, 619, 692 };
                string[] what = { "Команда", "Рейтинг", "Симадекс", "Справка", "На карту" };
                for (int k = 0; k < 5; k++)
                {
                    if (k == 4) fill(g, hex("074473"), 667, 325, 51, 15);
                    fill(g, hex("172526"), cx[k] - 35, 339, 70, 17);
                    type(g, what[k], round, 14, cotton, cx[k], 347, 65, 17);
                }
            }
            if (i == 18)
            {
                fill(g, hex("04164b"), 108, 282, 172, 40);
                desc(g, "ТОРИСИРОДЗИМА", 193, 291, 163, 11);
                type(g, "КАРТА", "Nunito-BoldItalic", 24, white, 193, 309, 155, 25);
                fill(g, hex("0a2545"), 621, 301, 72, 17); desc(g, "На карту", 657, 309, 69, 13);
                fill(g, hex("151b2d"), 486, 21, 75, 13); desc(g, "Отчаяние", 523, 28, 69, 10);
            }
        });
        sys("map_bg01", delegate (Graphics g, Bitmap b, int i)
        {
            if (i != 1) return;
            g.Clear(none);
            var haze = hex("7ac3f6");
            type(g, "ТОРИСИРОДЗИМА", book, 36, white, 298, 851, 446, 26, none, 0, haze, 13, 0, 15);
            type(g, "КУДА ПОЙТИ?", book, 76, white, 298, 911, 478, 66, none, 0, haze, 18, 0, 3);
        });
        sys("map_day01", delegate (Graphics g, Bitmap b, int i)
        {
            var s = g.Save();
            for (int x = 42; x < 125; x += 30)
            {
                g.SetClip(new Rectangle(x, 46, 30, 39)); g.DrawImageUnscaled(b, x - 12, 0);
            }
            g.Restore(s);
            type(g, i == 0 ? "Утро" : "День", book, 34, white, 78, 66, 112, 32, none, 0, i == 0 ? teal : cocoa, 3);
            using (var layer = new Bitmap(b.Width, b.Height))
            {
                using (var pen = Graphics.FromImage(layer))
                {
                    quality(pen);
                    type(pen, i == 0 ? "июля" : "августа", book, 40, hex("073d40"), 78, 178, 136, 39);
                }
                layer.Save(Path.Combine(dst, "__sys_map_day01_cut00" + (i + 2) + ".png"), System.Drawing.Imaging.ImageFormat.Png);
            }
        });
    }
    static void calendar()
    {
        var sea = hex("61cbbb");
        for (int n = 1; n <= 10; n++) sys("day_day" + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            // The final two layers are switched off separately in the night sequence.
            string[] parts = n < 3 ? new[] { "и", "ю", "л", "я" } : new[] { "а", "в", "г", "у", "с", "та" };
            if (i >= parts.Length) return;
            using (var full = glyphs(italic, string.Concat(parts), 108))
            using (var piece = glyphs(italic, parts[i], 108))
            using (var family = fonts[italic].Families[0])
            using (var font = new Font(family, 108, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Pixel))
            {
                var all = full.GetBounds();
                float sx = Math.Min(1f, (n < 3 ? 249 : 301) / all.Width);
                float start = n < 3 ? 1365 : 1265;
                float x = i == 0 ? 0 : g.MeasureString(string.Concat(parts.Take(i)), font, 1920, StringFormat.GenericTypographic).Width;
                using (var m = new Matrix(sx, 0, 0, 1, start + x * sx, 569 - all.Bottom + (n < 3 ? 0 : 29))) piece.Transform(m);
                glow(g, piece, sea, 11); g.FillPath(Brushes.White, piece);
            }
        }, true);
        foreach (var name in new[] { "day_day11", "day_day12" }) sys(name, delegate (Graphics g, Bitmap b, int i)
        {
            bool month = name.EndsWith("11");
            var rand = new Random(71 + i);
            int cx = month ? 1416 : i < 3 ? 1215 : 1190;
            string text = month ? "августа" : (7 + i).ToString();
            using (var tmp = new Bitmap(384, 209))
            {
                using (var t = Graphics.FromImage(tmp))
                {
                    quality(t);
                    type(t, text, italic, 113, white, 192, 103, 299, 137, none, 0, sea, 17);
                }
                for (int x = 0; x < 384;)
                {
                    int w = rand.Next(1, 5), off = rand.Next(-13, 15);
                    if (rand.Next(10) < 7) g.DrawImage(tmp, new Rectangle(cx - 192 + x, 435 + off, w, 209), new Rectangle(x, 0, w, 209), GraphicsUnit.Pixel);
                    x += w;
                }
            }
        }, true);
    }
    static partial void maps() { candy(); popupTags(); calendar(); }
}
