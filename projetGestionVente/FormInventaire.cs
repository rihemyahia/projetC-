using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Model;
using projetGestionVente.Controller;

namespace projetGestionVente
{
    public class FormInventaire : Form
    {
        // ================= PALETTE =================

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

        private const int Radius = 24;
        private const string IconFont = "Segoe MDL2 Assets";

        // ================= CONTROLS =================

        private Guna2DataGridView dgvInventaire = null!;

        private Guna2Button btnEnregistrer = null!;
        private Guna2Button btnValider = null!;
        private Guna2Button btnActualiser = null!;
        private Guna2Button btnNouveau = null!;
        private Guna2Button btnModifier = null!;

        private ComboBox cmbHistorique = null!;

        private Label lblNumero = null!;
        private Label lblDate = null!;
        private Label lblTotal = null!;
        private Label lblEcart = null!;
        private Label lblInstruction = null!;

        private readonly InventaireController controller =
            new InventaireController();

        private int inventaireId = 0;
        private string statutInventaire = "";

        private bool changementSelection = false;
        private bool modeModification = false;
        private int stockReelAvantModification;

        // ================= CONSTRUCTOR =================

        public FormInventaire()
        {
            InitializeInterface();

            if (!Session.IsAdmin && !Session.IsGestionnaireStock)
            {
                MessageBox.Show(
                    "Vous n'avez pas l'autorisation d'accéder au module Inventaire.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Load += (s, e) => Close();
                return;
            }

            ChargerHistorique();
        }

        // =====================================================
        // INTERFACE
        // =====================================================

        private void InitializeInterface()
        {
            Text = "Gestion de l'inventaire";
            Rectangle workingArea = Screen.FromPoint(Cursor.Position).WorkingArea;
            int minimumWidth = Math.Min(1000, Math.Max(640, workingArea.Width - 16));
            int minimumHeight = Math.Min(640, Math.Max(520, workingArea.Height - 16));
            MinimumSize = new Size(minimumWidth, minimumHeight);
            Size = new Size(
                Math.Max(minimumWidth, Math.Min(1320, workingArea.Width - 24)),
                Math.Max(minimumHeight, Math.Min(800, workingArea.Height - 24)));
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageBack;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            // HEADER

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
                Text = "\uE9D5",
                Font = new Font(IconFont, 13f),
                ForeColor = Blue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            header.Controls.Add(chip);

            header.Controls.Add(new Label
            {
                Text = "Inventaire du stock",
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 17f),
                Location = new Point(80, 14),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Système = stock enregistré  ·  Compté = quantité observée  ·  Écart = différence",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(82, 50),
                AutoSize = true
            });

            var infoBar = new Guna2Panel
            {
                Size = new Size(340, 56),
                Location = new Point(header.Width - 364, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 16,
                FillColor = SoftGrey,
                BackColor = Card
            };

            header.Controls.Add(infoBar);

            lblNumero = new Label
            {
                Text = "Inventaire : Nouveau",
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 9f),
                Location = new Point(16, 8),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            infoBar.Controls.Add(lblNumero);

            lblDate = new Label
            {
                Text = "Date : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                ForeColor = Muted,
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(16, 30),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            infoBar.Controls.Add(lblDate);

            Controls.Add(headerHost);

            // WORKSPACE

            var area = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = PageBack,
                Padding = new Padding(28, 0, 28, 20)
            };

            Controls.Add(area);

            // FOOTER

            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 88,
                BackColor = PageBack,
                Padding = new Padding(0, 12, 0, 16)
            };

            area.Controls.Add(footer);

            // GRID CARD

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

            // HISTORY BAR

            var historyBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 78,
                BackColor = PageBack
            };

            area.Controls.Add(historyBar);

            historyBar.Controls.Add(new Label
            {
                Text = "Choisir un inventaire",
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 9.5f),
                Location = new Point(4, 8),
                AutoSize = true
            });

            cmbHistorique = new ComboBox
            {
                Location = new Point(205, 4),
                Size = new Size(390, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f),
                BackColor = Card,
                ForeColor = Ink,
                FormattingEnabled = true
            };

            // Display inventory information in the ComboBox.

