using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;
using Model;

namespace projetGestionVente
{
    public class FormFournisseurs : Form
    {
        // ---------- Palette (identical to the rest of the app) ----------
        private static readonly Color PageBack = Color.FromArgb(250, 251, 253);
        private static readonly Color SoftGrey = Color.FromArgb(242, 245, 249);

        private static readonly Color Blue = Color.FromArgb(65, 85, 115);
        private static readonly Color BlueHover = Color.FromArgb(79, 101, 133);

        private static readonly Color SideBg = Color.FromArgb(245, 247, 251);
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

        // Stat chip tints (same as FormProduits)
        private static readonly Color[] ChipBg =
        {
            Color.FromArgb(232, 238, 247),
            Color.FromArgb(230, 240, 243),
            Color.FromArgb(237, 235, 246),
            Color.FromArgb(246, 231, 233)
        };

        private static readonly Color[] ChipFg =
        {
            Color.FromArgb(83, 108, 148),
            Color.FromArgb(82, 127, 143),
            Color.FromArgb(112, 103, 151),
            Color.FromArgb(160, 62, 72)
        };

        // ---------- Controls ----------
        private Guna2DataGridView dgvFournisseurs = null!;
        private Guna2TextBox txtNom = null!, txtTelephone = null!, txtEmail = null!, txtSearch = null!;
        private Guna2Button btnAdd = null!, btnUpdate = null!, btnDelete = null!, btnClear = null!;
        private Guna2Panel pnlMode = null!;
        private Label lblMode = null!, lblCount = null!;
        private Label statTotal = null!, statActifs = null!;

        private int selectedId = -1;
        private readonly FournisseurController controller = new FournisseurController();

        public FormFournisseurs()
        {
            Text = "Gestion des Fournisseurs";
            Size = new Size(1320, 800);
            MinimumSize = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageBack;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            BuildHeader();
            BuildStats();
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
                Text = "\uE7B8", // building-like MDL2 glyph
                Font = new Font(IconFont, 13f),
                ForeColor = Blue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Catalogue Fournisseurs",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(80, 14),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Gérez vos partenaires, coordonnées et contacts",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(82, 50),
                AutoSize = true
            });

