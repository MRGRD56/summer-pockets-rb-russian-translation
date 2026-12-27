using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
partial class TypeSet
{
    static readonly Color[] states = { Color.White, hex("F99435"), hex("00b1bf"), alpha(hex("bbd1d1"), 173) };
    static string no(int id) { return id.ToString("D2"); }
    static void sys(string name, Action<Graphics, Bitmap, int> fn, bool blank = false) { emit("__sys_" + name, fn, blank); }
    static void askButtons(string prefix, bool basic = false)
    {
        for (int n = 1; n < 3; n++) sys(prefix + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            bool hot = basic ? i >= 2 : i == 2 || i == 3 || i == 4;
            if (!basic && hot)
            {
                using (var brush = new SolidBrush(alpha(white, 68)))
                {
                    for (int k = -1; k <= 1; k += 2)
                    {
                        var anchor = g.Save(); g.TranslateTransform(b.Width / 2, 43); g.RotateTransform(-35 * k);
                        g.FillEllipse(brush, k < 0 ? -28 : 0, -39, 28, 44); g.FillEllipse(brush, k < 0 ? -24 : 0, -5, 24, 32);
                        g.Restore(anchor);
                    }
                }
            }
            type(g, n == 1 ? "ДА" : "НЕТ", book, 56, white, b.Width / 2, 46, b.Width - 20, 48, none, 0, hot ? hex("01dee9") : teal, hot ? 10 : 4);
        }, true);
    }
    static void checklabel(string name, string label, int start, float size)
    {
        sys(name, delegate (Graphics g, Bitmap b, int i)
        {
            bool on = i % 4 == 2 || i % 4 == 3;
            erase(g, start, 0, b.Width - start, b.Height);
            float h = b.Height / 2f;
            type(g, label, italic, size, white, start + 5, h, b.Width - start - 10, Math.Min(40, b.Height - 5), none, 0, on ? cyan : teal, on ? 8 : 4, -1);
        });
    }
    static void closeBtn(string name)
    {
        sys(name, delegate (Graphics g, Bitmap b, int i)
        {
            int start = 32;
            erase(g, start, 0, b.Width - start, b.Height);
            type(g, "Закрыть", rb, 18, states[Math.Min(i, 3)], start + 5, b.Height / 2f, b.Width - start - 6, b.Height - 4, none, 0, none, 0, -1);
        });
    }
    static void waveTitle(Graphics g, string s, float x, float y, float max, float size)
    {
        type(g, s, book, size, white, x, y, max, size * 1.14f, none, 0, hex("006d80"), 7);
    }
    static void titlemenu()
    {
        string[] names = { "Новая игра", "Продолжить", "Загрузить", "Настройки", "Галерея", "Выход", "Заново", "ALKA", "КАРМАН" };
        for (int n = 1; n <= 9; n++) sys("tm_btn" + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            bool hover = i == 2 || i == 3;
            var c = hover ? white : i == 4 ? hex("546268") : hex("11619b");
            var bg = hover ? hex("0084dc") : i == 4 ? alpha(white, 155) : white;
            type(g, names[n - 1].ToUpperInvariant(), book, 36, c, b.Width / 2, 30, 246, 39, c, .12f, bg, 12, 0, 2.1f);
        }, true);
        askButtons("tm_setbtn", true);
        checklabel("tm_setbtn03", "Такахара-сан", 102, 29);
        checklabel("tm_setbtn04", "Хайри-сан", 99, 29);
        checklabel("tm_setbtn05", "Братик", 54, 29);
        sys("tm_setbtn06", delegate (Graphics g, Bitmap b, int i)
        {
            var c = b.GetPixel(32, 34);
            fill(g, c, 35, 8, 145, 54);
            type(g, "Готово", book, 46, white, 107, 34, 170, 45);
        });
        sys("tm_setbtn_bg00", delegate (Graphics g, Bitmap b, int i)
        {
            if (i < 2)
            {
                int dy = i == 0 ? 0 : -65;
                var water = hex("19b5c4");
                fill(g, water, 760, 418 + dy, 438, 69);
                fill(g, water, 583, 552 + dy, 758, 92);
                waveTitle(g, "Пропустить пролог?", 960, 451 + dy, 445, 48);
                type(g, "Вы получите титул «Покладистый Люцифер».", rb, 26, white, 960, 586 + dy, 718, 30);
                type(g, "На достижения это не повлияет.", rb, 26, white, 960, 622 + dy, 718, 30);
                if (i == 1)
                {
                    fill(g, water, 673, 598, 570, 54);
                    type(g, "Как Уми будет вас называть?", round, 27, white, 960, 623, 551, 30);
                }
            }
            else
            {
                fill(g, white, 491, 573, 937, 60);
                type(g, "Выберите, как Уми будет к вам обращаться.", rb, 35, hex("066778"), 960, 603, 904, 45);
            }
        });
        sys("tm_warning", delegate (Graphics g, Bitmap b, int i)
        {
            g.Clear(white);
            string[] rows = { "Это художественное произведение.", "Все персонажи, организации, места, названия, события и произведения вымышлены.", "Любые совпадения с действительностью случайны.", "", "Все права на произведение принадлежат компании Visual Arts.", "Без разрешения правообладателя запрещены копирование, изменение, использование", "и распространение материалов игры, в том числе через файлообменные сети.", "", "В последнее время участились случаи незаконной публикации материалов на видеохостингах.", "Просим вас не выкладывать музыку, изображения и записи прохождения игры.", "Исключение составляет официальный трейлер." };
            for (int j = 0; j < rows.Length; j++) type(g, rows[j], j == 0 ? book : "CormorantGaramond-Medium", j == 0 ? 43 : 37, ink, 960, 192 + j * 58, 1640, 44);
            type(g, "Перевод от MRGRD56", book, 39, ink, 960, 888, 1640, 44);
        }, true);
    }
    static void message()
    {
        string[] names = "|Б. сохр.|Б. загр.|Сохранить|Загрузить|Назад||Авто|Пропуск|В меню|Выход|Настройки|Панель|Скрыть|Голос|Журнал||Медали|Панель".Split('|');
        foreach (int n in Enumerable.Range(1, 18))
        {
            if (names[n] == "") continue;
            foreach (string suf in new[] { 7, 8, 12, 18 }.Contains(n) ? new[] { "a", "b" } : new[] { "" })
            {
                sys("mw01c" + no(n) + suf, delegate (Graphics g, Bitmap b, int i)
                {
                    var c = new[] { suf == "b" && n <= 8 ? hex("ff7200") : white, hex("ffab36"), hex("ff7200"), alpha(white, 162) }[i];
                    if (b.Height == 60)
                    {
                        erase(g, 0, 39, 96, 21);
                        type(g, n == 12 ? (suf == "a" ? "Открепить" : "Закрепить") : names[n], sans, 17, c, 48, 49, 89, 17, teal, .5f, teal, 3.8f);
                    }
                    else
                    {
                        var fg = new[] { hex("00434a"), teal, cyan, alpha(hex("315661"), 175) }[i];
                        erase(g, 41, 0, 74, 40);
                        type(g, n == 18 ? (suf == "a" ? "Открепить" : "Закрепить") : names[n], round, 18.3f, fg, 76.4f, 19, 66, 21, white, 1.3f, white, 3);
                    }
                });
            }
        }
        closeBtn("bk_btn01");
        checklabel("bk_chk00", "Больше не спрашивать", 29, 23);
        askButtons("bk_setbtn");
        sys("bk_jump00", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 37, 2, 117, 30, 35);
            type(g, "Вернуться", sans, 18, i == 0 ? teal : i == 3 ? alpha(white, 160) : white, 94, 17, 112, 23);
        });
        sys("bk_selline00", delegate (Graphics g, Bitmap b, int i)
        {
            erase(g, 92, 0, 100, 36);
            type(g, "Выбор", round, 25, teal, 142, 17, 90, 25, white, 1.6f, cyan, 3);
        });
        sys("bk_setbtn_bg00", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 750, 94, 420, 59, 740);
            waveTitle(g, "Вернуться к этой сцене?", 960, 122, 391, 36);
        });
    }
    static void quickmenu()
    {
        string[] shortnames = { "Б. сохр.", "Б. загр.", "Запись", "Загрузка", "Назад", "Медали", "Авто", "Пропуск", "В меню", "Выход", "Опции" };
        string[] longnames = { "Сохранить", "Загрузить", "Назад", "Авто", "Пропуск", "Настройки", "Медали" };
        for (int n = 1; n <= 11; n++) sys("qmt_btn" + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            var c = b.GetPixel(24, 63);
            using (var p = new GraphicsPath())
            {
                p.AddEllipse(19, 19, 90, 90);
                var old = g.Save(); g.SetClip(p);
                fill(g, c, 17, 77, 94, 29);
                g.Restore(old);
            }
            type(g, shortnames[n - 1], rb, 17, i == 4 ? alpha(white, 144) : white, 64, 87, 63, 16);
        });
        for (int n = 1; n <= 7; n++) sys("qm_btn" + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            bool dim = i % 5 == 4, hot = i % 5 == 2 || i % 5 == 3, active = i == 5 || i == 7;
            var c = active ? hex("de8836") : hot ? hex("02b8ce") : hex("0b779f");
            using (var p = new GraphicsPath())
            {
                p.AddEllipse(23, 23, 192, 192);
                glow(g, p, alpha(c, hot ? 93 : 37), 13);
                using (var br = new LinearGradientBrush(new Rectangle(24, 22, 195, 198), alpha(c, dim ? 75 : 203), alpha(active ? hex("b15927") : blue, dim ? 95 : 210), 90f)) g.FillPath(br, p);
                stroke(g, p, alpha(white, dim ? 95 : 223), 1.2f);
            }
            using (var pen = new Pen(alpha(white, dim ? 84 : 174), 1.8f))
            {
                g.DrawArc(pen, 32, 32, 174, 174, 198, 144);
                g.DrawArc(pen, 32, 32, 174, 174, 18, 144);
                for (int k = -1; k <= 1; k += 2)
                {
                    int x = 119, y = 79;
                    g.DrawBezier(pen, x, y, x + k * 6, y - 29, x + k * 43, y - 31, x, y);
                    g.DrawBezier(pen, x, y, x + k * 29, y - 8, x + k * 20, y + 19, x, y);
                }
            }
            type(g, longnames[n - 1], book, 38, alpha(white, dim ? 134 : 255), 119, 122, 169, 45, none, 0, c, 6);
            for (int j = -1; j < 2; j++) fill(g, alpha(white, dim ? 105 : 201), 117 + j * 10, 159, 4, 4);
        }, true);
    }
    static partial void controls() { titlemenu(); message(); quickmenu(); }
}