            cmbHistorique.Format += (s, e) =>
            {
                if (e.ListItem is Inventaire inv)
                {
                    e.Value =
                        $"Inventaire #{inv.Id} - " +
                        $"{inv.DateInventaire:dd/MM/yyyy} - " +
                        $"{inv.Statut}";
                }
            };

            cmbHistorique.SelectedIndexChanged +=
                CmbHistorique_SelectedIndexChanged;

            historyBar.Controls.Add(cmbHistorique);

            btnNouveau = ActionButton(
                "+  Nouvel inventaire",
                Blue,
                Color.White,
                Color.Empty,
                BlueHover,
                new Point(historyBar.Width - 190, 1),
                new Size(180, 42));

            btnNouveau.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNouveau.Click += BtnNouveau_Click;
            historyBar.Controls.Add(btnNouveau);

            lblInstruction = new Label
            {
                Text = "Choisissez un inventaire ou commencez-en un nouveau.",
                Location = new Point(4, 43),
                Size = new Size(920, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Muted,
                Font = new Font("Segoe UI", 8.5f),
                BackColor = PageBack,
                AutoEllipsis = true
            };
            historyBar.Controls.Add(lblInstruction);

            // DATAGRIDVIEW

            dgvInventaire = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Card,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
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

            dgvInventaire.RowTemplate.Height = 46;

            dgvInventaire.ColumnHeadersDefaultCellStyle.BackColor = SoftGrey;
            dgvInventaire.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            dgvInventaire.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 8f);
            dgvInventaire.ColumnHeadersDefaultCellStyle.SelectionBackColor = SoftGrey;
            dgvInventaire.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            dgvInventaire.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(8, 0, 8, 0);

            dgvInventaire.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvInventaire.DefaultCellStyle.ForeColor = Ink;
            dgvInventaire.DefaultCellStyle.BackColor = Card;
            dgvInventaire.DefaultCellStyle.SelectionBackColor = RowSelected;
            dgvInventaire.DefaultCellStyle.SelectionForeColor = Ink;
            dgvInventaire.DefaultCellStyle.Padding = new Padding(14, 0, 14, 0);

