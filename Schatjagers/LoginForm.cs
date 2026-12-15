using System.Data;
using System.Drawing.Drawing2D;
using System.Net.Mail;
using System.Reflection;

namespace Schatjagers
{
    // Login + register screen in a treasure-map theme. The left side is a
    // hand-drawn map (painted in pnlMap_Paint), the right side holds two tabs.
    public partial class LoginForm : Form
    {
        private static readonly Color Gold = Color.FromArgb(222, 184, 65);
        private static readonly Color TabInactive = Color.FromArgb(150, 132, 100);
        private static readonly Color InputLine = Color.FromArgb(90, 74, 58);

        public LoginForm()
        {
            InitializeComponent();

            // Paint the map without flicker.
            typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(pnlMap, true);

            // Gold underline under the field that has focus.
            foreach (Panel input in new[] { pnlLoginUser, pnlLoginPass, pnlRegUser, pnlRegEmail, pnlRegPass, pnlRegConfirm })
            {
                input.Paint += inputPanel_Paint;
                input.Click += (_, _) => input.Controls[0].Focus();
                input.Controls[0].Enter += (_, _) => input.Invalidate();
                input.Controls[0].Leave += (_, _) => input.Invalidate();
            }

            ShowTab(login: true);
        }

        // ---------- Tabs ----------

        private void btnTabLogin_Click(object? sender, EventArgs e) => ShowTab(login: true);

        private void btnTabRegister_Click(object? sender, EventArgs e) => ShowTab(login: false);

        private void ShowTab(bool login)
        {
            pnlLogin.Visible = login;
            pnlRegister.Visible = !login;
            btnTabLogin.ForeColor = login ? Gold : TabInactive;
            btnTabRegister.ForeColor = login ? TabInactive : Gold;

            Button active = login ? btnTabLogin : btnTabRegister;
            pnlTabIndicator.Location = new Point(active.Left, active.Bottom);
            pnlTabIndicator.Width = active.Width;

            lblSubtitle.Text = login
                ? "Log in en begin aan je zoektocht naar het goud."
                : "Registreer als nieuwe schatjager.";
            AcceptButton = login ? btnLogin : btnRegister;
            lblLoginError.Text = "";
            lblRegisterError.Text = "";

            (login ? txtLoginUser : txtRegUser).Focus();
        }

        // ---------- Login ----------

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            lblLoginError.Text = "";
            string user = txtLoginUser.Text.Trim();
            string password = txtLoginPass.Text;

            if (user == "" || password == "")
            {
                lblLoginError.Text = "Vul je gebruikersnaam (of e-mail) en wachtwoord in.";
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                DataTable result = DBHelper.getdataTable(
                    "SELECT id, name, password, role_id, status FROM `user` WHERE name = @user OR email = @user LIMIT 1",
                    new Dictionary<string, object> { { "@user", user } });

                if (result.Rows.Count == 0 || !AuthHelper.VerifyPassword(password, Convert.ToString(result.Rows[0]["password"])))
                {
                    lblLoginError.Text = "Deze kaart klopt niet: onjuiste gebruikersnaam of wachtwoord.";
                    txtLoginPass.SelectAll();
                    txtLoginPass.Focus();
                    return;
                }

                DataRow row = result.Rows[0];
                if (Convert.ToInt32(row["status"]) != AuthHelper.StatusActive)
                {
                    lblLoginError.Text = "Dit account is geblokkeerd. Neem contact op met een beheerder.";
                    return;
                }
                StartSession(Convert.ToInt32(row["id"]), Convert.ToInt32(row["role_id"]), Convert.ToString(row["name"]) ?? user);
            }
            catch (Exception ex)
            {
                lblLoginError.Text = "Geen verbinding met de schatkamer (database): " + ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // ---------- Register ----------

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            lblRegisterError.Text = "";
            string username = txtRegUser.Text.Trim();
            string email = txtRegEmail.Text.Trim();
            string password = txtRegPass.Text;

            string? problem = ValidateRegistration(username, email, password, txtRegConfirm.Text);
            if (problem != null)
            {
                lblRegisterError.Text = problem;
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                var parameters = new Dictionary<string, object>
                {
                    { "@username", username },
                    { "@email", email },
                };

                if (Convert.ToInt32(DBHelper.getScalar("SELECT COUNT(*) FROM `user` WHERE name = @username", parameters)) > 0)
                {
                    lblRegisterError.Text = "Die gebruikersnaam is al geclaimd door een andere schatjager.";
                    return;
                }
                if (Convert.ToInt32(DBHelper.getScalar("SELECT COUNT(*) FROM `user` WHERE email = @email", parameters)) > 0)
                {
                    lblRegisterError.Text = "Er bestaat al een account met dit e-mailadres.";
                    return;
                }

                parameters.Add("@password", AuthHelper.HashPassword(password));
                parameters.Add("@role", AuthHelper.RolePlayer);
                parameters.Add("@status", AuthHelper.StatusActive);
                int newId = DBHelper.RunInsertReturnId(
                    "INSERT INTO `user` (role_id, name, email, password, status) VALUES (@role, @username, @email, @password, @status)",
                    parameters);

                StartSession(newId, AuthHelper.RolePlayer, username);
            }
            catch (Exception ex)
            {
                lblRegisterError.Text = "Geen verbinding met de schatkamer (database): " + ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private static string? ValidateRegistration(string username, string email, string password, string confirm)
        {
            if (username.Length < 3)
                return "Kies een gebruikersnaam van minstens 3 tekens.";
            if (!IsValidEmail(email))
                return "Vul een geldig e-mailadres in.";
            if (password.Length < 6)
                return "Je wachtwoord moet minstens 6 tekens lang zijn.";
            if (password != confirm)
                return "De wachtwoorden komen niet overeen.";
            return null;
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                return new MailAddress(email).Address == email && email.Contains('.');
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // ---------- Session ----------

        private void StartSession(int userId, int roleId, string username)
        {
            DBHelper.loggedinuserid = userId;
            AuthHelper.loggedinroleid = roleId;
            AuthHelper.loggedinusername = username;

            Hide();
            var main = new frmMain();
            main.FormClosed += (_, _) => Close();
            main.Show();
        }

        // ---------- Drawing ----------

        private void inputPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;
            bool focused = panel.ContainsFocus;
            using var pen = new Pen(focused ? Gold : InputLine, 2);
            e.Graphics.DrawLine(pen, 0, panel.Height - 1, panel.Width, panel.Height - 1);
        }

        private void pnlMap_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(26, 20, 16));

            // The map is designed on a 420 x 600 canvas; scale it to the panel (DPI-safe).
            const float designWidth = 420f, designHeight = 600f;
            g.ScaleTransform(pnlMap.Width / designWidth, pnlMap.Height / designHeight);

            DrawParchment(g, new Rectangle(28, 28, (int)designWidth - 56, (int)designHeight - 56));
            DrawWaves(g);
            DrawIslands(g);
            DrawTrail(g);
            DrawTreasure(g, new Point(252, 398));
            DrawCompass(g, new Point(318, 128), 42);

            using var captionFont = new Font("Georgia", 13F, FontStyle.Italic);
            using var ink = new SolidBrush(Color.FromArgb(96, 66, 36));
            var format = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("Kaart van de Verloren Kust", captionFont, ink, new RectangleF(28, 532, designWidth - 56, 30), format);
        }

