using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Model;
using projetGestionVente.Controller;

namespace projetGestionVente
{
    public class FormAlertesStock : Form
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
        private Guna2DataGridView dgvAlertes = null!;
        private Label lblNombre = null!;
        private Guna2Button btnActualiser = null!, btnFermer = null!;

        private readonly ProduitController controller = new ProduitController();

        public FormAlertesStock()
        {
            InitializeComponent();
            ChargerAlertes();
        }

        private void InitializeComponent()
        {
            Text = "Alertes de stock";
            Size = new Size(1320, 800);
            MinimumSize = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageBack;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            // =====================================================
            //  HEADER (floating rounded card)
            // =====================================================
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
                FillColor = DangerSoft,
                BackColor = Card
            };
            chip.Controls.Add(new Label
            {
                Text = "\uE7BA", // warning MDL2 glyph
                Font = new Font(IconFont, 13f),
                ForeColor = Danger,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Alertes de stock",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(80, 14),
                AutoSize = true
            });

            lblNombre = new Label
            {
                Text = "Chargement…",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(82, 50),
                AutoSize = true
            };
            header.Controls.Add(lblNombre);

            Controls.Add(headerHost);

            // =====================================================
            //  WORKSPACE
            // =====================================================
            var area = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = PageBack,
                Padding = new Padding(28, 0, 28, 20)
            };
            Controls.Add(area);
            area.BringToFront();

            // ----- Grid card -----
            var gridCard = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Padding = new Padding(14, 16, 14, 16)
            };
            area.Controls.Add(gridCard);

            dgvAlertes = new Guna2DataGridView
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
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                GridColor = Card,
                Cursor = Cursors.Hand
            };
            dgvAlertes.RowTemplate.Height = 46;

            dgvAlertes.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvAlertes.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvAlertes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8f);
            dgvAlertes.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            dgvAlertes.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            dgvAlertes.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvAlertes.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvAlertes.DefaultCellStyle.ForeColor = Ink;
            dgvAlertes.DefaultCellStyle.BackColor = Card;
            dgvAlertes.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvAlertes.DefaultCellStyle.SelectionForeColor = Ink;
            dgvAlertes.DefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            // Columns
            dgvAlertes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Reference",
                HeaderText = "RÉFÉRENCE",
                FillWeight = 90
            });
            dgvAlertes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Designation",
                HeaderText = "DÉSIGNATION",
                FillWeight = 200
            });
            dgvAlertes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantite",
                HeaderText = "STOCK ACTUEL",
                FillWeight = 90
            });
            dgvAlertes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SeuilMinimum",
                HeaderText = "SEUIL MINIMUM",
                FillWeight = 90
            });
            dgvAlertes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StockCible",
                HeaderText = "STOCK CIBLE",
                FillWeight = 90
            });
            dgvAlertes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "QuantiteSuggeree",
                HeaderText = "QTÉ SUGGÉRÉE",
                FillWeight = 90
            });

            // Numeric columns: center
            foreach (string name in new[] { "Quantite", "SeuilMinimum", "StockCible", "QuantiteSuggeree" })
            {
                dgvAlertes.Columns[name].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvAlertes.Columns[name].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Reference: bold
            dgvAlertes.Columns["Reference"].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);

            // Row separators
            dgvAlertes.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
                using (var pen = new Pen(RowLine))
                    e.Graphics!.DrawLine(pen, e.CellBounds.X, e.CellBounds.Bottom - 1,
                        e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
            };

            // Row hover
            dgvAlertes.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvAlertes.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowHover;
            };
            dgvAlertes.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvAlertes.Rows.Count)
                    dgvAlertes.Rows[e.RowIndex].DefaultCellStyle.BackColor = Card;
            };

            gridCard.Controls.Add(dgvAlertes);

            // ----- Footer bar (actions, right-aligned) -----
            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 88,
                BackColor = PageBack,
                Padding = new Padding(0, 12, 0, 16)
            };
            area.Controls.Add(footer);
            footer.BringToFront();

            btnFermer = ActionButton("✕  Fermer", Color.Transparent, Muted,
                SideBorder, SoftGrey,
                new Point(0, 10), new Size(140, 44));
            btnFermer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFermer.Click += (s, e) => Close();
            footer.Controls.Add(btnFermer);

            btnActualiser = ActionButton("↺  Actualiser", Blue, Color.White, Color.Empty, BlueHover,
                new Point(0, 10), new Size(160, 44));
            btnActualiser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualiser.Click += BtnActualiser_Click;
            footer.Controls.Add(btnActualiser);

            // Reposition on resize
            void LayoutFooter()
            {
                btnActualiser.Location = new Point(footer.Width - 160, 10);
                btnFermer.Location = new Point(footer.Width - 312, 10);
            }
            footer.Resize += (s, e) => LayoutFooter();
            LayoutFooter();
        }

        // =====================================================
        //  Shared button builder (matching other forms)
        // =====================================================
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
        //  DATA (logic unchanged)
        // =====================================================
        private void ChargerAlertes()
        {
            try
            {
                List<Produit> produits = controller.getProduitsEnAlerte();

                dgvAlertes.Rows.Clear();

                foreach (Produit p in produits)
                {
                    int index = dgvAlertes.Rows.Add(
                        p.Reference,
                        p.Designation,
                        p.Quantite,
                        p.SeuilMinimum,
                        p.StockCible,
                        p.QuantiteSuggeree
                    );

                    // Highlight the low-stock quantity
                    dgvAlertes.Rows[index].Cells["Quantite"].Style.ForeColor = Danger;
                    dgvAlertes.Rows[index].Cells["Quantite"].Style.Font =
                        new Font("Segoe UI Semibold", 9.5f);

                    // Suggested quantity in blue
                    dgvAlertes.Rows[index].Cells["QuantiteSuggeree"].Style.ForeColor = Blue;
                    dgvAlertes.Rows[index].Cells["QuantiteSuggeree"].Style.Font =
                        new Font("Segoe UI Semibold", 9.5f);
                }

                lblNombre.Text =
                    produits.Count + " produit(s) nécessitent un réapprovisionnement.";

                if (produits.Count == 0)
                {
                    lblNombre.ForeColor = Blue;
                    lblNombre.Text = "Aucune alerte : tous les stocks sont suffisants.";
                }
                else
                {
                    lblNombre.ForeColor = Danger;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des alertes : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnActualiser_Click(object? sender, EventArgs e)
        {
            ChargerAlertes();
        }
    }
}