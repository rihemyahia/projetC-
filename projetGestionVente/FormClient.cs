using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;
using Model;

namespace projetGestionVente
{
    public class FormClient : Form
    {
        // ---------- Palette (identical to the rest of the app) ----------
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

        private const int Radius = 24;
        private const string IconFont = "Segoe MDL2 Assets";

        // ---------- Controls ----------
        private Guna2DataGridView dgvClients = null!;
        private Guna2TextBox txtNom = null!, txtTelephone = null!, txtAdresse = null!;
        private Guna2Button btnAjouter = null!, btnModifier = null!, btnSupprimer = null!, btnVider = null!;
        private Guna2Panel pnlMode = null!;
        private Label lblMode = null!;
        private int? selectedClientId = null;

        private readonly ClientController controller = new ClientController();

        public FormClient()
        {
            Text = "Gestion des Clients";
            Size = new Size(1320, 800);
            MinimumSize = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = PageBack;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            BuildHeader();
            BuildGridCard();
            BuildFormCard();

            LoadData();
            SetMode(false);
        }

        // =====================================================
        //  HEADER (floating rounded card)
        // =====================================================
        private void BuildHeader()
        {
            var headerHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 112,
                BackColor = PageBack,
                Padding = new Padding(28, 16, 28, 20)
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
                Location = new Point(24, 16),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BackColor = Card
            };
            chip.Controls.Add(new Label
            {
                Text = "\uE716", // people MDL2 glyph
                Font = new Font(IconFont, 13f),
                ForeColor = Blue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Gestion des Clients",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(80, 14),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Gérez vos clients : coordonnées et informations de contact",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(82, 50),
                AutoSize = true
            });

            Controls.Add(headerHost);
        }

