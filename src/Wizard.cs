// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
[assembly: AssemblyTitle("VODKA Community | Wechsel 0.9.3")]
[assembly: AssemblyProduct("VODKA Community")]
[assembly: AssemblyVersion("0.9.3.0")]
[assembly: AssemblyFileVersion("0.9.3.0")]

sealed class Wizard : Form {
    static readonly Color Ink = Color.FromArgb(245,242,235);
    static readonly Color Muted = Color.FromArgb(197,195,191);
    static readonly Color Dark = Color.FromArgb(20,19,18);
    static readonly Color Orange = Color.FromArgb(255,136,68);
    static readonly Color PanelColor = Color.FromArgb(49,47,45);
    static readonly bool German = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "de";
    static string T(string de, string en) { return German ? de : en; }
    string target;
    string game = "";
    bool busy;
    Label headline, explanation, location, gamePath, hint;
    Button change, previous, clear, go, cancel;
    Panel form;
    static Font Face(float pt, bool bold) { return new Font("Segoe UI", pt, bold ? FontStyle.Bold : FontStyle.Regular); }

    Label AddLabel(Control parent, string value, int x, int y, int width, int height, float pt, bool bold, Color color) {
        var label = new Label {
            Text = value, Location = new Point(x,y), Size = new Size(width,height),
            Font = Face(pt,bold), ForeColor = color, AutoEllipsis = true, UseMnemonic = false,
            TextAlign = ContentAlignment.MiddleLeft
        };
        parent.Controls.Add(label);
        return label;
    }

    Button ActionButton(Control parent, string label, int x, int y, int width, bool primary, EventHandler handler) {
        var b = new Button {
            Text = label, Font = Face(10,true), Size = new Size(width,42), Location = new Point(x,y),
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, UseVisualStyleBackColor = false,
            BackColor = primary ? Orange : PanelColor, ForeColor = primary ? Dark : Ink
        };
        b.FlatAppearance.BorderSize = 0;
        b.Click += handler;
        parent.Controls.Add(b);
        return b;
    }

    public Wizard() {
        SuspendLayout();
        Font = Face(10,false);
        AutoScaleDimensions = new SizeF(96,96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(714,548);
        AutoScroll = true;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Text = "VODKA Community 0.9.3";
        BackColor = Dark;
        ForeColor = Ink;
        AddLabel(this,"VODKA    /    COMMUNITY                                     0.9.2    →    0.9.3",32,19,650,26,10,true,Orange);
        headline = AddLabel(this,T("Auf Version 0.9.3 wechseln","Switch to version 0.9.3"),30,52,656,51,23,true,Ink);
        explanation = AddLabel(this,T("Schließe Spiel und Launcher. Sichere deinen alten Datenordner vor dem Wechsel. Die neue Version erhält einen eigenen Ordner für Einstellungen und Spielstände.",
            "Close the game and launcher. Back up your old data folder first. This copy uses its own folder for settings and saves."),32,109,650,56,11,false,Muted);
        form = new Panel { Location = new Point(32,178),Size = new Size(650,203), BackColor = Color.FromArgb(34,32,31) };
        Controls.Add(form);
        AddLabel(form,T("Neuer Ordner","New folder"),18,14,435,25,11,true,Ink);
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (String.IsNullOrEmpty(home)) home = Environment.GetEnvironmentVariable("USERPROFILE");
        target = String.IsNullOrEmpty(home) || !Path.IsPathRooted(home) ? "" : Path.Combine(home,Transfer.FolderName);
        location = AddLabel(form,target.Length == 0 ? T("Bitte Ort wählen", "Choose a location") : target,18,50,612,30,10,false,Muted);
        change = ActionButton(form,T("Ort wählen","Choose location"),462,8,170,false,ChooseTarget);
        AddLabel(form,T("Spielordner aus 0.9.2  ·  optional","Game folder from 0.9.2  ·  optional"),18,87,610,23,11,true,Ink);
        gamePath = AddLabel(form,"",18,110,609,32,10,false,Muted);
        previous = ActionButton(form,T("Alte Konfiguration wählen","Choose old configuration"),18,148,248,false,ChooseOld);
        clear = ActionButton(form,T("Zurücksetzen","Clear"),280,148,160,false,delegate { game = ""; ShowGame(); });
        ShowGame();
        hint = AddLabel(this,T("Nach dem Wechsel kannst du unter „Spielstände“ eine Kopie importieren. Mods und alte Einstellungen bleiben bei 0.9.2.",
            "After switching, import a copy of your saves from the Saves page. Mods and old settings stay in 0.9.2."),32,391,650,63,10,false,Muted);
        cancel = ActionButton(this,T("Abbrechen","Cancel"),32,475,185,false,delegate { Close(); });
        go = ActionButton(this,T("0.9.3 einrichten","Set up 0.9.3"),425,475,257,true,Install);
        AcceptButton = go;
        CancelButton = cancel;
        FormClosing += delegate(object sender, FormClosingEventArgs e) { if (busy) e.Cancel = true; };
        ResumeLayout(true);
    }

    void ShowGame() {
        gamePath.Text = game.Length == 0 ? T("Später im Launcher auswählen","Choose later in the launcher") : game;
        clear.Visible = game.Length > 0;
    }

    void ChooseTarget(object sender, EventArgs e) {
        using (var dialog = new FolderBrowserDialog()) {
            dialog.Description = T("Übergeordneten Ordner auswählen. Darin wird ein neuer Ordner für 0.9.3 angelegt.",
                "Choose a parent folder. A new folder for 0.9.3 will be created inside it.");
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            target = Path.Combine(dialog.SelectedPath, Transfer.FolderName);
            location.Text = target;
        }
    }

    void ChooseOld(object sender, EventArgs e) {
        using (var dialog = new OpenFileDialog()) {
            dialog.Title = T("Nur den Spielordner aus der alten Konfiguration übernehmen","Use only the game folder from your previous configuration");
            dialog.Filter = "VODKA (launcher-config.json)|launcher-config.json";
            dialog.RestoreDirectory = true;
            dialog.InitialDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"app.skuza.vodka");
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            var selected = Transfer.ReadGame(dialog.FileName);
            if (String.IsNullOrEmpty(selected)) {
                Alert(T("Kein gültiger lokaler Spielordner gefunden. Du kannst ihn später im Launcher auswählen.",
                    "No valid local game folder found. Choose it later in the launcher."));
                return;
            }
            game = selected;
            ShowGame();
        }
    }

