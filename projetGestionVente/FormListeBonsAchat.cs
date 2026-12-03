using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;
using Model;

namespace projetGestionVente
{
    public partial class FormListeBonsAchat : Form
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

        private const int Radius = 24;
        private const string IconFont = "Segoe MDL2 Assets";

        // ---------- Controls ----------
        private Guna2DataGridView dgvBons = null!;
        private Guna2DataGridView dgvLignesDetail = null!;
        private Guna2TextBox txtSearch = null!;
        private Label lblCount = null!;

        private readonly BonAchatController controller = new BonAchatController();

        public FormListeBonsAchat()
        {
            Text = "Historique et Détails des Bons d'Achat";
            Size = new Size(1320, 800);
            MinimumSize = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageBack;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            BuildHeader();
            BuildMasterDetailLayout();
            LoadData();
        }

        // =====================================================
        //  HEADER (same floating rounded card as other forms)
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

            // Icon chip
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
                Text = "\uE8A5", // list/history MDL2 glyph
                Font = new Font(IconFont, 13f),
                ForeColor = Blue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Historique des Bons d'Achat",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(80, 14),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Cliquez sur un bon pour afficher ses lignes d'articles associées en bas",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(82, 50),
                AutoSize = true
            });

            Controls.Add(headerHost);
        }

        // =====================================================
        //  MASTER / DETAIL LAYOUT
        // =====================================================
        private void BuildMasterDetailLayout()
        {
            // Workspace area
            var area = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = PageBack,
                Padding = new Padding(28, 0, 28, 20)
            };
            Controls.Add(area);
            area.BringToFront();

            // ----- Top card: Master grid (Bons d'Achat) -----
            var cardTop = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 340,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Padding = new Padding(14, 14, 14, 14)
            };
            area.Controls.Add(cardTop);

            // Search box
            txtSearch = new Guna2TextBox
            {
                Location = new Point(16, 16),
                Size = new Size(360, 42),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                BackColor = Card,
                PlaceholderText = "🔍  Rechercher par numéro ou fournisseur…",
                PlaceholderForeColor = Muted,
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10f),
                TextOffset = new Point(8, 0)
            };
            txtSearch.HoverState.BorderColor = Color.FromArgb(190, 204, 223);
            txtSearch.FocusedState.BorderColor = Blue;
            txtSearch.FocusedState.FillColor = Color.White;
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cardTop.Controls.Add(txtSearch);

            // Count label
            lblCount = new Label
            {
                AutoSize = false,
                Size = new Size(200, 42),
                Location = new Point(cardTop.Width - 216, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Muted,
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.Transparent
            };
            cardTop.Controls.Add(lblCount);

            // Master grid
            dgvBons = new Guna2DataGridView
            {
                Location = new Point(14, 70),
                Size = new Size(cardTop.Width - 28, cardTop.Height - 84),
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
            dgvBons.RowTemplate.Height = 46;
            StyleGrid(dgvBons);
            AttachGridBehavior(dgvBons);

            dgvBons.CellClick += DgvBons_CellClick;
            dgvBons.DataBindingComplete += (s, e) => StyleMasterColumns();
            cardTop.Controls.Add(dgvBons);

            // ----- Bottom card: Detail grid (Lignes du bon sélectionné) -----
            var cardBottom = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Padding = new Padding(14, 16, 14, 14)
            };
            area.Controls.Add(cardBottom);

            cardBottom.Controls.Add(new Label
            {
                Text = "Articles (Lignes) du bon sélectionné",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(18, 14),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            dgvLignesDetail = new Guna2DataGridView
            {
                Location = new Point(14, 48),
                Size = new Size(cardBottom.Width - 28, cardBottom.Height - 62),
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
            dgvLignesDetail.RowTemplate.Height = 46;
            StyleGrid(dgvLignesDetail);
            AttachGridBehavior(dgvLignesDetail);

            dgvLignesDetail.DataBindingComplete += (s, e) => StyleDetailColumns();
            cardBottom.Controls.Add(dgvLignesDetail);

            // Leave a gap between master and detail cards
            area.Controls.SetChildIndex(cardBottom, 0);
            cardTop.Margin = new Padding(0, 0, 0, 20);

            // Extra spacer so the top card has breathing room below it
            var spacer = new Panel { Dock = DockStyle.Top, Height = 20, BackColor = PageBack };
            area.Controls.Add(spacer);
            area.Controls.SetChildIndex(spacer, 1);
        }

        // =====================================================
        //  Shared grid styling (matches all other forms)
        // =====================================================
        private void StyleGrid(Guna2DataGridView grid)
        {
            // Soft grey header band
            grid.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8f);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.BackColor = Card;
            grid.DefaultCellStyle.SelectionBackColor = RowSelected;
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.DefaultCellStyle.Padding = new Padding(14, 0, 14, 0);
        }

        private void AttachGridBehavior(Guna2DataGridView grid)
        {
            // Painted row separators
            grid.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
                using (var pen = new Pen(RowLine))
                    e.Graphics!.DrawLine(pen, e.CellBounds.X, e.CellBounds.Bottom - 1,
                        e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
            };

            // Row hover
            grid.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowHover;
            };
            grid.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count)
                    grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Card;
            };
        }

        // =====================================================
        //  DATA
        // =====================================================
        private void LoadData()
        {
            dgvBons.DataSource = controller.GetAllBons();
            ApplyFilter();

            if (dgvBons.Rows.Count > 0)
            {
                dgvBons.Rows[0].Selected = true;
                LoadDetailsForSelectedRow(0);
            }
        }

        private void StyleMasterColumns()
        {
            if (dgvBons.Columns.Contains("Id")) dgvBons.Columns["Id"].Visible = false;
            if (dgvBons.Columns.Contains("FournisseurId")) dgvBons.Columns["FournisseurId"].Visible = false;
            if (dgvBons.Columns.Contains("Lignes")) dgvBons.Columns["Lignes"].Visible = false;

            if (dgvBons.Columns.Contains("Numero"))
            {
                dgvBons.Columns["Numero"].HeaderText = "N° BON";
                dgvBons.Columns["Numero"].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            }
            if (dgvBons.Columns.Contains("DateAchat"))
            {
                dgvBons.Columns["DateAchat"].HeaderText = "DATE D'ACHAT";
                dgvBons.Columns["DateAchat"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvBons.Columns.Contains("NomFournisseur"))
                dgvBons.Columns["NomFournisseur"].HeaderText = "FOURNISSEUR";
            if (dgvBons.Columns.Contains("Utilisateur"))
                dgvBons.Columns["Utilisateur"].HeaderText = "ENREGISTRÉ PAR";
        }

        private void StyleDetailColumns()
        {
            if (dgvLignesDetail.Columns.Contains("ProduitRef"))
            {
                dgvLignesDetail.Columns["ProduitRef"].HeaderText = "RÉFÉRENCE PRODUIT";
                dgvLignesDetail.Columns["ProduitRef"].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            }
            if (dgvLignesDetail.Columns.Contains("Quantite"))
            {
                dgvLignesDetail.Columns["Quantite"].HeaderText = "QUANTITÉ";
                dgvLignesDetail.Columns["Quantite"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvLignesDetail.Columns["Quantite"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvLignesDetail.Columns.Contains("PrixAchat"))
            {
                dgvLignesDetail.Columns["PrixAchat"].HeaderText = "PRIX D'ACHAT UNITAIRE (TND)";
                dgvLignesDetail.Columns["PrixAchat"].DefaultCellStyle.Format = "N2";
                dgvLignesDetail.Columns["PrixAchat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvLignesDetail.Columns["PrixAchat"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void DgvBons_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadDetailsForSelectedRow(e.RowIndex);
        }

        private void LoadDetailsForSelectedRow(int rowIndex)
        {
            var row = dgvBons.Rows[rowIndex];
            if (row.DataBoundItem is BonAchat selectedBon)
            {
                dgvLignesDetail.DataSource = null;
                dgvLignesDetail.DataSource = selectedBon.Lignes;
            }
        }

        private void ApplyFilter()
        {
            string q = txtSearch.Text.Trim();
            foreach (DataGridViewRow r in dgvBons.Rows)
            {
                string num = r.Cells["Numero"].Value?.ToString() ?? "";
                string fournisseur = r.Cells["NomFournisseur"].Value?.ToString() ?? "";
                r.Visible = q.Length == 0
                    || num.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || fournisseur.Contains(q, StringComparison.OrdinalIgnoreCase);
            }

            int shown = 0;
            foreach (DataGridViewRow r in dgvBons.Rows) if (r.Visible) shown++;
            lblCount.Text = shown + " bon(s)";
        }
    }
}