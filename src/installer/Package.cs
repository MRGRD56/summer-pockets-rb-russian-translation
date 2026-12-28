using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Reflection;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace SummerRU
{
    internal sealed class Package
    {
        public const string Game = "SiglusEngine.exe", Link = "Summer Pockets RU.lnk",
            Marker = @"SummerRU\version.txt", Orig = @"SummerRU\original", Reg = "reg.ini";
        const string SaveDir = "savedata";
        readonly string root;
        readonly Action<int, string> report;
        string PathOf(string name) { return Path.Combine(root, name); }
        static readonly string[] progress = { "global.sav", "read.sav" };
        public static string UserData
        {
            get
            {
                var docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                return docs.Length == 0 ? "" : Path.Combine(docs, @"Key\Summer Pockets REFLECTION BLUE\savedata");
            }
        }
        public static bool CanImport(string path)
        {
            var docs = UserData;
            return !Directory.Exists(Path.Combine(path, SaveDir)) && docs.Length > 0 &&
                Array.Exists(progress, s => File.Exists(Path.Combine(docs, s)));
        }
        public Package(string path, Action<int, string> callback)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new IOException("Выберите папку с игрой.");
            root = Path.GetFullPath(path.Trim());
            report = callback;
        }
        class Entry
        {
            public string name, before, after;
            public bool image;
            public int length;
            public long offset;
            public byte[] Apply(BinaryReader br, byte[] old)
            {
                br.BaseStream.Position = offset;
                byte[] data;
                using (var input = new BinaryReader(new DeflateStream(new MemoryStream(br.ReadBytes(length)), CompressionMode.Decompress)))
                    data = Delta.Apply(input, old, image);
                if (Delta.Digest(data) != after) throw new InvalidDataException("Ошибка проверки файла " + name);
                return data;
            }
            public Entry(BinaryReader br)
            {
                name = br.ReadString(); before = br.ReadString(); after = br.ReadString();
                image = br.ReadBoolean(); length = br.ReadInt32();
                if (Path.IsPathRooted(name) || name.Contains("..") || name.IndexOfAny(new[] { ':', '/' }) >= 0 ||
                    length < 1 || length > 134217728)
                    throw new InvalidDataException("Ошибка в списке файлов.");
            }
        }
        static void Expect(string file, string sha)
        {
            if (sha == "")
            {
                if (File.Exists(file) || Directory.Exists(file))
                    throw new IOException("Этот файл уже существует. Сохраните его отдельно.\n" + file);
            }
            else if (!File.Exists(file) || Delta.Digest(file) != sha)
                throw new IOException("Отсутствует или изменён файл «" + Path.GetFileName(file) + "». Нужна совместимая версия игры.\n" + file);
        }
        static void Guard(string dir)
        {
            if (Directory.Exists(dir) && (File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("В папке обнаружено перенаправление. Выберите обычную копию игры.\n" + dir);
        }
        static void Shortcut(string filename, string game, string workdir)
        {
            dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
            dynamic lnk = shell.CreateShortcut(filename);
            lnk.TargetPath = game;
            lnk.WorkingDirectory = workdir;
            lnk.Description = "Summer Pockets REFLECTION BLUE · Русская версия";
            string icon = Path.Combine(workdir, "SummerPocketsRB.ico");
            lnk.IconLocation = (File.Exists(icon) ? icon : game) + ",0";
            lnk.Save();
            if (!File.Exists(filename)) throw new IOException("Не удалось создать ярлык.");
        }
        public void Run(string mode, bool import, string output = null, bool? quotes = null)
        {
            bool manual = mode == "check-manual";
            string staging = root;
            if (mode == "prepare")
            {
                output = Path.GetFullPath(output).TrimEnd('\\');
                Expect(output, "");
                if (output.StartsWith(root.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Для подготовки файлов выберите новую папку за пределами папки игры.");
                staging = Path.GetDirectoryName(output);
                if (!Directory.Exists(staging)) throw new IOException("Родительская папка не найдена.");
                Guard(staging);
            }
            report(1, "Проверяю версию игры…");
            string game = PathOf(Game);
            if (!File.Exists(game)) throw new IOException("Укажите папку, в которой лежит SiglusEngine.exe.");
            FileStream held;
            try { held = File.Open(game, FileMode.Open, FileAccess.Read, FileShare.None); }
            catch (IOException) { throw new IOException("Сначала закройте игру и другие экземпляры установщика."); }
            using (held)
            using (var src = Assembly.GetExecutingAssembly().GetManifestResourceStream("patch"))
            using (var br = new BinaryReader(src))
            {
                if (br.ReadString() != "SPRB-RU/4") throw new InvalidDataException();
                using (var hash = SHA256.Create())
                    if (BitConverter.ToString(hash.ComputeHash(held)).Replace("-", "") != br.ReadString())
                        throw new IOException("Эта сборка игры не поддерживается. Нужна версия с SiglusEngine 1.1.134.0 и английским переводом Alka.");
                string regHash = br.ReadString();
                int count = br.ReadInt32();
                if (count < 1 || count > 10000) throw new InvalidDataException();
                var entries = new List<Entry>();
                for (int i = 0; i < count; i++) entries.Add(new Entry(br));
                Entry quoted = new Entry(br);
                int scene = entries.FindIndex(e => e.name == "Scene.pck");
                if (scene < 0 || quoted.name != "Scene.pck" || quoted.before != entries[scene].before)
                    throw new InvalidDataException();
                Entry dashed = entries[scene];
                foreach (Entry e in entries)
                {
                    e.offset = br.BaseStream.Position;
                    br.BaseStream.Position += e.length;
                }
                quoted.offset = src.Position;
                src.Position += quoted.length;
                if (br.ReadString() != "END" || src.Position != src.Length) throw new InvalidDataException();
                bool installed = File.Exists(PathOf(Marker)), haveReg = File.Exists(PathOf(Reg)), ownLink = false;
                if (installed && (output != null || manual))
                    throw new IOException("Для уже установленного перевода используйте --check.");
                src.Position = 0;
                string build;
                using (var hash = SHA256.Create()) build = BitConverter.ToString(hash.ComputeHash(src)).Replace("-", "");
                bool currentQuotes = false;
                string linkHash = "";
                foreach (string s in new[] { "dat", "g00", "manual", "SummerRU", Orig, Orig + @"\dat", Orig + @"\g00" }) Guard(PathOf(s));
                if (manual)
                {
                    Expect(PathOf(Reg), "");
                    currentQuotes = File.Exists(PathOf(quoted.name)) && Delta.Digest(PathOf(quoted.name)) == quoted.after;
                }
                else if (installed)
                {
                    var lines = File.ReadAllLines(PathOf(Marker));
                    if (lines.Length != 4 || lines[0] != build || !(lines[1] == "0" || lines[1] == "1")
                        || !(lines[3] == "quotes" || lines[3] == "dash"))
                        throw new IOException("Установлен другой выпуск перевода. Для отката используйте установщик этого выпуска.");
                    haveReg = lines[1] == "1";
                    currentQuotes = lines[3] == "quotes";
                    linkHash = lines[2];
                    // Shell metadata may change when a shortcut is moved or used.
                    // User-edited shortcuts must not prevent restoring the game.
                    ownLink = File.Exists(PathOf(Link)) && Delta.Digest(PathOf(Link)) == lines[2];
                    Expect(PathOf(Reg), "");
                    if (haveReg) Expect(PathOf(Path.Combine(Orig, Reg)), regHash);
                }
                else
                {
                    if (mode == "restore") throw new IOException("В этой папке перевод ещё не установлен.");
                    Expect(PathOf("SummerRU"), ""); Expect(PathOf(Link), "");
                    if (haveReg) Expect(PathOf(Reg), regHash);
                }
                bool wantQuotes = quotes ?? currentQuotes;
                if (installed || manual ? currentQuotes : wantQuotes) entries[scene] = quoted;
                int iFile = 0;
                foreach (Entry e in entries)
                {
                    report(2 + 16 * iFile++ / count, installed ? "Сверяю перевод и резервную копию…" : "Сверяю исходные файлы…");
                    Expect(PathOf(e.name), installed || manual ? e.after : e.before);
                    if (installed && e.before != "") Expect(PathOf(Path.Combine(Orig, e.name)), e.before);
                }
                bool change = mode == "install" && installed && currentQuotes != wantQuotes;
                if (mode == "check" || manual || (mode == "install" && installed && !change)) { report(100, "Проверка завершена"); return; }
                string style = wantQuotes ? "quotes" : "dash";
                string marker = build + "\n" + (haveReg ? "1" : "0") + "\n";
                using (var tx = new Changes(staging))
                {
                    if (change)
                    {
                        report(40, "Меняю оформление прямой речи…");
                        Entry next = wantQuotes ? quoted : dashed;
                        byte[] old = File.ReadAllBytes(PathOf(Path.Combine(Orig, next.name)));
                        tx.Replace(next.name, next.Apply(br, old));
                        tx.Replace(Marker, Encoding.UTF8.GetBytes(marker + linkHash + "\n" + style));
                    }
                    else if (installed)
                    {
                        report(25, "Возвращаю исходные файлы…");
                        iFile = 0;
                        if (ownLink) tx.Take(Link);
                        foreach (Entry e in entries)
                        {
                            tx.Take(e.name);
                            if (e.before != "") tx.Restore(e.name);
                            report(25 + 73 * ++iFile / count, "Возвращаю исходные файлы…");
                        }
                        if (haveReg) tx.Restore(Reg);
                        tx.Take(Marker);
                    }
                    else
                    {
                        iFile = 0;
                        foreach (Entry e in entries)
                        {
                            string msg = e.image ? "Собираю русские надписи и меню…" : "Готовлю сценарий, шрифты и данные…";
                            report(18 + 66 * iFile++ / count, msg);
                            byte[] old = e.before == "" ? new byte[0] : File.ReadAllBytes(PathOf(e.name));
                            tx.Stage(e.name, e.Apply(br, old));
                        }
                        if (output != null)
                        {
                            tx.Export(output);
                            report(100, "Файлы для ручной установки готовы. Игра не изменена.");
                            return;
                        }
                        string link = tx.Fresh(Link);
                        Shortcut(link, game, root);
                        tx.Stage(Marker, Encoding.UTF8.GetBytes(marker + Delta.Digest(link) + "\n" + style));
                        var copied = new List<string>();
                        if (import && CanImport(root))
                        {
                            foreach (var s in progress)
                            {
                                string file = Path.Combine(UserData, s);
                                if (!File.Exists(file)) continue;
                                string dest = Path.Combine(SaveDir, s);
                                tx.Stage(dest, File.ReadAllBytes(file)); copied.Add(dest);
                            }
                        }
                        report(85, "Сохраняю оригиналы и устанавливаю перевод…");
                        iFile = 0;
                        foreach (Entry e in entries)
                        {
                            if (e.before != "") tx.Backup(e.name);
                            tx.Put(e.name);
                            report(85 + 14 * ++iFile / count, "Сохраняю оригиналы и устанавливаю перевод…");
                        }
                        if (haveReg) tx.Backup(Reg);
                        tx.Put(Link);
                        foreach (string s in copied) tx.Put(s);
                        tx.Put(Marker);
                    }
                    tx.Finish();
                }
                report(100, change ? "Оформление изменено" : installed ? "Исходные файлы восстановлены" : "Русская версия установлена");
            }
        }
    }

    // Only files owned by this transaction can be removed. User saves are
    // created once, only when requested, and are never part of restoration.
    internal sealed class Changes : IDisposable
    {
        readonly string root, work;
        readonly Stack<Action> undo = new Stack<Action>();
        readonly List<string> temporary = new List<string>();
        readonly HashSet<string> dirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public Changes(string root)
        {
            this.root = root;
            work = Path.Combine(root, ".SummerRU-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(work);
            dirs.Add(work);
        }
        string Live(string name) { return Path.Combine(root, name); }
        string Stored(string name) { return Path.Combine(root, Package.Orig, name); }
        void Prepare(string file)
        {
            string p = Path.GetDirectoryName(file);
            while (!Directory.Exists(p)) { dirs.Add(p); p = Path.GetDirectoryName(p); }
            Directory.CreateDirectory(Path.GetDirectoryName(file));
        }
        public string Fresh(string name)
        {
            string file = Path.Combine(work, name);
            Prepare(file); temporary.Add(file); return file;
        }
        public void Stage(string name, byte[] b) { File.WriteAllBytes(Fresh(name), b); }
        void Move(string src, string dst)
        {
            Prepare(dst); File.Move(src, dst);
            undo.Push(() => File.Move(dst, src));
        }
        public void Put(string name) { Move(Path.Combine(work, name), Live(name)); }
        public void Replace(string name, byte[] data)
        {
            Stage(name, data);
            Move(Live(name), Fresh(name + ".previous"));
            Put(name);
        }
        public void Take(string name) { Move(Live(name), Fresh(name)); }
        public void Backup(string name) { Move(Live(name), Stored(name)); }
        public void Restore(string name) { Move(Stored(name), Live(name)); }
        public void Export(string output)
        {
            Directory.Move(work, output);
            temporary.Clear();
            dirs.Clear();
        }
        public void Finish()
        {
            undo.Clear();
            if (!File.Exists(Live(Package.Marker)))
            {
                foreach (string d in new[] { @"original\dat", @"original\g00", "original", "" })
                    dirs.Add(Path.Combine(root, "SummerRU", d));
            }
        }
        public void Dispose()
        {
            bool failed = false;
            while (undo.Count != 0)
            {
                try { undo.Pop()(); } catch { failed = true; }
            }
            if (failed) throw new IOException("Откат прерван. Сохраните папки SummerRU и " + work + " для ручного восстановления.");
            foreach (string path in temporary)
                if (File.Exists(path)) File.Delete(path);
            var ordered = new List<string>(dirs);
            ordered.Sort((a, b) => b.Length.CompareTo(a.Length));
            foreach (string d in ordered)
                if (Directory.Exists(d) && Directory.GetFileSystemEntries(d).Length == 0)
                    Directory.Delete(d, false);
        }
    }
}