        // =====================================================
        //  GRID CARD (left)
        // =====================================================
        private void BuildGridCard()
        {
            var card = new Guna2Panel
            {
                Location = new Point(28, 262),
                Size = new Size(760, 480),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Padding = new Padding(14, 16, 14, 16)
            };
            Controls.Add(card);

            card.Controls.Add(new Label
            {
                Text = "Liste des clients",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(16, 16),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            dgvClients = new Guna2DataGridView
            {
                Location = new Point(14, 50),
                Size = new Size(card.Width - 28, card.Height - 64),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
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
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                GridColor = Card,
                Cursor = Cursors.Hand
            };
            dgvClients.RowTemplate.Height = 46;

            dgvClients.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvClients.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvClients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8f);
            dgvClients.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            dgvClients.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            dgvClients.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvClients.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvClients.DefaultCellStyle.ForeColor = Ink;
            dgvClients.DefaultCellStyle.BackColor = Card;
            dgvClients.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvClients.DefaultCellStyle.SelectionForeColor = Ink;
            dgvClients.DefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvClients.CellClick += DgvClients_CellClick;
            dgvClients.DataBindingComplete += (s, e) => StyleColumns();

            dgvClients.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
                using (var pen = new Pen(RowLine))
                    e.Graphics!.DrawLine(pen, e.CellBounds.X, e.CellBounds.Bottom - 1,
                        e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
            };

            dgvClients.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvClients.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowHover;
            };
            dgvClients.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvClients.Rows.Count)
                    dgvClients.Rows[e.RowIndex].DefaultCellStyle.BackColor = Card;
            };

            card.Controls.Add(dgvClients);
        }

        // =====================================================
        //  FORM CARD (right)
        // =====================================================
        private void BuildFormCard()
        {
            var card = new Guna2Panel
            {
                Location = new Point(812, 262),
                Size = new Size(480, 480),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Padding = new Padding(24, 20, 24, 20)
            };
            Controls.Add(card);

            int x = 24, w = 432, y = 20;

            card.Controls.Add(new Label
            {
                Text = "Détails du client",
                Font = new Font("Segoe UI Semibold", 11.5f),
                ForeColor = Ink,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            pnlMode = new Guna2Panel
            {
                Size = new Size(112, 24),
                Location = new Point(w - 112 + x - 24, y),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 12,
                FillColor = SoftGrey,
                BackColor = Card
            };

            lblMode = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Semibold", 8f),
                BackColor = Color.Transparent,
                ForeColor = Muted
            };
            pnlMode.Controls.Add(lblMode);
            card.Controls.Add(pnlMode);

            y += 44;
            card.Controls.Add(FieldLabel("NOM / SOCIÉTÉ", x, y));
            txtNom = FieldBox(x, y + 20, w, "Nom du client");
            card.Controls.Add(txtNom);

            y += 72;
            card.Controls.Add(FieldLabel("TÉLÉPHONE", x, y));
            txtTelephone = FieldBox(x, y + 20, w, "Ex : 20123456");
            card.Controls.Add(txtTelephone);

            y += 72;
            card.Controls.Add(FieldLabel("ADRESSE", x, y));
            txtAdresse = FieldBox(x, y + 20, w, "Adresse du client");
            card.Controls.Add(txtAdresse);

            // Separator
            y += 80;
            card.Controls.Add(new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, 1),
                BackColor = SideBorder
            });

            // Buttons
            y += 18;
            int bw = (w - 12) / 2;

            btnAjouter = ActionButton("＋  Ajouter", Blue, Color.White, Color.Empty, BlueHover,
                new Point(x, y), new Size(bw, 44));
            btnAjouter.Click += BtnAjouter_Click;

            btnModifier = ActionButton("✎  Modifier", SoftGrey, Ink, CardBorder, RowHover,
                new Point(x + bw + 12, y), new Size(bw, 44));
            btnModifier.Click += BtnModifier_Click;

            y += 54;

            btnSupprimer = ActionButton("🗑  Supprimer", Color.Transparent, Danger,
                Color.FromArgb(220, 200, 204), DangerSoft,
                new Point(x, y), new Size(bw, 44));
            btnSupprimer.Click += BtnSupprimer_Click;

            btnVider = ActionButton("↺  Vider", Color.Transparent, Blue,
                Color.FromArgb(200, 212, 228), SoftGrey,
                new Point(x + bw + 12, y), new Size(bw, 44));
            btnVider.Click += (s, e) => ClearFields();

            card.Controls.AddRange(new Control[] { btnAjouter, btnModifier, btnSupprimer, btnVider });
        }

        private Label FieldLabel(string text, int x, int y) => new Label
        {
            Text = text,
            Location = new Point(x, y),
            ForeColor = Muted,
            Font = new Font("Segoe UI Semibold", 7.5f),
            AutoSize = true,
            BackColor = Color.Transparent
        };

        private Guna2TextBox FieldBox(int x, int y, int width, string placeholder)
        {
            var tb = new Guna2TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 42),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                BackColor = Card,
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10f),
                PlaceholderText = placeholder,
                PlaceholderForeColor = Muted,
                TextOffset = new Point(8, 0)
            };

            tb.HoverState.BorderColor = Color.FromArgb(190, 204, 223);
            tb.FocusedState.BorderColor = Blue;
            tb.FocusedState.FillColor = Color.White;
            tb.DisabledState.FillColor = SoftGrey;
            tb.DisabledState.ForeColor = Muted;
            tb.DisabledState.BorderColor = SideBorder;

            return tb;
        }

        private Guna2Button ActionButton(string text, Color fill, Color fore, Color border, Color hover, Point loc, Size size)
        {
            var b = new Guna2Button
            {
                Text = text,
                Location = loc,
                Size = size,
                BorderRadius = size.Height / 2,
                FillColor = fill,
                ForeColor = fore,
                Font = new Font("Segoe UI Semibold", 9.5f),
                Cursor = Cursors.Hand,
                Animated = true
            };

            if (border != Color.Empty)
            {
                b.BorderColor = border;
                b.BorderThickness = 1;
            }

            b.HoverState.FillColor = hover;

            b.DisabledState.FillColor = SoftGrey;
            b.DisabledState.ForeColor = Muted;
            b.DisabledState.BorderColor = SideBorder;

            return b;
        }

        // =====================================================
        //  DATA / GRID
        // =====================================================
        private void LoadData()
        {
            dgvClients.DataSource = null;
            dgvClients.DataSource = controller.GetAll();
        }

        private void StyleColumns()
        {
            void Setup(string name, string header, DataGridViewContentAlignment align, float weight = 1f)
            {
                if (!dgvClients.Columns.Contains(name)) return;
                var c = dgvClients.Columns[name];
                c.HeaderText = header.ToUpperInvariant();
                c.FillWeight = weight * 100;
                c.DefaultCellStyle.Alignment = align;
                c.HeaderCell.Style.Alignment = align;
            }

            Setup("Id", "ID", DataGridViewContentAlignment.MiddleCenter, 0.5f);
            Setup("Nom", "Nom / Société", DataGridViewContentAlignment.MiddleLeft, 1.7f);
            Setup("Telephone", "Téléphone", DataGridViewContentAlignment.MiddleCenter, 1f);
            Setup("Adresse", "Adresse", DataGridViewContentAlignment.MiddleLeft, 1.8f);
        }

        // =====================================================
        //  FORM STATE
        // =====================================================
        private void SetMode(bool editing)
        {
            btnAjouter.Enabled = !editing;
            btnModifier.Enabled = editing;
            btnSupprimer.Enabled = editing;

            lblMode.Text = editing ? "MODIFICATION" : "NOUVEAU";
            lblMode.ForeColor = editing ? Blue : Muted;
            pnlMode.FillColor = editing ? Color.White : SoftGrey;
        }

        private void ClearFields()
        {
            txtNom.Clear();
            txtTelephone.Clear();
            txtAdresse.Clear();
            selectedClientId = null;
            dgvClients.ClearSelection();
            SetMode(false);
            txtNom.Focus();
        }

        private void DgvClients_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClients.Rows[e.RowIndex];
                selectedClientId = (int)row.Cells["Id"].Value;
                txtNom.Text = row.Cells["Nom"].Value?.ToString() ?? string.Empty;
                txtTelephone.Text = row.Cells["Telephone"].Value?.ToString() ?? string.Empty;
                txtAdresse.Text = row.Cells["Adresse"].Value?.ToString() ?? string.Empty;

                SetMode(true);
            }
        }

        // =====================================================
        //  ACTIONS (logic unchanged)
        // =====================================================
        private static void Warn(string msg) =>
            MessageBox.Show(msg, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Info(string msg) =>
            MessageBox.Show(msg, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void BtnAjouter_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                Warn("Le nom est obligatoire.");
                return;
            }

            try
            {
                Client c = new Client
                {
                    Nom = txtNom.Text.Trim(),
                    Telephone = txtTelephone.Text.Trim(),
                    Adresse = txtAdresse.Text.Trim()
                };
                controller.Ajouter(c);
                LoadData();
                ClearFields();
                Info("Client ajouté !");
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message); }
        }

        private void BtnModifier_Click(object? sender, EventArgs e)
        {
            if (selectedClientId == null)
            {
                Warn("Veuillez sélectionner un client dans la liste.");
                return;
            }

            try
            {
                Client c = new Client
                {
                    Id = selectedClientId.Value,
                    Nom = txtNom.Text.Trim(),
                    Telephone = txtTelephone.Text.Trim(),
                    Adresse = txtAdresse.Text.Trim()
                };
                controller.Update(c);
                LoadData();
                ClearFields();
                Info("Client modifié !");
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message); }
        }

        private void BtnSupprimer_Click(object? sender, EventArgs e)
        {
            if (selectedClientId == null)
            {
                Warn("Veuillez sélectionner un client.");
                return;
            }

            var confirm = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce client ?\n(Ses anciennes factures seront conservées)",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    controller.Delete(selectedClientId.Value);
                    LoadData();
                    ClearFields();
                    Info("Client supprimé !");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        Connexion.IsForeignKeyViolation(ex)
                            ? "Impossible de supprimer ce client car il est utilisé dans une autre table."
                            : "Impossible de supprimer ce client.",
                        "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
