using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;
using Model;

namespace projetGestionVente
{
    public class FormProduits : Form
    {
        // ---- Palette: super light page, soft blue sidebar, muted accents ----
        private static readonly Color PageBack = Color.FromArgb(250, 251, 253);
        private static readonly Color SoftGrey = Color.FromArgb(242, 245, 249);

        private static readonly Color Blue = Color.FromArgb(65, 85, 115);
        private static readonly Color BlueHover = Color.FromArgb(79, 101, 133);
        private static readonly Color BlueSoft = Color.FromArgb(91, 112, 143);
        private static readonly Color BlueText = Color.FromArgb(213, 222, 235);

        // Light sidebar palette
        private static readonly Color SideBg = Color.FromArgb(245, 247, 251);
        private static readonly Color SideBorder = Color.FromArgb(230, 234, 240);

        private static readonly Color Card = Color.White;
        private static readonly Color CardBorder = Color.FromArgb(230, 234, 240);

        private static readonly Color Ink = Color.FromArgb(38, 49, 65);
        private static readonly Color Muted = Color.FromArgb(133, 144, 159);

        private static readonly Color Track = Color.FromArgb(232, 236, 242);
        private static readonly Color RowHover = Color.FromArgb(248, 250, 253);
        private static readonly Color RowSelected = Color.FromArgb(238, 242, 248);
        private static readonly Color RowLine = Color.FromArgb(240, 243, 247);

        private static readonly Color Danger = Color.FromArgb(160, 62, 72);
        private static readonly Color DangerSoft = Color.FromArgb(246, 231, 233);

        private const int Radius = 24;
        private const string IconFont = "Segoe MDL2 Assets";

        // Tints (Stock / Achats / Ventes + alert rose) for stat chips and product avatars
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

        private static readonly Font FontBody = new Font("Segoe UI", 9.5f);
        private static readonly Font FontBold = new Font("Segoe UI Semibold", 9.5f);
        private static readonly Font FontNum = new Font("Segoe UI Semibold", 10f);
        private static readonly Font FontSub = new Font("Segoe UI", 8.5f);
        private static readonly Font FontPill = new Font("Segoe UI Semibold", 8.5f);
        private static readonly Font FontAvatar = new Font("Segoe UI Semibold", 11f);

        // ---------- Controls ----------
        private Guna2DataGridView dgvProduits = null!;

        private Guna2TextBox txtRef = null!;
        private Guna2TextBox txtDesignation = null!;
        private Guna2TextBox txtQuantite = null!;
        private Guna2TextBox txtPrix = null!;
        private Guna2TextBox txtSeuilMinimum = null!;
        private Guna2TextBox txtStockCible = null!;
        private Guna2TextBox txtSearch = null!;

        private Guna2Button btnAdd = null!;
        private Guna2Button btnUpdate = null!;
        private Guna2Button btnDelete = null!;
        private Guna2Button btnClear = null!;

        private Guna2Panel pnlMode = null!;
        private Label lblMode = null!;
        private Label lblCount = null!;

        private Label statProduits = null!;
        private Label statStock = null!;
        private Label statValeur = null!;
        private Label statAlerte = null!;

        private readonly ProduitController controller = new ProduitController();

        public FormProduits()
        {
            Text = "Gestion des Produits";
            Size = new Size(1320, 800);
            MinimumSize = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageBack;
            Font = FontBody;
            DoubleBuffered = true;

            // Dock order: Fill first, then Left (last added is docked first)
            BuildWorkspace();
            BuildSidebar();

            LoadData();
            SetMode(false);
        }

        // =====================================================
        //  SIDEBAR (floating rounded panel — light theme)
        // =====================================================

        private void BuildSidebar()
        {
            var host = new Panel
            {
                Dock = DockStyle.Left,
                Width = 380,
                BackColor = PageBack,
                Padding = new Padding(16)
            };

            var side = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = 28,
                FillColor = SideBg,
                BorderColor = SideBorder,
                BorderThickness = 1,
                BackColor = PageBack
            };

            host.Controls.Add(side);
            Controls.Add(host);

            int x = 26, w = 296, y = 24;

            // Logo mark
            var mark = new Guna2Panel
            {
                Size = new Size(44, 44),
                Location = new Point(x, y),
                BorderRadius = 16,
                FillColor = Blue,
                BackColor = SideBg
            };