        private static void DrawParchment(Graphics g, Rectangle area)
        {
            // Rough, torn edge: walk around the rectangle with a fixed jitter.
            var random = new Random(7);
            var points = new List<PointF>();
            const int step = 24;
            for (int x = area.Left; x < area.Right; x += step) points.Add(new PointF(x, area.Top + random.Next(-5, 6)));
            for (int y = area.Top; y < area.Bottom; y += step) points.Add(new PointF(area.Right + random.Next(-5, 6), y));
            for (int x = area.Right; x > area.Left; x -= step) points.Add(new PointF(x, area.Bottom + random.Next(-5, 6)));
            for (int y = area.Bottom; y > area.Top; y -= step) points.Add(new PointF(area.Left + random.Next(-5, 6), y));

            using var path = new GraphicsPath();
            path.AddPolygon(points.ToArray());

            // Light center fading into burnt edges.
            using (var brush = new PathGradientBrush(path))
            {
                brush.CenterColor = Color.FromArgb(246, 233, 196);
                brush.SurroundColors = new[] { Color.FromArgb(196, 160, 104) };
                brush.FocusScales = new PointF(0.72f, 0.8f);
                g.FillPath(brush, path);
            }
            using (var edge = new Pen(Color.FromArgb(120, 82, 44), 2))
            {
                g.DrawPath(edge, path);
            }

            // A few old stains.
            using var stain = new SolidBrush(Color.FromArgb(28, 140, 100, 50));
            g.FillEllipse(stain, 260, 470, 90, 50);
            g.FillEllipse(stain, 60, 250, 60, 40);
            g.FillEllipse(stain, 300, 220, 40, 30);
        }

        private static void DrawWaves(Graphics g)
        {
            using var pen = new Pen(Color.FromArgb(130, 104, 70), 1.6f);
            Point[] spots = { new(80, 300), new(330, 240), new(210, 210), new(320, 500), new(230, 520), new(60, 390), new(110, 80), new(200, 120) };
            foreach (Point p in spots)
            {
                g.DrawArc(pen, p.X, p.Y, 12, 8, 180, 180);
                g.DrawArc(pen, p.X + 12, p.Y, 12, 8, 0, 180);
                g.DrawArc(pen, p.X + 24, p.Y, 12, 8, 180, 180);
            }
        }

