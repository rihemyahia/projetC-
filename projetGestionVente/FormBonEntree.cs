using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Model;
using projetGestionVente.Controller;

namespace projetGestionVente
{
    public class FormBonEntree : Form
    {
        // ---------- Palette (identical to FormProduits / FormBonAchat / FormInventaire) ----------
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

        // ---------- Controls ----------
        private Guna2TextBox txtNumero = null!;
        private ComboBox cbBonAchat = null!;
        private Guna2DataGridView dgvLignes = null!;
        private Guna2Button btnSave = null!, btnClear = null!;
        private Label lblFournisseur = null!, lblCount = null!, lblTotal = null!;

        private readonly BonEntreeController controller = new BonEntreeController();
        private List<BonAchat> bonsDisponibles = new List<BonAchat>();

        public FormBonEntree()
        {
            Text = "Gestion des réceptions";
            Size = new Size(1320, 800);
            MinimumSize = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageBack;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            BuildInterface();
            LoadBonsAchat();
        }

        // =====================================================
        // UI
        // =====================================================
        private void BuildInterface()
        {
            // ---------------- Header card (same style as other forms) ----------------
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
                Text = "\uE7B8", // package MDL2 glyph
                Font = new Font(IconFont, 13f),
                ForeColor = Blue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Réception des marchandises",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(80, 14),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Enregistrez les quantités réellement livrées par le fournisseur",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(82, 50),
                AutoSize = true
            });

            Controls.Add(headerHost);

