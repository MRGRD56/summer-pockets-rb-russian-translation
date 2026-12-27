using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class TypeSet
{
    static void tip(Graphics g, Bitmap b, int x, int y, int w, int h, string txt)
    {
        string[] parts = txt.Split('|');
        int inset = w > 900 ? 30 : 20;
        for (int row = 0; row < h - 64; row += 5)
        {
            int margin = Math.Max(inset, 44 - Math.Min(row, h - 69 - row));
            fill(g, hex((row / 5) % 2 == 0 ? "f7f5de" : "fbfaef"), x + margin, y + 32 + row, w - margin * 2, 5);
        }
        for (int n = 0; n < parts.Length; n++)
        {
            bool hot = parts[n].StartsWith("*");
            type(g, parts[n].TrimStart('*'), hot ? round : rb, 44, hot ? hex("bf3413") : ink, x + w / 2, y + h / 2 + (n - (parts.Length - 1) / 2f) * 52, w - 67, 46);
        }
    }
    static partial void howTo()
    {
        sf("help01", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0) tip(g, b, 315, 822, 1286, 204, "Здесь отмечены бойцы, готовые принять ваш вызов.");
            if (i == 1) tip(g, b, 7, 530, 756, 204, "Эти кнопки открывают|соответствующие меню.");
            if (i == 2) tip(g, b, 1129, 530, 756, 204, "Вернуться на карту|острова.");
        });
        sf("help02", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0) tip(g, b, 315, 433, 1286, 204, "Выберите команду, состав которой хотите изменить.");
            if (i == 1) tip(g, b, 295, 373, 1286, 204, "Выбрав команду, нажмите сюда,|чтобы изменить её состав.");
            if (i == 2) tip(g, b, 1129, 530, 756, 204, "Нажмите, чтобы начать бой.");
        });
        sf("help03", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0) tip(g, b, 315, 822, 1286, 204, "Здесь показан состав вашей команды.|*Чтобы заменить симамона, перетащите на него другого.");
            if (i == 1) tip(g, b, 315, 533, 1286, 204, "Здесь собраны все ваши симамоны.");
            if (i == 2) tip(g, b, 859, 228, 756, 204, "Здесь можно изменить|название команды.");
            if (i == 3) tip(g, b, 410, 427, 756, 324, "У симамонов три стихии.|*Небо сильнее Земли.|*Земля сильнее Моря.|*Море сильнее Неба.|Круг замыкается.");
            if (i == 4) tip(g, b, 295, 373, 1286, 204, "Нажмите сюда, чтобы отсортировать|своих симамонов.");
            if (i == 5) tip(g, b, 295, 563, 1286, 204, "Нажмите сюда, чтобы сохранить|новый состав команды.");
        });
        sf("help05", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0) tip(g, b, 315, 822, 1286, 204, "Здесь показаны все участники рейтинга.");
            if (i == 1) tip(g, b, 7, 530, 756, 204, "Найти себя в рейтинге.");
        });
        sf("help07", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0) tip(g, b, 315, 822, 1286, 204, "Выберите место на карте и положите туда приманку,|чтобы поймать симамона.");
            if (i == 1) tip(g, b, 101, 764, 1286, 204, "Здесь видно, сколько ещё приманок можно разложить.|Нажмите на кнопку, чтобы закончить.");
        });
        sf("battle_status_icon", delegate (Graphics g, Bitmap b, int i)
        {
            if (i != 5 && i != 13 && i != 17) return;
            Color fc = b.GetPixel(6, 21);
            fill(g, fc, 5, 4, 48, 15);
            type(g, i == 13 ? "СКР" : "ДУХ", heavy, 16, white, 28, 12, 43, 14, dark, 1.3f);
        });
        sf("help06", battleGuide);
    }
    static void stamp(Graphics g, string stem, int index, int x, int y, int w, int h, bool modified = false)
    {
        using (var b = new Bitmap(Path.Combine(modified ? dst : ui, stem + "_cut" + index.ToString("000") + ".png")))
        {
            g.DrawImage(b, x, y, w, h);
        }
    }
    static void battleGuide(Graphics g, Bitmap b, int i)
    {
        int w = i == 0 ? 1670 : 1390;
        int x = 960 - w / 2;
        var green = hex("09aa02"); var leaf = hex("097543");
        fill(g, hex("f7f9f8"), x, 195, w, 708);
        fill(g, hex("f7f9f8"), x + 65, 160, 675 - x, 40);
        fill(g, hex("f7f9f8"), 1242, 160, 124, 40);
        fill(g, green, 685, 118, 552, 74);
        type(g, new[] { "Основы боя", "Три стихии", "Приёмы  ·  1", "Приёмы  ·  2" }[i], heavy, 51, white, 960, 149, 484, 56, hex("03470a"), 2);
        int btnX = i == 0 ? 1449 : 1329;
        plate(g, btnX, 810, 358, 60, hex("14b81a"), hex("088911"), leaf, 1.4f, 11);
        type(g, "Дальше", heavy, 39, white, btnX + 150, 840, 237, 42, hex("064307"), 1.8f);
        g.FillPolygon(Brushes.White, new Point[] { new Point(btnX + 307, 821), new Point(btnX + 333, 840), new Point(btnX + 307, 859) });
        if (i == 0 || i == 2)
        {
            string[] heads = i == 0 ? new[] { "Один на один", "Как победить", "Поражение" } : new[] { "Замешательство", "Яд", "Регенерация" };
            string[] lines = i == 0 ?
             new[] { "Симамоны сражаются|по очереди, один на один.", "Побеждает тот, кто одолеет|всех симамонов противника.", "Если ОЗ упали до нуля,|симамон выбывает из боя." } :
             new[] { "В смятении симамон|может ударить себя.", "Отравленный симамон|постепенно теряет ОЗ.", "Симамон понемногу|восстанавливает ОЗ." };
            int[] ids = i == 0 ? new[] { 16, 38, 41 } : new[] { 3, 18, 42 };
            for (int a = 0; a < 3; a++)
            {
                int cx = 960 + (a - 1) * (i == 0 ? 542 : 457);
                int pw = i == 0 ? 510 : 432;
                plate(g, cx - pw / 2, 232, pw, 449, white, hex("e3ede8"), hex("aacfc0"), 2, 16);
                type(g, heads[a], heavy, 39, leaf, cx, 280, pw - 26, 44);
                if (i == 0 && a == 0)
                {
                    var state = g.Save();
                    g.TranslateTransform(cx, 433); g.RotateTransform(-10);
                    stamp(g, "sfight_card_0016_full", 0, -154, -103, 140, 207, true);
                    g.RotateTransform(20); stamp(g, "sfight_card_0041_full", 0, 15, -103, 140, 207, true);
                    g.Restore(state);
                    medal(g, "VS", heavy, 55, cx, 429, 95, 54, gold, hex("df441a"), dark, 2, 1.2f, 2);
                }
                else
                {
                    stamp(g, "sfight_card_" + ids[a].ToString("0000") + "_icon", 0, cx - 138, 342, 277, 186);
                    if (i == 2) stamp(g, "sfight_battle_status_icon", new[] { 14, 6, 0 }[a], cx + 87, 309, 69, 80);
                    else
                    {
                        plate(g, cx - 102, 455, 204, 62, dark, hex("0c1a21"), gold, 2);
                        type(g, a == 1 ? "ПОБЕДА" : "0 ОЗ", heavy, 38, a == 1 ? gold : hex("ff7767"), cx, 486, 178, 42);
                    }
                }
                int y = 589;
                foreach (var s in lines[a].Split('|')) { type(g, s, rb, 35, ink, cx, y, pw - 31, 39); y += 43; }
            }
            if (i == 0) type(g, "Соберите команду и выберите, кто вступит в бой первым.", round, 40, ink, 910, 750, 1445, 49);
            else
            {
                type(g, "У каждого симамона свои приёмы. Срабатывают они случайно,", round, 37, ink, 960, 735, 1310, 44);
                type(g, "а порой решают исход всего боя.", round, 37, ink, 777, 806, 951, 45);
            }
        }
        else if (i == 1)
        {
            string[] elem = { "Небо", "Земля", "Море", "Небо" };
            int[] mark = { 0, 2, 1, 0 };
            for (int j = 0; j < 4; j++)
            {
                int cx = 402 + 372 * j;
                stamp(g, "sfight_card_attr", mark[j], cx - 75, 279, 150, 150);
                type(g, elem[j], heavy, 45, ink, cx, 489, 241, 51);
                if (j == 3) break;
                using (var pen = new Pen(hex("cb4423"), 9)) { pen.EndCap = LineCap.ArrowAnchor; g.DrawLine(pen, cx + 108, 349, cx + 268, 349); }
                type(g, "сильнее", round, 35, hex("bb3918"), cx + 186, 398, 155, 41);
            }
            int y = 596;
            foreach (string s in new[] { "У каждого симамона своя стихия.", "Если она сильнее стихии противника, урон возрастает.", "Если слабее, урон снижается." })
            {
                type(g, s, rb, 41, ink, 960, y, 1290, 51); y += 70;
            }
        }
        else
        {
            g.DrawImage(b, new Rectangle(537, 271, 850, 461), new Rectangle(537, 271, 850, 461), GraphicsUnit.Pixel);
            plate(g, 530, 271, 436, 460, hex("11182a"), hex("283b4b"), gold, 2, 0);
            stamp(g, "sfight_battle_end_font", 0, 559, 336, 342, 79, true);
            type(g, "8-е место", round, 33, white, 728, 505, 340, 38);
            type(g, "Сокровище утёса", rb, 28, gold, 728, 555, 345, 37);
            type(g, "Уми", heavy, 52, white, 728, 633, 345, 59);
            type(g, "Приёмы не зависят от стихии противника.", round, 39, leaf, 789, 784, 1004, 48);
            type(g, "Даже в невыгодном бою остаётся шанс на победу!", rb, 35, ink, 789, 841, 1024, 44);
        }
    }
}
