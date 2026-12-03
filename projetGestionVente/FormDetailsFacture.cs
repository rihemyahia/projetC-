
using System;
using System.Drawing;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;
using Model;

namespace projetGestionVente
{
    public class FormDetailsFacture : Form
    {
        // ---------- Palette ----------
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

        // Stat chip tints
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

        private readonly FactureController facCtrl = new FactureController();

        private Guna2DataGridView dgvFactures = null!;
        private Guna2DataGridView dgvLignes = null!;
        private Guna2TextBox txtSearch = null!;

        private Label lblCount = null!;
        private Label lblRevenue = null!;
        private Label lblAverage = null!;
        private Label lblLignesHint = null!;
        private Label lblItems = null!;
        private Label lblTotal = null!;

        private string? lastNumero;

        public FormDetailsFacture()
        {
            Text = "Factures";
            Size = new Size(1500, 900);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            BackColor = PageBack;
            Font = new Font("Segoe UI", 10f);
            DoubleBuffered = true;

            BuildBody();
            BuildStatCards();
            BuildHeader();

            LoadFactures();
        }

        // =====================================================
        // HEADER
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
                Text = "\uE8A5",
                Font = new Font(IconFont, 13f),
                ForeColor = Blue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Factures",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(80, 14),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Consultez l'historique des ventes et le détail de chaque facture.",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(82, 50),
                AutoSize = true
            });

            txtSearch = new Guna2TextBox
            {
                Size = new Size(320, 42),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                ForeColor = Ink,
                PlaceholderText = "🔍  Rechercher (n°, client, utilisateur...)",
                PlaceholderForeColor = Muted,
                Font = new Font("Segoe UI", 10f),
                TextOffset = new Point(8, 0)
            };

            txtSearch.HoverState.BorderColor = Color.FromArgb(190, 204, 223);
            txtSearch.FocusedState.BorderColor = Blue;
            txtSearch.FocusedState.FillColor = Color.White;
            txtSearch.TextChanged += (s, e) => ApplyFilter();

            var btnRefresh = new Guna2Button
            {
                Text = "⟳  Actualiser",
                Size = new Size(130, 42),
                BorderRadius = 21,
                FillColor = Blue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5f),
                Cursor = Cursors.Hand,
                Animated = true
            };

            btnRefresh.HoverState.FillColor = BlueHover;
            btnRefresh.Click += (s, e) =>
            {
                lastNumero = null;
                LoadFactures();
            };

            var btnPrint = new Guna2Button
            {
                Text = "Imprimer",
                Size = new Size(112, 42),
                BorderRadius = 21,
                FillColor = SoftGrey,
                ForeColor = Ink,
                BorderColor = CardBorder,
                BorderThickness = 1,
                Font = new Font("Segoe UI Semibold", 9.5f),
                Cursor = Cursors.Hand
            };
            btnPrint.Click += (s, e) => ImprimerFactureSelectionnee();

            header.Controls.Add(txtSearch);
            header.Controls.Add(btnPrint);
            header.Controls.Add(btnRefresh);

            void LayoutHeader()
            {
                btnRefresh.Location = new Point(
                    header.Width - btnRefresh.Width - 24, 30);

                btnPrint.Location = new Point(
                    btnRefresh.Left - btnPrint.Width - 10, 30);

                txtSearch.Location = new Point(
                    btnPrint.Left - txtSearch.Width - 12, 30);
            }

            header.Resize += (s, e) => LayoutHeader();
            LayoutHeader();

            Controls.Add(headerHost);
        }

        // =====================================================
        // SUMMARY CARDS
        // =====================================================
        private void BuildStatCards()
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
                ColumnCount = 3,
                RowCount = 1,
                BackColor = PageBack
            };

            for (int i = 0; i < 3; i++)
                tp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));

            tp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            row.Controls.Add(tp);

            var c1 = MakeStatCard("Factures", "\uE8A5", 0, out lblCount);
            var c2 = MakeStatCard("Total des ventes", "\uE719", 1, out lblRevenue);
            var c3 = MakeStatCard("Moyenne par facture", "\uE9D2", 2, out lblAverage);

            c1.Margin = new Padding(0, 0, 20, 0);
            c2.Margin = new Padding(0, 0, 20, 0);
            c3.Margin = new Padding(0);

            tp.Controls.Add(c1, 0, 0);
            tp.Controls.Add(c2, 1, 0);
            tp.Controls.Add(c3, 2, 0);

            Controls.Add(row);
        }

        private Control MakeStatCard(
            string title,
            string glyph,
            int index,
            out Label valueLabel)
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
        // BODY
        // =====================================================
        private void BuildBody()
        {
            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(28, 0, 28, 20),
                ColumnCount = 1,
                RowCount = 2,
                BackColor = PageBack
            };

            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            body.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            // ----- INVOICES CARD -----
            var cardFactures = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Margin = new Padding(0, 0, 0, 20),
                Padding = new Padding(14, 16, 14, 14)
            };

            dgvFactures = new Guna2DataGridView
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

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,

                RowHeadersVisible = false,
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,

                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 48,

                EnableHeadersVisualStyles = false,
                GridColor = Card,
                Cursor = Cursors.Hand
            };

            dgvFactures.RowTemplate.Height = 52;

            StyleGrid(dgvFactures);
            AttachGridBehavior(dgvFactures);

            dgvFactures.SelectionChanged += DgvFactures_SelectionChanged;
            dgvFactures.DataBindingComplete += (s, e) => SetupFactureColumns();

            cardFactures.Controls.Add(dgvFactures);
            cardFactures.Controls.Add(
                MakeTitleBar(
                    "Liste des factures",
                    "Sélectionnez une facture pour voir ses produits",
                    out _,
                    48
                )
            );

            // ----- LINES CARD -----
            var cardLignes = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Margin = new Padding(0),
                Padding = new Padding(14, 16, 14, 14)
            };

            dgvLignes = new Guna2DataGridView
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

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,

                RowHeadersVisible = false,
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,

                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 48,

                EnableHeadersVisualStyles = false,
                GridColor = Card,
                Cursor = Cursors.Hand
            };

            dgvLignes.RowTemplate.Height = 52;

            StyleGrid(dgvLignes);
            AttachGridBehavior(dgvLignes);

            dgvLignes.DataBindingComplete += (s, e) => SetupLigneColumns();

            // ----- FOOTER -----
            var footer = new Guna2Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BorderRadius = 16,
                FillColor = SoftGrey,
                BackColor = Card,
                Margin = new Padding(0, 12, 0, 0)
            };

            var footerHost = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 76,
                BackColor = Card,
                Padding = new Padding(0, 12, 0, 4)
            };

            footerHost.Controls.Add(footer);

            lblItems = new Label
            {
                Dock = DockStyle.Left,
                Width = 300,
                Padding = new Padding(20, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Muted,
                Font = new Font("Segoe UI Semibold", 10f),
                BackColor = Color.Transparent
            };

            lblTotal = new Label
            {
                Dock = DockStyle.Right,
                Width = 340,
                Padding = new Padding(0, 0, 20, 0),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 14f),
                BackColor = Color.Transparent
            };

            footer.Controls.Add(lblItems);
            footer.Controls.Add(lblTotal);

            cardLignes.Controls.Add(dgvLignes);
            cardLignes.Controls.Add(footerHost);

            cardLignes.Controls.Add(
                MakeTitleBar(
                    "Produits de la facture",
                    "",
                    out lblLignesHint,
                    48
                )
            );

            body.Controls.Add(cardFactures, 0, 0);
            body.Controls.Add(cardLignes, 0, 1);

            Controls.Add(body);
        }

        // =====================================================
        // TITLE BAR
        // =====================================================
        private Panel MakeTitleBar(
            string title,
            string hint,
            out Label hintLabel,
            int height)
        {
            var bar = new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                Padding = new Padding(6, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 12f),
                BackColor = Color.Transparent
            };

            hintLabel = new Label
            {
                Text = hint,
                Dock = DockStyle.Right,
                Width = 360,
                Padding = new Padding(0, 0, 6, 0),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Muted,
                Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.Transparent
            };

            bar.Controls.Add(lblTitle);
            bar.Controls.Add(hintLabel);

            return bar;
        }

        // =====================================================
        // GRID STYLING
        // =====================================================
        private static void StyleGrid(Guna2DataGridView g)
        {
            g.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            g.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 9.5f);

            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            g.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            g.DefaultCellStyle.ForeColor = Ink;
            g.DefaultCellStyle.BackColor = Card;
            g.DefaultCellStyle.SelectionBackColor = RowSelected;
            g.DefaultCellStyle.SelectionForeColor = Ink;
            g.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                g,
                new object[] { true }
            );
        }

        private static void AttachGridBehavior(Guna2DataGridView grid)
        {
            grid.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                e.Paint(e.ClipBounds, DataGridViewPaintParts.All);

                using (var pen = new Pen(RowLine))
                {
                    e.Graphics!.DrawLine(
                        pen,
                        e.CellBounds.X,
                        e.CellBounds.Bottom - 1,
                        e.CellBounds.Right,
                        e.CellBounds.Bottom - 1
                    );
                }

                e.Handled = true;
            };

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
        // COLUMN CONFIGURATION
        // =====================================================
        private static void SetupColumn(
            DataGridView g,
            string name,
            string header,
            int width,
            int minimumWidth,
            bool right = false,
            string? format = null,
            bool bold = false,
            Color? color = null)
        {
            if (!g.Columns.Contains(name)) return;

            var c = g.Columns[name]!;

            c.HeaderText = header.ToUpperInvariant();
            c.MinimumWidth = minimumWidth;
            c.Width = width;
            c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            if (right)
            {
                c.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                c.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            if (format != null)
                c.DefaultCellStyle.Format = format;

            if (bold)
                c.DefaultCellStyle.Font =
                    new Font("Segoe UI Semibold", 10.5f);

            if (color.HasValue)
                c.DefaultCellStyle.ForeColor = color.Value;
        }

        private void SetupFactureColumns()
        {
            foreach (string internalColumn in new[]
                     { "ClientNom", "Telephone", "Adresse", "TVAId", "TotalHT", "TauxTVA", "MontantTVA" })
            {
                if (dgvFactures.Columns.Contains(internalColumn))
                    dgvFactures.Columns[internalColumn].Visible = false;
            }

            SetupColumn(
                dgvFactures, "Numero", "N° Facture",
                260, 220, bold: true, color: Blue
            );

            SetupColumn(
                dgvFactures, "DateCreation", "Date",
                200, 170, format: "dd/MM/yyyy"
            );

            SetupColumn(
                dgvFactures, "ClientId", "Client ID",
                150, 120
            );

            SetupColumn(
                dgvFactures, "Utilisateur", "Utilisateur",
                240, 190
            );

            SetupColumn(
                dgvFactures, "Total", "Total (DT)",
                200, 170, right: true, format: "N3", bold: true
            );
        }

        private void SetupLigneColumns()
        {
            SetupColumn(
                dgvLignes, "ProduitRef", "Référence",
                220, 180
            );

            SetupColumn(
                dgvLignes, "Designation", "Désignation du produit",
                360, 280
            );

            SetupColumn(
                dgvLignes, "Quantite", "Quantité",
                140, 110, right: true
            );

            SetupColumn(
                dgvLignes, "PrixVente", "Prix unitaire (DT)",
                220, 180, right: true, format: "N3"
            );

            SetupColumn(
                dgvLignes, "SousTotal", "Sous-total (DT)",
                230, 190, right: true, format: "N3", bold: true
            );
        }

        // =====================================================
        // DATA
        // =====================================================
        private void LoadFactures()
        {
            try
            {
                dgvFactures.DataSource = facCtrl.GetAllFactures();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Impossible de charger les factures : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (dgvFactures.DataSource == null) return;

            string q = txtSearch.Text.Trim();
            dgvFactures.CurrentCell = null;

            CurrencyManager? cm = null;

            try
            {
                cm = BindingContext?[dgvFactures.DataSource] as CurrencyManager;
            }
            catch { }

            cm?.SuspendBinding();

            try
            {
                foreach (DataGridViewRow row in dgvFactures.Rows)
                {
                    row.Visible = q.Length == 0 ||
                        row.Cells.Cast<DataGridViewCell>().Any(c =>
                            (Convert.ToString(
                                c.FormattedValue ?? c.Value,
                                CultureInfo.CurrentCulture) ?? "")
                            .IndexOf(
                                q,
                                StringComparison.CurrentCultureIgnoreCase
                            ) >= 0
                        );
                }
            }
            finally
            {
                cm?.ResumeBinding();
            }

            var first = dgvFactures.Rows
                .Cast<DataGridViewRow>()
                .FirstOrDefault(r => r.Visible);

            if (first != null)
            {
                dgvFactures.CurrentCell = first.Cells[0];
                first.Selected = true;
                ShowSelectedLignes();
            }
            else
            {
                lastNumero = null;
                dgvLignes.DataSource = null;
                lblLignesHint.Text = "";
                lblItems.Text = "Aucune facture";
                lblTotal.Text = "";
            }

            UpdateStatCards();
        }

        private void DgvFactures_SelectionChanged(object? sender, EventArgs e)
        {
            ShowSelectedLignes();
        }

        private void ImprimerFactureSelectionnee()
        {
            var row = dgvFactures.CurrentRow;
            if (row == null || !row.Visible)
            {
                MessageBox.Show("Sélectionnez une facture à imprimer.", "Impression");
                return;
            }

            try
            {
                string numero = Convert.ToString(row.Cells["Numero"].Value) ?? "";
                DataTable lignes = facCtrl.GetLignesFacture(numero);
                var document = new DocumentVente
                {
                    Titre = "Facture",
                    Numero = numero,
                    DateCreation = Convert.ToDateTime(row.Cells["DateCreation"].Value),
                    Client = Convert.ToString(row.Cells["ClientNom"].Value) ?? "",
                    Telephone = Convert.ToString(row.Cells["Telephone"].Value) ?? "",
                    Adresse = Convert.ToString(row.Cells["Adresse"].Value) ?? "",
                    Utilisateur = Convert.ToString(row.Cells["Utilisateur"].Value) ?? "",
                    TotalHT = Convert.ToDecimal(row.Cells["TotalHT"].Value),
                    TauxTVA = Convert.ToDecimal(row.Cells["TauxTVA"].Value),
                    MontantTVA = Convert.ToDecimal(row.Cells["MontantTVA"].Value),
                    Total = Convert.ToDecimal(row.Cells["Total"].Value),
                    Lignes = lignes.Rows.Cast<DataRow>().Select(l => new DocumentVenteLigne
                    {
                        Reference = Convert.ToString(l["ProduitRef"]) ?? "",
                        Designation = Convert.ToString(l["Designation"]) ?? "",
                        Quantite = Convert.ToInt32(l["Quantite"]),
                        PrixVente = Convert.ToDecimal(l["PrixVente"])
                    }).ToList()
                };
                DocumentVentePrinter.Imprimer(document, this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible d'imprimer cette facture : " + ex.Message,
                    "Erreur d'impression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowSelectedLignes()
        {
            var row = dgvFactures.CurrentRow;

            if (row == null ||
                !row.Visible ||
                !dgvFactures.Columns.Contains("Numero"))
                return;

            string numero =
                Convert.ToString(row.Cells["Numero"].Value) ?? "";

            if (numero.Length == 0 || numero == lastNumero)
                return;

            lastNumero = numero;

            try
            {
                dgvLignes.DataSource = facCtrl.GetLignesFacture(numero);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Impossible de charger les produits : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            lblLignesHint.Text = "Facture N° " + numero;

            decimal total = 0;

            if (dgvLignes.Columns.Contains("SousTotal"))
            {
                foreach (DataGridViewRow r in dgvLignes.Rows)
                    total += ToDec(r.Cells["SousTotal"].Value);
            }

            int n = dgvLignes.Rows.Count;

            lblItems.Text = n == 0
                ? "Aucun produit"
                : n + (n > 1 ? " produits" : " produit");

            lblTotal.Text = "Total :  " + Money(total);
        }

        private void UpdateStatCards()
        {
            int count = 0;
            decimal sum = 0;

            bool hasTotal = dgvFactures.Columns.Contains("Total");

            foreach (DataGridViewRow r in dgvFactures.Rows)
            {
                if (!r.Visible) continue;

                count++;

                if (hasTotal)
                    sum += ToDec(r.Cells["Total"].Value);
            }

            lblCount.Text = count.ToString();
            lblRevenue.Text = Money(sum);
            lblAverage.Text = Money(count == 0 ? 0 : sum / count);
        }

        // =====================================================
        // HELPERS
        // =====================================================
        private static string Money(decimal v)
        {
            return v.ToString("N3", CultureInfo.CurrentCulture) + " DT";
        }

        private static decimal ToDec(object? v)
        {
            if (v == null || v == DBNull.Value)
                return 0m;

            try
            {
                return Convert.ToDecimal(v, CultureInfo.CurrentCulture);
            }
            catch
            {
                return 0m;
            }
        }
    }
}