            // ---------------- Workspace area ----------------
            var area = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = PageBack,
                Padding = new Padding(28, 0, 28, 20)
            };
            Controls.Add(area);
            area.BringToFront();

            // ---------------- Main card ----------------
            var mainCard = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Padding = new Padding(24, 20, 24, 20)
            };
            area.Controls.Add(mainCard);

            int x = 24, y = 20;

            mainCard.Controls.Add(new Label
            {
                Text = "1. Informations de réception",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            y += 34;

            // Reception number
            mainCard.Controls.Add(FieldLabel("NUMÉRO DU BON D'ENTRÉE", x, y));
            txtNumero = FieldBox(x, y + 20, 300, "Ex : BE-2026-001");
            txtNumero.ReadOnly = true;
            txtNumero.Text = "BE-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            mainCard.Controls.Add(txtNumero);

            // Purchase order selection
            mainCard.Controls.Add(FieldLabel("BON D'ACHAT À RÉCEPTIONNER", 348, y));
            cbBonAchat = StyledCombo(348, y + 20, 300);
            cbBonAchat.SelectedIndexChanged += CbBonAchat_SelectedIndexChanged;
            mainCard.Controls.Add(cbBonAchat);

            // Supplier information
            mainCard.Controls.Add(FieldLabel("FOURNISSEUR", 672, y));

            var fournisseurBox = new Guna2Panel
            {
                Location = new Point(672, y + 20),
                Size = new Size(300, 42),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BorderColor = SideBorder,
                BorderThickness = 1,
                BackColor = Card
            };
            mainCard.Controls.Add(fournisseurBox);

            lblFournisseur = new Label
            {
                Text = "Sélectionnez un bon",
                Dock = DockStyle.Fill,
                ForeColor = Blue,
                Font = new Font("Segoe UI Semibold", 9.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                BackColor = Color.Transparent
            };
            fournisseurBox.Controls.Add(lblFournisseur);

            // Separator
            y += 84;

            mainCard.Controls.Add(new Panel
            {
                Location = new Point(x, y),
                Size = new Size(1030, 1),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = SideBorder
            });

            y += 18;

            mainCard.Controls.Add(new Label
            {
                Text = "2. Produits à réceptionner",
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Ink,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            mainCard.Controls.Add(new Label
            {
                Text = "Saisissez uniquement les quantités livrées aujourd'hui.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Muted,
                Location = new Point(x, y + 24),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            // ---------------- Products grid ----------------
            dgvLignes = new Guna2DataGridView
            {
                Location = new Point(0, y + 54),
                Size = new Size(1030, 300),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = Card,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = false,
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
            dgvLignes.RowTemplate.Height = 46;

            // Soft grey header band
            dgvLignes.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvLignes.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvLignes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8f);
            dgvLignes.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            dgvLignes.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            dgvLignes.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvLignes.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvLignes.DefaultCellStyle.ForeColor = Ink;
            dgvLignes.DefaultCellStyle.BackColor = Card;
            dgvLignes.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvLignes.DefaultCellStyle.SelectionForeColor = Ink;
            dgvLignes.DefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            // Columns
            dgvLignes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProduitRef",
                HeaderText = "RÉFÉRENCE PRODUIT",
                ReadOnly = true,
                FillWeight = 150
            });
            dgvLignes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "QuantiteRestante",
                HeaderText = "QTÉ RESTANTE",
                ReadOnly = true,
                FillWeight = 100
            });
            dgvLignes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "QuantiteRecue",
                HeaderText = "QTÉ REÇUE",
                ReadOnly = false,
                FillWeight = 100
            });
            dgvLignes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PrixUnitaire",
                HeaderText = "PRIX UNITAIRE (TND)",
                ReadOnly = true,
                FillWeight = 100
            });

            dgvLignes.Columns["QuantiteRestante"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLignes.Columns["QuantiteRecue"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLignes.Columns["PrixUnitaire"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvLignes.Columns["QuantiteRestante"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLignes.Columns["QuantiteRecue"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLignes.Columns["PrixUnitaire"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvLignes.Columns["PrixUnitaire"].DefaultCellStyle.Format = "N2";

            // Editable cell: soft grey background; focus will highlight
            dgvLignes.Columns["QuantiteRecue"].DefaultCellStyle.BackColor = SoftGrey;
            dgvLignes.Columns["QuantiteRecue"].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            dgvLignes.Columns["QuantiteRecue"].DefaultCellStyle.ForeColor = Ink;

            // Row separators (painted like other forms)
            dgvLignes.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
                using (var pen = new Pen(RowLine))
                    e.Graphics!.DrawLine(pen, e.CellBounds.X, e.CellBounds.Bottom - 1,
                        e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
            };

            // Row hover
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

            dgvLignes.CellEndEdit += (s, e) => UpdateTotal();

            mainCard.Controls.Add(dgvLignes);

            // ---------------- Footer bar ----------------
            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 92,
                BackColor = PageBack,
                Padding = new Padding(0, 12, 0, 16)
            };
            area.Controls.Add(footer);
            footer.BringToFront();

            // Stats + total pill (left)
            var statsPill = new Guna2Panel
            {
                Size = new Size(420, 52),
                Location = new Point(0, 6),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BackColor = PageBack
            };
            footer.Controls.Add(statsPill);

            lblCount = new Label
            {
                Text = "0 produit(s)",
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 9f),
                Location = new Point(18, 8),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            statsPill.Controls.Add(lblCount);

            lblTotal = new Label
            {
                Text = "Total réception : 0.00 TND",
                ForeColor = Muted,
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(18, 28),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            statsPill.Controls.Add(lblTotal);

            // Action buttons (right-aligned)
            btnClear = ActionButton("↺  Actualiser", SoftGrey, Ink, CardBorder, RowHover,
                new Point(footer.Width - 360, 10), new Size(160, 44));
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.Click += (s, e) => LoadBonsAchat();
            footer.Controls.Add(btnClear);

            btnSave = ActionButton("✓  Enregistrer la réception", Blue, Color.White, Color.Empty, BlueHover,
                new Point(footer.Width - 230, 10), new Size(230, 44));
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Click += BtnSave_Click;
            footer.Controls.Add(btnSave);

            // Reposition buttons on resize
            footer.Resize += (s, e) =>
            {
                btnClear.Location = new Point(footer.Width - 360, 10);
                btnSave.Location = new Point(footer.Width - 230, 10);
            };

            // Ensure grid fills vertically as window grows
            area.Resize += (s, e) =>
            {
                int gridTop = dgvLignes.Top;
                int availableH = mainCard.ClientSize.Height - gridTop - 20;
                if (availableH > 120)
                    dgvLignes.Height = availableH;
            };
        }

        // =====================================================
        // Shared control builders (identical to other forms)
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
        // LOAD PURCHASE ORDERS
        // =====================================================
        private void LoadBonsAchat()
        {
            try
            {
                bonsDisponibles = controller.GetBonsAchatDisponibles();

                cbBonAchat.DataSource = null;
                cbBonAchat.DisplayMember = "Numero";
                cbBonAchat.DataSource = bonsDisponibles;

                dgvLignes.Rows.Clear();

                if (bonsDisponibles.Count == 0)
                {
                    lblFournisseur.Text = "Aucun bon à réceptionner";
                    lblCount.Text = "0 produit(s)";
                    UpdateTotal();

                    MessageBox.Show(
                        "Il n'existe aucun bon d'achat avec des quantités restantes.",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    DisplaySelectedBon();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des bons d'achat : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void CbBonAchat_SelectedIndexChanged(object? sender, EventArgs e)
        {
            DisplaySelectedBon();
        }

        // =====================================================
        // DISPLAY SELECTED PURCHASE ORDER
        // =====================================================
        private void DisplaySelectedBon()
        {
            BonAchat bon = cbBonAchat.SelectedItem as BonAchat;

            dgvLignes.Rows.Clear();

            if (bon == null)
            {
                lblFournisseur.Text = "Aucun fournisseur";
                lblCount.Text = "0 produit(s)";
                UpdateTotal();
                return;
            }

            lblFournisseur.Text = bon.NomFournisseur;

            foreach (LigneBonAchat ligne in bon.Lignes)
            {
                int index = dgvLignes.Rows.Add(
                    ligne.ProduitRef,
                    ligne.Quantite,
                    0,
                    ligne.PrixAchat
                );

                // Keep the original purchase line for saving.
                dgvLignes.Rows[index].Tag = ligne;
            }

            lblCount.Text = bon.Lignes.Count + " produit(s) restant(s)";

            UpdateTotal();
        }

        // =====================================================
        // CALCULATE TOTAL
        // =====================================================
        private void UpdateTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvLignes.Rows)
            {
                int.TryParse(Convert.ToString(row.Cells["QuantiteRecue"].Value), out int quantite);
                decimal.TryParse(
                    Convert.ToString(row.Cells["PrixUnitaire"].Value),
                    NumberStyles.Any,
                    CultureInfo.CurrentCulture,
                    out decimal prix
                );

                total += quantite * prix;
            }

            lblTotal.Text = "Total réception : " + total.ToString("N2") + " TND";
        }

        // =====================================================
        // SAVE RECEPTION
        // =====================================================
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                BonAchat bonAchat = cbBonAchat.SelectedItem as BonAchat;

                if (bonAchat == null)
                {
                    MessageBox.Show(
                        "Veuillez sélectionner un bon d'achat.",
                        "Attention",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNumero.Text))
                {
                    MessageBox.Show(
                        "Veuillez saisir le numéro du bon d'entrée.",
                        "Attention",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtNumero.Focus();
                    return;
                }

                dgvLignes.EndEdit();

                List<LigneBonEntree> lignes = new List<LigneBonEntree>();

                foreach (DataGridViewRow row in dgvLignes.Rows)
                {
                    string valeur = Convert.ToString(row.Cells["QuantiteRecue"].Value) ?? "0";

                    if (!int.TryParse(valeur, out int qte))
                    {
                        MessageBox.Show(
                            "Veuillez saisir des quantités entières valides.",
                            "Attention",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    if (qte < 0)
                    {
                        MessageBox.Show(
                            "Une quantité ne peut pas être négative.",
                            "Attention",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    if (qte == 0)
                        continue;

                    LigneBonAchat ligneAchat = row.Tag as LigneBonAchat;

                    if (ligneAchat == null)
                        continue;

                    lignes.Add(new LigneBonEntree
                    {
                        ProduitRef = ligneAchat.ProduitRef,
                        Quantite = qte,
                        PrixUnitaire = ligneAchat.PrixAchat
                    });
                }

                if (lignes.Count == 0)
                {
                    MessageBox.Show(
                        "Saisissez au moins une quantité réceptionnée.",
                        "Attention",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                BonEntree bonEntree = new BonEntree
                {
                    Numero = txtNumero.Text.Trim(),
                    BonAchatId = bonAchat.Id,
                    Fournisseur = bonAchat.NomFournisseur,
                    DateDoc = DateTime.Now,
                    Utilisateur = Session.CurrentUser?.Username ?? "Admin",
                    Statut = "Reçu",
                    Lignes = lignes
                };

                controller.CreerBonEntree(bonEntree);

                MessageBox.Show(
                    "Réception enregistrée avec succès !\nLe stock et le CMP ont été mis à jour.",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtNumero.Text = "BE-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                LoadBonsAchat();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la réception : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}