            Controls.Add(headerHost);
        }

        // =====================================================
        //  STATS (2 chips, same style as FormProduits)
        // =====================================================
        private void BuildStats()
        {
            var row = new Panel
            {
                Dock = DockStyle.Top,
                Height = 138,
                Padding = new Padding(28, 0, 28, 20),
                BackColor = PageBack
            };

            var tp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = PageBack
            };
            tp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            row.Controls.Add(tp);

            var c1 = MakeStatCard("Total Fournisseurs", "\uE7B8", 0, out statTotal);
            var c2 = MakeStatCard("Partenaires Actifs", "\uE73E", 1, out statActifs);

            c1.Margin = new Padding(0, 0, 20, 0);
            c2.Margin = new Padding(0, 0, 0, 0);

            tp.Controls.Add(c1, 0, 0);
            tp.Controls.Add(c2, 1, 0);

            Controls.Add(row);
        }

        private Control MakeStatCard(string title, string glyph, int index, out Label valueLabel)
        {
            var tile = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack
            };

            var chip = new Guna2Panel
            {
                Size = new Size(44, 44),
                Location = new Point(20, 18),
                BorderRadius = 16,
                FillColor = ChipBg[index],
                BackColor = Card
            };
            chip.Controls.Add(new Label
            {
                Text = glyph,
                Font = new Font(IconFont, 13f),
                ForeColor = ChipFg[index],
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            tile.Controls.Add(chip);

            tile.Controls.Add(new Label
            {
                Text = title,
                ForeColor = Muted,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(74, 31),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            valueLabel = new Label
            {
                Text = "0",
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 20f),
                Location = new Point(18, 70),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            tile.Controls.Add(valueLabel);

            return tile;
        }

        // =====================================================
        //  GRID CARD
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

            txtSearch = new Guna2TextBox
            {
                Location = new Point(16, 16),
                Size = new Size(360, 42),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                BackColor = Card,
                PlaceholderText = "🔍  Rechercher un fournisseur…",
                PlaceholderForeColor = Muted,
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10f),
                TextOffset = new Point(8, 0)
            };
            txtSearch.HoverState.BorderColor = Color.FromArgb(190, 204, 223);
            txtSearch.FocusedState.BorderColor = Blue;
            txtSearch.FocusedState.FillColor = Color.White;
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            card.Controls.Add(txtSearch);

            lblCount = new Label
            {
                AutoSize = false,
                Size = new Size(200, 42),
                Location = new Point(card.Width - 216, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Muted,
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.Transparent
            };
            card.Controls.Add(lblCount);

            dgvFournisseurs = new Guna2DataGridView
            {
                Location = new Point(14, 72),
                Size = new Size(card.Width - 28, card.Height - 86),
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
            dgvFournisseurs.RowTemplate.Height = 46;

            dgvFournisseurs.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8f);
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvFournisseurs.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvFournisseurs.DefaultCellStyle.ForeColor = Ink;
            dgvFournisseurs.DefaultCellStyle.BackColor = Card;
            dgvFournisseurs.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvFournisseurs.DefaultCellStyle.SelectionForeColor = Ink;
            dgvFournisseurs.DefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvFournisseurs.CellClick += DgvFournisseurs_CellClick;
            dgvFournisseurs.DataBindingComplete += (s, e) => StyleColumns();

            dgvFournisseurs.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
                using (var pen = new Pen(RowLine))
                    e.Graphics!.DrawLine(pen, e.CellBounds.X, e.CellBounds.Bottom - 1,
                        e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
            };

            dgvFournisseurs.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvFournisseurs.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowHover;
            };
            dgvFournisseurs.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvFournisseurs.Rows.Count)
                    dgvFournisseurs.Rows[e.RowIndex].DefaultCellStyle.BackColor = Card;
            };

            card.Controls.Add(dgvFournisseurs);
        }

        // =====================================================
        //  FORM CARD (right side)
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
                Text = "Détails du fournisseur",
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
            card.Controls.Add(FieldLabel("NOM", x, y));
            txtNom = FieldBox(x, y + 20, w, "Nom du fournisseur");
            card.Controls.Add(txtNom);

            y += 72;
            card.Controls.Add(FieldLabel("TÉLÉPHONE", x, y));
            txtTelephone = FieldBox(x, y + 20, w, "Ex : 20123456");
            card.Controls.Add(txtTelephone);

            y += 72;
            card.Controls.Add(FieldLabel("EMAIL", x, y));
            txtEmail = FieldBox(x, y + 20, w, "contact@fournisseur.com");
            card.Controls.Add(txtEmail);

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

            btnAdd = ActionButton("＋  Ajouter", Blue, Color.White, Color.Empty, BlueHover,
                new Point(x, y), new Size(bw, 44));
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = ActionButton("✎  Modifier", SoftGrey, Ink, CardBorder, RowHover,
                new Point(x + bw + 12, y), new Size(bw, 44));
            btnUpdate.Click += BtnUpdate_Click;

            y += 54;

            btnDelete = ActionButton("🗑  Supprimer", Color.Transparent, Danger,
                Color.FromArgb(220, 200, 204), DangerSoft,
                new Point(x, y), new Size(bw, 44));
            btnDelete.Click += BtnDelete_Click;

            btnClear = ActionButton("↺  Vider", Color.Transparent, Blue,
                Color.FromArgb(200, 212, 228), SoftGrey,
                new Point(x + bw + 12, y), new Size(bw, 44));
            btnClear.Click += (s, e) => ClearFields();

            card.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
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
            dgvFournisseurs.DataSource = controller.GetAll();
            ApplyFilter();
            RefreshStats();
        }

        private void StyleColumns()
        {
            void Setup(string name, string header, DataGridViewContentAlignment align, float weight = 1f)
            {
                if (!dgvFournisseurs.Columns.Contains(name)) return;
                var c = dgvFournisseurs.Columns[name];
                c.HeaderText = header.ToUpperInvariant();
                c.FillWeight = weight * 100;
                c.DefaultCellStyle.Alignment = align;
                c.HeaderCell.Style.Alignment = align;
            }

            Setup("Id", "ID", DataGridViewContentAlignment.MiddleCenter, 0.5f);
            Setup("Nom", "Nom", DataGridViewContentAlignment.MiddleLeft, 1.5f);
            Setup("Telephone", "Téléphone", DataGridViewContentAlignment.MiddleCenter, 1f);
            Setup("Email", "Email", DataGridViewContentAlignment.MiddleLeft, 1.5f);
        }

        private void ApplyFilter()
        {
            if (dgvFournisseurs == null) return;
            string q = txtSearch.Text.Trim();

            if (dgvFournisseurs.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = q.Length == 0
                    ? ""
                    : $"Convert(Nom,'System.String') LIKE '%{q.Replace("'", "''")}%' OR Convert(Telephone,'System.String') LIKE '%{q.Replace("'", "''")}%' OR Convert(Email,'System.String') LIKE '%{q.Replace("'", "''")}%'";
            }
            else
            {
                var cm = BindingContext?[dgvFournisseurs.DataSource] as CurrencyManager;
                cm?.SuspendBinding();
                foreach (DataGridViewRow r in dgvFournisseurs.Rows)
                {
                    string nom = r.Cells["Nom"].Value?.ToString() ?? "";
                    string tel = r.Cells["Telephone"].Value?.ToString() ?? "";
                    string email = r.Cells["Email"].Value?.ToString() ?? "";
                    r.Visible = q.Length == 0
                        || nom.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || tel.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || email.Contains(q, StringComparison.OrdinalIgnoreCase);
                }
                cm?.ResumeBinding();
            }

            int shown = 0;
            foreach (DataGridViewRow r in dgvFournisseurs.Rows) if (r.Visible) shown++;
            lblCount.Text = shown + " fournisseur" + (shown > 1 ? "s" : "");
        }

        private void RefreshStats()
        {
            int count = 0;
            foreach (DataGridViewRow r in dgvFournisseurs.Rows)
            {
                if (r.IsNewRow) continue;
                count++;
            }

            statTotal.Text = count.ToString("N0");
            statActifs.Text = count.ToString("N0");
        }

        // =====================================================
        //  FORM STATE
        // =====================================================
        private void SetMode(bool editing)
        {
            btnAdd.Enabled = !editing;
            btnUpdate.Enabled = editing;
            btnDelete.Enabled = editing;

            lblMode.Text = editing ? "MODIFICATION" : "NOUVEAU";
            lblMode.ForeColor = editing ? Blue : Muted;
            pnlMode.FillColor = editing ? Color.White : SoftGrey;
        }

        private void ClearFields()
        {
            selectedId = -1;
            txtNom.Clear();
            txtTelephone.Clear();
            txtEmail.Clear();
            dgvFournisseurs.ClearSelection();
            SetMode(false);
            txtNom.Focus();
        }

        private void DgvFournisseurs_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvFournisseurs.Rows[e.RowIndex];

            if (row.DataBoundItem is Fournisseur f)
            {
                selectedId = f.Id;
                txtNom.Text = f.Nom;
                txtTelephone.Text = f.Telephone;
                txtEmail.Text = f.Email;
            }
            else
            {
                selectedId = Convert.ToInt32(row.Cells["Id"].Value ?? -1);
                txtNom.Text = row.Cells["Nom"].Value?.ToString() ?? string.Empty;
                txtTelephone.Text = row.Cells["Telephone"].Value?.ToString() ?? string.Empty;
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? string.Empty;
            }

            SetMode(true);
        }

        // =====================================================
        //  ACTIONS (logic unchanged)
        // =====================================================
        private bool TryReadForm(out string nom, out string telephone, out string email)
        {
            nom = txtNom.Text.Trim();
            telephone = txtTelephone.Text.Trim();
            email = txtEmail.Text.Trim();

            if (nom.Length == 0)
            {
                Warn("Veuillez remplir au moins le nom du fournisseur.");
                txtNom.Focus();
                return false;
            }
            return true;
        }

        private static void Warn(string msg) =>
            MessageBox.Show(msg, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Info(string msg) =>
            MessageBox.Show(msg, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!TryReadForm(out string nom, out string telephone, out string email)) return;

                controller.Ajouter(new Fournisseur { Nom = nom, Telephone = telephone, Email = email });

                LoadData();
                ClearFields();
                Info("Fournisseur ajouté avec succès !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (selectedId == -1)
                {
                    Warn("Veuillez sélectionner un fournisseur à modifier.");
                    return;
                }
                if (!TryReadForm(out string nom, out string telephone, out string email)) return;

                controller.Modifier(new Fournisseur { Id = selectedId, Nom = nom, Telephone = telephone, Email = email });

                LoadData();
                ClearFields();
                Info("Fournisseur modifié avec succès !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                Warn("Veuillez sélectionner un fournisseur à supprimer.");
                return;
            }

            var confirm = MessageBox.Show("Voulez-vous vraiment supprimer ce fournisseur ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                controller.Supprimer(selectedId);

                LoadData();
                ClearFields();
                Info("Fournisseur supprimé avec succès !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Connexion.IsForeignKeyViolation(ex)
                        ? "Impossible de supprimer ce fournisseur car il est utilisé dans une autre table."
                        : "Impossible de supprimer ce fournisseur.",
                    "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
