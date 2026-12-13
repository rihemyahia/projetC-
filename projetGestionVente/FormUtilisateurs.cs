using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Model;
using projetGestionVente.Controller;

namespace projetGestionVente
{
    public class FormUtilisateurs : Form
    {
        // ---------- Palette (same as FormMouvementsStock) ----------
        private static readonly Color PageBack = Color.FromArgb(250, 251, 253);
        private static readonly Color SoftGrey = Color.FromArgb(242, 245, 249);

        private static readonly Color Blue = Color.FromArgb(65, 85, 115);
        private static readonly Color BlueHover = Color.FromArgb(79, 101, 133);

        private static readonly Color SideBorder = Color.FromArgb(230, 234, 240);
        private static readonly Color Card = Color.White;
        private static readonly Color CardBorder = Color.FromArgb(230, 234, 240);

        private static readonly Color Ink = Color.FromArgb(38, 49, 65);
        private static readonly Color Muted = Color.FromArgb(133, 144, 159);

        private static readonly Color RowHover = Color.FromArgb(248, 250, 253);
        private static readonly Color RowSelected = Color.FromArgb(238, 242, 248);
        private static readonly Color RowLine = Color.FromArgb(240, 243, 247);

        private static readonly Color Danger = Color.FromArgb(160, 62, 72);
        private static readonly Color DangerSoft = Color.FromArgb(246, 231, 233);
        private static readonly Color DangerSoftHover = Color.FromArgb(240, 220, 223);

        private const int Radius = 24;
        private const int TableRadius = 18;
        private const int FieldGap = 20;
        private const string IconFont = "Segoe MDL2 Assets";

        // ---------- Controller ----------
        private readonly UtilisateurController ctrl = new UtilisateurController();

        // ---------- Controls ----------
        private Panel area = null!;
        private Guna2Panel formCard = null!;
        private Guna2Panel historyCard = null!;
        private Guna2Panel tableContainer = null!;

        private Label lblUsername = null!;
        private Label lblPassword = null!;
        private Label lblRole = null!;
        private Label lblCount = null!;

        private Guna2DataGridView dgvUsers = null!;
        private Guna2TextBox txtUsername = null!;
        private Guna2TextBox txtPassword = null!;
        private Guna2ComboBox cmbRole = null!;

        private Guna2Button btnAjouter = null!;
        private Guna2Button btnModifier = null!;
        private Guna2Button btnSupprimer = null!;
        private Guna2Button btnVider = null!;

        private int selectedId = 0;
        private Role? selectedUserRole = null;

        public FormUtilisateurs()
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show(
                    "Accès réservé à l'administrateur.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                // Closing inside the constructor is unreliable;
                // close as soon as the form loads instead.
                Load += (s, e) => Close();
                return;
            }

            Text = "Gestion des utilisateurs";
            Size = new Size(1180, 760);
            MinimumSize = new Size(960, 640);
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.CenterScreen;

            BackColor = PageBack;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            BuildHeader();
            BuildMainLayout();

            Load += (s, e) => AjusterDisposition();

            ChargerUtilisateurs();
        }

        // =====================================================
        // HEADER
        // =====================================================
        private void BuildHeader()
        {
            var headerHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = PageBack,
                Padding = new Padding(24, 14, 24, 14)
            };

