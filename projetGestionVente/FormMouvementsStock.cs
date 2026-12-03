using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;

namespace projetGestionVente
{
    public class FormMouvementsStock : Form
    {
        // ---------- Palette (FormFacture) ----------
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

        private static readonly Color Success = Color.FromArgb(34, 150, 100);
        private static readonly Color SuccessSoft = Color.FromArgb(232, 245, 239);

        private static readonly Color Danger = Color.FromArgb(160, 62, 72);
        private static readonly Color DangerSoft = Color.FromArgb(246, 231, 233);

        private const int Radius = 24;
        private const int TableRadius = 18;
        private const int StatGap = 16;
        private const string IconFont = "Segoe MDL2 Assets";

        // ---------- Controls ----------
        private Guna2ComboBox cmbType = null!;
        private Guna2Button btnActualiser = null!;
        private Guna2DataGridView dgvMouvements = null!;
        private Guna2Panel tableContainer = null!;

        private Panel area = null!;
        private Panel statsPanel = null!;
        private Guna2Panel historyCard = null!;
        private readonly Guna2Panel[] statCards = new Guna2Panel[3];

        private Label lblTotal = null!;
        private Label lblEntrees = null!;
        private Label lblSorties = null!;

        private readonly MouvementStockController controller =
            new MouvementStockController();

