using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;
using Model;

namespace projetGestionVente
{
    public class FormLogin : Form
    {
        // ---------- Palette (neutral, muted) ----------
        private static readonly Color Ink = Color.FromArgb(32, 36, 42);
        private static readonly Color Muted = Color.FromArgb(120, 126, 136);
        private static readonly Color Line = Color.FromArgb(224, 226, 230);
        private static readonly Color Field = Color.FromArgb(250, 250, 251);
        private static readonly Color Accent = Color.FromArgb(44, 58, 74);      // deep slate
        private static readonly Color AccentHover = Color.FromArgb(30, 41, 54);
        private static readonly Color ErrorRed = Color.FromArgb(176, 52, 52);

        // Put your photo here (copy to output: "Copy if newer"), or change the path.
        private const string ImagePath = @"E:\2emeing\c#\projetGestionVente\Assets\login.jpg";
        private Guna2TextBox txtUsername = null!;
        private Guna2TextBox txtPassword = null!;
        private Guna2Button btnLogin = null!;
        private Label lblError = null!;
        private Label lblToggle = null!;

        public FormLogin()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 540);
            BackColor = Color.White;
            DoubleBuffered = true;
            new Guna2Elipse { TargetControl = this, BorderRadius = 8 };

            BuildImagePanel();
            BuildFormPanel();

