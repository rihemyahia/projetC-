
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;
using Model;

namespace projetGestionVente
{
    public partial class FormBonAchat : Form
    {
        // ---------- Palette ----------
        private static readonly Color PageBack = Color.FromArgb(250, 251, 253);
        private static readonly Color SoftGrey = Color.FromArgb(242, 245, 249);

        private static readonly Color Blue = Color.FromArgb(65, 85, 115);
        private static readonly Color BlueHover = Color.FromArgb(79, 101, 133);
        private static readonly Color BlueSoft = Color.FromArgb(91, 112, 143);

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

        // ---------- Controls ----------
        private Guna2TextBox txtNumero = null!, txtQte = null!,
            txtPrix = null!, txtSearch = null!;

        private ComboBox cbFournisseur = null!, cbProduit = null!;

        private Guna2DataGridView dgvLignes = null!, dgvBons = null!;

        private Guna2Button btnAddLigne = null!, btnRemoveLigne = null!,
            btnSave = null!, btnClear = null!;

        private Label lblTotalGeneral = null!, lblCount = null!;

        private readonly BonAchatController controller = new BonAchatController();
        private readonly FournisseurController fournisseurController = new FournisseurController();
        private readonly ProduitController produitController = new ProduitController();

        private readonly List<LigneBonAchat> lignesList =
            new List<LigneBonAchat>();

        public FormBonAchat()
        {
            Text = "Gestion des Bons d'Achat";
            Size = new Size(1320, 800);
            MinimumSize = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageBack;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            BuildHeader();
            BuildMainLayout();

            LoadCombos();
            ClearForm();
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
                Text = "\uE8CC",
                Font = new Font(IconFont, 13f),
                ForeColor = Blue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Réception & Bons d'Achat",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(80, 14),
                AutoSize = true
            });

            lblCount = new Label
            {
                Text = "Enregistrez vos approvisionnements et mettez à jour le stock automatiquement",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(82, 50),
                AutoSize = true
            };

