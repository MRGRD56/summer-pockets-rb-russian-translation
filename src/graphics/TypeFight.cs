using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
partial class TypeSet
{
    static partial void pingpong();
    static partial void howTo();
    static partial void credits();
    static partial void games() { fight(); pingpong(); howTo(); credits(); }
    const string heavy = "Manrope-ExtraBold";
    static readonly Color dark = hex("121721"), gold = hex("f7c456");
    static void plate(Graphics g, int x, int y, int width, int h, Color top, Color bottom, Color border, float lw = 1.5f, int cut = 8)
    {
        using (var p = new GraphicsPath())
        {
            p.AddPolygon(new Point[]{new Point(x+cut,y),new Point(x+width-cut,y),new Point(x+width,y+cut),new Point(x+width,y+h-cut),
     new Point(x+width-cut,y+h),new Point(x+cut,y+h),new Point(x,y+h-cut),new Point(x,y+cut)});
            using (var brush = new LinearGradientBrush(new Rectangle(x - 1, y - 1, width + 2, h + 2), top, bottom, 90)) g.FillPath(brush, p);
            stroke(g, p, border, lw / 2);
        }
    }
    static void medal(Graphics g, string label, string face, float size, float x, float y, float max, float high, Color top, Color bottom, Color border, float outline, float weight = 0, float rim = 0)
    {
        using (var p = glyphs(face, label, size))
        {
            var b = p.GetBounds();
            float sy = Math.Min(1, Math.Min(high / b.Height, max / (b.Width * .7f))), sx = Math.Min(sy, max / b.Width);
            using (var m = new Matrix(sx, 0, 0, sy, x - (b.X + b.Width * .5f) * sx, y - (b.Y + b.Height * .5f) * sy)) p.Transform(m);
            b = p.GetBounds();
            var st = g.Save();
            g.TranslateTransform(outline * .4f, outline * .9f);
            stroke(g, p, alpha(Color.Black, 142), outline + weight + rim);
            g.Restore(st);
            if (rim > 0) { stroke(g, p, dark, outline + weight + rim * 1.6f); stroke(g, p, white, outline + weight + rim); }
            stroke(g, p, border, outline + weight);
            using (var brush = new LinearGradientBrush(new RectangleF(b.Left - 3, b.Top - weight - 1, b.Width + 6, b.Height + 2 * weight + 2), top, bottom, 90))
            {
                if (weight > 0) using (var pen = new Pen(brush, weight * 2)) { pen.LineJoin = LineJoin.Round; g.DrawPath(pen, p); }
                g.FillPath(brush, p);
            }
        }
    }
    static void arcade(Graphics g, string label, float x, float y, float max, float h, bool hot = false)
    {
        medal(g, label.ToUpperInvariant(), heavy, h * 1.5f, x, y, max, h, white, hot ? white : hex("f7d582"), hex("0d0e17"), h * .09f, h * .019f);
    }
    static void sf(string name, Action<Graphics, Bitmap, int> fn, bool blank = false) { emit("sfight_" + name, fn, blank); }
    static string[][] battleData(string name)
    {
        return File.ReadAllLines(Path.Combine(root, "database", "sfight_" + name + ".txt")).Select(a => a.Split('|')).ToArray();
    }
    static void fight()
    {
        var critters = battleData("shimamon"); var bait = battleData("feed"); var land = battleData("capture_spot");
        for (int n = 0; n < 103; n++) sf("card_" + (n + 1).ToString("0000") + "_full", delegate (Graphics g, Bitmap b, int i) { spine(g, b, critters[n][0], false); });
        sf("feed_card", delegate (Graphics g, Bitmap b, int i) { spine(g, b, bait[i][0], true); });
        foreach (string t in new[] { "feed_setting_thumb", "feed_setting_thumb_bg" }) sf(t, delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0)
            {
                erase(g, 33, 51, 104, 62);
                if (t.EndsWith("bg")) fill(g, b.GetPixel(26, 81), 33, 51, 104, 62);
                type(g, "Пусто", round, 30, white, 82, 82, 135, 32, dark, 2);
                return;
            }
            string[] rows = bait[i - 1][0].Replace(" от ", " от|").Replace(" для ", " для|").Split('|');
            if (rows.Length == 1) rows = rows[0].Split(' ');
            erase(g, 0, 95, 164, 69);
            plate(g, 4, 91, 156, 66, hex("1b3341"), hex("111920"), hex("577a82"), 1);
            for (int j = 0; j < rows.Length; j++) type(g, rows[j], round, 26, white, 82, 124 + 23 * (j - (rows.Length - 1) / 2f), 145, 22, dark, 1);
        });
        sf("battle_end_font", delegate (Graphics g, Bitmap b, int i)
        {
            medal(g, "Победитель", book, 240, 455, 96, 853, 152, hex("bc0000"), hex("ffec1d"), Color.Black, 7, 3.8f, 6);
        }, true);
        foreach (string side in new[] { "left", "right" }) sf("battle_hpbar_" + side, delegate (Graphics g, Bitmap b, int i)
        {
            if (i != 2) return;
            int x = side == "left" ? 341 : 39;
            strip(g, b, x - 19, 78, 40, 30, x + 26);
            type(g, "ОЗ", heavy, 29, white, x, 93, 39, 26, Color.Black, 1.3f);
        });
        foreach (string t in new[] { "battle_header_filed", "battle_header_turn", "battle_select_font", "card_hp" }) sf(t, delegate (Graphics g, Bitmap b, int i)
        {
            string s = t.EndsWith("filed") ? "СТИХИЯ ПОЛЯ" : t.EndsWith("turn") ? "ХОД" : t.EndsWith("hp") ? "ОЗ" : "Выберите симамона для боя!";
            type(g, s, heavy, b.Height - 1, white, b.Width * .5f, b.Height * .5f, b.Width - 7, b.Height - 6, t == "card_hp" ? hex("6c0a00") : Color.Black, 2.3f);
        }, true);
        sf("card_icon_overlay", delegate (Graphics g, Bitmap b, int i)
        {
            var edge = new[] { hex("082bd9"), hex("bf1800"), hex("484345"), hex("7b4900") }[i];
            var s = new[] { "В  КОМАНДЕ", "ПОБЕЖДЁН", "ПУСТО", "НЕ ВЫБРАН" }[i];
            strip(g, b, 22, 51, 227, 80, 20);
            var p = g.Save(); g.TranslateTransform(i == 0 ? 105 : 135, 91); if (i == 1) g.RotateTransform(-5);
            medal(g, s, heavy, 39, 0, 0, i == 0 ? 174 : 231, 38, white, white, edge, 2.5f, .5f, 1);
            g.Restore(p);
        });
        fightButtons();
        fightPanels();
        fightPlaces(land);
    }
    static void spine(Graphics g, Bitmap b, string name, bool bait)
    {
        int y = bait ? 292 : 460;
        var st = g.Save(); g.TranslateTransform(40, y); g.RotateTransform(-90);
        Color baseColor = b.GetPixel(58, b.Height / 2);
        Color edge = Color.FromArgb(Math.Max(82, (int)baseColor.R), Math.Max(84, (int)baseColor.G), Math.Max(95, (int)baseColor.B));
        plate(g, 0, -18, y - 12, 36, hex("323849"), hex("101625"), edge, 1.3f, 7);
        type(g, name.ToUpperInvariant(), heavy, 25, white, bait ? (y - 12) / 2 : 171, 0, bait ? y - 33 : 288, 24, dark, 1, none, 0, 0, .9f);
        g.Restore(st);
    }
    static void fightButtons()
    {
        foreach (string spec in new[]{"common_btn_back|Назад","common_btn_help|Справка","deck_btn_edit|Изменить|команду","deck_btn_save|Сохранить","deck_btn_sort|Порядок",
    "main_btn_back|На карту","main_btn_deck|Моя|команда","main_btn_library|Симадекс","main_btn_ranking|Рейтинг","deck_btn_battle|В бой!"})
        {
            var s = spec.Split('|');
            sf(s[0], delegate (Graphics g, Bitmap b, int i)
            {
                bool big = b.Width > 280, high = s.Length > 2 || s[0] == "main_btn_back";
                int h = big ? 73 : high ? 79 : 47, bot = big ? 257 - i * 10 : 177 - i * 12;
                int x = big ? 51 : 25, w = big ? 259 : 179;
                plate(g, x, bot - h, w, h, i == 1 ? hex("145965") : hex("34354a"), hex("151721"), i == 1 ? hex("a3fffd") : hex("d9b677"), 2, big ? 15 : 9);
                for (int j = 1; j < s.Length; j++) arcade(g, s[j], x + w * .5f, bot - h * .5f + (j - s.Length * .5f) * 32, w - 17, big ? 49 : high && s.Length == 2 ? 35 : 25, i == 1);
            });
        }
        foreach (string spec in new[] { "common_btn_cancel|Отмена", "common_btn_ok|Да", "feed_setting_btn_complete|Готово", "feed_setting_btn_ok|Положить", "library_tab_btn|Симамоны|Приманки|Бойцы", "ranking_mypage_btn|Моё место" })
        {
            var s = spec.Split('|');
            sf(s[0], delegate (Graphics g, Bitmap b, int i)
            {
                int y = 89 - (i % 2) * 19;
                bool cold = s[0].EndsWith("cancel"), hot = (i % 2) != 0;
                Color hi = hex(cold ? (hot ? "7ce1ff" : "1988d3") : (hot ? "f79781" : "e93d0a")), lo = hex(cold ? (hot ? "2a96dd" : "023a68") : (hot ? "d94735" : "890400"));
                plate(g, 23, y - 38, 299, 76, hi, lo, alpha(white, 100), 1.2f, 14);
                arcade(g, s[1 + i / 2], 172, y - 2, 277, 46, hot);
            });
        }
        sf("common_tag", delegate (Graphics g, Bitmap b, int i)
        {
            var str = new[] { "Выбор  команды", "Состав  команды", "Рейтинг", "Симадекс", "Выбор  соперника" }[i];
            plate(g, -11, 19, 358, 73, hex("a3710b"), hex("785009"), hex("e1c263"), 1.75f, 9);
            arcade(g, str, 174, 55, 327, 38);
        });
        sf("library_new_mark", delegate (Graphics g, Bitmap b, int i)
        {
            var st = g.Save(); g.TranslateTransform(49, 33); g.RotateTransform(-12);
            fill(g, hex("ffd3d3"), -31, -13, 62, 27); type(g, "НОВ.", heavy, 24, hex("fb423c"), 1, 1, 66, 23);
            g.Restore(st);
        });
        sf("library_thumb_btn", delegate (Graphics g, Bitmap b, int i)
        {
            // The English resource overlaps both the scrollbar and the back button.
            erase(g, 1030, 0, b.Width - 1030, b.Height);
            g.SetClip(new Rectangle(1030, 0, 83, b.Height));
            g.DrawImageUnscaled(b, -400, 0);
        });
        sf("common_yscroll_bar_bg", delegate (Graphics g, Bitmap b, int i)
        {
            fill(g, alpha(Color.Black, 156), 0, 0, b.Width, b.Height);
            fill(g, alpha(white, 36), 2, 3, b.Width - 4, b.Height - 6);
        }, true);
        sf("common_yscroll_bar", delegate (Graphics g, Bitmap b, int i)
        {
            fill(g, alpha(Color.Black, 136), 1, 3, 22, 241);
            fill(g, hex("ffeb94"), 3, 5, 18, 237);
            fill(g, hex("ffcb10"), 5, 7, 14, 233);
        }, true);
        sf("ranking_challenger", delegate (Graphics g, Bitmap b, int i)
        {
            medal(g, "НОВЫЙ СОПЕРНИК", heavy, 164, 759, 84, 1448, 115, hex("bf0000"), hex("ffdb0e"), Color.Black, 5, 1.5f, 4);
        }, true);
    }
    static void fightLabel(Graphics g, int x, int y, int width, int height, string s)
    {
        plate(g, x, y, width, height, hex("147f18"), hex("03520c"), hex("f8ffd3"), 1, 5);
        type(g, s, heavy, height * .62f, white, x + width / 2, y + height / 2, width - 11, height - 9, hex("003406"), 1.4f);
    }
    static void fightPanels()
    {
        sf("character_select_info_bg", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0)
            {
                g.Clear(none); type(g, "Вызвать этого бойца на поединок?", round, 47, white, 557, 636, 1032, 52, Color.Black, 3);
            }
            else if (i == 1 || i == 2)
            {
                g.Clear(none); int[] yy = { 46, 216, 276, 376 };
                string[] text = { "Место", "Итоги боёв", "Где найти", "Симамоны" };
                for (int j = 0; j < yy.Length; j++) if ((j < 3) == (i == 1)) fightLabel(g, 553, yy[j], 167, 43, text[j]);
            }
        });
        sf("common_info_bg", delegate (Graphics g, Bitmap b, int i)
        {
            if (i != 0) return;
            g.Clear(none);
            int pos = 130;
            foreach (string s in new[] { "Имя", "Редкость", "Стихия", "ОЗ", "Сила" }) { fightLabel(g, 472, pos, 143, 55, s); pos += 60; }
        });
        sf("common_feed_info_bg", delegate (Graphics g, Bitmap b, int i)
        {
            erase(g, 523, 178, 154, 121);
            string[] labels = { "Приманка", "Редкость", "Описание" };
            for (int n = 0; n < 3; n++) fightLabel(g, 516, 120 + 60 * n, 152, 55, labels[n]);
        });
        sf("deck_font_save", delegate (Graphics g, Bitmap b, int i)
        {
            g.DrawImage(b, new Rectangle(281, 50, 746, 122), new Rectangle(281, 210, 746, 122), GraphicsUnit.Pixel);
            type(g, "Состав команды изменился.", round, 40, white, 294, 95, 742, 42, dark, 2.4f, none, 0, -1);
            type(g, "Сохранить изменения?", round, 40, white, 294, 144, 742, 42, dark, 2.4f, none, 0, -1);
        });
        sf("sort_bg", delegate (Graphics g, Bitmap b, int i)
        {
            g.DrawImage(b, new Rectangle(200, 43, 714, 85), new Rectangle(200, 203, 714, 85), GraphicsUnit.Pixel);
            type(g, "В каком порядке расставить карты?", round, 48, white, 557, 86, 980, 53, dark, 2.8f);
        });
        sf("sort_btn", delegate (Graphics g, Bitmap b, int i)
        {
            int y = 68 - (i % 2) * 5;
            int left = i < 8 ? 91 : 107;
            plate(g, left, y - 32, 315 - left, 64, hex("46c64a"), hex("269d2b"), alpha(white, 120), 1, 6);
            int sign = i % 8 < 4 ? 1 : -1;
            int x = left + 22;
            using (var p = new GraphicsPath())
            {
                p.AddLines(new Point[] { new Point(x - 9, y - sign * 7), new Point(x, y - sign * 17), new Point(x + 9, y - sign * 7) });
                p.StartFigure(); p.AddLine(x, y - sign * 17, x, y + sign * 17);
                stroke(g, p, hex("064307"), 4.7f); stroke(g, p, white, 2.4f);
            }
            type(g, i < 8 ? "Редкость" : "Поимка", round, 37, white, 222, y, 161, 45, hex("064307"), 2.3f);
        });
        sf("sort_text", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 40, 1, 385, 46, 32);
            type(g, new[] { "Редкость по возрастанию", "Редкость по убыванию", "Сначала старые", "Сначала новые" }[i], round, 31, white, 230, 24, 398, 39, hex("034308"), 2);
        });
        sf("feed_setting_panel_bg", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 421, 16, 273, 50, 413);
            type(g, "Выбор приманки", round, 34, white, 557, 44, 282, 37, hex("064307"), 2.4f);
        });
        sf("feed_setting_spot_number_bg", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 17, 5, 136, 40, 15);
            type(g, "Осталось", round, 29, white, 83, 25, 126, 37);
        });
        sf("main_date_bg", delegate (Graphics g, Bitmap b, int i)
        {
            g.TranslateTransform(148, 78); g.RotateTransform(-10);
            fill(g, hex("fbfaf7"), -34, -15, 69, 32);
            type(g, i == 0 ? "Утро" : "День", round, 26, hex(i == 0 ? "042754" : "a0202c"), 0, 0, 78, 27);
        });
        foreach (var time in new[] { "am", "pm" }) sf("main_date_split_" + time, delegate (Graphics g, Bitmap b, int i)
        {
            using (var dot = new SolidBrush(hex(time == "am" ? "042754" : "a0202c"))) g.FillEllipse(dot, 4, 34, 11, 11);
        }, true);
    }
    static void fightPlaces(string[][] land)
    {
        sf("feed_setting_spot_image", delegate (Graphics g, Bitmap b, int i)
        {
            plate(g, 46, 264, 1022, 66, hex("1c302c"), hex("101b21"), alpha(white, 130), 1, 10);
            type(g, land[i][0].ToUpperInvariant(), heavy, 34, white, 229, 296, 310, 47);
            fill(g, alpha(white, 120), 400, 277, 2, 41);
            type(g, land[i][1], rb, 27, white, 424, 296, 632, 40, dark, .7f, none, 0, -1);
        });
        var cx = new[] { 309, 149, 251, 165, 134, 137, 174, 134, 131, 117 };
        var cy = new[] { 66, 170, 67, 61, 151, 55, 210, 56, 77, 64 };
        var width = new[] { 228, 169, 179, 224, 204, 192, 185, 173, 183, 165 };
        for (int n = 0; n < 10; n++) sf("map_spot" + no(n + 1), delegate (Graphics g, Bitmap b, int i)
        {
            string[] ss = land[n][0].Split(' ');
            int x = cx[n], y = cy[n];
            Color c = b.GetPixel(x - 13, n == 0 ? 40 : y - 7); int min = 1000;
            for (int a = -22; a < 21; a++) for (int k = -44; k < 45; k++)
            {
                var pix = b.GetPixel(x + k, y + a);
                if (pix.A == 255 && pix.R + pix.G + pix.B < min) { c = pix; min = pix.R + pix.G + pix.B; }
            }
            for (int a = 0; a < b.Height; a++) for (int k = 0; k < b.Width; k++)
            {
                var pix = b.GetPixel(k, a);
                if (pix.A >= 90 && pix.R + pix.G + pix.B > c.R + c.G + c.B + 70) fill(g, c, k - 1, a - 1, 3, 3);
            }
            for (int j = 0; j < ss.Length; j++) type(g, ss[j], "Nunito-BoldItalic", ss.Length > 1 ? 39 : 47, white, x, y + (j - (ss.Length - 1) / 2f) * 35, width[n], ss.Length > 1 ? 35 : 47, white, .7f);
        });
    }
}