            MouseDown += DragWindow;
            AcceptButton = btnLogin;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtUsername.Focus();
        }

        // =====================================================
        //  LEFT: photo
        // =====================================================
        private void BuildImagePanel()
        {
            var pic = new ImagePanel(ImagePath)
            {
                Location = new Point(0, 0),
                Size = new Size(430, 540)
            };
            pic.MouseDown += DragWindow;
            Controls.Add(pic);
        }

        // =====================================================
        //  RIGHT: form
        // =====================================================
        private void BuildFormPanel()
        {
            const int x = 490;
            const int w = 340;

            var close = new Label
            {
                Text = "✕",
                ForeColor = Muted,
                Font = new Font("Segoe UI", 11),
                Location = new Point(866, 12),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            close.Click += (s, e) => Application.Exit();
            close.MouseEnter += (s, e) => close.ForeColor = ErrorRed;
            close.MouseLeave += (s, e) => close.ForeColor = Muted;
            Controls.Add(close);

            Controls.Add(Lbl("Connexion", x - 3, 96, Ink, new Font("Segoe UI Semibold", 22)));
            Controls.Add(Lbl("Entrez vos identifiants pour continuer.", x, 144, Muted, new Font("Segoe UI", 9.5f)));

            Controls.Add(Lbl("Nom d'utilisateur", x, 200, Ink, new Font("Segoe UI", 9)));
            txtUsername = Input(new Point(x, 222));
            Controls.Add(txtUsername);

            Controls.Add(Lbl("Mot de passe", x, 282, Ink, new Font("Segoe UI", 9)));
            txtPassword = Input(new Point(x, 304));
            txtPassword.PasswordChar = '•';
            txtPassword.KeyUp += (s, e) => CapsHint();
            txtPassword.Enter += (s, e) => CapsHint();
            Controls.Add(txtPassword);

            lblToggle = new Label
            {
                Text = "Afficher",
                ForeColor = Muted,
                BackColor = Field,
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(x + w - 62, 316),
                Size = new Size(54, 18),
                TextAlign = ContentAlignment.MiddleRight,
                Cursor = Cursors.Hand
            };
            lblToggle.Click += (s, e) =>
            {
                bool hidden = txtPassword.PasswordChar != '\0';
                txtPassword.PasswordChar = hidden ? '\0' : '•';
                lblToggle.Text = hidden ? "Masquer" : "Afficher";
                txtPassword.Focus();
            };
            Controls.Add(lblToggle);
            lblToggle.BringToFront();

            lblError = new Label
            {
                ForeColor = ErrorRed,
                Font = new Font("Segoe UI", 9),
                Location = new Point(x, 366),
                Size = new Size(w, 20),
                AutoSize = false
            };
            Controls.Add(lblError);

            btnLogin = new Guna2Button
            {
                Text = "Se connecter",
                Location = new Point(x, 396),
                Size = new Size(w, 46),
                BorderRadius = 6,
                FillColor = Accent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10),
                Cursor = Cursors.Hand,
                Animated = true
            };
            btnLogin.HoverState.FillColor = AccentHover;
            btnLogin.Click += BtnLogin_Click;
            Controls.Add(btnLogin);

            var forgot = Lbl("Mot de passe oublié ?", x, 460, Muted, new Font("Segoe UI", 8.5f));
            forgot.Cursor = Cursors.Hand;
            forgot.MouseEnter += (s, e) => forgot.ForeColor = Ink;
            forgot.MouseLeave += (s, e) => forgot.ForeColor = Muted;
            forgot.Click += (s, e) => ShowMessage("Contactez l'administrateur pour réinitialiser votre mot de passe.", Muted);
            Controls.Add(forgot);

            txtUsername.TextChanged += (s, e) => lblError.Text = "";
            txtPassword.TextChanged += (s, e) => lblError.Text = "";
        }

        // =====================================================
        //  Helpers
        // =====================================================
        private static Label Lbl(string text, int x, int y, Color color, Font font) => new Label
        {
            Text = text,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = font,
            Location = new Point(x, y),
            AutoSize = true
        };

        private static Guna2TextBox Input(Point location)
        {
            var tb = new Guna2TextBox
            {
                Location = location,
                Size = new Size(340, 44),
                BorderRadius = 6,
                BorderThickness = 1,
                FillColor = Field,
                BorderColor = Line,
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10.5f),
                TextOffset = new Point(6, 0)
            };
            tb.FocusedState.BorderColor = Accent;
            tb.FocusedState.FillColor = Color.White;
            tb.HoverState.BorderColor = Color.FromArgb(170, 176, 186);
            return tb;
        }

        private void ShowMessage(string text, Color color)
        {
            lblError.ForeColor = color;
            lblError.Text = text;
        }

        private void CapsHint()
        {
            if (IsKeyLocked(Keys.CapsLock))
                ShowMessage("Verr. Maj activé", Muted);
        }

        private void SetBusy(bool busy)
        {
            btnLogin.Enabled = !busy;
            txtUsername.Enabled = !busy;
            txtPassword.Enabled = !busy;
            btnLogin.Text = busy ? "Connexion..." : "Se connecter";
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        // =====================================================
        //  Login
        // =====================================================
        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Veuillez remplir tous les champs.", ErrorRed);
                return;
            }

            SetBusy(true);
            try
            {
                var controller = new UtilisateurController();
                Utilisateur? user = await Task.Run(() => controller.Login(username, password));

                if (user != null)
                {
                    Session.CurrentUser = user;
                    Hide();
                    using (var mainMenu = new FormMain())
                        mainMenu.ShowDialog();
                    Close();
                    return;
                }

                SetBusy(false);
                txtPassword.Clear();
                txtPassword.Focus();
                ShowMessage("Nom d'utilisateur ou mot de passe incorrect.", ErrorRed);
            }
            catch (Exception ex)
            {
                SetBusy(false);
                ShowMessage("Erreur de connexion : " + ex.Message, ErrorRed);
            }
        }

        // =====================================================
        //  Window dragging
        // =====================================================
        private void DragWindow(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        [DllImport("user32.dll")] private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();

        // =====================================================
        //  Image panel: "cover" fit + subtle dark overlay + caption
        // =====================================================
        private sealed class ImagePanel : Panel
        {
            private readonly Image? img;

            public ImagePanel(string relativePath)
            {
                DoubleBuffered = true;
                BackColor = Color.FromArgb(48, 54, 62); // fallback if no image found

                string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
                if (File.Exists(full))
                {
                    // Load via stream so the file isn't locked
                    using var fs = new FileStream(full, FileMode.Open, FileAccess.Read);
                    img = Image.FromStream(fs);
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                if (img != null)
                {
                    // Scale to cover, centered
                    float scale = Math.Max((float)Width / img.Width, (float)Height / img.Height);
                    float w = img.Width * scale, h = img.Height * scale;
                    g.DrawImage(img, (Width - w) / 2f, (Height - h) / 2f, w, h);
                }

                // Gentle bottom fade so the caption stays readable
                using (var fade = new LinearGradientBrush(
                    new Rectangle(0, Height - 200, Width, 200),
                    Color.FromArgb(0, 0, 0, 0), Color.FromArgb(170, 12, 14, 18), 90f))
                    g.FillRectangle(fade, 0, Height - 200, Width, 200);

                using var white = new SolidBrush(Color.White);
                using var soft = new SolidBrush(Color.FromArgb(215, 255, 255, 255));
                using var f1 = new Font("Segoe UI Semibold", 16);
                using var f2 = new Font("Segoe UI", 9.5f);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.DrawString("Gestion de Vente", f1, white, 36, Height - 84);
                g.DrawString("Ventes, stock, factures et clients au même endroit.", f2, soft, 37, Height - 50);
            }
        }
    }
}