            dgvInventaire.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProduitRef",
                HeaderText = "RÉFÉRENCE",
                ReadOnly = true,
                FillWeight = 180
            });

            dgvInventaire.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StockTheorique",
                HeaderText = "SYSTÈME",
                ReadOnly = true,
                FillWeight = 95,
                MinimumWidth = 72
            });

            dgvInventaire.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StockReel",
                HeaderText = "COMPTÉ",
                ReadOnly = false,
                FillWeight = 105,
                MinimumWidth = 72
            });

            dgvInventaire.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Difference",
                HeaderText = "ÉCART",
                ReadOnly = true,
                FillWeight = 75,
                MinimumWidth = 56
            });

            dgvInventaire.Columns["StockTheorique"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvInventaire.Columns["StockReel"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvInventaire.Columns["Difference"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvInventaire.Columns["StockTheorique"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvInventaire.Columns["StockReel"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvInventaire.Columns["Difference"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvInventaire.CellPainting += (s, e) =>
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

            dgvInventaire.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvInventaire.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        RowHover;
            };

            dgvInventaire.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 &&
                    e.RowIndex < dgvInventaire.Rows.Count)
                {
                    dgvInventaire.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        Card;
                }
            };

            dgvInventaire.CellBeginEdit += DgvInventaire_CellBeginEdit;
            dgvInventaire.CellEndEdit += DgvInventaire_CellEndEdit;

            gridCard.Controls.Add(dgvInventaire);

            // FOOTER STATISTICS

            var statsPill = new Guna2Panel
            {
                Size = new Size(360, 52),
                Location = new Point(0, 6),
                BorderRadius = 16,
                FillColor = SoftGrey,
                BackColor = PageBack
            };

            footer.Controls.Add(statsPill);

            lblTotal = new Label
            {
                Text = "Nombre de produits : 0",
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 9f),
                Location = new Point(18, 8),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            statsPill.Controls.Add(lblTotal);

            lblEcart = new Label
            {
                Text = "Produits avec écart : 0",
                ForeColor = Muted,
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(18, 28),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            statsPill.Controls.Add(lblEcart);

            // MODIFIER

            btnModifier = ActionButton(
                "✎  Modifier",
                SoftGrey,
                Ink,
                CardBorder,
                RowHover,
                new Point(footer.Width - 684, 10),
                new Size(140, 42));

            btnModifier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnModifier.Click += BtnModifier_Click;
            btnModifier.Enabled = false;

            footer.Controls.Add(btnModifier);

            // ACTUALISER

            btnActualiser = ActionButton(
                "↺  Recharger",
                SoftGrey,
                Ink,
                CardBorder,
                RowHover,
                new Point(footer.Width - 520, 10),
                new Size(120, 42));

            btnActualiser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualiser.Click += BtnActualiser_Click;

            footer.Controls.Add(btnActualiser);

            // ENREGISTRER

            btnEnregistrer = ActionButton(
                "💾  Enregistrer",
                Blue,
                Color.White,
                Color.Empty,
                BlueHover,
                new Point(footer.Width - 356, 10),
                new Size(160, 42));

            btnEnregistrer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEnregistrer.Click += BtnEnregistrer_Click;

            footer.Controls.Add(btnEnregistrer);

            // VALIDER

            btnValider = ActionButton(
                "Valider l'inventaire",
                Blue,
                Color.White,
                Color.Empty,
                BlueHover,
                new Point(footer.Width - 172, 10),
                new Size(190, 42));

            btnValider.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnValider.Click += BtnValider_Click;
            btnValider.Enabled = false;

            footer.Controls.Add(btnValider);

            // FOOTER RESIZE

            footer.Resize += (s, e) =>
            {
                PositionnerActionsFooter(footer);
            };

            PositionnerActionsFooter(footer);

            area.Controls.SetChildIndex(gridCard, 0);
            area.Controls.SetChildIndex(footer, 1);
            area.Controls.SetChildIndex(historyBar, 2);
        }

        // =====================================================
        // BUTTON BUILDER
        // =====================================================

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

        private void PositionnerActionsFooter(Panel footer)
        {
            int startX = Math.Max(0, footer.ClientSize.Width - 640);
            const int y = 10;

            btnModifier.Location = new Point(startX, y);
            btnActualiser.Location = new Point(startX + 150, y);
            btnEnregistrer.Location = new Point(startX + 280, y);
            btnValider.Location = new Point(startX + 450, y);
        }

        // =====================================================
        // LOAD HISTORY
        // =====================================================

        private void ChargerHistorique()
        {
            try
            {
                changementSelection = true;

                cmbHistorique.Items.Clear();
                cmbHistorique.Items.Add("Nouvel inventaire");

                List<Inventaire> inventaires =
                    controller.GetAllInventaires();

                inventaires = inventaires
                    .OrderByDescending(i => i.DateInventaire)
                    .ToList();

                int indexSelectionne = 0;

                if (Session.IsAdmin)
                {
                    // First priority: latest pending request.
                    Inventaire? demande = inventaires.FirstOrDefault(
                        i => i.Statut?.Trim() == "En attente de validation");

                    // If there is no pending request, show the latest inventory.
                    Inventaire? dernierInventaire =
                        demande ?? inventaires.FirstOrDefault();

                    foreach (Inventaire inventaire in inventaires)
                    {
                        cmbHistorique.Items.Add(inventaire);

                        if (dernierInventaire != null &&
                            inventaire.Id == dernierInventaire.Id)
                        {
                            indexSelectionne =
                                cmbHistorique.Items.Count - 1;
                        }
                    }
                }
                else
                {
                    foreach (Inventaire inventaire in inventaires)
                    {
                        cmbHistorique.Items.Add(inventaire);
                    }
                }

                cmbHistorique.SelectedIndex = indexSelectionne;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement de l'historique : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                changementSelection = false;
            }

            if (cmbHistorique.SelectedItem is Inventaire selected)
            {
                ChargerInventaire(selected);
            }
            else
            {
                DemarrerNouvelInventaire();
            }
        }
        // =====================================================
        // SELECT INVENTORY
        // =====================================================

        private void CmbHistorique_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (changementSelection ||
                cmbHistorique.SelectedIndex < 0)
                return;

            if (cmbHistorique.SelectedIndex == 0)
            {
                DemarrerNouvelInventaire();
                return;
            }

            if (cmbHistorique.SelectedItem is Inventaire inventaire)
            {
                ChargerInventaire(inventaire);
            }
        }

        // =====================================================
        // OPEN EXISTING INVENTORY
        // =====================================================

        private void ChargerInventaire(Inventaire inventaire)
        {
            try
            {
                inventaireId = inventaire.Id;
                statutInventaire = inventaire.Statut?.Trim() ?? "";
                modeModification = false;

                List<LigneInventaire> lignes =
                    controller.GetLignesInventaire(inventaire.Id);

                dgvInventaire.Rows.Clear();

                foreach (LigneInventaire ligne in lignes)
                {
                    int difference =
                        ligne.StockReel - ligne.StockTheorique;

                    int index = dgvInventaire.Rows.Add(
                        ligne.ProduitRef,
                        ligne.StockTheorique,
                        ligne.StockReel,
                        difference);

                    dgvInventaire.Rows[index]
                        .Cells["Difference"].Style.ForeColor =
                        difference < 0 ? Danger :
                        difference > 0 ? Blue :
                        Muted;
                }

                lblNumero.Text =
                    "Inventaire : " + inventaire.Id;

                lblDate.Text =
                    "Date : " +
                    inventaire.DateInventaire.ToString("dd/MM/yyyy HH:mm") +
                    " | " + inventaire.Utilisateur;

                VerrouillerTableau();

                btnEnregistrer.Enabled = false;
                btnActualiser.Enabled = false;

                bool inventaireEnCours =
                    statutInventaire == "En cours";

                bool demandeEnAttente =
                    statutInventaire == "En attente de validation";

                lblInstruction.Text = statutInventaire switch
                {
                    "En cours" => "En cours : cliquez sur Modifier, saisissez le stock compté, puis Enregistrer.",
                    "En attente de validation" => "En attente : cet inventaire est en lecture seule pendant la validation.",
                    "Validé" when Session.IsAdmin => "Validé : cliquez sur Modifier puis Enregistrer pour appliquer uniquement le nouvel écart.",
                    "Validé" => "Validé : inventaire en consultation seule.",
                    _ => "Choisissez un inventaire ou commencez-en un nouveau."
                };

                // Admin AND stock manager can modify an inventory
                // while its status is En cours.
                btnModifier.Enabled =
                    (Session.IsGestionnaireStock && inventaireEnCours) ||
                    (Session.IsAdmin &&
                        (inventaireEnCours || statutInventaire == "Validé"));

                // MANAGER
                if (Session.IsGestionnaireStock)
                {
                    btnValider.Text = "Demander validation";
                    btnValider.Enabled = inventaireEnCours;

                    btnNouveau.Text = "+  Nouvel inventaire";
                    btnNouveau.Enabled = true;
                }

                // ADMIN
                else if (Session.IsAdmin)
                {
                    btnValider.Text = inventaireEnCours
                        ? "Demander validation"
                        : "Valider l'inventaire";

                    // An admin may submit an in-progress correction or approve
                    // a request that is already pending.
                    btnValider.Enabled = inventaireEnCours || demandeEnAttente;

                    btnNouveau.Text = "+  Nouvel inventaire";
                    btnNouveau.Enabled = false;
                }

                CalculerStatistiques();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'ouverture de l'inventaire : " +
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // START NEW INVENTORY
        // =====================================================

        private void DemarrerNouvelInventaire()
        {
            inventaireId = 0;
            statutInventaire = "";
            modeModification = false;

            lblNumero.Text = "Inventaire : Nouveau";
            lblDate.Text =
                "Date : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            bool gestionnaire = Session.IsGestionnaireStock;

            lblInstruction.Text = Session.IsAdmin
                ? "Sélectionnez une demande en attente pour la consulter et la valider."
                : "Saisissez le stock compté, enregistrez, puis demandez la validation.";

            // Admin cannot create a new inventory.
            if (Session.IsAdmin && !gestionnaire)
            {
                dgvInventaire.Rows.Clear();
                VerrouillerTableau();

                btnEnregistrer.Enabled = false;
                btnActualiser.Enabled = false;
                btnModifier.Enabled = false;
                btnValider.Enabled = false;
                btnNouveau.Enabled = false;

                btnValider.Text = "Valider l'inventaire";

                lblNumero.Text = "Inventaire : Aucune sélection";
                lblDate.Text =
                    "Sélectionnez une demande dans l'historique.";

                CalculerStatistiques();

                return;
            }

            dgvInventaire.ReadOnly = !gestionnaire;

            dgvInventaire.Columns["ProduitRef"].ReadOnly = true;
            dgvInventaire.Columns["StockTheorique"].ReadOnly = true;
            dgvInventaire.Columns["StockReel"].ReadOnly = !gestionnaire;
            dgvInventaire.Columns["Difference"].ReadOnly = true;

            btnEnregistrer.Enabled = gestionnaire;
            btnActualiser.Enabled = gestionnaire;
            btnModifier.Enabled = false;

            btnValider.Text = "Demander validation";
            btnValider.Enabled = false;

            btnNouveau.Enabled = gestionnaire;

            ChargerProduits();
        }

        // =====================================================
        // LOAD PRODUCTS
        // =====================================================

        private void ChargerProduits()
        {
            try
            {
                dgvInventaire.Rows.Clear();

                List<LigneInventaire> lignes =
                    controller.GetProduitsInventaire();

                foreach (LigneInventaire ligne in lignes)
                {
                    dgvInventaire.Rows.Add(
                        ligne.ProduitRef,
                        ligne.StockTheorique,
                        ligne.StockTheorique,
                        0);
                }

                CalculerStatistiques();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des produits : " +
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // NEW INVENTORY BUTTON
        // =====================================================

        private void BtnNouveau_Click(object? sender, EventArgs e)
        {
            if (!Session.IsGestionnaireStock)
                return;

            DialogResult result = MessageBox.Show(
                "Voulez-vous commencer un nouvel inventaire ?",
                "Nouvel inventaire",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            changementSelection = true;
            cmbHistorique.SelectedIndex = 0;
            changementSelection = false;

            DemarrerNouvelInventaire();
        }

        // =====================================================
        // ENABLE EDIT MODE
        // =====================================================

        private void BtnModifier_Click(object? sender, EventArgs e)
        {
            if (!Session.IsGestionnaireStock && !Session.IsAdmin)
            {
                MessageBox.Show("Accès refusé.");
                return;
            }

            if (inventaireId == 0 ||
                (statutInventaire != "En cours" &&
                 !(Session.IsAdmin && statutInventaire == "Validé")))
            {
                MessageBox.Show(
                    "Un inventaire en cours peut être modifié. Un inventaire validé peut être corrigé par un administrateur.",
                    "Modification impossible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            modeModification = true;

            dgvInventaire.ReadOnly = false;

            dgvInventaire.Columns["ProduitRef"].ReadOnly = true;
            dgvInventaire.Columns["StockTheorique"].ReadOnly = true;
            dgvInventaire.Columns["StockReel"].ReadOnly = false;
            dgvInventaire.Columns["Difference"].ReadOnly = true;

            btnModifier.Enabled = false;
            btnEnregistrer.Enabled = true;
            btnActualiser.Enabled = false;
            btnValider.Enabled = false;

            MessageBox.Show(
                "Mode modification activé.\n" +
                "Vous pouvez maintenant modifier les quantités réelles.",
                "Modification",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =====================================================
        // EDIT REAL STOCK
        // =====================================================

        private void DgvInventaire_CellBeginEdit(
            object? sender,
            DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dgvInventaire.Columns[e.ColumnIndex].Name == "StockReel")
            {
                int.TryParse(
                    Convert.ToString(dgvInventaire.Rows[e.RowIndex].Cells[e.ColumnIndex].Value),
                    out stockReelAvantModification);
            }
        }

        private void DgvInventaire_CellEndEdit(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (!Session.IsGestionnaireStock && !Session.IsAdmin)
                return;

            bool nouveauInventaire = inventaireId == 0;

            if (!nouveauInventaire &&
                (!modeModification ||
                 (statutInventaire != "En cours" &&
                  !(Session.IsAdmin && statutInventaire == "Validé"))))
                return;

            if (dgvInventaire.Columns[e.ColumnIndex].Name != "StockReel")
                return;

            DataGridViewRow row =
                dgvInventaire.Rows[e.RowIndex];

            int stockTheorique =
                Convert.ToInt32(row.Cells["StockTheorique"].Value);

            if (!int.TryParse(
                    Convert.ToString(row.Cells["StockReel"].Value),
                    out int stockReel) ||
                stockReel < 0)
            {
                MessageBox.Show(
                    "Entrez une quantité entière positive ou nulle.");

                row.Cells["StockReel"].Value = stockReelAvantModification;
                row.Cells["Difference"].Value = stockReelAvantModification - stockTheorique;

                CalculerStatistiques();
                return;
            }

            int difference = stockReel - stockTheorique;

            row.Cells["Difference"].Value = difference;

            row.Cells["Difference"].Style.ForeColor =
                difference < 0 ? Danger :
                difference > 0 ? Blue :
                Muted;

            row.Cells["Difference"].Style.Font =
                new Font("Segoe UI Semibold", 9.5f);

            CalculerStatistiques();
        }

        // =====================================================
        // STATISTICS
        // =====================================================

        private void CalculerStatistiques()
        {
            int total = dgvInventaire.Rows.Count;
            int ecarts = 0;

            foreach (DataGridViewRow row in dgvInventaire.Rows)
            {
                int difference =
                    Convert.ToInt32(row.Cells["Difference"].Value ?? 0);

                if (difference != 0)
                    ecarts++;
            }

            lblTotal.Text =
                "Nombre de produits : " + total;

            lblEcart.Text =
                "Produits avec écart : " + ecarts;

            lblEcart.ForeColor =
                ecarts > 0 ? Danger : Muted;
        }

        // =====================================================
        // SAVE NEW INVENTORY OR MODIFICATIONS
        // =====================================================

        private void BtnEnregistrer_Click(object? sender, EventArgs e)
        {
            if (!Session.IsGestionnaireStock && !Session.IsAdmin)
            {
                MessageBox.Show("Accès refusé.");
                return;
            }

            // Admins correct approved records in place; only stock managers
            // can create a new inventory.
            if (Session.IsAdmin && inventaireId == 0)
            {
                MessageBox.Show(
                    "L'administrateur ne peut pas créer un nouvel inventaire.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dgvInventaire.Rows.Count == 0)
            {
                MessageBox.Show("Aucun produit à inventorier.");
                return;
            }

            try
            {
                dgvInventaire.EndEdit();

                List<LigneInventaire> lignes =
                    new List<LigneInventaire>();

                foreach (DataGridViewRow row in dgvInventaire.Rows)
                {
                    int stockTheorique =
                        Convert.ToInt32(row.Cells["StockTheorique"].Value);

                    if (!int.TryParse(
                            Convert.ToString(row.Cells["StockReel"].Value),
                            out int stockReel) ||
                        stockReel < 0)
                    {
                        throw new Exception(
                            "Quantité invalide pour le produit " +
                            row.Cells["ProduitRef"].Value);
                    }

                    lignes.Add(new LigneInventaire
                    {
                        ProduitRef =
                            Convert.ToString(row.Cells["ProduitRef"].Value) ?? "",

                        StockTheorique = stockTheorique,
                        StockReel = stockReel
                    });
                }

                // CASE 1: CREATE NEW INVENTORY.
                // Only GestionnaireStock can do this.

                if (inventaireId == 0)
                {
                    if (!Session.IsGestionnaireStock)
                        return;

                    Inventaire inventaire = new Inventaire
                    {
                        DateInventaire = DateTime.Now,
                        Utilisateur =
                            Session.CurrentUser?.Username ?? "",
                        Statut = "En cours"
                    };

                    foreach (LigneInventaire ligne in lignes)
                        inventaire.Lignes.Add(ligne);

                    inventaireId =
                        controller.CreerInventaire(inventaire);

                    statutInventaire = "En cours";
                    modeModification = false;

                    lblNumero.Text =
                        "Inventaire : " + inventaireId;

                    lblDate.Text =
                        "Date : " +
                        inventaire.DateInventaire.ToString("dd/MM/yyyy HH:mm");

                    VerrouillerTableau();

                    btnEnregistrer.Enabled = false;
                    btnActualiser.Enabled = false;
                    btnModifier.Enabled = true;

                    btnValider.Text = "Demander validation";
                    btnValider.Enabled = true;

                    ActualiserHistoriqueSelectionne();

                    MessageBox.Show(
                        "Inventaire enregistré avec succès.\n" +
                        "Le stock n'a pas encore été modifié.\n\n" +
                        "Vous pouvez le modifier ou demander sa validation.",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // CASE 2: UPDATE EXISTING INVENTORY.

                if (!modeModification ||
                    (statutInventaire != "En cours" &&
                     !(Session.IsAdmin && statutInventaire == "Validé")))
                {
                    MessageBox.Show(
                        "Cliquez d'abord sur Modifier pour changer les quantités.",
                        "Modification impossible",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                bool correctionValidee =
                    Session.IsAdmin && statutInventaire == "Validé";

                if (correctionValidee)
                {
                    controller.CorrigerInventaireValide(
                        inventaireId,
                        lignes,
                        Session.CurrentUser?.Username ?? "Admin");
                }
                else
                {
                    controller.ModifierInventaire(inventaireId, lignes);
                }

                modeModification = false;

                VerrouillerTableau();

                btnEnregistrer.Enabled = false;
                btnActualiser.Enabled = false;
                btnModifier.Enabled = true;

                if (correctionValidee)
                {
                    btnModifier.Enabled = Session.IsAdmin;
                    btnValider.Text = "Valider l'inventaire";
                    btnValider.Enabled = false;
                    ActualiserHistoriqueSelectionne();
                    MessageBox.Show(
                        "La correction a été enregistrée et le stock a été ajusté. L'inventaire reste validé.",
                        "Correction enregistrée",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Manager can request validation.
                // Admin cannot approve an inventory still marked En cours.
                if (Session.IsGestionnaireStock)
                {
                    btnValider.Text = "Demander validation";
                    btnValider.Enabled = true;
                }
                else if (Session.IsAdmin)
                {
                    btnValider.Text = "Demander validation";
                    btnValider.Enabled = true;
                }
                else
                {
                    btnValider.Text = "Valider l'inventaire";
                    btnValider.Enabled = false;
                }

                ActualiserHistoriqueSelectionne();

                MessageBox.Show(
                    "Les modifications de l'inventaire ont été enregistrées.",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'enregistrement : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // LOCK GRID
        // =====================================================

        private void VerrouillerTableau()
        {
            dgvInventaire.ReadOnly = true;

            dgvInventaire.Columns["ProduitRef"].ReadOnly = true;
            dgvInventaire.Columns["StockTheorique"].ReadOnly = true;
            dgvInventaire.Columns["StockReel"].ReadOnly = true;
            dgvInventaire.Columns["Difference"].ReadOnly = true;
        }

        // =====================================================
        // REQUEST VALIDATION / ADMIN APPROVAL
        // =====================================================

        private void BtnValider_Click(object? sender, EventArgs e)
        {
            if (inventaireId == 0)
                return;

            // =========================================
            // STOCK MANAGER: REQUEST VALIDATION
            // =========================================

            if (Session.IsGestionnaireStock)
            {
                if (statutInventaire != "En cours" ||
                    modeModification)
                {
                    MessageBox.Show(
                        "Enregistrez vos modifications avant de demander la validation.",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Voulez-vous envoyer cet inventaire à l'administrateur pour validation ?\n\n" +
                    "Le stock ne sera pas modifié à cette étape.",
                    "Demande de validation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                try
                {
                    controller.DemanderValidationInventaire(inventaireId);

                    statutInventaire = "En attente de validation";
                    lblInstruction.Text = "En attente : cet inventaire est en lecture seule pendant la validation.";

                    btnValider.Enabled = false;
                    btnEnregistrer.Enabled = false;
                    btnActualiser.Enabled = false;
                    btnModifier.Enabled = false;

                    ActualiserHistoriqueSelectionne();

                    MessageBox.Show(
                        "Votre demande de validation a été envoyée.\n" +
                        "L'administrateur peut maintenant la consulter.",
                        "Demande envoyée",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Erreur lors de l'envoi de la demande : " +
                        ex.Message,
                        "Erreur",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                return;
            }

            // =========================================
            // ADMIN: APPROVE REQUEST
            // =========================================

            if (Session.IsAdmin)
            {
                // Admin-created corrections still pass through the pending state
                // before stock is changed, matching the normal inventory flow.
                if (statutInventaire == "En cours")
                {
                    DialogResult demande = MessageBox.Show(
                        "Envoyer cet inventaire à l'étape de validation ? Le stock ne changera pas encore.",
                        "Demande de validation",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (demande != DialogResult.Yes)
                        return;

                    try
                    {
                        controller.DemanderValidationInventaire(inventaireId);
                        statutInventaire = "En attente de validation";
                        btnValider.Text = "Valider l'inventaire";
                        btnValider.Enabled = true;
                        btnEnregistrer.Enabled = false;
                        btnActualiser.Enabled = false;
                        btnModifier.Enabled = false;
                        ActualiserHistoriqueSelectionne();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Erreur lors de l'envoi de la demande : " + ex.Message,
                            "Erreur",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }

                    return;
                }

                if (statutInventaire != "En attente de validation")
                {
                    MessageBox.Show(
                        "Cet inventaire n'est pas en attente de validation.",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Voulez-vous valider cet inventaire et appliquer les corrections au stock ?",
                    "Confirmation de validation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                try
                {
                    string utilisateur =
                        Session.CurrentUser?.Username ?? "Admin";

                    controller.ValiderInventaire(
                        inventaireId,
                        utilisateur);

                    statutInventaire = "Validé";
                    lblInstruction.Text = Session.IsAdmin
                        ? "Validé : cliquez sur Modifier puis Enregistrer pour appliquer uniquement le nouvel écart."
                        : "Validé : inventaire en consultation seule.";

                    VerrouillerTableau();

                    btnValider.Enabled = false;
                    btnEnregistrer.Enabled = false;
                    btnActualiser.Enabled = false;
                    btnModifier.Enabled = false;

                    ActualiserHistoriqueSelectionne();

                    MessageBox.Show(
                        "Inventaire validé avec succès !\n" +
                        "Les quantités de stock ont été corrigées.",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Erreur lors de la validation : " +
                        ex.Message,
                        "Erreur",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                return;
            }

            MessageBox.Show(
                "Vous n'avez pas l'autorisation d'effectuer cette opération.",
                "Accès refusé",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        // =====================================================
        // REFRESH HISTORY AND KEEP SELECTED INVENTORY
        // =====================================================

        private void ActualiserHistoriqueSelectionne()
        {
            int idSelectionne = inventaireId;

            changementSelection = true;

            try
            {
                cmbHistorique.Items.Clear();
                cmbHistorique.Items.Add("Nouvel inventaire");

                List<Inventaire> inventaires =
                    controller.GetAllInventaires();

                inventaires = inventaires
                    .OrderByDescending(i => i.DateInventaire)
                    .ToList();

                int indexSelectionne = 0;

                foreach (Inventaire item in inventaires)
                {
                    cmbHistorique.Items.Add(item);

                    if (item.Id == idSelectionne)
                    {
                        indexSelectionne =
                            cmbHistorique.Items.Count - 1;
                    }
                }

                cmbHistorique.SelectedIndex = indexSelectionne;
            }
            finally
            {
                changementSelection = false;
            }
        }

        // =====================================================
        // REFRESH PRODUCTS
        // =====================================================

        private void BtnActualiser_Click(object? sender, EventArgs e)
        {
            if (!Session.IsGestionnaireStock)
                return;

            if (inventaireId != 0)
                return;

            ChargerProduits();
        }
    }
}
