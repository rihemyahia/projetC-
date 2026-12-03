
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;
using Model;

namespace projetGestionVente
{
    public class FormFacture : Form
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

        private static readonly Color Danger = Color.FromArgb(160, 62, 72);
        private static readonly Color DangerSoft = Color.FromArgb(246, 231, 233);

        private const int Radius = 24;
        private const string IconFont = "Segoe MDL2 Assets";

        // ---------- Controls ----------
        private Guna2ComboBox cbxClients = null!, cbxProduits = null!;
        private Guna2TextBox txtNumero = null!, txtQuantite = null!, txtPrixVente = null!;

        private Guna2Button btnAjouterLigne = null!, btnEnregistrer = null!, btnNewClient = null!;

        private Guna2DataGridView dgvPanier = null!;
        private Label lblTotal = null!;
        private Label lblTotalCaption = null!;

        private readonly ProduitController prodCtrl = new ProduitController();
        private readonly FactureController facCtrl = new FactureController();
        private readonly ClientController clientCtrl = new ClientController();
        private readonly DevisController devisCtrl = new DevisController();

        private readonly Facture currentFacture = new Facture();
        private readonly bool devisMode;

        public FormFacture()
            : this(false)
        {
        }

        public FormFacture(bool devisMode)
        {
            this.devisMode = devisMode;
            Text = devisMode ? "Nouveau devis" : "Nouvelle facture";
            Rectangle workingArea = Screen.FromPoint(Cursor.Position).WorkingArea;
            int minimumWidth = Math.Min(1000, Math.Max(640, workingArea.Width - 16));
            int minimumHeight = Math.Min(680, Math.Max(520, workingArea.Height - 16));
            MinimumSize = new Size(minimumWidth, minimumHeight);
            Size = new Size(
                Math.Max(minimumWidth, Math.Min(1280, workingArea.Width - 24)),
                Math.Max(minimumHeight, Math.Min(820, workingArea.Height - 24)));
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageBack;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            currentFacture.Numero = (devisMode ? "DEV-" : "FAC-") + DateTime.Now.ToString("yyyyMMddHHmmss");
            currentFacture.Utilisateur = Session.CurrentUser?.Username ?? "Inconnu";
            currentFacture.DateCreation = DateTime.Now;

            BuildHeader();
            BuildMainLayout();

            LoadClients();
            LoadProduits();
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
                Text = devisMode ? "Nouveau devis" : "Nouvelle facture",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(80, 14),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Sélectionnez un client et ajoutez des produits au panier",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(82, 50),
                AutoSize = true
            });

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

            // ----- LEFT CARD -----
            var leftCard = new Guna2Panel
            {
                Location = new Point(0, 0),
                Size = new Size(380, 700),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Padding = new Padding(24, 20, 24, 20)
            };

            area.Controls.Add(leftCard);

            int x = 24, y = 20;

            leftCard.Controls.Add(new Label
            {
                Text = "1. Informations Client",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            y += 34;

            leftCard.Controls.Add(FieldLabel("CLIENT", x, y));

            cbxClients = new Guna2ComboBox
            {
                Location = new Point(x, y + 20),
                Size = new Size(284, 42),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                BackColor = Card,
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            leftCard.Controls.Add(cbxClients);

            btnNewClient = new Guna2Button
            {
                Text = "+",
                Location = new Point(x + 290, y + 20),
                Size = new Size(42, 42),
                BorderRadius = 21,
                FillColor = Blue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 14f),
                Cursor = Cursors.Hand,
                Animated = true
            };

            btnNewClient.HoverState.FillColor = BlueHover;

            btnNewClient.Click += (s, e) =>
            {
                new FormClient().ShowDialog();
                LoadClients();
            };

            leftCard.Controls.Add(btnNewClient);

            y += 72;

            leftCard.Controls.Add(FieldLabel(devisMode ? "N° DEVIS" : "N° FACTURE", x, y));

            txtNumero = FieldBox(x, y + 20, 332, "");
            txtNumero.Text = currentFacture.Numero;
            txtNumero.ReadOnly = true;

            leftCard.Controls.Add(txtNumero);

            y += 80;

            leftCard.Controls.Add(new Panel
            {
                Location = new Point(x, y),
                Size = new Size(340, 1),
                BackColor = SideBorder
            });

            y += 18;

            leftCard.Controls.Add(new Label
            {
                Text = "2. Ajouter des articles",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            y += 32;

            leftCard.Controls.Add(FieldLabel("PRODUIT", x, y));

            cbxProduits = new Guna2ComboBox
            {
                Location = new Point(x, y + 20),
                Size = new Size(332, 42),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                BackColor = Card,
                ForeColor = Ink,
                Font = new Font("Segoe UI", 10f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cbxProduits.SelectedIndexChanged += CbxProduits_SelectedIndexChanged;

            leftCard.Controls.Add(cbxProduits);

            y += 72;

            leftCard.Controls.Add(FieldLabel("QUANTITÉ", x, y));

            txtQuantite = FieldBox(x, y + 20, 152, "1");
            leftCard.Controls.Add(txtQuantite);

            leftCard.Controls.Add(FieldLabel("PRIX VENTE (DT)", x + 180, y));

            txtPrixVente = FieldBox(x + 180, y + 20, 152, "0.00");
            leftCard.Controls.Add(txtPrixVente);

            y += 80;

            btnAjouterLigne = ActionButton(
                devisMode ? "＋  Ajouter au devis" : "＋  Ajouter à la facture",
                Blue,
                Color.White,
                Color.Empty,
                BlueHover,
                new Point(x, y),
                new Size(210, 40)
            );

            btnAjouterLigne.Click += BtnAjouterLigne_Click;

            leftCard.Controls.Add(btnAjouterLigne);

            // ----- RIGHT CARD -----
            var rightCard = new Guna2Panel
            {
                Location = new Point(404, 0),
                Size = new Size(850, 640),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Padding = new Padding(14, 16, 14, 16)
            };

            area.Controls.Add(rightCard);

            rightCard.Controls.Add(new Label
            {
                Text = devisMode ? "Contenu du devis" : "Panier de la facture",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(18, 16),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            // =====================================================
            // DATAGRIDVIEW
            // =====================================================
            dgvPanier = new Guna2DataGridView
            {
                Location = new Point(14, 48),
                Size = new Size(rightCard.Width - 28, rightCard.Height - 180),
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
                ColumnHeadersHeight = 44,

                EnableHeadersVisualStyles = false,
                GridColor = Card,
                Cursor = Cursors.Hand
            };

            dgvPanier.RowTemplate.Height = 48;

            dgvPanier.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvPanier.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvPanier.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.5f);
            dgvPanier.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            dgvPanier.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            dgvPanier.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgvPanier.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvPanier.DefaultCellStyle.ForeColor = Ink;
            dgvPanier.DefaultCellStyle.BackColor = Card;
            dgvPanier.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvPanier.DefaultCellStyle.SelectionForeColor = Ink;
            dgvPanier.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgvPanier.CellPainting += (s, e) =>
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

            dgvPanier.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvPanier.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowHover;
            };

            dgvPanier.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvPanier.Rows.Count)
                    dgvPanier.Rows[e.RowIndex].DefaultCellStyle.BackColor = Card;
            };

            // Column sizing and formatting
            dgvPanier.DataBindingComplete += (s, e) =>
            {
                if (dgvPanier.Columns.Contains("ProduitRef"))
                {
                    var col = dgvPanier.Columns["ProduitRef"];

                    col.HeaderText = "RÉFÉRENCE";
                    col.MinimumWidth = 85;
                    col.FillWeight = 130;

                    col.DefaultCellStyle.Font =
                        new Font("Segoe UI Semibold", 9.5f);
                }

                if (dgvPanier.Columns.Contains("Designation"))
                {
                    var col = dgvPanier.Columns["Designation"];

                    col.HeaderText = "DÉSIGNATION";
                    col.MinimumWidth = 120;
                    col.FillWeight = 230;
                }

                if (dgvPanier.Columns.Contains("Quantite"))
                {
                    var col = dgvPanier.Columns["Quantite"];

                    col.HeaderText = "QTÉ";
                    col.MinimumWidth = 48;
                    col.FillWeight = 75;

                    col.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    col.HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvPanier.Columns.Contains("PrixVente"))
                {
                    var col = dgvPanier.Columns["PrixVente"];

                    col.HeaderText = "PRIX VENTE";
                    col.MinimumWidth = 85;
                    col.FillWeight = 120;

                    col.DefaultCellStyle.Format = "N2";

                    col.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                    col.HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                }

                if (dgvPanier.Columns.Contains("SousTotal"))
                {
                    var col = dgvPanier.Columns["SousTotal"];

                    col.HeaderText = "SOUS-TOTAL";
                    col.MinimumWidth = 90;
                    col.FillWeight = 130;

                    col.DefaultCellStyle.Format = "N2";

                    col.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                    col.HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                    col.DefaultCellStyle.Font =
                        new Font("Segoe UI Semibold", 9.5f);
                }
            };

            rightCard.Controls.Add(dgvPanier);

            // =====================================================
            // TOTAL BAR
            // =====================================================
            var totalBar = new Guna2Panel
            {
                Location = new Point(14, rightCard.Height - 116),
                Size = new Size(rightCard.Width - 28, 64),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BackColor = Card
            };

            rightCard.Controls.Add(totalBar);

            lblTotalCaption = new Label
            {
                Text = "TOTAL HT",
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = Muted,
                Location = new Point(18, 22),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            totalBar.Controls.Add(lblTotalCaption);

            lblTotal = new Label
            {
                Text = "0.00 DT",
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = Ink,
                Location = new Point(totalBar.Width - 200, 16),
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = false,
                Size = new Size(180, 32),
                BackColor = Color.Transparent
            };

            totalBar.Controls.Add(lblTotal);

            // =====================================================
            // SAVE BUTTON
            // =====================================================
            btnEnregistrer = ActionButton(
                devisMode ? "✓  Enregistrer le devis" : "✓  Enregistrer la facture",
                Blue,
                Color.White,
                Color.Empty,
                BlueHover,
                new Point(rightCard.Width - 234, rightCard.Height - 44),
                new Size(220, 40)
            );

            btnEnregistrer.Click += BtnEnregistrer_Click;

            rightCard.Controls.Add(btnEnregistrer);

            // =====================================================
            // RESPONSIVE RESIZE
            // =====================================================
            void LayoutRightCard()
            {
                int innerWidth = Math.Max(0, rightCard.ClientSize.Width - 28);
                int buttonTop = rightCard.ClientSize.Height - 16 - 40;
                int totalTop = buttonTop - 10 - 58;

                btnEnregistrer.Location = new Point(
                    rightCard.ClientSize.Width - 14 - btnEnregistrer.Width,
                    buttonTop);

                totalBar.Location = new Point(14, totalTop);
                totalBar.Size = new Size(innerWidth, 58);
                lblTotal.Location = new Point(totalBar.Width - 198, 13);

                dgvPanier.Location = new Point(14, 48);
                dgvPanier.Size = new Size(
                    innerWidth,
                    Math.Max(100, totalTop - 58)
                );
            }

            rightCard.Resize += (s, e) => LayoutRightCard();
            LayoutRightCard();

            area.Resize += (s, e) =>
            {
                const int leftW = 380;
                const int gap = 24;
                int cardH = Math.Max(420, area.ClientSize.Height);

                leftCard.Size = new Size(leftW, cardH);

                rightCard.Location = new Point(leftW + gap, 0);
                rightCard.Size = new Size(
                    Math.Max(420, area.ClientSize.Width - leftW - gap),
                    cardH
                );
            };
        }

        // =====================================================
        // SHARED CONTROL BUILDERS
        // =====================================================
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
        // LOGIC
        // =====================================================
        private void LoadClients()
        {
            cbxClients.Items.Clear();

            foreach (var c in clientCtrl.GetAll())
                cbxClients.Items.Add(c);
        }

        private void LoadProduits()
        {
            cbxProduits.Items.Clear();

            foreach (var p in prodCtrl.getAll())
                cbxProduits.Items.Add(p.Reference);
        }

        private void CbxProduits_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cbxProduits.SelectedIndex != -1)
            {
                string reference = cbxProduits.SelectedItem.ToString()!;

                var produit = prodCtrl.getAll()
                    .Find(p => p.Reference == reference);

                if (produit != null)
                {
                    decimal sellingPrice = produit.PrixAchat * 1.20m;

                    txtPrixVente.Text = sellingPrice.ToString("0.00");
                    txtQuantite.Text = "1";
                }
            }
        }

        private void BtnAjouterLigne_Click(object? sender, EventArgs e)
        {
            if (cbxProduits.SelectedIndex == -1 ||
                string.IsNullOrEmpty(txtQuantite.Text))
                return;

            try
            {
                string reference = cbxProduits.SelectedItem.ToString()!;

                int qte = int.Parse(txtQuantite.Text);
                decimal prix = decimal.Parse(txtPrixVente.Text);

                if (qte <= 0 || prix < 0)
                {
                    MessageBox.Show("Veuillez saisir une quantité et un prix valides.", "Attention");
                    return;
                }

                var produit = prodCtrl.getAll()
                    .Find(p => p.Reference == reference);

                if (produit == null || produit.Quantite < qte)
                {
                    MessageBox.Show(
                        $"Stock insuffisant ! Il ne reste que {produit?.Quantite ?? 0} unités.",
                        "Erreur"
                    );

                    return;
                }

                LigneFacture ligne = new LigneFacture
                {
                    ProduitRef = reference,
                    Designation = produit.Designation,
                    Quantite = qte,
                    PrixVente = prix
                };

                currentFacture.Lignes.Add(ligne);

                RefreshPanier();

                txtQuantite.Clear();
                cbxProduits.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void RefreshPanier()
        {
            dgvPanier.DataSource = null;
            dgvPanier.DataSource = currentFacture.Lignes;

            decimal total = 0;

            foreach (var l in currentFacture.Lignes)
                total += l.SousTotal;

            currentFacture.Total = total;

            lblTotal.Text = total.ToString("N2") + " DT";
            lblTotalCaption.Text = devisMode ? "TOTAL ESTIMÉ HT" : "TOTAL HT";
        }

        private void BtnEnregistrer_Click(object? sender, EventArgs e)
        {
            if (cbxClients.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un client.", "Attention");
                return;
            }

            if (currentFacture.Lignes.Count == 0)
            {
                MessageBox.Show("Le panier est vide.", "Attention");
                return;
            }

            try
            {
                if (cbxClients.SelectedItem is not Client selectedClient)
                    throw new Exception("Le client sélectionné est invalide.");
                currentFacture.ClientId = selectedClient.Id;

                DocumentVente document;
                if (devisMode)
                {
                    var devis = new Devis
                    {
                        Numero = currentFacture.Numero,
                        DateCreation = currentFacture.DateCreation,
                        ClientId = currentFacture.ClientId,
                        Utilisateur = currentFacture.Utilisateur
                    };
                    devis.Lignes.AddRange(currentFacture.Lignes.Select(l => new LigneDevis
                    {
                        ProduitRef = l.ProduitRef,
                        Designation = l.Designation,
                        Quantite = l.Quantite,
                        PrixVente = l.PrixVente
                    }));
                    devisCtrl.CreerDevis(devis);
                    document = CreerDocumentImprimable(
                        selectedClient, devis.TauxTVA, devis.TotalHT,
                        devis.MontantTVA, devis.Total, devis.Lignes.Select(l => new DocumentVenteLigne
                        {
                            Reference = l.ProduitRef,
                            Designation = l.Designation,
                            Quantite = l.Quantite,
                            PrixVente = l.PrixVente
                        }));
                }
                else
                {
                    facCtrl.CreerFacture(currentFacture);
                    document = CreerDocumentImprimable(
                        selectedClient, currentFacture.TauxTVA,
                        currentFacture.TotalHT, currentFacture.MontantTVA,
                        currentFacture.Total, currentFacture.Lignes.Select(l => new DocumentVenteLigne
                        {
                            Reference = l.ProduitRef,
                            Designation = l.Designation,
                            Quantite = l.Quantite,
                            PrixVente = l.PrixVente
                        }));
                }

                DialogResult imprimer = MessageBox.Show(
                    devisMode
                        ? "Le devis a été enregistré sans modifier le stock. Voulez-vous l'imprimer maintenant ?"
                        : "La facture a été enregistrée et le stock a été mis à jour. Voulez-vous l'imprimer maintenant ?",
                    "Enregistrement réussi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (imprimer == DialogResult.Yes)
                {
                    try
                    {
                        DocumentVentePrinter.Imprimer(document, this);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Le document a été enregistré, mais l'impression a échoué : " + ex.Message,
                            "Impression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'enregistrement : " + ex.Message,
                    "Erreur"
                );
            }
        }

        private DocumentVente CreerDocumentImprimable(
            Client client,
            decimal tauxTva,
            decimal totalHt,
            decimal montantTva,
            decimal total,
            IEnumerable<DocumentVenteLigne> lignes)
        {
            return new DocumentVente
            {
                Titre = devisMode ? "Devis" : "Facture",
                Numero = currentFacture.Numero,
                DateCreation = currentFacture.DateCreation,
                Client = client.Nom,
                Telephone = client.Telephone,
                Adresse = client.Adresse,
                Utilisateur = currentFacture.Utilisateur,
                TotalHT = totalHt,
                TauxTVA = tauxTva,
                MontantTVA = montantTva,
                Total = total,
                Lignes = lignes.ToList()
            };
        }
    }
}
