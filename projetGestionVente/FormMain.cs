
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Controller;
using Guna.UI2.WinForms;
using Model;

namespace projetGestionVente
{
    public class FormMain : Form
    {
        // ---- Palette: modernized ----
        private static readonly Color PageBack = Color.FromArgb(245, 247, 250);
        private static readonly Color Blue = Color.FromArgb(65, 85, 115);
        private static readonly Color BlueHover = Color.FromArgb(79, 101, 133);
        private static readonly Color BlueSoft = Color.FromArgb(91, 112, 143);
        private static readonly Color BlueText = Color.FromArgb(213, 222, 235);
        private static readonly Color Card = Color.White;
        private static readonly Color CardBorder = Color.FromArgb(235, 238, 242);
        private static readonly Color Ink = Color.FromArgb(30, 41, 59);
        private static readonly Color Muted = Color.FromArgb(148, 163, 184);
        private static readonly Color Chevron = Color.FromArgb(203, 213, 225);
        private static readonly Color Danger = Color.FromArgb(225, 80, 80);
        private static readonly Color Success = Color.FromArgb(34, 197, 94);

        private const int Radius = 24;
        private const string IconFont = "Segoe MDL2 Assets";

        private static readonly Dictionary<string, (Color Bg, Color Fg)> Tints = new()
        {
            ["Stock"] = (Color.FromArgb(239, 246, 255), Color.FromArgb(59, 130, 246)),
            ["Achats"] = (Color.FromArgb(240, 253, 244), Color.FromArgb(34, 197, 94)),
            ["Ventes"] = (Color.FromArgb(250, 245, 255), Color.FromArgb(168, 85, 247)),
            ["Administration"] = (Color.FromArgb(255, 247, 237), Color.FromArgb(249, 115, 22)),
        };

        private Panel pnlSidebarHost;
        private Guna2Panel pnlSidebar;
        private Panel pnlContent;
        private FlowLayoutPanel flowNav;
        private FlowLayoutPanel flowTiles;
        private NavItem? activeItem;

        // Dashboard KPIs
        private readonly DashboardController dashboardController = new();
        private Label lblTotalProduits = new();
        private Label lblAlertes = new();
        private Label lblVentes = new();
        private StatsRing ringAlertes = new();

        private readonly System.Windows.Forms.Timer refreshTimer =
            new() { Interval = 60_000 };


        private readonly (string Section, string Glyph, string Title, string Desc,
                         Func<Form> Create, Role[] Roles)[] modules =
        {
    // STOCK
    ("Stock", "\uE7BA", "Alertes de stock",
        "Produits à réapprovisionner",
        () => new FormAlertesStock(),
        new[] { Role.Admin, Role.GestionnaireStock }),
    ("Stock", "\uE7B8", "Produits",
        "Catalogue, prix et quantités",
        () => new FormProduits(),
        new[] { Role.Admin, Role.GestionnaireStock, Role.Caissier }),

    ("Stock", "\uE8FD", "Inventaire",
        "Comptage et état du stock",
        () => new FormInventaire(),
        new[] { Role.Admin, Role.GestionnaireStock }),

    ("Stock", "\uE895", "Mouvements du stock",
        "Consulter les entrées et sorties",
        () => new FormMouvementsStock(),
        new[] { Role.Admin, Role.GestionnaireStock }),

    // ACHATS
    ("Achats", "\uE719", "Bons d'achat",
        "Créer un nouveau bon d'achat",
        () => new FormBonAchat(),
        new[] { Role.Admin, Role.GestionnaireStock }),

    ("Achats", "\uE74D", "Bons d'entrée",
        "Réceptionner les produits commandés",
        () => new FormBonEntree(),
        new[] { Role.Admin, Role.GestionnaireStock }),

    ("Achats", "\uE8F1", "Liste des bons",
        "Consulter les bons existants",
        () => new FormListeBonsAchat(),
        new[] { Role.Admin, Role.GestionnaireStock }),

    ("Achats", "\uE716", "Fournisseurs",
        "Gérer vos fournisseurs",
        () => new FormFournisseurs(),
        new[] { Role.Admin, Role.GestionnaireStock }),

    // VENTES
    ("Ventes", "\uE8A5", "Devis",
        "Préparer et imprimer une proposition client",
        () => new FormFacture(true),
        new[] { Role.Admin, Role.Caissier }),

    ("Ventes", "\uE7C3", "Liste des devis",
        "Consulter et réimprimer les devis",
        () => new FormDetailsDevis(),
        new[] { Role.Admin, Role.Caissier }),

    ("Ventes", "\uE8A5", "Factures",
        "Créer une nouvelle facture",
        () => new FormFacture(),
        new[] { Role.Admin, Role.Caissier }),

    ("Ventes", "\uE7C3", "Liste des factures",
        "Détails et historique des factures",
        () => new FormDetailsFacture(),
        new[] { Role.Admin, Role.Caissier }),

    ("Ventes", "\uE77B", "Clients",
        "Gérer les clients",
        () => new FormClient(),
        new[] { Role.Admin, Role.Caissier }),

    // ADMINISTRATION
    ("Administration", "\uE77B", "Gestion des utilisateurs",
        "Gérer les comptes et les rôles",
        () => new FormUtilisateurs(),
        new[] { Role.Admin })
};