            var header = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack
            };

            headerHost.Controls.Add(header);

            var chip = new Guna2Panel
            {
                Size = new Size(44, 44),
                Location = new Point(22, 14),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BackColor = Card
            };

            chip.Controls.Add(new Label
            {
                Text = "\uE716", // People
                Font = new Font(IconFont, 15f),
                ForeColor = Blue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Gestion des utilisateurs",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 16f),
                Location = new Point(78, 10),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Gérez les comptes et les rôles de l'application",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(80, 44),
                AutoSize = true
            });

            Controls.Add(headerHost);
        }

        // =====================================================
        // MAIN LAYOUT
        // =====================================================
        private void BuildMainLayout()
        {
            area = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = PageBack,
                Padding = new Padding(24, 4, 24, 20)
            };

            Controls.Add(area);
            area.BringToFront();

            BuildFormCard();
            BuildHistoryCard();

            area.Resize += (s, e) => AjusterDisposition();
        }

        // ---------- ACCOUNT FORM CARD ----------
        private void BuildFormCard()
        {
            formCard = new Guna2Panel
            {
                Location = new Point(24, 4),
                Size = new Size(1000, 186),
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack
            };

            area.Controls.Add(formCard);

            formCard.Controls.Add(new Label
            {
                Text = "Informations du compte",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(20, 16),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            lblUsername = FieldLabel("NOM D'UTILISATEUR", 20, 52);
            lblPassword = FieldLabel("MOT DE PASSE", 340, 52);
            lblRole = FieldLabel("RÔLE", 660, 52);

            formCard.Controls.Add(lblUsername);
            formCard.Controls.Add(lblPassword);
            formCard.Controls.Add(lblRole);

            txtUsername = InputBox(new Point(20, 72), "Ex : Jean Dupont");
            formCard.Controls.Add(txtUsername);

            txtPassword = InputBox(new Point(340, 72), "••••••••");
            txtPassword.PasswordChar = '●';
            formCard.Controls.Add(txtPassword);

            cmbRole = new Guna2ComboBox
            {
                Location = new Point(660, 72),
                Size = new Size(300, 40),
                BorderRadius = 14,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                BackColor = Card,
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Admin cannot create another admin: only assignable roles
            cmbRole.DataSource = Role.Assignable;
            cmbRole.DisplayMember = "DisplayName";
            cmbRole.ValueMember = "Code";
            formCard.Controls.Add(cmbRole);

            // ---------- ACTION BUTTONS ----------
            btnAjouter = ActionButton(
                "+  Ajouter", Blue, Color.White, Color.Empty, BlueHover,
                new Point(20, 128), new Size(130, 40));

            btnModifier = ActionButton(
                "Modifier", SoftGrey, Ink, SideBorder, RowHover,
                new Point(162, 128), new Size(130, 40));

            btnSupprimer = ActionButton(
                "Supprimer", DangerSoft, Danger, Color.Empty, DangerSoftHover,
                new Point(304, 128), new Size(130, 40));

            btnVider = ActionButton(
                "Vider", Card, Muted, SideBorder, RowHover,
                new Point(446, 128), new Size(110, 40));

            btnAjouter.Click += BtnAjouter_Click;
            btnModifier.Click += BtnModifier_Click;
            btnSupprimer.Click += BtnSupprimer_Click;
            btnVider.Click += BtnVider_Click;

            formCard.Controls.Add(btnAjouter);
            formCard.Controls.Add(btnModifier);
            formCard.Controls.Add(btnSupprimer);
            formCard.Controls.Add(btnVider);
        }

        // ---------- USERS LIST CARD ----------
        private void BuildHistoryCard()
        {
            historyCard = new Guna2Panel
            {
                Location = new Point(24, 204),
                Size = new Size(1000, 400),
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack
            };

            area.Controls.Add(historyCard);

            historyCard.Controls.Add(new Label
            {
                Text = "Liste des utilisateurs",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(20, 16),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            lblCount = new Label
            {
                Text = "0 utilisateur",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Muted,
                Location = new Point(200, 19),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            historyCard.Controls.Add(lblCount);

            // ---------- ROUNDED TABLE CONTAINER ----------
            tableContainer = new Guna2Panel
            {
                Location = new Point(20, 54),
                Size = new Size(960, 320),
                BorderRadius = TableRadius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = Card,
                Padding = new Padding(1)
            };

            historyCard.Controls.Add(tableContainer);

            // ---------- DATAGRIDVIEW ----------
            dgvUsers = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,

                BackgroundColor = Card,
                BorderStyle = BorderStyle.None,

                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,

                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,

                CellBorderStyle = DataGridViewCellBorderStyle.None,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,

                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing,

                ColumnHeadersHeight = 44,
                EnableHeadersVisualStyles = false,
                GridColor = Card,
                Cursor = Cursors.Hand
            };

            dgvUsers.RowTemplate.Height = 46;

            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 8.5f);
            dgvUsers.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            dgvUsers.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            dgvUsers.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 6, 0);

            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvUsers.DefaultCellStyle.ForeColor = Ink;
            dgvUsers.DefaultCellStyle.BackColor = Card;
            dgvUsers.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvUsers.DefaultCellStyle.SelectionForeColor = Ink;
            dgvUsers.DefaultCellStyle.Padding = new Padding(10, 0, 6, 0);

            // Subtle row separators
            dgvUsers.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                e.Paint(e.ClipBounds, DataGridViewPaintParts.All);

                using (var pen = new Pen(RowLine))
                {
                    e.Graphics!.DrawLine(
                        pen,
                        e.CellBounds.X,
                        e.CellBounds.Bottom - 1,
                        e.CellBounds.Right,
                        e.CellBounds.Bottom - 1);
                }

                e.Handled = true;
            };

            // Clip the grid to rounded corners so it sits inside the card
            dgvUsers.SizeChanged += (s, e) =>
                AppliquerCoinsArrondis(dgvUsers, TableRadius - 1);

            dgvUsers.DataBindingComplete += (s, e) => ConfigurerColonnes();
            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;

            tableContainer.Controls.Add(dgvUsers);
        }

        // =====================================================
        // RESPONSIVE LAYOUT
        // =====================================================
        private void AjusterDisposition()
        {
            if (area == null || area.ClientSize.Width <= 0)
                return;

            int left = area.Padding.Left;
            int width = area.ClientSize.Width
                        - area.Padding.Left - area.Padding.Right;

            // Form card: three fields share the width equally
            formCard.Location = new Point(left, area.Padding.Top);
            formCard.Width = width;

            int fieldWidth = (width - 40 - 2 * FieldGap) / 3;
            int x1 = 20;
            int x2 = x1 + fieldWidth + FieldGap;
            int x3 = x2 + fieldWidth + FieldGap;

            lblUsername.Left = x1;
            lblPassword.Left = x2;
            lblRole.Left = x3;

            txtUsername.SetBounds(x1, 72, fieldWidth, 40);
            txtPassword.SetBounds(x2, 72, fieldWidth, 40);
            cmbRole.SetBounds(x3, 72, fieldWidth, 40);

            // List card fills the remaining space
            int top = formCard.Bottom + 14;
            historyCard.Location = new Point(left, top);
            historyCard.Size = new Size(
                width,
                Math.Max(260, area.ClientSize.Height - top - area.Padding.Bottom));

            tableContainer.Location = new Point(20, 54);
            tableContainer.Size = new Size(
                historyCard.Width - 40,
                historyCard.Height - 54 - 20);
        }

        private static void AppliquerCoinsArrondis(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            using (GraphicsPath path = CheminArrondi(
                       new Rectangle(0, 0, control.Width, control.Height),
                       radius))
            {
                Region? ancienne = control.Region;
                control.Region = new Region(path);
                ancienne?.Dispose();
            }
        }

        private static GraphicsPath CheminArrondi(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        // =====================================================
        // SHARED CONTROL BUILDERS
        // =====================================================
        private Label FieldLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                ForeColor = Muted,
                Font = new Font("Segoe UI Semibold", 7.5f),
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private Guna2TextBox InputBox(Point loc, string placeholder)
        {
            return new Guna2TextBox
            {
                Location = loc,
                Size = new Size(300, 40),
                BorderRadius = 14,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                BackColor = Card,
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10f),
                PlaceholderText = placeholder,
                PlaceholderForeColor = Muted
            };
        }

        private Guna2Button ActionButton(
            string text,
            Color fill,
            Color fore,
            Color border,
            Color hover,
            Point loc,
            Size size)
        {
            var button = new Guna2Button
            {
                Text = text,
                Location = loc,
                Size = size,
                BorderRadius = size.Height / 2,
                FillColor = fill,
                ForeColor = fore,
                BackColor = Card,
                Font = new Font("Segoe UI Semibold", 9.5f),
                Cursor = Cursors.Hand,
                Animated = true
            };

            if (border != Color.Empty)
            {
                button.BorderColor = border;
                button.BorderThickness = 1;
            }

            button.HoverState.FillColor = hover;
            button.DisabledState.FillColor = SoftGrey;
            button.DisabledState.ForeColor = Muted;
            button.DisabledState.BorderColor = SideBorder;

            return button;
        }

        // =====================================================
        // DATA GRID FORMATTING
        // =====================================================
        private void ConfigurerColonnes()
        {
            if (dgvUsers.Columns.Contains("Id"))
                dgvUsers.Columns["Id"].Visible = false;

            if (dgvUsers.Columns.Contains("Username"))
            {
                var col = dgvUsers.Columns["Username"];
                col.HeaderText = "NOM D'UTILISATEUR";
                col.FillWeight = 200;
                col.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            }

            if (dgvUsers.Columns.Contains("Role"))
            {
                var col = dgvUsers.Columns["Role"];
                col.HeaderText = "RÔLE";
                col.MinimumWidth = 110;
                col.FillWeight = 120;
                col.DefaultCellStyle.ForeColor = Blue;
            }
        }

        // =====================================================
        // DATA
        // =====================================================
        private void ChargerUtilisateurs()
        {
            dgvUsers.DataSource = ctrl.GetAllUsers();

            if (dgvUsers.Columns.Contains("Id"))
                dgvUsers.Columns["Id"].Visible = false;

            int n = dgvUsers.Rows.Count;
            lblCount.Text = n + (n > 1 ? " utilisateurs" : " utilisateur");
        }

        private void BtnAjouter_Click(object? sender, EventArgs e)
        {
            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un rôle.", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Role selectedRole = (Role)cmbRole.SelectedItem;

            if (!Role.IsAssignable(selectedRole))
            {
                MessageBox.Show("Vous ne pouvez pas créer un autre administrateur.", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ctrl.AjouterUtilisateur(txtUsername.Text.Trim(), txtPassword.Text, selectedRole);

                MessageBox.Show("Utilisateur ajouté avec succès.", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChargerUtilisateurs();
                ViderChamps();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnModifier_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur dans la liste.", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Role selectedRole;

            if (selectedUserRole != null && selectedUserRole.IsAdmin)
            {
                // An existing admin keeps the Admin role (name/password can still change)
                selectedRole = Role.Admin;
            }
            else
            {
                if (cmbRole.SelectedItem == null)
                {
                    MessageBox.Show("Veuillez sélectionner un rôle.", "Attention",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                selectedRole = (Role)cmbRole.SelectedItem;

                if (!Role.IsAssignable(selectedRole))
                {
                    MessageBox.Show("Vous ne pouvez pas promouvoir un utilisateur administrateur.", "Attention",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                ctrl.ModifierUtilisateur(selectedId, txtUsername.Text.Trim(), txtPassword.Text, selectedRole);

                MessageBox.Show("Utilisateur modifié avec succès.", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChargerUtilisateurs();
                ViderChamps();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSupprimer_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur dans la liste.", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment supprimer cet utilisateur ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                ctrl.SupprimerUtilisateur(selectedId, Session.CurrentUser!.Id);
                MessageBox.Show("Utilisateur supprimé avec succès.", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChargerUtilisateurs();
                ViderChamps();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Connexion.IsForeignKeyViolation(ex)
                        ? "Impossible de supprimer cet utilisateur car il est utilisé dans une autre table."
                        : ex.Message,
                    "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.CurrentRow.IsNewRow)
                return;

            selectedId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);
            txtUsername.Text = dgvUsers.CurrentRow.Cells["Username"].Value?.ToString();

            string? roleCode = dgvUsers.CurrentRow.Cells["Role"].Value?.ToString();
            Role? userRole = Role.FromCode(roleCode);
            selectedUserRole = userRole;

            if (userRole != null && userRole.IsAdmin)
            {
                // Admin is not in the list: lock the role field for admin accounts
                cmbRole.SelectedIndex = -1;
                cmbRole.Enabled = false;
            }
            else
            {
                cmbRole.Enabled = true;

                if (userRole != null)
                    cmbRole.SelectedItem = userRole;
                else
                    cmbRole.SelectedIndex = -1;
            }

            // Password is never loaded from the database.
            txtPassword.Clear();
        }

        private void BtnVider_Click(object? sender, EventArgs e)
        {
            ViderChamps();
        }

        private void ViderChamps()
        {
            selectedId = 0;
            selectedUserRole = null;
            cmbRole.Enabled = true;
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
            dgvUsers.ClearSelection();
        }
    }
}