            header.Controls.Add(lblCount);
            Controls.Add(headerHost);
        }

        // =====================================================
        // MAIN LAYOUT
        // =====================================================
        private void BuildMainLayout()
        {
            var area = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = PageBack,
                Padding = new Padding(28, 0, 28, 20)
            };

            Controls.Add(area);
            area.BringToFront();

            // LEFT CARD
            var formCard = new Guna2Panel
            {
                Location = new Point(0, 0),
                Size = new Size(520, 608),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
                BorderRadius = Radius,
                FillColor = Card,
                BorderColor = CardBorder,
                BorderThickness = 1,
                BackColor = PageBack,
                Padding = new Padding(24, 20, 24, 20)
            };

            area.Controls.Add(formCard);

            int x = 24, w = 472, y = 20;

            formCard.Controls.Add(new Label
            {
                Text = "1. Informations du Bon",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            y += 34;

            formCard.Controls.Add(FieldLabel("NUMÉRO DE BON", x, y));

            txtNumero = FieldBox(
                x, y + 20, w, "Généré automatiquement"
            );

            txtNumero.ReadOnly = true;
            txtNumero.Enabled = true;
            txtNumero.TabStop = false;

            formCard.Controls.Add(txtNumero);

            y += 68;

            formCard.Controls.Add(FieldLabel("FOURNISSEUR", x, y));

            cbFournisseur = StyledCombo(x, y + 20, w);
            formCard.Controls.Add(cbFournisseur);

            y += 70;

            formCard.Controls.Add(new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, 1),
                BackColor = SideBorder
            });

            y += 18;

            formCard.Controls.Add(new Label
            {
                Text = "2. Ajouter des articles",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            y += 32;

            formCard.Controls.Add(FieldLabel("PRODUIT", x, y));

            cbProduit = StyledCombo(x, y + 20, w);
            formCard.Controls.Add(cbProduit);

            y += 70;

            formCard.Controls.Add(FieldLabel("QUANTITÉ", x, y));

            txtQte = FieldBox(x, y + 20, 226, "0");
            formCard.Controls.Add(txtQte);

            formCard.Controls.Add(FieldLabel(
                "PRIX D'ACHAT (TND)", x + 246, y
            ));

            txtPrix = FieldBox(x + 246, y + 20, 226, "0.00");
            formCard.Controls.Add(txtPrix);

            y += 70;

            btnAddLigne = ActionButton(
                "＋  Ajouter la ligne",
                SoftGrey, Ink, CardBorder, RowHover,
                new Point(x, y), new Size(w, 42)
            );

            btnAddLigne.Click += BtnAddLigne_Click;
            formCard.Controls.Add(btnAddLigne);

            // RIGHT CARD
            var rightCard = new Guna2Panel
            {
                Location = new Point(544, 0),
                Size = new Size(720, 608),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                BorderRadius = Radius,
                FillColor = Card,
                BorderColor = CardBorder,
                BorderThickness = 1,
                BackColor = PageBack,
                Padding = new Padding(20, 16, 20, 16)
            };

            area.Controls.Add(rightCard);

            rightCard.Controls.Add(new Label
            {
                Text = "Articles inclus dans ce bon",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(20, 18),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            btnRemoveLigne = ActionButton(
                "🗑  Supprimer",
                Color.Transparent, Danger,
                Color.FromArgb(220, 200, 204), DangerSoft,
                new Point(rightCard.Width - 170, 14),
                new Size(150, 34)
            );

            btnRemoveLigne.Font = new Font("Segoe UI Semibold", 8.5f);
            btnRemoveLigne.Click += BtnRemoveLigne_Click;
            rightCard.Controls.Add(btnRemoveLigne);

            dgvLignes = new Guna2DataGridView
            {
                Location = new Point(16, 60),
                Size = new Size(rightCard.Width - 32, 440),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = Card,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                GridColor = Card,
                Cursor = Cursors.Hand
            };

            dgvLignes.RowTemplate.Height = 46;

            dgvLignes.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvLignes.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvLignes.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 8f);
            dgvLignes.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            dgvLignes.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            dgvLignes.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(14, 0, 14, 0);

            dgvLignes.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvLignes.DefaultCellStyle.ForeColor = Ink;
            dgvLignes.DefaultCellStyle.BackColor = Card;
            dgvLignes.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvLignes.DefaultCellStyle.SelectionForeColor = Ink;
            dgvLignes.DefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvLignes.CellPainting += (s, e) =>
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
                        e.CellBounds.Bottom - 1
                    );
                }

                e.Handled = true;
            };

            dgvLignes.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvLignes.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowHover;
            };

            dgvLignes.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvLignes.Rows.Count)
                    dgvLignes.Rows[e.RowIndex].DefaultCellStyle.BackColor = Card;
            };

            rightCard.Controls.Add(dgvLignes);

            // TOTAL BAR
            var totalBar = new Guna2Panel
            {
                Location = new Point(16, 512),
                Size = new Size(rightCard.Width - 32, 64),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left |
                         AnchorStyles.Right,
                BorderRadius = 16,
                FillColor = SoftGrey,
                BackColor = Card
            };

            rightCard.Controls.Add(totalBar);

            totalBar.Controls.Add(new Label
            {
                Text = "MONTANT TOTAL GLOBAL",
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = Muted,
                Location = new Point(18, 22),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            lblTotalGeneral = new Label
            {
                Text = "0.00 TND",
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = Ink,
                Location = new Point(totalBar.Width - 200, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = false,
                Size = new Size(180, 32),
                BackColor = Color.Transparent
            };

            totalBar.Controls.Add(lblTotalGeneral);

            // BOTTOM ACTIONS
            var actions = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                BackColor = PageBack,
                Padding = new Padding(0, 12, 0, 16)
            };

            area.Controls.Add(actions);
            actions.BringToFront();

            btnSave = ActionButton(
                "💾  Enregistrer le Bon d'Achat",
                Blue, Color.White, Color.Empty, BlueHover,
                new Point(0, 8), new Size(300, 46)
            );

            btnSave.Click += BtnSave_Click;
            actions.Controls.Add(btnSave);

            btnClear = ActionButton(
                "↺  Vider",
                Color.Transparent, Danger,
                Color.FromArgb(220, 200, 204), DangerSoft,
                new Point(316, 8), new Size(140, 46)
            );

            btnClear.Click += (s, e) => ClearForm();
            actions.Controls.Add(btnClear);

            // RESIZE
            area.Resize += (s, e) =>
            {
                const int gap = 24;
                int leftW = 520;

                int cardH = area.ClientSize.Height - actions.Height - 8;
                if (cardH < 300)
                    cardH = 300;

                formCard.Size = new Size(leftW, cardH);

                rightCard.Location = new Point(leftW + gap, 0);

                rightCard.Size = new Size(
                    area.ClientSize.Width - leftW - gap,
                    cardH
                );

                dgvLignes.Size = new Size(
                    rightCard.Width - 32,
                    cardH - 60 - 80
                );

                totalBar.Location = new Point(16, cardH - 74);
                totalBar.Size = new Size(rightCard.Width - 32, 64);

                lblTotalGeneral.Location =
                    new Point(totalBar.Width - 200, 16);

                btnRemoveLigne.Location =
                    new Point(rightCard.Width - 170, 14);
            };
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

        private Guna2TextBox FieldBox(
            int x, int y, int width, string placeholder)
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

        private ComboBox StyledCombo(int x, int y, int width)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 36),
                Font = new Font("Segoe UI", 9.5f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Ink,
                FlatStyle = FlatStyle.Flat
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
        // LOAD COMBOS
        // =====================================================
        private void LoadCombos()
        {
            cbFournisseur.DataSource = fournisseurController.GetAll();
            cbFournisseur.DisplayMember = "Nom";
            cbFournisseur.ValueMember = "Id";

            cbProduit.DataSource = produitController.getAll();
            cbProduit.DisplayMember = "Designation";
            cbProduit.ValueMember = "Reference";
        }

        // =====================================================
        // REFRESH NUMBER PREVIEW
        // =====================================================
        private void RefreshNumeroPreview()
        {
            try
            {
                txtNumero.Text =
                    controller.GetProchainNumeroBonAchat(DateTime.Now);
            }
            catch (Exception ex)
            {
                txtNumero.Text = "";

                MessageBox.Show(
                    "Impossible de générer le numéro du bon d'achat.\n\n" +
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // REFRESH GRID
        // =====================================================
        private void RefreshGrid()
        {
            dgvLignes.DataSource = null;
            dgvLignes.DataSource = lignesList;

            if (dgvLignes.Columns.Contains("ProduitRef"))
                dgvLignes.Columns["ProduitRef"].HeaderText = "RÉF. PRODUIT";

            if (dgvLignes.Columns.Contains("Quantite"))
                dgvLignes.Columns["Quantite"].HeaderText = "QTÉ";

            if (dgvLignes.Columns.Contains("PrixAchat"))
            {
                dgvLignes.Columns["PrixAchat"].HeaderText = "PRIX ACHAT (TND)";
                dgvLignes.Columns["PrixAchat"].DefaultCellStyle.Format = "N2";
                dgvLignes.Columns["PrixAchat"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvLignes.Columns["PrixAchat"].HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            decimal totalGlobal = 0;

            foreach (var l in lignesList)
                totalGlobal += l.Quantite * l.PrixAchat;

            lblTotalGeneral.Text = totalGlobal.ToString("N2") + " TND";
        }

        // =====================================================
        // CLEAR FORM
        // =====================================================
        private void ClearForm()
        {
            txtQte.Clear();
            txtPrix.Clear();

            lignesList.Clear();
            RefreshGrid();

            if (cbFournisseur.Items.Count > 0)
                cbFournisseur.SelectedIndex = 0;

            if (cbProduit.Items.Count > 0)
                cbProduit.SelectedIndex = 0;

            // Generate and display the next number automatically
            RefreshNumeroPreview();

            txtQte.Focus();
        }

        // =====================================================
        // ADD LINE
        // =====================================================
        private void BtnAddLigne_Click(object? sender, EventArgs e)
        {
            if (cbProduit.SelectedValue == null)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un produit valide.",
                    "Attention",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!int.TryParse(txtQte.Text.Trim(), out int qte) || qte <= 0)
            {
                MessageBox.Show(
                    "Veuillez saisir une quantité entière valide.",
                    "Attention",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtQte.Focus();
                return;
            }

            string rawPrix = txtPrix.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(
                rawPrix,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal prix) || prix < 0)
            {
                MessageBox.Show(
                    "Veuillez saisir un prix d'achat valide.",
                    "Attention",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPrix.Focus();
                return;
            }

            string refProduit = cbProduit.SelectedValue.ToString() ?? "";

            var existing = lignesList.Find(
                x => x.ProduitRef == refProduit
            );

            if (existing != null)
            {
                existing.Quantite += qte;
                existing.PrixAchat = prix;
            }
            else
            {
                lignesList.Add(new LigneBonAchat
                {
                    ProduitRef = refProduit,
                    Quantite = qte,
                    PrixAchat = prix
                });
            }

            txtQte.Clear();
            txtPrix.Clear();

            RefreshGrid();
        }

        // =====================================================
        // REMOVE LINE
        // =====================================================
        private void BtnRemoveLigne_Click(object? sender, EventArgs e)
        {
            if (dgvLignes.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une ligne à supprimer.",
                    "Attention",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            var selectedLine =
                dgvLignes.SelectedRows[0].DataBoundItem as LigneBonAchat;

            if (selectedLine != null)
            {
                lignesList.Remove(selectedLine);
                RefreshGrid();
            }
        }

        // =====================================================
        // SAVE PURCHASE ORDER
        // =====================================================
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cbFournisseur.SelectedValue == null)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un fournisseur.",
                    "Attention",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (lignesList.Count == 0)
            {
                MessageBox.Show(
                    "Le bon d'achat doit contenir au moins un article.",
                    "Attention",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            var bon = new BonAchat
            {
                // Do not send the preview number as the definitive number.
                // The controller generates the definitive number.
                FournisseurId = Convert.ToInt32(cbFournisseur.SelectedValue),
                DateAchat = DateTime.Now,
                Utilisateur = Session.CurrentUser?.Username ?? "Admin",
                Lignes = new List<LigneBonAchat>(lignesList)
            };

            btnSave.Enabled = false;

            try
            {
                controller.CreerBonAchat(bon);

                MessageBox.Show(
                    "Le bon d'achat " + bon.Numero +
                    " a été créé avec succès !\n\n" +
                    "Le stock sera mis à jour lors de la réception des produits.",
                    "Création réussie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Clear the form and display the next number
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la création du bon d'achat :\n\n" +
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                // Refresh preview in case another user used that number
                RefreshNumeroPreview();
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
    }
}
