using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class TypeSet
{
    static readonly Color deep = hex("082431"), aqua = hex("17e1df");
    static void indexDisc(Graphics g, int x, int y, int n)
    {
        using (var brush = new SolidBrush(deep)) g.FillEllipse(brush, x - 49, y - 49, 98, 98);
        using (var p = new Pen(aqua, 4)) g.DrawEllipse(p, x - 49, y - 49, 98, 98);
        type(g, n.ToString(), "Nunito-BoldItalic", 55, white, x, y, 70, 65);
    }
    static void pongText(Graphics g, int x, int y, int w, int h, string text, int num, int size = 35)
    {
        plate(g, x, y, w, h, hex("113b4b"), deep, aqua, 2.4f, 23);
        indexDisc(g, x + 28, y + 27, num);
        string[] lines = text.Split('|');
        for (int n = 0; n < lines.Length; n++)
        {
            bool emph = lines[n].StartsWith("*");
            type(g, lines[n].TrimStart('*'), emph ? round : rb, size, emph ? hex("73f8ea") : white, x + 96, y + h / 2 + (n - (lines.Length - 1) / 2f) * size * 1.23f, w - 118, size * 1.1f, none, 0, none, 0, -1);
        }
    }
    static partial void pongTips()
    {
        tt("help_info", delegate (Graphics g, Bitmap b, int i)
        {
            if (i == 0) pongText(g, 367, 211, 1160, 182, "Вовремя нажимайте на мишени,|чтобы отбивать мячи Тэндзэна.", 1, 43);
            if (i == 1) pongText(g, 1095, 220, 780, 108, "Здесь показан ваш счёт.", 2, 41);
            if (i == 2) pongText(g, 390, 60, 705, 507, "Это шкала азарта Тэндзэна.|Чем точнее вы бьёте, тем|быстрее она заполняется.|*Когда шкала заполнится,|*Тэндзэн войдёт в раж.|Отбивать его удары|станет сложнее.", 3, 42);
        }, true);
        tt("tutorial_bg", delegate (Graphics g, Bitmap b, int i)
        {
            string[] title = { "Лимит мячей", "Бесконечный режим", "Экстрим" };
            string[] task = { "Число мячей ограничено. Наберите как можно больше очков!", "Как можно дольше поддерживайте азарт Тэндзэна!", "Продержитесь в игре, пока Тэндзэн не потеряет азарт!" };
            string[] first ={
    "Чтобы отбить мяч, нажмите на мишень в нужный момент.|Чем точнее вы бьёте, тем больше очков получаете|и тем сильнее разгорается азарт Тэндзэна.|*Промахи охлаждают его пыл. Не медлите с ударом!",
    "Таймер в углу экрана показывает, сколько вы уже играете.|С каждой минутой Тэндзэн бьёт всё хитрее.|*Чем дольше продержитесь, тем больше будет|*прибавка к итоговому счёту.",
    "Теперь Тэндзэн играет всерьёз. Чтобы вас одолеть,|он пустит в ход весь арсенал тайных приёмов.|*Отбивать такие удары труднее, чем обычные,|*зато и очков за них вы получите больше."
   };
            string[] second ={
    "Когда шкала азарта заполнится,|*вы попадёте в Зону Тэндзэна.|Теперь отбить мяч куда труднее. Зато каждый точный|удар принесёт больше очков. Смелее, не отступайте!",
    "Мишень меняет цвет в зависимости от того, сколько|раз вы отбили мяч в этой точке.|*Последней появится золотая мишень.|Попадите по ней и получите дополнительные очки!",
    "Чем чаще вы отбиваете мяч в одной точке,|тем быстрее мишень в ней меняет цвет.|*Напоследок появится мишень суперудара.|Попадите по ней, и Хайри применит тайный приём!"
   };
            g.Clear(hex("152432"));
            // Preserve the portrait from the corresponding lesson, with the original expression.
            using (var pane = new GraphicsPath())
            {
                pane.AddPolygon(new Point[] { new Point(1413, 201), new Point(1920, 201), new Point(1920, 1080), new Point(1354, 1080), new Point(1354, 260) });
                var st = g.Save(); g.SetClip(pane);
                g.DrawImage(b, new Rectangle(1354, 201, 566, 879), new Rectangle(1354, 201, 566, 879), GraphicsUnit.Pixel);
                g.Restore(st); stroke(g, pane, alpha(aqua, 170), 1.3f);
            }
            plate(g, 18, 18, 1884, 96, hex("22cfc6"), hex("088d9e"), aqua, 2, 18);
            fast(g, "Пинг-понг   /   " + title[i], 960, 64, 1781, 54, white, ice, outBlue, 2.2f);
            type(g, task[i], round, 43, white, 959, 162, 1832, 50, dark, 1.3f);
            pongText(g, 61, 239, 1245, 221, first[i], 1, 38);
            pongText(g, 61, 517, 1245, 221, second[i], 2, 38);
            if (i == 0)
            {
                for (int j = 0; j < 3; j++)
                {
                    int cx = 260 + j * 413;
                    stamp(g, "table_tennis_tap_icon", 0, cx - 120, 793, 241, 241);
                    stamp(g, "table_tennis_tap_font", new[] { 3, 2, 0 }[j], cx - 190, 884, 380, 55, true);
                }
            }
            else
            {
                for (int j = 0; j < 5; j++) stamp(g, "table_tennis_tap_icon", j == 4 ? (i == 1 ? 5 : 4) : j, 75 + 160 * j, 865 - j * 16, 152 + j * 22, 152 + j * 22);
                var mark = i == 1 ? "Бонус|очков!" : "Супер-|удар!";
                int row = 0;
                foreach (var s in mark.Split('|')) fast(g, s, 834, 895 + row++ * 51, 212, 44, white, gold, maroon, 2.2f, 1.6f);
                type(g, i == 1 ? "Больше очков" : "Тайный приём", round, 35, white, 1137, 912, 326, 42, none, 0, aqua, 5);
                using (var pen = new Pen(aqua, 7))
                {
                    pen.EndCap = LineCap.ArrowAnchor;
                    g.DrawLine(pen, 987, 964, 1282, 964);
                }
            }
        });
    }
}
