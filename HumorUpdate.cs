// Humor-Update – ein völlig sinnloses "Update" im Vollbild. Esc beendet es jederzeit.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        UI.Init();
        // "HumorUpdate.exe --direkt" überspringt das Startfenster.
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "--direkt") > 0) Application.Run(new Updater());
        else Application.Run(new Launcher());
    }
}

class Launcher : Form
{
    readonly Btn now = new Btn("Sofort starten"), later = new Btn("In 30 Sekunden starten");
    readonly Timer wait = new Timer { Interval = 30000 };

    public Launcher()
    {
        Text = "Humor-Update";
        Icon = UI.AppIcon();
        BackColor = UI.Bg;
        ClientSize = new Size(UI.P(480), UI.P(300));
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;
        now.Accent = Color.FromArgb(124, 77, 255);
        now.Size = later.Size = new Size(UI.P(420), UI.P(50));
        now.Location = new Point(UI.P(30), UI.P(150));
        later.Location = new Point(UI.P(30), UI.P(214));
        now.Click += delegate { Go(); };
        later.Click += delegate { Hide(); wait.Start(); };
        wait.Tick += delegate { wait.Stop(); Go(); };
        Controls.Add(now); Controls.Add(later);
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); UI.Dark(this); }
    protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Escape) Close(); base.OnKeyDown(e); }

    void Go()
    {
        Hide();
        Updater u = new Updater();
        u.FormClosed += delegate { Close(); };
        u.Show();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; UI.Hq(g);
        float u = UI.S;
        using (Font f = UI.F(18, true)) using (SolidBrush b = new SolidBrush(UI.Text)) g.DrawString("Humor-Update", f, b, 26 * u, 22 * u);
        using (Font f = UI.F(10.5f, false)) using (SolidBrush b = new SolidBrush(UI.Dim))
            g.DrawString("Zeigt ein völlig absurdes Update im Vollbild.\nPerfekt, wenn jemand kurz den Raum verlässt.\nEsc beendet es jederzeit, es passiert nichts am PC.", f, b, new RectangleF(28 * u, 62 * u, 430 * u, 80 * u));
    }
}

class Updater : Form
{
    struct Step { public string Text; public float To, Secs; public Step(string t, float to, float s) { Text = t; To = to; Secs = s; } }

    static readonly Step[] Steps =
    {
        new Step("Suche nach Witzen ...", 4, 3),
        new Step("Lade Katzenvideos herunter (4.812 von unendlich)", 11, 4),
        new Step("Entferne Staub aus dem Lüfter. Virtuell.", 17, 3.5f),
        new Step("Bringe dem Drucker Manieren bei", 23, 4),
        new Step("Hoppla. Ein paar Prozent zurück.", 19, 2),
        new Step("Installiere Sarkasmus-Modul 2.0", 31, 4),
        new Step("Sortiere Socken nach Farbe", 38, 3.5f),
        new Step("Verhandle mit dem WLAN", 44, 4),
        new Step("Zähle alle Pixel. Bisher: sehr viele.", 52, 4),
        new Step("Ersetze alle Pausen durch längere Pausen", 58, 3.5f),
        new Step("Kalibriere Ironie-Detektor ... oh, wie toll.", 64, 4),
        new Step("Füttere den Hamster im Netzteil", 71, 3.5f),
        new Step("Lösche langweilige Momente", 78, 4),
        new Step("Poliere den Papierkorb", 84, 3),
        new Step("Optimiere Lachfalten", 90, 3.5f),
        new Step("Fast fertig", 97, 3),
        new Step("Noch 2 Minuten", 99, 3),
        new Step("Noch 2 Minuten. Ehrlich.", 99, 4),
        new Step("Nur noch ein ganz kleines bisschen", 99, 4),
        new Step("Okay, jetzt wirklich", 100, 2.5f),
    };

    class Bit { public float X, Y, VX, VY, Rot, VRot; public Color C; }

    readonly Timer timer = new Timer { Interval = 16 };
    readonly List<Bit> confetti = new List<Bit>();
    readonly Random R = new Random();
    readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
    int step;
    float progress, stepTime, t;
    bool done;

