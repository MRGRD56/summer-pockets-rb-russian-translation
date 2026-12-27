using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
partial class TypeSet
{
    static void confirm(string name, string text)
    {
        var labels = text.Split('|');
        sys(name, delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 750, 94, 420, 59, 740);
            waveTitle(g, labels[i], 960, 122, 393, 36);
        });
    }
    static void bar(string prefix, string text)
    {
        var list = text.Split('|');
        for (int n = 1; n <= list.Length; n++) sys(prefix + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            int start = prefix == "sm_page" ? 62 : 65;
            fill(g, white, start, 2, b.Width - start - 2, b.Height - 4);
            var color = i == 2 ? orange : i == 3 || i == 4 && prefix == "sm_page" ? green : hex("557479");
            type(g, list[n - 1], book, b.Width < 230 ? 32 : 35, color, (b.Width + start) / 2f - 4, b.Height / 2f, b.Width - start - 15, 37);
        });
    }
    static void save()
    {
        bar("sm_page", "Сохранить|Загрузить|Настройки|Медали|В меню|Выход|Назад");
        bar("map_btn", "Сохранить|Загрузить|Назад|Медали|В меню|Выход|Настройки");
        confirm("mw_setbtn_bg00", "Быстро сохранить игру?|Загрузить быстрое сохранение?|К предыдущему выбору?|Вернуться в главное меню?|Выйти из игры?");
        confirm("sa_setbtn_bg00", "Сохранить игру?|Перезаписать сохранение?|Поменять ячейки местами?|Удалить сохранение?");
        confirm("lo_setbtn_bg00", "Загрузить сохранение?");
        askButtons("sa_setbtn", true);
        checklabel("sa_chk00", "Больше не спрашивать", 29, 23);
        sys("mw_info00", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 46, 2, 236, 37, 48);
            type(g, i == 0 ? "Быстрое сохранение" : "Автосохранение", round, 21, white, 161, 20, 225, 28, teal, 1.3f);
        });
        for (int n = 1; n <= 2; n++)
        {
            sys("lo_setbtn" + no(n), delegate (Graphics g, Bitmap b, int i)
            {
                erase(g, 2, 2, b.Width - 4, b.Height - 4);
                if (i > 1) fill(g, i == 2 ? hex("3498db") : white, 2, 2, b.Width - 4, b.Height - 4);
                type(g, n == 1 ? "Да" : "Нет", rb, 28, i == 3 ? blue : white, b.Width / 2f, b.Height / 2f, 120, 31);
            });
            sys("sa_info" + no(n), delegate (Graphics g, Bitmap b, int i)
            {
                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, b.Width, b.Height), hex("33b0bc"), hex("036776"), 90f)) g.FillRectangle(brush, 0, 0, b.Width, b.Height);
                string[] info = { "Сохранение…", "Игра сохранена", "Ячейки поменяны местами", "Сохранение удалено" };
                desc(g, info[(n - 1) * 2 + i], b.Width / 2f, 39, b.Width - 25, 28);
            });
            sys("sls_btn" + no(n), delegate (Graphics g, Bitmap b, int i)
            {
                erase(g, 2, 2, 96, 40);
                if (i >= 2) fill(g, white, 2, 2, 96, 40);
                type(g, n == 1 ? "Сохранить" : "Загрузить", sans, 17, i < 2 ? white : i == 2 ? blue : hex("9b3348"), 50, 22, 92, 32);
            });
        }
        foreach (string pre in new[] { "sa_", "lo_" })
        {
            bool isSave = pre == "sa_";
            Color shade = isSave ? hex("de7f9a") : hex("6d96f0");
            sys(pre + "bg00", delegate (Graphics g, Bitmap b, int i) { banner(g, isSave ? "ЗАПИСЬ" : "ЗАГРУЗКА", shade, 409); });
            sys(pre + "page000", delegate (Graphics g, Bitmap b, int i)
            {
                erase(g, 0, 45, 100, 50);
                if (i >= 3) fill(g, white, 0, 45, 100, 50);
                type(g, "Новое", book, 28, i < 2 ? white : i == 2 ? (isSave ? hex("90394d") : blue) : shade, 50, 69, 96, 35);
            });
            sys(pre + "data01", delegate (Graphics g, Bitmap b, int i)
            {
                if (i > 3) return;
                fill(g, b.GetPixel(226, 213), 102, 186, 239, 42);
                type(g, "Пусто", book, 27, white, 336, 213, 220, 31, none, 0, none, 0, 1);
            });
        }
        sys("sa_mark01", delegate (Graphics g, Bitmap b, int i)
        {
            g.Clear(b.GetPixel(3, 5)); desc(g, i == 0 ? "Новое" : "Далее", 32, 12, 60, 17);
        });
        sys("sls_mark00", delegate (Graphics g, Bitmap b, int i)
        {
            type(g, "Новая", rb, 15, hex("ffad30"), 22, 8, 41, 13, i == 0 ? hex("962447") : blue, 1.3f);
        }, true);
        sys("sl_page_info00", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0)
            {
                desc(g, "Стр.", 89, 20, 60, 24); desc(g, "/ 100", 215, 20, 87, 24);
            }
            string[] pages = { "Здесь можно сохранять игру в любую свободную ячейку.", "Автосохранения создаются в начале каждого игрового дня.", "Здесь хранятся быстрые сохранения.", "Выберите две ячейки, чтобы поменять их местами." };
            desc(g, pages[i], i == 0 ? 287 : 62, 20, 1400, 24, -1);
        }, true);
        sys("sl_page_info_bg00", delegate (Graphics g, Bitmap b, int i)
        {
            helpBox(g, 1032, 164, 860, 208, "Выбор страницы", "«Новое» открывает страницу последнего сохранения.|Страницы 1–100 предназначены для обычных сохранений.|A — автосохранения.  Q — быстрые сохранения.");
            helpBox(g, 90, 284, 600, 117, "Защита ячейки", "Запрещает удалять это сохранение.");
            helpBox(g, 90, 644, 600, 157, "Обмен ячеек", "Нажмите здесь, а затем выберите ячейку,|с которой хотите поменять эту местами.");
            helpBox(g, 1004, 683, 364, 118, "Удаление", "Удалить сохранение.");
            helpBox(g, 1527, 746, 364, 118, "Справка", "Показать подсказки.");
        });
        sys("rc_bg01", delegate (Graphics g, Bitmap b, int i)
        {
            banner(g, "МЕДАЛИ", green, 609);
            fill(g, green, 1440, 9, 230, 83);
            type(g, "Собрано", book, 36, white, 1551, 50, 194, 41);
        });
        sys("rc_btn03", delegate (Graphics g, Bitmap b, int i)
        {
            fill(g, b.GetPixel(38, 20), 39, 6, 48, 36);
            type(g, "№", sans, 22, i == 0 ? fog : white, 65, 24, 39, 34);
        });
        sys("rc_disp01", delegate (Graphics g, Bitmap b, int i)
        {
            fill(g, hex("ff7400"), 4, 0, 71, 16);
            desc(g, "Медаль", 39, 8, 65, 15);
        });
    }
    static void helpBox(Graphics g, int x, int y, int w, int h, string title, string text)
    {
        fill(g, green, x + 1, y + 1, w - 2, h - 2);
        fill(g, hex("e3eded"), x + 2, y + 50, w - 4, h - 61);
        desc(g, title, x + 19, y + 26, w - 38, 25, -1);
        var lines = text.Split('|');
        float span = (h - 62f) / lines.Length;
        for (int j = 0; j < lines.Length; j++) type(g, lines[j], rb, 23, ink, x + 19, y + 50 + span * (j + .5f), w - 36, 31, none, 0, none, 0, -1);
    }
    static partial void other() { save(); maps(); extras(); }
    static partial void maps();
    static partial void extras();
}
