using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Reflection;
using System.Text;

[assembly: AssemblyTitle("Summer Pockets REFLECTION BLUE — Русская версия")]
[assembly: AssemblyDescription("Установка и удаление перевода для английской версии игры")]
[assembly: AssemblyProduct("Summer Pockets REFLECTION BLUE · RU")]
[assembly: AssemblyVersion("1.0.1.0")]

namespace SummerRU
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0)
            {
                bool import = args.Length == 3 && args[0] == "--install" && args[2] == "--import";
                bool prepare = args.Length == 3 && args[0] == "--prepare";
                if (!import && !prepare && (args.Length != 2 || !(args[0] == "--install" || args[0] == "--restore" || args[0] == "--check" || args[0] == "--check-manual"))) return 2;
                try
                {
                    Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true });
                    Console.SetError(new StreamWriter(Console.OpenStandardError(), new UTF8Encoding(false)) { AutoFlush = true });
                    int old = -1;
                    new Package(args[1], (x, msg) =>
                    {
                        if (x / 10 == old) return;
                        old = x / 10;
                        Console.WriteLine("{0}%  {1}", x, msg);
                    }).Run(args[0].Substring(2), import, prepare ? args[2] : null);
                    return 0;
                }
                catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Setup());
            return 0;
        }
    }

    sealed class Coast : Panel
    {
        public Coast() { DoubleBuffered = true; }
        static void Print(Graphics g, string s, string face, float size, FontStyle style, int x, int y)
        {
            using (var f = new Font(face, size, style, GraphicsUnit.Pixel)) g.DrawString(s, f, Brushes.White, x, y, StringFormat.GenericTypographic);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.ScaleTransform(Width / 660f, Height / 162f);
            using (var b = new LinearGradientBrush(new Rectangle(0, 0, 660, 132), Color.FromArgb(8, 116, 174), Color.FromArgb(129, 225, 222), 87)) g.FillRectangle(b, 0, 0, 660, 132);
            using (var b = new LinearGradientBrush(new Rectangle(0, 130, 660, 34), Color.FromArgb(49, 184, 199), Color.FromArgb(8, 122, 163), 85)) g.FillRectangle(b, 0, 130, 660, 34);
            var rng = new Random(731);
            for (int i = 0; i < 130; i++)
            {
                int x = rng.Next(640), y = rng.Next(131, 162);
                using (var p = new Pen(Color.FromArgb(rng.Next(30, 165), Color.White), .5f + rng.Next(2) * .5f))
                    g.DrawLine(p, x, y, x + rng.Next(2, 27), y);
            }
            using (var b = new SolidBrush(Color.FromArgb(52, 255, 255, 255)))
                for (int i = 0; i < 7; i++) g.FillEllipse(b, 492 + i * 5, 20 + i * 5, 108 - i * 10, 108 - i * 10);
            g.FillEllipse(Brushes.Ivory, 519, 47, 54, 54);
            using (var p = new Pen(Color.FromArgb(160, 255, 255, 255), 1f))
            {
                for (int i = 0; i < 34; i++)
                {
                    int x = 546 + rng.Next(-50, 51), y = rng.Next(132, 161);
                    g.DrawLine(p, x, y, x + rng.Next(3, 19), y);
                }
                g.DrawLine(p, 0, 130, 660, 130);
            }
            using (var b = new SolidBrush(Color.FromArgb(79, 180, 185)))
                g.FillPolygon(b, new[] { new Point(367, 130), new Point(417, 122), new Point(470, 106), new Point(501, 113), new Point(559, 95), new Point(601, 112), new Point(660, 114), new Point(660, 130) });
            using (var b = new SolidBrush(Color.FromArgb(19, 125, 146)))
            {
                g.FillPolygon(b, new[] { new Point(457, 131), new Point(505, 120), new Point(547, 117), new Point(584, 101), new Point(601, 80), new Point(630, 89), new Point(660, 83), new Point(660, 131) });
                for (int x = 554; x < 662; x += 3)
                {
                    int y = (x < 602 ? 112 - (x - 554) * 2 / 3 : 82) + rng.Next(-4, 8);
                    g.FillEllipse(b, x - 3, y, 9, 13);
                    g.FillRectangle(b, x - 3, y + 6, 10, 124 - y);
                }
            }
            using (var b = new SolidBrush(Color.FromArgb(11, 97, 128)))
            {
                g.FillEllipse(b, 508, 118, 54, 8); g.FillRectangle(b, 517, 117, 43, 10);
                g.FillRectangle(b, 581, 74, 25, 5);
            }
            g.FillPolygon(Brushes.White, new[] { new Point(586, 76), new Point(600, 76), new Point(604, 111), new Point(582, 111) });
            g.FillRectangle(Brushes.White, 587, 64, 12, 10);
            using (var b = new SolidBrush(Color.FromArgb(246, 102, 69)))
            {
                g.FillPolygon(b, new[] { new Point(582, 65), new Point(593, 55), new Point(604, 65) });
                g.FillRectangle(b, 585, 87, 16, 6);
            }
            foreach (Point center in new[] { new Point(430, 44), new Point(451, 32), new Point(473, 51) })
            {
                int x = center.X, y = center.Y;
                using (var p = new Pen(Color.White, 1.8f))
                {
                    g.DrawBezier(p, x - 9, y - 4, x - 2, y - 3, x - 1, y, x, y + 1);
                    g.DrawBezier(p, x, y + 1, x + 1, y - 2, x + 4, y - 5, x + 9, y - 6);
                }
            }
            using (var b = new LinearGradientBrush(new Rectangle(-1, 0, 554, 163), Color.FromArgb(148, 7, 67, 113), Color.FromArgb(0, 7, 67, 113), 0f)) g.FillRectangle(b, 0, 0, 550, 163);
            Print(g, "Summer Pockets", "Georgia", 44, FontStyle.Italic, 29, 14);
            Print(g, "R E F L E C T I O N   B L U E", "Segoe UI", 15, FontStyle.Bold, 32, 72);
            Print(g, "Нейроперевод от MRGRD56", "Segoe UI Semibold", 16, FontStyle.Regular, 32, 98);
        }
    }

    sealed class Setup : Form
    {
        readonly Color ink = Color.FromArgb(20, 54, 77), muted = Color.FromArgb(69, 96, 112), accent = Color.FromArgb(6, 119, 145);
        readonly TextBox path = new TextBox();
        readonly CheckBox migrate = new CheckBox();
        readonly ProgressBar bar = new ProgressBar();
        Label info, heading, status;
        Button main, browse, close;
        bool busy = false, installed = false, done = false;
        Label Caption(string text, int x, int y, int w, int h, float size, Color color, FontStyle style = FontStyle.Regular)
        {
            var l = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                ForeColor = color,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", size, style, GraphicsUnit.Pixel),
                UseMnemonic = false
            };
            Controls.Add(l); return l;
        }
        Button ButtonAt(string text, int x, int y, int w, int h, bool primary)
        {
            var b = new Button
            {
                Text = text,
                Bounds = new Rectangle(x, y, w, h),
                ForeColor = primary ? Color.White : ink,
                Font = new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Pixel),
                FlatStyle = FlatStyle.Flat,
                BackColor = primary ? accent : Color.FromArgb(233, 244, 246),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            Controls.Add(b); return b;
        }
        public Setup()
        {
            Text = "Summer Pockets REFLECTION BLUE   ·   Русская версия";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Font = new Font("Segoe UI", 15, FontStyle.Regular, GraphicsUnit.Pixel);
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            ClientSize = new Size(660, 545);
            Controls.Add(new Coast { Bounds = new Rectangle(0, 0, 660, 162) });
            heading = Caption("", 27, 181, 608, 38, 26, ink, FontStyle.Bold);
            info = Caption("", 29, 224, 605, 55, 16, muted);
            Caption("Папка с игрой", 29, 287, 600, 26, 15, ink, FontStyle.Bold);
            path.Bounds = new Rectangle(32, 317, 488, 28); path.ForeColor = ink;
            Controls.Add(path);
            browse = ButtonAt("Обзор…", 531, 313, 97, 34, false);
            browse.Click += delegate
            {
                using (var dialog = new FolderBrowserDialog { Description = "Выберите папку, где находится SiglusEngine.exe", ShowNewFolderButton = false, SelectedPath = path.Text })
                    if (dialog.ShowDialog(this) == DialogResult.OK) path.Text = dialog.SelectedPath;
            };
            migrate.Text = "Скопировать открытые сцены и отметки о прочитанном из «Документов»";
            migrate.Bounds = new Rectangle(32, 365, 605, 26);
            migrate.Checked = true; migrate.ForeColor = ink; Controls.Add(migrate);
            status = Caption("", 29, 404, 607, 50, 15, muted);
            bar.Bounds = new Rectangle(32, 374, 596, 9); bar.Visible = false; Controls.Add(bar);
            main = ButtonAt("", 388, 471, 240, 46, true);
            close = ButtonAt("Закрыть", 249, 471, 128, 46, false);
            close.Click += delegate { Close(); };
            main.Click += Run;
            AcceptButton = main; CancelButton = close;
            path.TextChanged += delegate { RefreshState(); };
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            if (!File.Exists(Path.Combine(folder, Package.Game)) && File.Exists(Path.Combine(Environment.CurrentDirectory, Package.Game))) folder = Environment.CurrentDirectory;
            path.Text = folder;
            FormClosing += (s, e) => { if (busy) e.Cancel = true; };
        }
        void RefreshState()
        {
            if (busy || done) return;
            installed = false;
            bool valid = false;
            try
            {
                string folder = path.Text.Trim();
                valid = folder.Length > 0 && File.Exists(Path.Combine(folder, Package.Game));
                installed = valid && File.Exists(Path.Combine(folder, Package.Marker));
                migrate.Visible = valid && !installed && Package.CanImport(folder);
            }
            catch (ArgumentException) { migrate.Visible = false; }
            heading.Text = installed ? "Восстановление оригинала" : "Установка русского перевода";
            info.Text = installed ? "Установщик проверит резервную копию и вернёт исходные файлы. Сохранения и настройки в папке savedata останутся на месте." : "Для английской версии Alka. Оригиналы останутся в папке SummerRU. Ярлык для запуска появится рядом с игрой.";
            main.Text = installed ? "Вернуть оригинал" : "Установить перевод";
            main.Enabled = valid;
            status.Text = !valid ? "Выберите папку с файлом SiglusEngine.exe." : installed ? "Перед восстановлением закройте игру." : "Менять язык и региональные параметры Windows не придётся.";
        }
        async void Run(object sender, EventArgs args)
        {
            if (done)
            {
                try { Process.Start(new ProcessStartInfo(Path.Combine(path.Text.Trim(), Package.Game)) { WorkingDirectory = path.Text.Trim(), UseShellExecute = true }); Close(); }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
                return;
            }
            if (busy) return;
            var target = path.Text.Trim();
            bool copy = migrate.Visible && migrate.Checked;
            busy = true;
            path.Enabled = browse.Enabled = main.Enabled = close.Enabled = migrate.Visible = false;
            bar.Visible = true;
            try
            {
                int previous = -1;
                var package = new Package(target, (v, msg) =>
                {
                    if (v == previous) return;
                    previous = v;
                    BeginInvoke(new Action(() => { bar.Value = v; status.Text = msg; }));
                });
                await Task.Run(() => package.Run(installed ? "restore" : "install", copy));
                done = true;
                heading.Text = installed ? "Оригинал восстановлен" : "Всё готово";
                info.Text = installed ? "Чтобы снова установить русскую версию, откройте этот установщик." : "Запускайте игру через Summer Pockets RU в папке игры.\nЗдесь же находится руководство — manual\\index.html.";
                status.Text = installed ? "Папка сохранений оставлена без изменений." : copy ? "Общий прогресс скопирован. Старые сохранения остались в «Документах»." : "При повторном запуске установщик предложит вернуть оригинал.";
                main.Text = "Запустить игру";
                main.Enabled = !installed;
                main.Visible = !installed;
                if (installed) close.Left = 500;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                path.Enabled = browse.Enabled = true;
                bar.Visible = false;
            }
            finally { busy = false; close.Enabled = true; RefreshState(); }
        }
    }
}
