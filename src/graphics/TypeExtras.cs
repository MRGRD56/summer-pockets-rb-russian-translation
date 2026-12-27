using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Linq;
partial class TypeSet
{
    static void album()
    {
        sys("extra_player_list_bg", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 11, 0, 391, 43, 450);
            type(g, "МУЗЫКА", book, 55, green, 21, 20, 572, 36, none, 0, none, 0, -1, 2);
        });
        foreach (string line in File.ReadAllLines(Path.Combine(root, "graphics", "catalog.txt"), Encoding.UTF8))
        {
            string[] r = line.Split('|');
            string title = r[1], composer = r[2], arr = r.Length > 3 ? r[3] : composer;
            string credits = (r.Length > 4 ? "Вокал — " + r[4] + "     " : "") + (r.Length > 5 ? "Слова — " + r[5] + "     " : "") +
              (composer == arr ? "Музыка и аранжировка — " + composer : (composer != "" ? "Музыка — " + composer + "     " : "") + "Аранжировка — " + arr);
            sys("extra_player_info_BGM" + r[0], delegate (Graphics g, Bitmap b, int i)
            {
                type(g, title, book, 30, white, 508, 15, 923, 25);
                type(g, credits, rb, 16, white, 508, 40, 940, 17);
            }, true);
            sys("extra_player_list_BGM" + r[0], delegate (Graphics g, Bitmap b, int i)
            {
                erase(g, 24, 0, b.Width - 24, 27);
                if (i < 2) erase(g, 0, 0, 24, 27);
                type(g, title, rb, 17, i % 2 == 0 ? white : green, b.Width / 2f + 8, 14, b.Width - 36, 21);
            });
        }
    }
    static void cast()
    {
        string[] tags = { "Сироха Нарусэ", "Ао Соракадо", "Камомэ Кусима", "Цумуги Вендерс", "Мики Номура", "Сидзуку Мидзуори", "Уми Като", "Сики Камияма", "Будни летних каникул", "Карман" };
        int[] widths = { 282, 245, 306, 319, 233, 302, 195, 275, 699, 155 };
        for (int n = 0; n < 10; n++) sys("extra_cg_nametag_" + n, delegate (Graphics g, Bitmap b, int i)
        {
            int w = i == 1 ? 241 : widths[n], x = 808 - w / 2;
            strip(g, b, x, 10, w, 46, x - 2);
            type(g, (i == 1 ? "Уми Такахара" : tags[n]).ToUpperInvariant(), book, 31, white, 808, 34, w - 10, 32, none, 0, none, 0, 0, 1.1f);
        });
        foreach (string key in new[] { "bg|Фон", "blur|Размытие", "dist|План", "dress|Одежда", "face|Мимика", "pose|Поза" })
        {
            string[] item = key.Split('|');
            sys("ex_ch_frame_" + item[0], delegate (Graphics g, Bitmap b, int i)
            {
                int x = b.Width / 2, to = b.Width > 300 ? 85 : 55;
                fill(g, white, x - to, 3, to * 2, 30);
                type(g, item[1], round, 21, hex("53737a"), x, 18, 2 * to - 8, 25);
            });
        }
        string[] help = { "", "Скрыть меню", "", "Сохранить сцену в файл", "Загрузить сцену из файла", "Изменить имя и текст", "Вернуть персонажа на место", "Начать заново" };
        sys("ex_ch_frame_ex", delegate (Graphics g, Bitmap b, int i)
        {
            if (help[i] == "") return;
            fill(g, white, 19, 73, 486, 28);
            type(g, help[i], rb, 20, hex("53737a"), 262, 87, 462, 25);
        });
        foreach (string key in new[] { "blur_off|Выкл.", "blur_on|Вкл.", "pos_n|Ближ.", "pos_m|Сред.", "pos_f|Дал." })
        {
            string[] item = key.Split('|');
            sys("ex_ch_" + item[0], delegate (Graphics g, Bitmap b, int i)
            {
                bool on = i == 4 || i == 5;
                var c = i < 2 ? hex("007f8b") : i == 6 ? alpha(hex("bbd1d1"), 135) : white;
                using (var pn = new Pen(i < 2 ? hex("499498") : c, 2))
                {
                    if (on) using (var brush = new SolidBrush(orange)) g.FillEllipse(brush, 3, 3, 54, 54);
                    g.DrawEllipse(pn, 3, 3, 54, 54);
                }
                type(g, item[1], round, 19, c, 30, 30, 48, 21);
            }, true);
        }
        foreach (string key in new[] { "name|Имя", "text|Реплика", "disp1|Оставлять текст при скрытом меню" })
        {
            string[] item = key.Split('|');
            sys("ex_ch_text_" + item[0], delegate (Graphics g, Bitmap b, int i)
            {
                bool hot = i % 4 >= 2;
                strip(g, b, 37, 5, b.Width - 43, 26, 36);
                type(g, item[1], rb, 18, hot ? white : hex("0095a3"), (b.Width + 32) / 2f, 18, b.Width - 53, 21);
            });
        }
    }
    static partial void extras()
    {
        string[] keys = { "extra_cg_title", "ex_ch_title", "extra_record_title" };
        string[] labels = { "ГАЛЕРЕЯ", "ПЕРСОНАЖИ", "МЕДАЛИ", "В МЕНЮ" };
        for (int k = 0; k < keys.Length; k++) sys(keys[k], delegate (Graphics g, Bitmap b, int i)
        {
            fill(g, white, 0, 64, 1920, 2);
            type(g, labels[k], book, 96, white, 20, 33.5f, 1020, 63, none, 0, none, 0, -1, 2);
        }, true);
        string[] tabs = { "cg", "chara", "record", "title" };
        for (int k = 0; k < tabs.Length; k++) sys("extra_tab_" + tabs[k], delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 2) return;
            fill(g, i == 1 ? green : white, 41, 17, 214, 36);
            type(g, labels[k], book, 30, i == 1 ? white : hex("007f8b"), 148, 35, 201, 32);
        });
        sys("extra_comp_title", delegate (Graphics g, Bitmap b, int i)
        {
            erase(g, 45, 0, 111, 117);
            type(g, "Открыто", book, 25, hex("357cdb"), 101, 59, 103, 30, white, 1, white, 9);
        });
        cast(); album();
    }
}