        private static void DrawIslands(Graphics g)
        {
            using var land = new SolidBrush(Color.FromArgb(214, 190, 132));
            using var coast = new Pen(Color.FromArgb(110, 78, 42), 2.2f);
            using var shallow = new Pen(Color.FromArgb(70, 110, 78, 42), 1f) { DashStyle = DashStyle.Dot };

            PointF[] bigIsland = { new(150, 330), new(232, 296), new(312, 328), new(334, 402), new(292, 472), new(200, 484), new(138, 432) };
            PointF[] smallIsland = { new(70, 150), new(130, 124), new(168, 158), new(132, 204), new(82, 196) };

            foreach (PointF[] island in new[] { bigIsland, smallIsland })
            {
                // Dotted shallow-water ring around the coast.
                PointF center = new(island.Average(p => p.X), island.Average(p => p.Y));
                PointF[] ring = island.Select(p => new PointF(center.X + (p.X - center.X) * 1.12f, center.Y + (p.Y - center.Y) * 1.12f)).ToArray();
                g.DrawClosedCurve(shallow, ring, 0.5f, FillMode.Alternate);

                g.FillClosedCurve(land, island, FillMode.Alternate, 0.5f);
                g.DrawClosedCurve(coast, island, 0.5f, FillMode.Alternate);
            }

            // Mountains and a palm on the big island.
            using var ink = new Pen(Color.FromArgb(110, 78, 42), 1.8f);
            foreach (int x in new[] { 190, 214, 240 })
            {
                int y = x == 214 ? 336 : 344;
                g.DrawLines(ink, new PointF[] { new(x - 12, y + 14), new(x, y - 4), new(x + 12, y + 14) });
            }
            g.DrawBezier(ink, 176, 452, 178, 440, 182, 430, 186, 420);
            g.DrawArc(ink, 172, 414, 14, 10, 180, 120);
            g.DrawArc(ink, 186, 414, 14, 10, 240, 120);
        }

        private static void DrawTrail(Graphics g)
        {
            using var pen = new Pen(Color.FromArgb(168, 48, 34), 2.6f) { DashPattern = new[] { 2.2f, 1.8f } };
            PointF[] trail = { new(64, 500), new(96, 470), new(92, 420), new(150, 404), new(204, 420), new(238, 402) };
            g.DrawCurve(pen, trail, 0.6f);

            // A tiny ship where the trail starts.
            using var hull = new SolidBrush(Color.FromArgb(96, 66, 36));
            g.FillPolygon(hull, new PointF[] { new(44, 508), new(84, 508), new(76, 518), new(52, 518) });
            using var mast = new Pen(Color.FromArgb(96, 66, 36), 1.6f);
            g.DrawLine(mast, 64, 508, 64, 486);
            g.FillPolygon(Brushes.White, new PointF[] { new(65, 488), new(78, 504), new(65, 504) });
            g.DrawPolygon(mast, new PointF[] { new(65, 488), new(78, 504), new(65, 504) });
        }

        private static void DrawTreasure(Graphics g, Point at)
        {
            // Gold coins scattered near the X.
            using var coin = new SolidBrush(Color.FromArgb(226, 186, 60));
            using var coinEdge = new Pen(Color.FromArgb(150, 110, 30), 1.2f);
            foreach (Point c in new[] { new Point(at.X + 18, at.Y + 12), new Point(at.X + 28, at.Y + 4), new Point(at.X + 24, at.Y + 20) })
            {
                g.FillEllipse(coin, c.X, c.Y, 10, 10);
                g.DrawEllipse(coinEdge, c.X, c.Y, 10, 10);
            }

            using var x = new Pen(Color.FromArgb(178, 36, 28), 5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(x, at.X - 11, at.Y - 11, at.X + 11, at.Y + 11);
            g.DrawLine(x, at.X - 11, at.Y + 11, at.X + 11, at.Y - 11);
        }

        private static void DrawCompass(Graphics g, Point c, int r)
        {
            using var ring = new Pen(Color.FromArgb(110, 78, 42), 1.6f);
            g.DrawEllipse(ring, c.X - r, c.Y - r, r * 2, r * 2);
            g.DrawEllipse(ring, c.X - r + 6, c.Y - r + 6, (r - 6) * 2, (r - 6) * 2);

            using var dark = new SolidBrush(Color.FromArgb(110, 78, 42));
            using var light = new SolidBrush(Color.FromArgb(226, 196, 120));
            float w = r * 0.22f;

            // Diagonal points (small), then the main four (large), each half light / half dark.
            for (int i = 0; i < 8; i++)
            {
                double angle = i * Math.PI / 4 - Math.PI / 2;
                float len = i % 2 == 0 ? r - 2 : r * 0.55f;
                float width = i % 2 == 0 ? w : w * 0.7f;
                PointF tip = new(c.X + (float)Math.Cos(angle) * len, c.Y + (float)Math.Sin(angle) * len);
                PointF left = new(c.X + (float)Math.Cos(angle - Math.PI / 2) * width, c.Y + (float)Math.Sin(angle - Math.PI / 2) * width);
                PointF right = new(c.X + (float)Math.Cos(angle + Math.PI / 2) * width, c.Y + (float)Math.Sin(angle + Math.PI / 2) * width);
                g.FillPolygon(light, new[] { tip, left, c });
                g.FillPolygon(dark, new[] { tip, right, c });
            }

            using var font = new Font("Georgia", 11F, FontStyle.Bold);
            var format = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("N", font, dark, new RectangleF(c.X - 15, c.Y - r - 22, 30, 20), format);
        }
    }
}
