using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class TypeSet
{
    static readonly Color maroon = hex("461800"), ice = hex("dfefff"), glacier = hex("07eaf3"), outBlue = hex("0a2542");
    static void tt(string name, Action<Graphics, Bitmap, int> fn, bool blank = false) { emit("table_tennis_" + name, fn, blank); }
    static void sima(string name, Action<Graphics, Bitmap, int> fn, bool blank = false) { emit("RB_table_tennis_" + name, fn, blank); }
    static void fast(Graphics g, string label, float cx, float cy, float max, float high, Color top, Color bottom, Color edge, float w = 2, float rim = 0)
    {
        var state = g.Save();
        g.TranslateTransform(cx, cy);
        using (var m = new Matrix(1, 0, -.139f, 1, 0, 0)) g.MultiplyTransform(m);
        medal(g, label.ToUpperInvariant(), heavy, high * 1.36f, 0, 0, max - high * .14f, high, top, bottom, edge, w, w * .165f, rim);
        g.Restore(state);
    }
    static void banner(Graphics g, Bitmap b, string text, bool brilliant = true)
    {
        var h = b.Height; var w = b.Width;
        float edge = Math.Min(h * .069f, w * .009f);
        fast(g, text, w * .5f - 1, h * .46f, w - edge * 5, Math.Min(h * .72f, w * .21f), brilliant ? hex("ffff93") : white, brilliant ? hex("f69209") : glacier, brilliant ? maroon : outBlue, edge, edge * .72f);
    }
    static partial void pingpong()
    {
        tt("font_start", delegate (Graphics g, Bitmap b, int i) { banner(g, b, "Старт!"); }, true);
        tt("font_finish", delegate (Graphics g, Bitmap b, int i)
        {
            fast(g, "Финиш!", 328, 72, 616, 109, hex("ffdcc8"), hex("ff2329"), outBlue, 7, 5);
        }, true);
        tt("combo_bg", delegate (Graphics g, Bitmap b, int i)
        {
            fast(g, "Серия", 66, 32, 118, 32, white, gold, outBlue, 3, 2);
        }, true);
        tt("score_bg", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 62, 18, 125, 40, 198);
            fast(g, "Счёт", 121, 38, 116, 29, hex("e73431"), hex("aa1116"), white, 1.3f);
        });
        tt("timer_bg", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 40, 16, 104, 42, 37);
            strip(g, b, 253, 16, 41, 42, 233); strip(g, b, 335, 16, 33, 42, 313);
            type(g, "Время", heavy, 29, white, 92, 37, 129, 30, outBlue, 1);
            type(g, "м", heavy, 27, white, 265, 38, 28, 30);
            type(g, "с", heavy, 27, white, 350, 38, 23, 30);
        });
        tt("life_bg", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 18, 23, 148, 34, 17);
            type(g, "Осталось", heavy, 28, white, 91, 38, 139, 28, maroon, .8f);
        });
        foreach (var name in new[] { "continue_btn_yes", "continue_btn_no", "entry_btn_yes", "entry_btn_no", "pause_dialog_btn" })
        {
            bool start = name.StartsWith("entry");
            Action<Graphics, Bitmap, int> btn = delegate (Graphics g, Bitmap b, int i)
            {
                string s = name.StartsWith("pause") ? "Продолжить" : name.EndsWith("yes") ? (start ? "Да" : "Играть дальше") : (start ? "Нет" : "Передохнуть");
                if (start) strip(g, b, 42, 5, 132, 55, 35);
                else strip(g, b, 87, 10, 349, 63, 73);
                type(g, s, start ? heavy : "Nunito-BoldItalic", start ? 45 : 44, start || i == 0 ? white : hex("5e1517"), b.Width * .5f, b.Height * .5f, start ? 155 : 424, start ? 51 : 56);
            };
            if (name.StartsWith("pause")) sima(name, btn); else tt(name, btn);
        }
        tt("entry_bg", delegate (Graphics g, Bitmap b, int i)
        {
            strip(g, b, 335, 158, 1233, 105, 334);
            type(g, "Сыграть в настольный теннис?", round, 56, white, 951, 188, 1199, 56, dark, 1.4f);
            type(g, "Ваш выбор не повлияет на сюжет.", rb, 33, ice, 951, 243, 1206, 36, dark, 1);
        });
        tt("continue_bg", delegate (Graphics g, Bitmap b, int i)
        {
            plate(g, 488, 162, 929, 97, hex("7c1219"), hex("521722"), gold, 2, 15);
            type(g, "Сыграем ещё?", round, 55, white, 951, 211, 868, 59, dark, 2);
        });
        sima("pause_dialog_bg", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 1) return;
            plate(g, 659, 488, 602, 87, hex("7c1219"), hex("521722"), gold, 2, 15);
            type(g, "Пауза", round, 53, white, 960, 530, 526, 62, dark, 2);
        });
        tt("result_bonus_bg", delegate (Graphics g, Bitmap b, int i)
        {
            erase(g, 0, 0, 479, 50);
            type(g, new[] { "Основные очки", "Лучшая серия", "Зона Тэндзэна", "За нокаут", "За выносливость" }[i], "Nunito-BoldItalic", 38, white, 380, 24, 355, 36, dark, 2, dark, 3, 1);
        });
        tt("result_bonus_time", delegate (Graphics g, Bitmap b, int i)
        {
            type(g, i == 1 ? "с" : "м", heavy, 38, white, 24, 21, 39, 36, dark, 2, dark, 5);
        }, true);
        tt("result_mode", delegate (Graphics g, Bitmap b, int i)
        {
            fast(g, new[] { "Лимит мячей", "Бесконечный", "Экстрим" }[i], 393, 42, 760, 68, hex("ffff89"), gold, outBlue, 5);
            fast(g, "Итоги", 575, 129, 371, 61, white, ice, outBlue, 5);
        }, true);
        tt("result_newrecord", delegate (Graphics g, Bitmap b, int i)
        {
            fast(g, "Новый", 90, 20, 158, 28, white, gold, outBlue, 3);
            fast(g, "Рекорд!", 90, 58, 162, 29, white, gold, outBlue, 3);
        }, true);
        tt("result_next", delegate (Graphics g, Bitmap b, int i)
        {
            fast(g, "Нажмите, чтобы продолжить", 289, 36, 550, 42, white, ice, outBlue, 3.8f);
        }, true);
        tt("result_score_bg", delegate (Graphics g, Bitmap b, int i)
        {
            erase(g, 0, 0, 460, 65);
            type(g, i == 0 ? "Итого" : "Рекорд", "Nunito-BoldItalic", 56, white, i == 0 ? 420 : 415, 33, 368, 51, dark, 2.4f, dark, 3, 1);
        });
        tt("tap_icon", delegate (Graphics g, Bitmap b, int i)
        {
            if (i < 6) return;
            g.Clear(none);
            fast(g, i == 6 ? "Супер-" : "Бонус", 151, 118, 266, 52, white, i == 6 ? hex("ff3917") : gold, maroon, 3, 3);
            fast(g, i == 6 ? "удар!" : "очков!", 151, 183, 266, 52, white, i == 6 ? hex("ff3917") : gold, maroon, 3, 3);
        });
        foreach (string stem in new[] { "table_tennis_tap_font", "RB_table_tennis_tap_font" }) emit(stem, delegate (Graphics g, Bitmap b, int i)
        {
            string[] grade = { "Промах", "Хорошо", "Отлично", "Идеально" };
            Color hi = hex(new[] { "b325d6", "118fff", "0ec732", "ffbc00" }[i]);
            Color low = hex(new[] { "551365", "063166", "00370a", "693208" }[i]);
            fast(g, grade[i], 294, 40, 568, 63, white, hi, low, 4);
        }, true);
        islandPong(); pongTips();
    }
    static void islandPong()
    {
        string[] match = { "Тренировка", "Турнирный матч", "Свободный матч" };
        sima("battle_start_match_font", delegate (Graphics g, Bitmap b, int i) { banner(g, b, match[i]); }, true);
        sima("header_match_bg", delegate (Graphics g, Bitmap b, int i)
        {
            fast(g, match[i], 124, 10, 243, 17, white, white, dark, 1.6f);
        }, true);
        sima("header_score_bg", delegate (Graphics g, Bitmap b, int i) { fast(g, "За стиль", 96, 10, 185, 17, white, white, dark, 1.7f); }, true);
        sima("cutin_font", delegate (Graphics g, Bitmap b, int i)
        {
            string[] cues = { "Подстраховка!", "Поломка!", "Нокаут!", "Смеш!", "Смена!", "Подача!", "Контрудар!" };
            banner(g, b, cues[i], i != 5);
        }, true);
        sima("damage_font", delegate (Graphics g, Bitmap b, int i)
        {
            string[] effect = { "+ Бонус Зоны", "+ За серию", "Щит!", "Критический удар", "Отражено!", "Урон от яда", "Паралич", "Проклятие", "Сброс счётчика", "Смертельный яд", "Печать", "Уменьшение" };
            Color col = hex(new[] { "ee720b", "f9560a", "01e4fa", "fc2a00", "fcc000", "9209af", "f8ce00", "cc00db", "0044cd", "fe0066", "e50b92", "00effe" }[i]);
            fast(g, effect[i], 249, 37, 474, 48, white, col, dark, 3.2f, 2);
        }, true);
        sima("free_match_character_btn", delegate (Graphics g, Bitmap b, int i)
        {
            if (i >= 3 && i < 45) return;
            Color fc = i % 3 == 2 ? hex("454550") : hex("084973");
            plate(g, 23, 104, 177, 57, fc, dark, i % 3 == 0 ? glacier : ice, 1.7f, 9);
            fast(g, i < 3 ? "Одиночный" : "Парный", 111, 131, 166, 28, i % 3 == 0 ? glacier : white, ice, dark, 1);
        });
        sima("free_match_character_select_font", delegate (Graphics g, Bitmap b, int i) { banner(g, b, "Выбор игрока"); }, true);
        sima("partner_select_font", delegate (Graphics g, Bitmap b, int i) { banner(g, b, "Выбор напарника"); }, true);
        sima("free_match_difficulty_btn", delegate (Graphics g, Bitmap b, int i)
        {
            var accent = hex(new[] { "373558", "725206", "821912" }[i / 2]);
            if (i % 2 == 0) strip(g, b, 48, 11, 198, 41, 37);
            else plate(g, 43, 9, 206, 45, accent, dark, alpha(white, 160), 1, 5);
            fast(g, new[] { "Легко", "Нормально", "Сложно" }[i / 2], 146, 30, 179, 25, white, i % 2 == 0 ? ice : gold, dark, 1.5f);
        });
        sima("map_title", delegate (Graphics g, Bitmap b, int i)
        {
            type(g, "Т О Р И С И Р О Д З И М А", heavy, 27, ice, 260, 23, 479, 35, outBlue, 1.2f, blue, 7);
            fast(g, "Карта острова", 260, 80, 493, 58, white, ice, outBlue, 3, 1.9f);
        }, true);
        sima("map_return_btn", delegate (Graphics g, Bitmap b, int i)
        {
            erase(g, 13, 16, 230, 51);
            type(g, "На карту", round, 37, i == 1 ? glacier : white, 134, 41, 210, 41, outBlue, 1.3f, hex("000984"), 6);
        });
        sima("map_date_bg", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 3 || i == 4)
            {
                g.Clear(none); fast(g, i == 3 ? "Утро" : "День", 130, 106, 131, 33, white, white, outBlue, 1);
            }
        });
        sima("map_place_image", delegate (Graphics g, Bitmap b, int i)
        {
            int[] xx = { 367, 279, 303, 255, 231, 151, 255, 263, 359, 415, 383, 279 };
            string[] title = { "Окраина острова", "Лавка сладостей", "Набережная", "Маяк", "Управа", "Пляж", "Просёлок", "Главная улица", "Дом Като", "Жилая улица", "Дом Нарусэ", "Секретная база" };
            strip(g, b, 27, 303, xx[i] - 21, 32, 20);
            type(g, title[i].ToUpperInvariant(), heavy, 25, hex("001549"), 35, 318, xx[i] - 30, 28, none, 0, none, 0, -1);
        });
        foreach (string spec in new[] { "01 Хайри", "02 Сироха", "03 Ао", "04 Камомэ", "05 Цумуги", "06 Уми", "07 Кёко", "08 Рёити", "09 Тэндзэн", "10 Мики", "11 Сидзуку", "11a Мидзуори", "11b Лунная Грудь", "12 Старик", "12a Гэмбу", "13 Сики", "15 Инари" })
        {
            int pos = spec.IndexOf(' ');
            sima("player_thumb_name" + spec.Substring(0, pos), delegate (Graphics g, Bitmap b, int i)
            {
                fast(g, spec.Substring(pos + 1), b.Width * .5f, 11.5f, b.Width - 5, 17, hex("ffff06"), white, outBlue, 1.9f);
            }, true);
        }
        sima("result_bg", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0) { g.Clear(none); fast(g, "Итоги", 1790, 43, 196, 32, hex("4dbeff"), hex("1979d3"), dark, 1); }
        });
        sima("result_subtitle", delegate (Graphics g, Bitmap b, int i)
        {
            type(g, i == 0 ? "РЕШАЮЩИЙ УДАР" : "ОЧКИ ЗА СТИЛЬ", heavy, 43, hex("34a4ff"), 5, 18, 426, 35, none, 0, none, 0, -1);
        }, true);
        sima("result_winner", delegate (Graphics g, Bitmap b, int i) { banner(g, b, "Победитель"); }, true);
        sima("spshot_font", delegate (Graphics g, Bitmap b, int i) { banner(g, b, "Отбейте на «Идеально»!"); }, true);
        sima("tournament_bg", delegate (Graphics g, Bitmap b, int i)
        {
            if (i < 3)
            {
                g.Clear(none);
                fast(g, new[] { "Первый тур", "Второй тур", "Финал" }[i], 960, 99, 560, 53, white, gold, maroon, 4, 2);
            }
            else if (i == 3)
            {
                erase(g, 630, 954, 660, 126);
                g.DrawImage(b, new Rectangle(860, 954, 237, 31), new Rectangle(860, 949, 237, 4), GraphicsUnit.Pixel);
                plate(g, 659, 957, 600, 75, hex("593217"), maroon, white, 3, 14);
                fast(g, "Парный турнир", 960, 995, 608, 64, white, gold, maroon, 5, 3);
            }
        });
        sima("zone_battle_font", delegate (Graphics g, Bitmap b, int i)
        {
            fast(g, "Жми!", 236, 108, 421, 112, hex("ffe424"), hex("f43606"), maroon, 7, 4);
        }, true);
        sima("zone_detail", delegate (Graphics g, Bitmap b, int i)
        {
            if (i < 2)
            {
                int cx = i == 0 ? 84 : 326;
                strip(g, b, cx - 45, 15, 93, 30, cx - 48);
                type(g, "Эффект", heavy, 22, i == 0 ? glacier : hex("ff366a"), cx, 29, 110, 29);
                return;
            }
            g.Clear(none);
            string[] text ={"Мишени крупнее","Мишени меньше","Меньше мишеней","Больше мишеней","Проще попасть","Сложнее попасть",
     "Восстановление ОЗ","Потеря ОЗ","Ремонт ракетки","Износ ракетки","Запрет суперудара","Запрет суперудара",
     "Больше урона","Больше урона","Меньше урона","Меньше урона","Урон выше|Мишени меньше","Урон выше|Мишени крупнее",
     "Щит","Щит","Быстрая зарядка","Медленная зарядка","Предвидение","Обманный удар","Вечное мгновение","Вечное мгновение","Ки-и-и-и-и-и!","Ки-и-и-и-и-и!"};
            var lines = text[i - 2].Split('|');
            for (int j = 0; j < lines.Length; j++) type(g, lines[j], heavy, lines.Length == 1 ? 26 : 21, white, i % 2 == 0 ? 280 : 132, 30 + 23 * (j - (lines.Length - 1) / 2f), 226, lines.Length == 1 ? 33 : 22, dark, 2.1f);
        });
    }
    static partial void pongTips();
}