        public FormMouvementsStock()
        {
            Text = "Mouvements du stock";

            // Smaller, centered window (no longer maximized)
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

            ChargerMouvements();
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
                Text = "\uE9D2",
                Font = new Font(IconFont, 15f),
                ForeColor = Blue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Mouvements du stock",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 16f),
                Location = new Point(78, 10),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Consultez l'historique des entrées et sorties de produits",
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

            // ---------- STATISTICS ----------
            statsPanel = new Panel
            {
                Location = new Point(24, 4),
                Size = new Size(1000, 90),
                BackColor = PageBack
            };

            area.Controls.Add(statsPanel);

            statCards[0] = CreerCarteStatistique(
                "Total mouvements", "0", Blue, SoftGrey, out lblTotal);
            statCards[1] = CreerCarteStatistique(
                "Entrées", "0", Success, SuccessSoft, out lblEntrees);
            statCards[2] = CreerCarteStatistique(
                "Sorties", "0", Danger, DangerSoft, out lblSorties);

            statsPanel.Controls.AddRange(statCards);

            // ---------- HISTORY CARD ----------
            historyCard = new Guna2Panel
            {
                Location = new Point(24, 110),
                Size = new Size(1000, 500),
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack
            };

            area.Controls.Add(historyCard);

            historyCard.Controls.Add(new Label
            {
                Text = "Historique des mouvements",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(20, 16),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            historyCard.Controls.Add(FieldLabel(
                "TYPE DE MOUVEMENT", 20, 52));

            // ---------- FILTER ----------
            cmbType = new Guna2ComboBox
            {
                Location = new Point(20, 72),
                Size = new Size(220, 40),
                BorderRadius = 14,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                BackColor = Card,
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbType.Items.AddRange(new object[]
            {
                "Tous",
                "Entree",
                "Sortie"
            });

            cmbType.SelectedIndex = 0;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;

            historyCard.Controls.Add(cmbType);

            // ---------- REFRESH BUTTON ----------
            btnActualiser = ActionButton(
                "↻  Actualiser",
                SoftGrey,
                Ink,
                SideBorder,
                RowHover,
                new Point(255, 72),
                new Size(145, 40));

            btnActualiser.Click += btnActualiser_Click;
            historyCard.Controls.Add(btnActualiser);

            // ---------- ROUNDED TABLE CONTAINER ----------
            tableContainer = new Guna2Panel
            {
                Location = new Point(20, 128),
                Size = new Size(960, 340),
                BorderRadius = TableRadius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = Card,
                Padding = new Padding(1)
            };

            historyCard.Controls.Add(tableContainer);

            // ---------- DATAGRIDVIEW ----------
            dgvMouvements = new Guna2DataGridView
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

            dgvMouvements.RowTemplate.Height = 46;

            dgvMouvements.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvMouvements.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvMouvements.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 8.5f);
            dgvMouvements.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                SoftGrey;
            dgvMouvements.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Muted;
            dgvMouvements.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 6, 0);

            dgvMouvements.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvMouvements.DefaultCellStyle.ForeColor = Ink;
            dgvMouvements.DefaultCellStyle.BackColor = Card;
            dgvMouvements.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvMouvements.DefaultCellStyle.SelectionForeColor = Ink;
            dgvMouvements.DefaultCellStyle.Padding = new Padding(10, 0, 6, 0);

            // Subtle row separators
            dgvMouvements.CellPainting += (s, e) =>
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
            dgvMouvements.SizeChanged += (s, e) =>
                AppliquerCoinsArrondis(dgvMouvements, TableRadius - 1);

            // Column formatting
            dgvMouvements.DataBindingComplete += (s, e) =>
            {
                ConfigurerColonnes();
                ColorerTypesMouvement();
            };

            tableContainer.Controls.Add(dgvMouvements);

            // ---------- RESPONSIVE RESIZE ----------
            area.Resize += (s, e) => AjusterDisposition();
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

            // Stats cards share the width equally
            statsPanel.Location = new Point(left, area.Padding.Top);
            statsPanel.Size = new Size(width, 90);

            int cardWidth = (width - 2 * StatGap) / 3;
            for (int i = 0; i < statCards.Length; i++)
            {
                statCards[i].Location = new Point(i * (cardWidth + StatGap), 0);
                statCards[i].Size = new Size(cardWidth, 86);
            }

            // History card fills the remaining space
            int top = statsPanel.Bottom + 14;
            historyCard.Location = new Point(left, top);
            historyCard.Size = new Size(
                width,
                Math.Max(320, area.ClientSize.Height - top - area.Padding.Bottom));

            // Rounded table inside the history card
            tableContainer.Location = new Point(20, 128);
            tableContainer.Size = new Size(
                historyCard.Width - 40,
                historyCard.Height - 128 - 20);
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
        // STATISTICS CARD
        // =====================================================
        private Guna2Panel CreerCarteStatistique(
            string titre,
            string valeur,
            Color couleur,
            Color fondIcone,
            out Label lblValeur)
        {
            var card = new Guna2Panel
            {
                Size = new Size(320, 86),
                BorderRadius = 18,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack
            };

            var iconPanel = new Guna2Panel
            {
                Location = new Point(15, 16),
                Size = new Size(54, 54),
                BorderRadius = 16,
                FillColor = fondIcone,
                BackColor = Card
            };

            iconPanel.Controls.Add(new Label
            {
                Text = titre == "Entrées" ? "\uE74A" :
                       titre == "Sorties" ? "\uE74B" : "\uE9D2",
                Font = new Font(IconFont, 17f),
                ForeColor = couleur,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            card.Controls.Add(iconPanel);

            card.Controls.Add(new Label
            {
                Text = titre,
                Location = new Point(84, 14),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9.5f),
                ForeColor = Muted,
                BackColor = Color.Transparent
            });

            lblValeur = new Label
            {
                Text = valeur,
                Location = new Point(83, 35),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 21f),
                ForeColor = Ink,
                BackColor = Color.Transparent
            };

            card.Controls.Add(lblValeur);

            return card;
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
            if (dgvMouvements.Columns.Contains("ProduitRef"))
            {
                var col = dgvMouvements.Columns["ProduitRef"];
                col.HeaderText = "RÉFÉRENCE";
                col.MinimumWidth = 100;
                col.FillWeight = 110;
                col.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            }

            if (dgvMouvements.Columns.Contains("Designation"))
            {
                var col = dgvMouvements.Columns["Designation"];
                col.HeaderText = "DÉSIGNATION";
                col.MinimumWidth = 150;
                col.FillWeight = 180;
            }

            if (dgvMouvements.Columns.Contains("TypeMouvement"))
            {
                var col = dgvMouvements.Columns["TypeMouvement"];
                col.HeaderText = "TYPE";
                col.MinimumWidth = 80;
                col.FillWeight = 85;
            }

            if (dgvMouvements.Columns.Contains("Quantite"))
            {
                var col = dgvMouvements.Columns["Quantite"];
                col.HeaderText = "QUANTITÉ";
                col.MinimumWidth = 80;
                col.FillWeight = 80;
                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                col.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvMouvements.Columns.Contains("PrixUnitaire"))
            {
                var col = dgvMouvements.Columns["PrixUnitaire"];
                col.HeaderText = "PRIX UNITAIRE";
                col.MinimumWidth = 100;
                col.FillWeight = 105;
                col.DefaultCellStyle.Format = "N2";
                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                col.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvMouvements.Columns.Contains("Utilisateur"))
            {
                var col = dgvMouvements.Columns["Utilisateur"];
                col.HeaderText = "UTILISATEUR";
                col.MinimumWidth = 100;
                col.FillWeight = 105;
            }

            if (dgvMouvements.Columns.Contains("DateMouvement"))
            {
                var col = dgvMouvements.Columns["DateMouvement"];
                col.HeaderText = "DATE";
                col.MinimumWidth = 130;
                col.FillWeight = 130;
                col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
        }

        private void ColorerTypesMouvement()
        {
            if (!dgvMouvements.Columns.Contains("TypeMouvement"))
                return;

            foreach (DataGridViewRow row in dgvMouvements.Rows)
            {
                string type = row.Cells["TypeMouvement"].Value?.ToString() ?? "";

                if (type == "Entree")
                {
                    row.Cells["TypeMouvement"].Style.ForeColor = Success;
                    row.Cells["TypeMouvement"].Style.Font =
                        new Font("Segoe UI Semibold", 9f);
                }
                else if (type == "Sortie")
                {
                    row.Cells["TypeMouvement"].Style.ForeColor = Danger;
                    row.Cells["TypeMouvement"].Style.Font =
                        new Font("Segoe UI Semibold", 9f);
                }
            }
        }

        // =====================================================
        // LOAD MOVEMENTS
        // =====================================================
        private void ChargerMouvements()
        {
            try
            {
                string type = cmbType.SelectedItem?.ToString() ?? "Tous";

                DataTable dt = controller.GetAllMouvements(type);
                dgvMouvements.DataSource = dt;

                // Statistics always use all movements
                DataTable tous = controller.GetAllMouvements("Tous");

                lblTotal.Text = tous.Rows.Count.ToString();

                int entrees = 0;
                int sorties = 0;

                foreach (DataRow row in tous.Rows)
                {
                    string mouvement = row["TypeMouvement"].ToString() ?? "";

                    if (mouvement == "Entree")
                        entrees++;
                    else if (mouvement == "Sortie")
                        sorties++;
                }

                lblEntrees.Text = entrees.ToString();
                lblSorties.Text = sorties.ToString();

                ColorerTypesMouvement();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Impossible de charger les mouvements : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ChargerMouvements();
        }

        private void btnActualiser_Click(object? sender, EventArgs e)
        {
            ChargerMouvements();
        }
    }
}