            mark.Controls.Add(new Label
            {
                Text = "\uE7B8",
                Font = new Font(IconFont, 14f),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            side.Controls.Add(mark);

            side.Controls.Add(new Label
            {
                Text = "Produits",
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 12.5f),
                Location = new Point(x + 58, y + 3),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            side.Controls.Add(new Label
            {
                Text = "Références, stocks et prix d'achat",
                ForeColor = Muted,
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(x + 59, y + 26),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            side.Controls.Add(new Panel
            {
                Location = new Point(x, 96),
                Size = new Size(w, 1),
                BackColor = SideBorder
            });

            // Section heading + mode pill
            y = 116;

            side.Controls.Add(new Label
            {
                Text = "Détails du produit",
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 11.5f),
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            pnlMode = new Guna2Panel
            {
                Size = new Size(112, 24),
                Location = new Point(x + w - 112, y),
                BorderRadius = 12,
                FillColor = SoftGrey,
                BackColor = SideBg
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
            side.Controls.Add(pnlMode);

            // Fields
            y = 160;

            side.Controls.Add(FieldLabel("RÉFÉRENCE", x, y));
            txtRef = FieldBox(x, y + 20, w, "Ex : PRD-001");
            side.Controls.Add(txtRef);

            y += 66;

            side.Controls.Add(FieldLabel("DÉSIGNATION", x, y));
            txtDesignation = FieldBox(x, y + 20, w, "Nom du produit");
            side.Controls.Add(txtDesignation);

            y += 66;

            int half = (w - 14) / 2;

            side.Controls.Add(FieldLabel("QUANTITÉ INITIALE", x, y));
            txtQuantite = FieldBox(x, y + 20, half, "0");
            side.Controls.Add(txtQuantite);

            side.Controls.Add(FieldLabel("PRIX D'ACHAT", x + half + 14, y));
            txtPrix = FieldBox(x + half + 14, y + 20, half, "0.00");
            side.Controls.Add(txtPrix);

            y += 66;

            side.Controls.Add(FieldLabel("SEUIL MINIMUM", x, y));
            txtSeuilMinimum = FieldBox(x, y + 20, half, "5");
            side.Controls.Add(txtSeuilMinimum);

            side.Controls.Add(FieldLabel("STOCK CIBLE", x + half + 14, y));
            txtStockCible = FieldBox(x + half + 14, y + 20, half, "20");
            side.Controls.Add(txtStockCible);

            // Buttons
            y += 86;

            btnAdd = ActionButton("＋  Ajouter", Blue, Color.White, Color.Empty,
                BlueHover, new Point(x, y), new Size(w, 46));
            btnAdd.Click += BtnAdd_Click;

            y += 56;

            btnUpdate = ActionButton("✎  Modifier", SoftGrey, Ink, CardBorder,
                Color.FromArgb(232, 236, 242), new Point(x, y), new Size(w, 46));
            btnUpdate.Click += BtnUpdate_Click;

            y += 56;

            int bw = (w - 14) / 2;

            btnDelete = ActionButton("🗑  Supprimer", Color.Transparent, Danger,
                Color.FromArgb(220, 200, 204), DangerSoft,
                new Point(x, y), new Size(bw, 44));
            btnDelete.Click += BtnDelete_Click;

            btnClear = ActionButton("↺  Vider", Color.Transparent, Blue,
                Color.FromArgb(200, 212, 228), SoftGrey,
                new Point(x + bw + 14, y), new Size(bw, 44));
            btnClear.Click += (s, e) => ClearFields();

            side.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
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
                BackColor = SideBg,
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
                Cursor = Cursors.Hand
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
        //  WORKSPACE (header card, stat tiles, table card)
        // =====================================================

        private void BuildWorkspace()
        {
            var area = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = PageBack,
                Padding = new Padding(4, 16, 20, 16)
            };

            Controls.Add(area);

            // Added in reverse visual order: grid (Fill), stats (Top), header (Top)
            BuildGridCard(area);
            BuildStats(area);
            BuildHeader(area);
        }

        private void BuildHeader(Panel area)
        {
            var headerHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 112,
                BackColor = PageBack,
                Padding = new Padding(0, 0, 0, 20)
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

            header.Controls.Add(new Label
            {
                Text = "Inventaire",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(28, 14),
                AutoSize = true
            });

            lblCount = new Label
            {
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(30, 50),
                AutoSize = true
            };

            header.Controls.Add(lblCount);

            var searchHost = new Panel
            {
                Dock = DockStyle.Right,
                Width = 380,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 24, 24, 24)
            };

            txtSearch = new Guna2TextBox
            {
                Dock = DockStyle.Fill,
                BorderRadius = 22,
                FillColor = SoftGrey,
                BorderColor = CardBorder,
                BackColor = Card,
                PlaceholderText = "🔍  Rechercher une référence, un nom…",
                PlaceholderForeColor = Color.FromArgb(160, 170, 184),
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10f),
                TextOffset = new Point(10, 0)
            };

            txtSearch.HoverState.BorderColor = Color.FromArgb(190, 204, 223);
            txtSearch.FocusedState.BorderColor = Blue;
            txtSearch.FocusedState.FillColor = Color.White;
            txtSearch.TextChanged += (s, e) => ApplyFilter();

            searchHost.Controls.Add(txtSearch);
            header.Controls.Add(searchHost);

            area.Controls.Add(headerHost);
        }

        private void BuildStats(Panel area)
        {
            var row = new Panel
            {
                Dock = DockStyle.Top,
                Height = 138,
                Padding = new Padding(0, 0, 0, 20),
                BackColor = PageBack
            };

            var tp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = PageBack
            };

            for (int i = 0; i < 4; i++)
                tp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            tp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            row.Controls.Add(tp);

            var cards = new[]
            {
                MakeStatCard("Produits", "\uE7B8", 0, out statProduits),
                MakeStatCard("Unités en stock", "\uE8AB", 1, out statStock),
                MakeStatCard("Valeur", "\uE719", 2, out statValeur),
                MakeStatCard("En alerte", "\uE7BA", 3, out statAlerte)
            };

            statAlerte.ForeColor = Danger;

            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Margin = new Padding(0, 0, i < 3 ? 20 : 0, 0);
                tp.Controls.Add(cards[i], i, 0);
            }

            area.Controls.Add(row);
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

        private void BuildGridCard(Panel area)
        {
            var card = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Padding = new Padding(14, 16, 14, 16)
            };

            area.Controls.Add(card);

            dgvProduits = new Guna2DataGridView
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

            dgvProduits.RowTemplate.Height = 60;

            // Soft grey header band
            dgvProduits.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvProduits.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvProduits.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8f);
            dgvProduits.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            dgvProduits.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            dgvProduits.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvProduits.DefaultCellStyle.Font = FontBody;
            dgvProduits.DefaultCellStyle.ForeColor = Ink;
            dgvProduits.DefaultCellStyle.BackColor = Card;
            dgvProduits.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvProduits.DefaultCellStyle.SelectionForeColor = Ink;
            dgvProduits.DefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvProduits.CellClick += DgvProduits_CellClick;
            dgvProduits.DataBindingComplete += (s, e) => StyleColumns();
            dgvProduits.CellFormatting += DgvProduits_CellFormatting;
            dgvProduits.CellPainting += DgvProduits_CellPainting;

            // Row hover
            dgvProduits.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvProduits.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowHover;
            };
            dgvProduits.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvProduits.Rows.Count)
                    dgvProduits.Rows[e.RowIndex].DefaultCellStyle.BackColor = Card;
            };

