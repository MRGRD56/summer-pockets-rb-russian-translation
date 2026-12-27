using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
partial class TypeSet
{
    static readonly Color green = hex("00adbe"), muted = hex("426970"), fog = hex("8dccda");
    static void restore(Graphics g, Bitmap b, int x, int y, int w, int h)
    {
        var s = g.Save(); g.CompositingMode = CompositingMode.SourceCopy; g.SetClip(new Rectangle(x, y, w, h)); g.DrawImageUnscaled(b, 0, 0); g.Restore(s);
    }
    static Bitmap src(string name, int i = 0)
    {
        return new Bitmap(Path.Combine(ui, "__sys_" + name + "_cut" + i.ToString("D3") + ".png"));
    }
    static void banner(Graphics g, string title, Color bg, int span = 612)
    {
        fill(g, bg, 0, 0, span, 95);
        fill(g, white, 0, 95, span, 2);
        type(g, title, book, 102, white, 23, 48, span - 48, 86, none, 0, none, 0, -1, 3.8f);
    }
    static void desc(Graphics g, string t, float x, float y, float max, float size = 23, int align = 0)
    {
        type(g, t, rb, size, white, x, y, max, size * 1.1f, none, 0, none, 0, align);
    }
    static void caption(Graphics g, string t, float x, float y, float max = 420)
    {
        fill(g, hex("74f3ef"), x, y - 12, 4, 24);
        type(g, t, sans, 26, white, x + 17, y, max - 17, 30, none, 0, none, 0, -1);
    }
    static void settingsBase()
    {
        for (int n = 1; n <= 3; n++) sys("cf_bg" + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            using (var clean = src("rc_bg01"))
            {
                // Unlabelled background common to all these screens. All native control anchors stay in place.
                banner(g, "НАСТРОЙКИ", green);
                restore(g, clean, 72, 125, 480, 65);
                restore(g, clean, 995, 125, 480, 65);
                caption(g, new[] { "Режим экрана", "Шрифт и скорость текста", "Громкость" }[n - 1], 89, 153, 557);
                caption(g, new[] { "Правая кнопка мыши", "Авточтение", "Голоса персонажей" }[n - 1], 1006, 153);
                if (n == 1)
                {
                    int[] yy = { 241, 646, 739, 834, 926, 344, 641, 821, 926 };
                    string[] tt = { "Анимация", "Пропуск текста", "Автосохранение", "Медали", "Сенсорный режим", "Подтверждения", "Прочее", "Быстрые действия", "Воспроизведение видео" };
                    for (int k = 0; k < tt.Length; k++)
                    {
                        int x = k < 5 ? 89 : 1006, y = yy[k];
                        restore(g, clean, x - 5, y - 23, 351, 46);
                        caption(g, tt[k], x, y, k == 8 ? 303 : 320);
                    }
                    string[] types = { "Персонажи", "Фоны", "Иллюстрации", "Окно реплик", "Меню", "Мимика" };
                    for (int k = 0; k < 6; k++)
                    {
                        restore(g, clean, 99, 295 + 48 * k, 251, 30);
                        desc(g, types[k], 224, 310 + 48 * k, 244, 22);
                    }
                    restore(g, clean, 1368, 846, 455, 28);
                    desc(g, "Недоступно в сенсорном режиме", 1800, 857, 365, 16, 1);
                }
                if (n == 2)
                {
                    restore(g, clean, 85, 299, 840, 46);
                    desc(g, "Медленно", 148, 320, 126, 20, 1); desc(g, "Быстро", 857, 320, 108, 20, -1);
                    restore(g, clean, 71, 383, 300, 53);
                    caption(g, "Окно реплик", 89, 411);
                    restore(g, clean, 12, 455, 140, 207);
                    string[] rgb = { "Красный", "Зелёный", "Синий", "Прозрачность" };
                    for (int j = 0; j < 4; j++) desc(g, rgb[j], 148, 480 + 50 * j, 135, 20, 1);
                    restore(g, clean, 1000, 235, 844, 437);
                    desc(g, "В этом режиме игра сама переходит к следующей реплике.", 1036, 258, 770, 22, -1);
                    desc(g, "Ниже можно настроить длительность паузы.", 1036, 283, 770, 22, -1);
                    using (var pen = new Pen(green, 2)) g.DrawRectangle(pen, 1036, 322, 743, 52);
                    type(g, "Пауза  =  число знаков  ×  время на знак  +  минимум", sans, 23, hex("68eeee"), 1408, 348, 720, 32);
                    for (int j = 0; j < 3; j++)
                    {
                        int y = 439 + 103 * j;
                        string[] text = { "На один знак", "Минимум", "Пауза для 10 знаков" };
                        desc(g, text[j], 1011, y, j == 2 ? 285 : 174, 23, -1);
                        desc(g, ",", new[] { 1226, 1256, 1650 }[j], y + 9, 8, 25);
                        desc(g, "сек.", j == 2 ? 1735 : 1312, y, 87, 22, -1);
                        if (j < 2)
                        {
                            desc(g, "Быстрее", 1065, 479 + 103 * j, 103, 19, 1);
                            desc(g, "Медленнее", 1773, 479 + 103 * j, 131, 19, -1);
                        }
                    }
                }
                if (n == 3)
                {
                    restore(g, clean, 71, 843, 281, 55);
                    caption(g, "Прочее", 89, 867);
                }
            }
        });
    }
    static void choices(string prefix, int n, string s)
    {
        sys(prefix + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            int start = 33;
            erase(g, start, 0, b.Width - start, b.Height);
            Color fg = i % 4 == 2 || i % 4 == 3 ? hex("ff9832") : white;
            type(g, s, rb, 23, fg, 38, 15, b.Width - 41, 25, none, 0, none, 0, -1);
        });
    }
    static void settingsBtn()
    {
        var names = "|В окне|На весь экран|Подробнее|Показывать|Скрывать|Обычная|Мгновенная|Вкл.|Выкл.|Прочитанное|Весь текст|Да|Нет|Быстрое меню|Скрыть текст|Сохранение|Загрузка|Настройки|Сохранение / быстрое|Загрузка / быстрая|Перезапись сохранения|К сцене или выбору|Обмен ячеек местами|Возврат в главное меню|Удаление данных|Выход из игры|Настройки видео|Nunito|Manrope|Другой шрифт|По умолчанию||Включить все|Выключить все|Меню слева|Меню справа|Выкл.|Слева|Справа".Split('|');
        for (int n = 1; n < names.Length; n++)
        {
            if (n == 32) continue;
            if (n >= 19 && n <= 26) { choices("cf_btn", n, names[n]); continue; }
            sys("cf_btn" + no(n), delegate (Graphics g, Bitmap b, int i)
            {
                Color bg = b.GetPixel(6, 5);
                bool light = bg.R >= 246 && bg.G >= 246 && bg.B >= 246;
                g.Clear(bg);
                type(g, names[n], sans, 22, light ? muted : white, b.Width / 2f, b.Height / 2f, b.Width - 13, b.Height - 6);
            });
        }
        var options = "|Следующая реплика при прокрутке вниз|Снизить нагрузку на процессор|Текст сразу целиком|Включить авточтение|Общая|Музыка|Приглушать музыку|Голоса|Звуки|Звуки меню|Видео|Дослушивать голос при смене реплики".Split('|');
        for (int n = 1; n <= 12; n++) choices("cf_chk", n, options[n]);
        for (int n = 1; n <= 3; n++) sys("cf_page" + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            erase(g, 4, 10, 206, 62);
            if (i >= 2) fill(g, white, 4, 10, 206, 62);
            var color = i <= 1 ? white : i == 2 || i == 3 ? orange : green;
            type(g, new[] { "СИСТЕМА", "ТЕКСТ", "ЗВУК" }[n - 1], book, 40, color, 107, 39, 188, 47, none, 0, none, 0, 0, 2);
        });
        var voices = "|Сироха Нарусэ|Ао Соракадо|Камомэ Кусима|Цумуги Вендерс|Мики Номура|Сидзуку Мидзуори|Уми Като|Сики Камияма|Рёити Митани|Тэндзэн Кано|Кёко Мисаки|Кобато Нарусэ|Инари|Аи Соракадо|Нанами|Хайри Такахара|Другие (жен.)|Другие (муж.)".Split('|');
        for (int n = 1; n <= 18; n++) sys("cf_cvbtn" + no(n), delegate (Graphics g, Bitmap b, int i)
        {
            if (i % 2 != 0) return;
            fill(g, white, 2, 91, 173, 29);
            type(g, voices[n], sans, 16.3f, muted, 88.5f, 103, 166, 19);
        });
        sys("cf_tablet02", delegate (Graphics g, Bitmap b, int i)
        {
            erase(g, 48, 0, 111, 52);
            type(g, "Назад", book, 36, i < 2 ? white : green, 103, 27, 105, 43);
        });
        sys("cf_tablet01", delegate (Graphics g, Bitmap b, int i)
        {
            fill(g, green, 618, 4, 671, 92);
            type(g, "Сенсорное управление", italic, 57, white, 960, 49, 641, 76);
            for (int a = 0; a < 2; a++)
            {
                int x = a == 0 ? 283 : 1421;
                fill(g, hex("073542"), x + 10, 174, 185, 24);
                desc(g, a == 0 ? "Меню справа" : "Меню слева", x + 102, 186, 184, 19);
                int left = a == 0 ? 268 : 975;
                fill(g, hex("17417c"), left, 535, 667, 42);
                desc(g, "Проведите " + (a == 0 ? "влево" : "вправо") + ", чтобы открыть меню.", left + 334, 556, 641, 25);
                fill(g, hex("17417c"), left, 988, 667, 76);
                desc(g, a == 0 ? "Кнопки крупнее, их удобнее нажимать." : "Проведите вверх, чтобы открыть журнал.", left + 334, 1021, 625, 23);
                int[] buttons = { 1, 2, 3, 4, 5, 7, 8, 6, 9, 10, 11 };
                int[] ypos = { 210, 257, 321, 369, 434, 481 };
                fill(g, hex("173d47"), a == 0 ? 827 : 980, 175, 109, 335);
                for (int j = 0; j < buttons.Length; j++)
                {
                    int col = j == 10 ? 26 : (j % 2) * 51;
                    using (var icon = new Bitmap(Path.Combine(dst, "__sys_qmt_btn" + no(buttons[j]) + "_cut000.png")))
                    {
                        g.DrawImage(icon, new Rectangle((a == 0 ? 835 : 986) + col, ypos[j / 2] - 23, 46, 46));
                    }
                }
            }
            fill(g, alpha(navy, 244), 382, 863, 528, 114);
            desc(g, "Сироха", 402, 888, 130, 21, -1);
            desc(g, "— …Ну, пока.", 402, 929, 320, 23, -1);
            fill(g, hex("0b424f"), 1083, 615, 450, 368);
            string[] rows = { "Сироха   — …", "Девушка рассеянно смотрела вслед парому.", "Значит, она не ждала его.", "А чего же она тогда ждала?", "Понурившись, она пошла в мою сторону.", "Шла, глядя под ноги, и не замечала меня.", "Я уже хотел было пройти мимо…", "Сироха   — …?..", "Она остановилась и подняла голову.", "Сироха   — А.", "Хайри     — А.", "Сироха   — …", "Хайри     — …" };
            for (int j = 0; j < rows.Length; j++) desc(g, rows[j], 1101, 637 + j * 27, 369, 16, -1);
            fill(g, hex("0b424f"), 1533, 617, 50, 21);
            desc(g, "×  Назад", 1558, 626, 47, 10);
            Point[] arrow = { new Point(1469, 738), new Point(1496, 711), new Point(1523, 738), new Point(1515, 746), new Point(1503, 733), new Point(1503, 874), new Point(1489, 874), new Point(1489, 733), new Point(1477, 746) };
            using (var pn = new Pen(white, 6)) g.DrawPolygon(pn, arrow);
            using (var brush = new SolidBrush(orange)) g.FillPolygon(brush, arrow);
        });
    }
    static partial void settings() { settingsBase(); settingsBtn(); }
}