    public Updater()
    {
        FormBorderStyle = FormBorderStyle.None;
        Bounds = Screen.PrimaryScreen.Bounds;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        BackColor = Color.FromArgb(28, 16, 60);
        DoubleBuffered = true;
        KeyPreview = true;
        ShowInTaskbar = false;
        Text = "Humor-Update";
        timer.Tick += delegate { Tick(); };
        timer.Start();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape || done) Close();
        base.OnKeyDown(e);
    }

    protected override void OnMouseClick(MouseEventArgs e) { if (done) Close(); base.OnMouseClick(e); }

    void Tick()
    {
        float now = (float)clock.Elapsed.TotalSeconds, dt = Math.Min(0.1f, now - t);
        t = now;
        if (!done)
        {
            Step s = Steps[step];
            float from = step == 0 ? 0 : Steps[step - 1].To;
            stepTime += dt;
            float k = Math.Min(1, stepTime / s.Secs);
            // Ruckelig wie ein echtes Update: mal schnell, mal gar nicht.
            float eased = (float)Math.Floor(k * 6) / 6f * 0.7f + k * 0.3f;
            progress = from + (s.To - from) * eased;
            if (k >= 1)
            {
                if (step + 1 < Steps.Length) { step++; stepTime = 0; }
                else Finish();
            }
        }
        else
        {
            foreach (Bit b in confetti) { b.VY += 0.25f * UI.S; b.VX *= 0.99f; b.X += b.VX; b.Y += b.VY; b.Rot += b.VRot; if (b.Y > Height + 20) { b.Y = -20; b.VY = R.Next(2, 6) * UI.S; } }
        }
        Invalidate();
    }

    void Finish()
    {
        done = true;
        progress = 100;
        Color[] cs = { Color.FromArgb(255, 89, 94), Color.FromArgb(255, 202, 58), Color.FromArgb(138, 201, 38), Color.FromArgb(25, 130, 196), Color.FromArgb(255, 105, 180) };
        for (int i = 0; i < 220; i++)
            confetti.Add(new Bit { X = R.Next(Width), Y = -R.Next(Height), VX = (float)(R.NextDouble() - 0.5) * 3 * UI.S, VY = R.Next(2, 7) * UI.S, Rot = R.Next(360), VRot = R.Next(-10, 10), C = cs[R.Next(cs.Length)] });
        Synth.Play(Synth.Tones(new double[] { 523, 659, 784, 1047 }, 0.14));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; UI.Hq(g);
        float u = UI.S, w = Width, h = Height, cx = w / 2f, cy = h / 2f;
        using (LinearGradientBrush bg = new LinearGradientBrush(ClientRectangle, Color.FromArgb(52, 22, 92), Color.FromArgb(16, 10, 38), 70f)) g.FillRectangle(bg, ClientRectangle);

        if (!done)
        {
            // Kreisende Punkte
            for (int i = 0; i < 6; i++)
            {
                double a = t * 4.2 - i * 0.38 - Math.Pow(Math.Sin(t * 1.3), 2) * 0.6;
                float r = 26 * u, dot = (5 - i * 0.5f) * u;
                float x = cx + (float)Math.Cos(a) * r, y = cy - 130 * u + (float)Math.Sin(a) * r;
                using (SolidBrush b = new SolidBrush(Color.FromArgb(255 - i * 30, 255, 255, 255))) g.FillEllipse(b, x - dot, y - dot, dot * 2, dot * 2);
            }
            using (Font f = UI.F(26, false)) UI.Centered(g, "Dein PC bekommt gerade ein Humor-Update", f, Color.White, new RectangleF(0, cy - 70 * u, w, 60 * u));
            using (Font f = UI.F(20, true)) UI.Centered(g, (int)progress + " % abgeschlossen", f, Color.White, new RectangleF(0, cy - 10 * u, w, 44 * u));
            using (Font f = UI.F(14, false)) UI.Centered(g, Steps[step].Text, f, Color.FromArgb(200, 190, 255), new RectangleF(0, cy + 40 * u, w, 36 * u));

            RectangleF track = new RectangleF(cx - 240 * u, cy + 96 * u, 480 * u, 8 * u);
            using (GraphicsPath p = UI.Round(track, 4 * u)) using (SolidBrush b = new SolidBrush(Color.FromArgb(60, 255, 255, 255))) g.FillPath(b, p);
            RectangleF fill = new RectangleF(track.X, track.Y, Math.Max(8 * u, track.Width * progress / 100f), track.Height);
            using (GraphicsPath p = UI.Round(fill, 4 * u)) using (LinearGradientBrush b = new LinearGradientBrush(track, Color.FromArgb(255, 140, 200), Color.FromArgb(140, 200, 255), 0f)) g.FillPath(b, p);

            using (Font f = UI.F(12, false))
                UI.Centered(g, "Bitte schalte deinen PC nicht aus. Oder doch, ist eh nur Spaß.", f, Color.FromArgb(170, 255, 255, 255), new RectangleF(0, h - 110 * u, w, 30 * u));
            using (Font f = UI.F(9, false))
                UI.Centered(g, "Esc beendet", f, Color.FromArgb(70, 255, 255, 255), new RectangleF(0, h - 44 * u, w, 24 * u));
        }
        else
        {
            foreach (Bit b in confetti)
            {
                GraphicsState st = g.Save();
                g.TranslateTransform(b.X, b.Y); g.RotateTransform(b.Rot);
                using (SolidBrush br = new SolidBrush(b.C)) g.FillRectangle(br, -4 * u, -8 * u, 8 * u, 16 * u * Math.Abs((float)Math.Sin(t * 6 + b.Rot)));
                g.Restore(st);
            }
            using (Font f = UI.F(34, true)) UI.Centered(g, "Update abgeschlossen!", f, Color.White, new RectangleF(0, cy - 90 * u, w, 70 * u));
            using (Font f = UI.F(17, false)) UI.Centered(g, "Dein PC ist jetzt 3 % lustiger. Gern geschehen.", f, Color.FromArgb(220, 210, 255), new RectangleF(0, cy - 10 * u, w, 40 * u));
            using (Font f = UI.F(11, false)) UI.Centered(g, "Beliebige Taste oder Klick zum Beenden", f, Color.FromArgb(150, 255, 255, 255), new RectangleF(0, cy + 60 * u, w, 30 * u));
        }
    }
}