            card.Controls.Add(dgvProduits);
        }

        // =====================================================
        //  DATA / GRID
        // =====================================================

        private void LoadData()
        {
            dgvProduits.DataSource = controller.getAll();

            ApplyFilter();
            RefreshStats();
        }

        private void StyleColumns()
        {
            // Computed status column (drawn in CellPainting)
            if (!dgvProduits.Columns.Contains("Statut"))
            {
                dgvProduits.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Statut",
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    ReadOnly = true
                });
            }

            void Setup(
                string name,
                string header,
                DataGridViewContentAlignment align,
                string? format = null,
                float weight = 1f)
            {
                if (!dgvProduits.Columns.Contains(name))
                    return;

                var c = dgvProduits.Columns[name];

                c.HeaderText = header.ToUpperInvariant();
                c.FillWeight = weight * 100;
                c.DefaultCellStyle.Alignment = align;
                c.HeaderCell.Style.Alignment = align;

                if (format != null)
                    c.DefaultCellStyle.Format = format;
            }

            Setup("Designation", "Produit", DataGridViewContentAlignment.MiddleLeft, null, 2.4f);
            Setup("Quantite", "Stock", DataGridViewContentAlignment.MiddleLeft, "N0", 1.3f);
            Setup("Statut", "Statut", DataGridViewContentAlignment.MiddleLeft, null, 1f);
            Setup("PrixAchat", "Prix d'achat", DataGridViewContentAlignment.MiddleRight, "N2", 1f);

            // Data still available for the form, but shown inside the product / stock cells
            foreach (string hidden in new[] { "Reference", "SeuilMinimum", "StockCible" })
            {
                if (dgvProduits.Columns.Contains(hidden))
                    dgvProduits.Columns[hidden].Visible = false;
            }

            string[] order = { "Designation", "Quantite", "Statut", "PrixAchat" };

            for (int i = 0; i < order.Length; i++)
            {
                if (dgvProduits.Columns.Contains(order[i]))
                    dgvProduits.Columns[order[i]].DisplayIndex = i;
            }
        }

        private void DgvProduits_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvProduits.Columns[e.ColumnIndex].Name == "PrixAchat")
            {
                e.CellStyle!.Font = FontNum;
                e.CellStyle.ForeColor = Ink;
            }
        }

        private int IntCell(DataGridViewRow row, string name) =>
            int.TryParse(Convert.ToString(row.Cells[name].Value, CultureInfo.InvariantCulture), out int v) ? v : 0;

        // Custom cells: product (avatar + name + ref), stock (number + progress bar), status pill.
        // Every cell (custom or default) gets a thin separator line at the bottom.
        private void DgvProduits_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string col = dgvProduits.Columns[e.ColumnIndex].Name;
            var g = e.Graphics!;
            var b = e.CellBounds;

            bool custom = col == "Designation" || col == "Quantite" || col == "Statut";

            if (!custom)
            {
                // Default painting (e.g. PrixAchat), then the row separator
                e.Paint(e.ClipBounds, DataGridViewPaintParts.All);

                using (var pen = new Pen(RowLine))
                    g.DrawLine(pen, b.X, b.Bottom - 1, b.Right, b.Bottom - 1);

                e.Handled = true;
                return;
            }

            e.PaintBackground(e.CellBounds, true);

            var row = dgvProduits.Rows[e.RowIndex];

            g.SmoothingMode = SmoothingMode.AntiAlias;

            int q = IntCell(row, "Quantite");
            int seuil = IntCell(row, "SeuilMinimum");
            int cible = IntCell(row, "StockCible");

            if (col == "Designation")
            {
                string des = Convert.ToString(row.Cells["Designation"].Value) ?? "";
                string rf = Convert.ToString(row.Cells["Reference"].Value) ?? "";
                DrawProductCell(g, b, des, rf);
            }
            else if (col == "Quantite")
            {
                DrawStockCell(g, b, q, seuil, cible);
            }
            else
            {
                DrawStatusCell(g, b, q, seuil);
            }

            using (var pen = new Pen(RowLine))
                g.DrawLine(pen, b.X, b.Bottom - 1, b.Right, b.Bottom - 1);

            e.Handled = true;
        }

        private void DrawProductCell(Graphics g, Rectangle b, string designation, string reference)
        {
            int hash = 0;
            foreach (char c in reference)
                hash += c;

            int idx = hash % 3; // Stock / Achats / Ventes tints

            var avatar = new Rectangle(b.X + 14, b.Y + (b.Height - 40) / 2, 40, 40);

            FillRound(g, avatar, 14, ChipBg[idx]);

            string initial = designation.Length > 0 ? designation.Substring(0, 1).ToUpperInvariant() : "?";

            TextRenderer.DrawText(g, initial, FontAvatar, avatar, ChipFg[idx],
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            int tx = avatar.Right + 12;
            int tw = Math.Max(10, b.Right - tx - 8);

            const TextFormatFlags flags =
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;

            TextRenderer.DrawText(g, designation, FontBold,
                new Rectangle(tx, b.Y + 10, tw, 20), Ink, flags);

            TextRenderer.DrawText(g, reference, FontSub,
                new Rectangle(tx, b.Y + 30, tw, 18), Muted, flags);
        }

        private void DrawStockCell(Graphics g, Rectangle b, int q, int seuil, int cible)
        {
            bool low = q <= seuil;
            int x = b.X + 14;

            const TextFormatFlags flags =
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;

            string qs = q.ToString("N0");
            Size qsz = TextRenderer.MeasureText(g, qs, FontNum, new Size(int.MaxValue, int.MaxValue), flags);

            TextRenderer.DrawText(g, qs, FontNum,
                new Rectangle(x, b.Y + 10, qsz.Width + 2, 20), low ? Danger : Ink, flags);

            TextRenderer.DrawText(g, " / " + cible.ToString("N0"), FontSub,
                new Rectangle(x + qsz.Width, b.Y + 10, 80, 20), Muted, flags);

            int barW = Math.Min(130, Math.Max(20, b.Width - 32));
            var track = new Rectangle(x, b.Y + 38, barW, 6);

            FillRound(g, track, 3, Track);

            if (q > 0 && cible > 0)
            {
                float ratio = Math.Min(1f, (float)q / cible);
                int fw = Math.Max(6, (int)(barW * ratio));

                FillRound(g, new Rectangle(x, track.Y, fw, 6), 3, low ? Danger : Blue);
            }
        }

        private void DrawStatusCell(Graphics g, Rectangle b, int q, int seuil)
        {
            string text;
            Color fill, fore;

            if (q <= 0)
            {
                text = "Rupture";
                fill = Danger;
                fore = Color.White;
            }
            else if (q <= seuil)
            {
                text = "Stock bas";
                fill = DangerSoft;
                fore = Danger;
            }
            else
            {
                text = "En stock";
                fill = ChipBg[1];
                fore = ChipFg[1];
            }

            Size ts = TextRenderer.MeasureText(g, text, FontPill, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);

            int h = 26;
            int w = ts.Width + 28;

            var r = new Rectangle(b.X + 14, b.Y + (b.Height - h) / 2, w, h);

            FillRound(g, r, h / 2, fill);

            TextRenderer.DrawText(g, text, FontPill, r, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private static void FillRound(Graphics g, Rectangle r, int radius, Color color)
        {
            using var path = RoundedRect(r, radius);
            using var brush = new SolidBrush(color);
            g.FillPath(brush, path);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void ApplyFilter()
        {
            if (dgvProduits == null || txtSearch == null)
                return;

            string q = txtSearch.Text.Trim();

            if (dgvProduits.DataSource is DataTable dt)
            {
                string escaped = q.Replace("'", "''");

                dt.DefaultView.RowFilter = q.Length == 0
                    ? ""
                    : $"Convert(Reference,'System.String') LIKE '%{escaped}%' OR Convert(Designation,'System.String') LIKE '%{escaped}%'";
            }
            else
            {
                var cm = BindingContext?[dgvProduits.DataSource] as CurrencyManager;
                cm?.SuspendBinding();

                foreach (DataGridViewRow r in dgvProduits.Rows)
                {
                    string a = r.Cells["Reference"].Value?.ToString() ?? "";
                    string b = r.Cells["Designation"].Value?.ToString() ?? "";

                    r.Visible = q.Length == 0
                        || a.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || b.Contains(q, StringComparison.OrdinalIgnoreCase);
                }

                cm?.ResumeBinding();
            }

            int shown = 0;

            foreach (DataGridViewRow r in dgvProduits.Rows)
            {
                if (r.Visible)
                    shown++;
            }

            lblCount.Text = shown + " produit" + (shown > 1 ? "s" : "") + " affiché" + (shown > 1 ? "s" : "");
        }

        private void RefreshStats()
        {
            int count = 0;
            int stock = 0;
            int low = 0;
            decimal valeur = 0;

            foreach (DataGridViewRow r in dgvProduits.Rows)
            {
                if (r.IsNewRow)
                    continue;

                count++;

                int.TryParse(
                    Convert.ToString(r.Cells["Quantite"].Value, CultureInfo.InvariantCulture),
                    out int q
                );

                decimal.TryParse(
                    Convert.ToString(r.Cells["PrixAchat"].Value, CultureInfo.InvariantCulture),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal p
                );

                int.TryParse(
                    Convert.ToString(r.Cells["SeuilMinimum"].Value, CultureInfo.InvariantCulture),
                    out int seuil
                );

                stock += q;
                valeur += q * p;

                if (q <= seuil)
                    low++;
            }

            statProduits.Text = count.ToString("N0");
            statStock.Text = stock.ToString("N0");
            statValeur.Text = valeur.ToString("N2");
            statAlerte.Text = low.ToString("N0");
        }

        // =====================================================
        //  FORM STATE
        // =====================================================

        private void SetMode(bool editing)
        {
            txtRef.Enabled = !editing;
            btnAdd.Enabled = !editing;
            btnUpdate.Enabled = editing;
            btnDelete.Enabled = editing;

            lblMode.Text = editing ? "MODIFICATION" : "NOUVEAU";
            lblMode.ForeColor = editing ? Blue : Muted;
            pnlMode.FillColor = editing ? Color.White : SoftGrey;
        }

        private void ClearFields()
        {
            txtRef.Clear();
            txtDesignation.Clear();
            txtQuantite.Clear();
            txtPrix.Clear();
            txtSeuilMinimum.Text = "5";
            txtStockCible.Text = "20";

            dgvProduits.ClearSelection();

            SetMode(false);
            txtRef.Focus();
        }

        private void DgvProduits_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvProduits.Rows[e.RowIndex];

            txtRef.Text = row.Cells["Reference"].Value?.ToString() ?? string.Empty;
            txtDesignation.Text = row.Cells["Designation"].Value?.ToString() ?? string.Empty;
            txtQuantite.Text = row.Cells["Quantite"].Value?.ToString() ?? "0";
            txtPrix.Text = row.Cells["PrixAchat"].Value?.ToString() ?? "0";
            txtSeuilMinimum.Text = row.Cells["SeuilMinimum"].Value?.ToString() ?? "5";
            txtStockCible.Text = row.Cells["StockCible"].Value?.ToString() ?? "20";

            SetMode(true);
        }

        // =====================================================
        //  ACTIONS (unchanged logic)
        // =====================================================

        private bool TryReadForm(
            out string reference,
            out string designation,
            out int qte,
            out decimal prix,
            out int seuilMinimum,
            out int stockCible)
        {
            reference = txtRef.Text.Trim();
            designation = txtDesignation.Text.Trim();
            qte = 0;
            prix = 0;
            seuilMinimum = 0;
            stockCible = 0;

            if (reference.Length == 0 || designation.Length == 0)
            {
                Warn("Veuillez remplir au moins la référence et la désignation.");
                return false;
            }

            if (!int.TryParse(txtQuantite.Text, out qte) || qte < 0)
            {
                Warn("La quantité doit être un nombre entier positif.");
                txtQuantite.Focus();
                return false;
            }

            string rawPrix = txtPrix.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(
                rawPrix,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out prix) || prix < 0)
            {
                Warn("Le prix d'achat doit être un nombre positif.");
                txtPrix.Focus();
                return false;
            }

            if (!int.TryParse(txtSeuilMinimum.Text, out seuilMinimum) || seuilMinimum < 0)
            {
                Warn("Le seuil minimum doit être un nombre entier positif.");
                txtSeuilMinimum.Focus();
                return false;
            }

            if (!int.TryParse(txtStockCible.Text, out stockCible) ||
                stockCible <= seuilMinimum)
            {
                Warn("Le stock cible doit être supérieur au seuil minimum.");
                txtStockCible.Focus();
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
                if (!TryReadForm(
                    out string reference,
                    out string designation,
                    out int qte,
                    out decimal prix,
                    out int seuilMinimum,
                    out int stockCible))
                    return;

                Produit p = new Produit(
                    reference,
                    designation,
                    qte,
                    prix,
                    seuilMinimum,
                    stockCible
                );

                controller.ajouter(p);

                LoadData();
                ClearFields();

                Info("Produit ajouté avec succès !");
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
                if (!TryReadForm(
                    out string reference,
                    out string designation,
                    out int qte,
                    out decimal prix,
                    out int seuilMinimum,
                    out int stockCible))
                    return;

                Produit p = new Produit(
                    reference,
                    designation,
                    qte,
                    prix,
                    seuilMinimum,
                    stockCible
                );

                controller.update(p);

                LoadData();
                ClearFields();

                Info("Produit modifié avec succès !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRef.Text))
            {
                Warn("Veuillez sélectionner un produit à supprimer.");
                return;
            }

            var confirm = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce produit ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                controller.delete(txtRef.Text.Trim());

                LoadData();
                ClearFields();

                Info("Produit supprimé avec succès !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Connexion.IsForeignKeyViolation(ex)
                        ? "Impossible de supprimer ce produit car il est utilisé dans une autre table."
                        : "Impossible de supprimer ce produit.",
                    "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