    void Alert(string text) { MessageBox.Show(this,text,Text,MessageBoxButtons.OK,MessageBoxIcon.Information); }
    void Open(bool launcher) {
        try {
            if (launcher) Process.Start(new ProcessStartInfo(Path.Combine(target,"vodka-launcher.exe")) {
                WorkingDirectory = target, UseShellExecute = false
            });
            else Process.Start(new ProcessStartInfo(target) { UseShellExecute = true, Verb = "open" });
            if (launcher) Close();
        } catch (Exception ex) { Alert(ex.Message); }
    }

    async void Install(object sender, EventArgs e) {
        if (busy) return;
        if (target.Length == 0) {
            ChooseTarget(sender,e);
            return;
        }
        busy = true;
        go.Enabled = cancel.Enabled = form.Enabled = false;
        var old = go.Text;
        go.Text = T("Paket wird geprüft …","Checking package …");
        try {
            await Task.Run(delegate { Transfer.Install(target,game); });
        } catch (Exception ex) {
            go.Enabled = cancel.Enabled = form.Enabled = true;
            go.Text = old;
            string message;
            switch(ex.Message) {
            case "EXISTS": message = T("Das Ziel ist schon vorhanden. Wähle einen anderen Ort. Es wurde nichts überschrieben.",
                "That folder already exists. Choose another location. Nothing was overwritten."); break;
            case "GAME": message = T("Spielordner nicht verfügbar. Setze die Auswahl zurück oder wähle die Konfiguration erneut.",
                "Game directory unavailable. Clear the selection or choose your configuration again."); break;
            case "TARGET": message = T("Wähle einen kurzen lokalen Pfad außerhalb deiner bisherigen Installation, des Spiels und seiner Daten.",
                "Choose a short local path outside the existing installation, game and data directories."); break;
            case "ZIP": message = T("Paketprüfung fehlgeschlagen. Lade die Datei erneut über das GitHub-Release herunter.",
                "Package verification failed. Download a fresh copy from the GitHub release."); break;
            default: message = ex.Message; break;
            }
            Alert(message);
            return;
        } finally { busy = false; }

        headline.Text = T("0.9.3 ist eingerichtet","0.9.3 is ready");
        explanation.Text = T("Deine alte Version ist erhalten. Öffne den neuen Launcher und prüfe vor dem Spielen den aktiven Datenordner.",
            "Your previous version is unchanged. Open the new launcher and check the active data folder before playing.");
        form.Visible = false;
        var steps = new Panel { Bounds = form.Bounds, BackColor = form.BackColor };
        Controls.Add(steps);
        int margin = form.Width / 35;
        AddLabel(steps,T("Spielstände mitnehmen","Bring your saves over"),margin,margin,form.Width-2*margin,form.Height/6,12,true,Orange);
        AddLabel(steps,T("1. Öffne „Spielstände“ → „Andere Ordner mit Spielständen“.\n2. Wähle den bisherigen Datenordner und „Importieren…“.\n3. Prüfe die Speicherplätze und bestätige den Import in das leere Ziel.",
            "1. Open Saves and look for other folders with saves.\n2. Choose your old data folder and select Import.\n3. Review the slots and confirm copying into the empty destination."),
            margin,form.Height/4,form.Width-2*margin,form.Height*2/3,11,false,Ink);
        hint.Text = target;
        cancel.Text = T("Ordner öffnen","Open folder");
        var folder = ActionButton(this,cancel.Text,0,0,150,false,delegate { Open(false); });
        folder.Bounds = cancel.Bounds;
        cancel.Visible = false;
        CancelButton = null;
        go.Text = T("Launcher öffnen","Open launcher");
        go.Click -= Install;
        go.Click += delegate { Open(true); };
        go.Enabled = true;
        AcceptButton = null;
        folder.Focus();
    }

    [STAThread]
    public static void Main() {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Wizard());
    }
}