        public FormMain()
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            BackColor = PageBack;
            DoubleBuffered = true;

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = PageBack,
                Padding = new Padding(4, 16, 20, 16)
            };

            Controls.Add(pnlContent);

            pnlSidebarHost = new Panel
            {
                Dock = DockStyle.Left,
                Width = 284,
                BackColor = PageBack,
                Padding = new Padding(16)
            };

            pnlSidebar = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = 28,
                FillColor = Blue,
                BackColor = PageBack,
                Padding = new Padding(12)
            };

            pnlSidebarHost.Controls.Add(pnlSidebar);
            Controls.Add(pnlSidebarHost);

            flowNav = new FlowLayoutPanel();
            flowTiles = new FlowLayoutPanel();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            BuildSidebar();
            BuildContent();

            refreshTimer.Tick += async (s, e) => await RefreshStatsAsync();
            refreshTimer.Start();

            Shown += async (s, e) => await RefreshStatsAsync();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            refreshTimer.Stop();
            refreshTimer.Dispose();
            base.OnFormClosed(e);
        }

        private async Task RefreshStatsAsync()
        {
            try
            {
                var s = await dashboardController.GetStatsAsync();

                if (IsDisposed) return;

                var fr = new CultureInfo("fr-FR");

                lblTotalProduits.Text = s.TotalProduits.ToString("N0", fr);
                lblAlertes.Text = s.Alertes.ToString("N0", fr);
                lblVentes.Text = s.VentesDuJour.ToString("N0", fr);

                ringAlertes.Value = s.TotalProduits == 0
                    ? 0
                    : (int)((s.Alertes / (double)s.TotalProduits) * 100);

                ringAlertes.Invalidate();
            }
            catch
            {
                if (IsDisposed) return;

                lblTotalProduits.Text = "0";
                lblAlertes.Text = "0";
                lblVentes.Text = "0";
            }
        }

        private static bool CanAccess(Role[] allowedRoles)
        {
            var role = Session.CurrentUser?.Role;

            if (role is null) return false;

            return allowedRoles.Contains(role);
        }

        private void BuildSidebar()
        {
            flowNav = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Blue,
                Padding = new Padding(2, 0, 2, 8)
            };

            pnlSidebar.Controls.Add(flowNav);

            var logo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 84,
                BackColor = Blue
            };

            var mark = new Guna2Panel
            {
                Size = new Size(44, 44),
                Location = new Point(10, 18),
                BorderRadius = 16,
                FillColor = Color.White,
                BackColor = Blue
            };

            mark.Controls.Add(new Label
            {
                Text = "GV",
                ForeColor = Blue,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            logo.Controls.Add(mark);

            logo.Controls.Add(new Label
            {
                Text = "Gestion de vente",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 12.5f),
                Location = new Point(66, 29),
                AutoSize = true
            });

            pnlSidebar.Controls.Add(logo);
            pnlSidebar.Controls.Add(BuildUserBlock());

            string? currentSection = null;
            Label? currentLabel = null;
            bool sectionHasVisibleItem = false;

            foreach (var m in modules)
            {
                bool visible = CanAccess(m.Roles);

                if (m.Section != currentSection)
                {
                    if (currentLabel != null)
                        currentLabel.Visible = sectionHasVisibleItem;

                    currentSection = m.Section;
                    sectionHasVisibleItem = false;

                    currentLabel = new Label
                    {
                        Text = m.Section.ToUpper(),
                        ForeColor = BlueText,
                        BackColor = Blue,
                        Font = new Font("Segoe UI Semibold", 8f),
                        Size = new Size(228, 32),
                        Padding = new Padding(16, 0, 0, 4),
                        TextAlign = ContentAlignment.BottomLeft,
                        Margin = new Padding(0, 6, 0, 0)
                    };

                    flowNav.Controls.Add(currentLabel);
                }

                var item = new NavItem(m.Glyph, m.Title)
                {
                    Visible = visible
                };

                var create = m.Create;

                item.Click += (s, e) => OpenModule(item, create);

                flowNav.Controls.Add(item);

                if (visible)
                    sectionHasVisibleItem = true;
            }

            if (currentLabel != null)
                currentLabel.Visible = sectionHasVisibleItem;
        }

        private Control BuildUserBlock()
        {
            string username = Session.CurrentUser?.Username ?? "Utilisateur";
            string displayRole = Session.CurrentUser?.Role?.DisplayName ?? "—";

            var host = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 140,
                BackColor = Blue,
                Padding = new Padding(0, 8, 0, 0)
            };

            var card = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = 24,
                FillColor = BlueSoft,
                BackColor = Blue
            };

            host.Controls.Add(card);

            var avatar = new Guna2Panel
            {
                Size = new Size(42, 42),
                Location = new Point(14, 14),
                BorderRadius = 21,
                FillColor = Color.White,
                BackColor = BlueSoft
            };

            avatar.Controls.Add(new Label
            {
                Text = username.Substring(0, 1).ToUpper(),
                ForeColor = Blue,
                Font = new Font("Segoe UI Semibold", 12f),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            card.Controls.Add(avatar);

            card.Controls.Add(new Label
            {
                Text = username,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 10f),
                Location = new Point(64, 15),
                AutoSize = true
            });

            card.Controls.Add(new Label
            {
                Text = displayRole,
                ForeColor = BlueText,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(65, 36),
                AutoSize = true
            });

            var btnExit = new Guna2Button
            {
                Text = "Déconnexion",
                Location = new Point(14, 72),
                Size = new Size(206, 40),
                BorderRadius = 20,
                FillColor = Color.White,
                ForeColor = Blue,
                Font = new Font("Segoe UI Semibold", 9.5f),
                Cursor = Cursors.Hand
            };

            btnExit.HoverState.FillColor = Color.FromArgb(238, 242, 248);

            btnExit.Click += (s, e) =>
            {
                Session.CurrentUser = null;
                Application.Restart();
            };

            card.Controls.Add(btnExit);

            return host;
        }

        private void BuildContent()
        {
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = PageBack,
                Padding = new Padding(0)
            };

            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlContent.Controls.Add(mainLayout);

            // --- 1. HEADER ---

            string username = Session.CurrentUser?.Username ?? "Utilisateur";

            string date = DateTime.Now.ToString(
                "dddd d MMMM yyyy",
                new CultureInfo("fr-FR"));

            date = char.ToUpper(date[0]) + date.Substring(1);

            var headerHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = PageBack,
                Padding = new Padding(0, 0, 0, 20)
            };

            var header = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                FillColor = Card,
                BackColor = PageBack
            };

            headerHost.Controls.Add(header);

            header.Controls.Add(new Label
            {
                Text = "Bonjour, " + username,
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 18f),
                Location = new Point(28, 14),
                AutoSize = true
            });

            header.Controls.Add(new Label
            {
                Text = "Voici un aperçu de votre activité aujourd'hui.",
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10f),
                Location = new Point(30, 52),
                AutoSize = true
            });

            var chipHost = new Panel
            {
                Dock = DockStyle.Right,
                Width = 270,
                BackColor = Card,
                Padding = new Padding(0, 20, 24, 20)
            };

            var chip = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = 20,
                FillColor = Color.FromArgb(248, 250, 252),
                BorderColor = CardBorder,
                BorderThickness = 1,
                BackColor = Card
            };

            chip.Controls.Add(new Label
            {
                Text = "\uE787  " + date,
                ForeColor = Blue,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 10f),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            chipHost.Controls.Add(chip);
            header.Controls.Add(chipHost);

            mainLayout.Controls.Add(headerHost, 0, 0);

            // --- 2. MODERN STATS ROW ---

            var statsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = PageBack,
                Margin = new Padding(0, 0, 0, 20)
            };

            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));

            // Card 1: Total Products

            statsPanel.Controls.Add(
                CreateStatCard(
                    "Total Produits",
                    "\uE7B8",
                    Color.FromArgb(59, 130, 246),
                    Color.FromArgb(239, 246, 255),
                    out lblTotalProduits,
                    null),
                0, 0);

            // Card 2: Alerts with Progress Ring

            ringAlertes = new StatsRing
            {
                Dock = DockStyle.Right,
                Width = 80,
                Margin = new Padding(0, 0, 15, 0)
            };

            statsPanel.Controls.Add(
                CreateStatCard(
                    "Alertes Stock",
                    "\uE7BA",
                    Danger,
                    Color.FromArgb(254, 242, 242),
                    out lblAlertes,
                    ringAlertes),
                1, 0);

            // Card 3: Sales

            statsPanel.Controls.Add(
                CreateStatCard(
                    "Ventes du jour",
                    "\uE8A5",
                    Success,
                    Color.FromArgb(240, 253, 244),
                    out lblVentes,
                    null),
                2, 0);

            mainLayout.Controls.Add(statsPanel, 0, 1);

            // --- 3. MODULES GRID ---

            flowTiles = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = PageBack,
                Padding = new Padding(2, 0, 0, 0)
            };

            var modTitle = new Label
            {
                Text = "Vos modules",
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 14f),
                AutoSize = true,
                Margin = new Padding(4, 10, 0, 15)
            };

            flowTiles.Controls.Add(modTitle);
            flowTiles.SetFlowBreak(modTitle, true);

            string? section = null;
            Control? lastInGroup = null;

            foreach (var m in modules)
            {
                if (!CanAccess(m.Roles))
                    continue;

                if (m.Section != section)
                {
                    if (lastInGroup != null)
                        flowTiles.SetFlowBreak(lastInGroup, true);

                    section = m.Section;

                    var heading = new Label
                    {
                        Text = section.ToUpper(),
                        ForeColor = Muted,
                        Font = new Font("Segoe UI Semibold", 9f),
                        AutoSize = true,
                        Margin = new Padding(6, 10, 0, 12)
                    };

                    flowTiles.Controls.Add(heading);
                    flowTiles.SetFlowBreak(heading, true);
                }

                var create = m.Create;
                string title = m.Title;

                var tile = CreateTile(
                    m.Section,
                    m.Glyph,
                    m.Title,
                    m.Desc,
                    () => OpenModule(FindNavItem(title), create));

                flowTiles.Controls.Add(tile);
                lastInGroup = tile;
            }

            mainLayout.Controls.Add(flowTiles, 0, 2);
        }

        private Guna2Panel CreateStatCard(
            string title,
            string glyph,
            Color fgColor,
            Color bgColor,
            out Label valueLabel,
            Control? rightControl)
        {
            var shadowPanel = new Guna2ShadowPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 15, 0),
                BackColor = Color.Transparent,
                ShadowColor = Color.FromArgb(20, 0, 0, 0),
                ShadowDepth = 2,
                Radius = Radius
            };

            var card = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = Radius,
                FillColor = Card,
                BackColor = Color.Transparent
            };

            shadowPanel.Controls.Add(card);

            var iconPanel = new Guna2Panel
            {
                Size = new Size(54, 54),
                Location = new Point(24, 24),
                BorderRadius = 16,
                FillColor = bgColor,
                BackColor = Color.Transparent
            };

            iconPanel.Controls.Add(new Label
            {
                Text = glyph,
                Font = new Font(IconFont, 18f),
                ForeColor = fgColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            card.Controls.Add(iconPanel);

            card.Controls.Add(new Label
            {
                Text = title,
                ForeColor = Muted,
                Font = new Font("Segoe UI Semibold", 10f),
                Location = new Point(90, 26),
                AutoSize = true,
                BackColor = Color.Transparent
            });

            valueLabel = new Label
            {
                Text = "0",
                ForeColor = Ink,
                Font = new Font("Segoe UI Bold", 26f),
                Location = new Point(88, 48),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            card.Controls.Add(valueLabel);

            if (rightControl != null)
                card.Controls.Add(rightControl);

            return card;
        }

        private Guna2Panel CreateTile(
            string section,
            string glyph,
            string title,
            string desc,
            Action onClick)
        {
            // Corrected tuple declaration
            (Color Bg, Color Fg) tint = Tints.TryGetValue(section, out var t)
                ? t
                : (Color.FromArgb(240, 240, 240), Ink);

            var tile = new Guna2Panel
            {
                Size = new Size(320, 130),
                Margin = new Padding(0, 0, 20, 20),
                BorderRadius = Radius,
                BorderThickness = 1,
                BorderColor = CardBorder,
                FillColor = Card,
                BackColor = PageBack,
                Cursor = Cursors.Hand
            };

            var chip = new Guna2Panel
            {
                Size = new Size(56, 56),
                Location = new Point(24, 37),
                BorderRadius = 20,
                FillColor = tint.Bg,
                BackColor = Card
            };

            var chipLabel = new Label
            {
                Text = glyph,
                Font = new Font(IconFont, 17f),
                ForeColor = tint.Fg,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            chip.Controls.Add(chipLabel);
            tile.Controls.Add(chip);

            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 12f),
                Location = new Point(96, 36),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            var lblDesc = new Label
            {
                Text = desc,
                ForeColor = Muted,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(97, 64),
                Size = new Size(180, 40),
                BackColor = Color.Transparent
            };

            var arrow = new Label
            {
                Text = "\uE76C",
                Font = new Font(IconFont, 10f),
                ForeColor = Chevron,
                Location = new Point(286, 58),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            tile.Controls.Add(lblTitle);
            tile.Controls.Add(lblDesc);
            tile.Controls.Add(arrow);

            void SetHover(bool on)
            {
                tile.FillColor = on
                    ? Color.FromArgb(250, 252, 255)
                    : Card;

                tile.BorderColor = on
                    ? Color.FromArgb(190, 204, 223)
                    : CardBorder;

                arrow.ForeColor = on ? Blue : Chevron;
            }

            void Wire(Control c)
            {
                c.Cursor = Cursors.Hand;

                c.Click += (s, e) => onClick();

                c.MouseEnter += (s, e) => SetHover(true);

                c.MouseLeave += (s, e) =>
                {
                    if (!tile.ClientRectangle.Contains(
                        tile.PointToClient(Cursor.Position)))
                    {
                        SetHover(false);
                    }
                };

                foreach (Control child in c.Controls)
                    Wire(child);
            }

            Wire(tile);

            return tile;
        }

        private NavItem FindNavItem(string title)
        {
            foreach (Control c in flowNav.Controls)
            {
                if (c is NavItem n && n.Title == title)
                    return n;
            }

            throw new InvalidOperationException(
                "Nav item not found: " + title);
        }

        private async void OpenModule(NavItem item, Func<Form> create)
        {
            SetActive(item);

            using (Form f = create())
            {
                f.ShowDialog(this);
            }

            await RefreshStatsAsync();
        }

        private void SetActive(NavItem item)
        {
            activeItem?.SetState(false);

            activeItem = item;

            item.SetState(true);
        }

        [DesignerCategory("")]
        [ToolboxItem(false)]
        private class NavItem : Control
        {
            private bool hover;
            private bool active;

            private readonly string glyph;

            public readonly string Title;

            public void SetState(bool isActive)
            {
                active = isActive;
                Invalidate();
            }

            public NavItem(string glyph, string title)
            {
                this.glyph = glyph;
                Title = title;

                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor,
                    true
                );

                BackColor = Color.Transparent;
                Size = new Size(228, 46);
                Margin = new Padding(0, 2, 0, 2);
                Cursor = Cursors.Hand;
                Font = new Font("Segoe UI Semibold", 10f);
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                hover = true;
                Invalidate();
                base.OnMouseEnter(e);
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                hover = false;
                Invalidate();
                base.OnMouseLeave(e);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;

                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                var rect = new Rectangle(0, 0, Width - 1, Height - 1);

                if (active || hover)
                {
                    using var path = Pill(rect);

                    using var brush = new SolidBrush(
                        active ? Color.White : BlueHover);

                    g.FillPath(brush, path);
                }

                Color fg = active
                    ? Blue
                    : (hover ? Color.White : BlueText);

                using var iconFont = new Font(IconFont, 12f);

                TextRenderer.DrawText(
                    g,
                    glyph,
                    iconFont,
                    new Rectangle(18, 0, 28, Height),
                    fg,
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.Left |
                    TextFormatFlags.NoPadding
                );

                TextRenderer.DrawText(
                    g,
                    Title,
                    Font,
                    new Rectangle(54, 0, Width - 60, Height),
                    fg,
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.Left |
                    TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPadding
                );
            }

            private static GraphicsPath Pill(Rectangle r)
            {
                int d = r.Height;

                var p = new GraphicsPath();

                p.AddArc(r.X, r.Y, d, d, 90, 180);
                p.AddArc(r.Right - d, r.Y, d, d, 270, 180);

                p.CloseFigure();

                return p;
            }
        }
    }

    // ------------------------------------------------------------
    // CUSTOM PROGRESS RING CONTROL
    // ------------------------------------------------------------

    [DesignerCategory("")]
    [ToolboxItem(false)]
    public class StatsRing : Control
    {
        // Prevent Designer serialization warnings
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Value { get; set; } = 0;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color RingColor { get; set; } =
            Color.FromArgb(225, 80, 80);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BackRingColor { get; set; } =
            Color.FromArgb(254, 242, 242);

        public StatsRing()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true
            );

            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            int thickness = 8;

            int size = Math.Min(Width, Height) - thickness;

            int x = (Width - size) / 2;
            int y = (Height - size) / 2;

            var rect = new Rectangle(x, y, size, size);

            // Background circle
            using var penBg = new Pen(BackRingColor, thickness);

            g.DrawEllipse(penBg, rect);

            // Foreground circle
            if (Value > 0)
            {
                using var penFg = new Pen(RingColor, thickness);

                penFg.StartCap = LineCap.Round;
                penFg.EndCap = LineCap.Round;

                float sweepAngle = (Value / 100f) * 360f;

                g.DrawArc(penFg, rect, -90, sweepAngle);
            }

            // Draw Percentage text in center
            string text = Value + "%";

            using var font = new Font(
                "Segoe UI",
                9f,
                FontStyle.Bold);

            var textSize = g.MeasureString(text, font);

            g.DrawString(
                text,
                font,
                Brushes.DimGray,
                (Width - textSize.Width) / 2,
                (Height - textSize.Height) / 2
            );
        }
    }
}
