using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Model;
using projetGestionVente.Controller;

namespace projetGestionVente
{
    public class FormDetailsDevis : Form
    {
        private readonly DevisController controller = new();
        private readonly Guna2DataGridView grid = new();

        public FormDetailsDevis()
        {
            Text = "Devis";
            Size = new Size(1180, 760);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(250, 251, 253);
            Font = new Font("Segoe UI", 9.5f);

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                Padding = new Padding(24, 14, 24, 12),
                BackColor = Color.White
            };
            header.Controls.Add(new Label
            {
                Text = "Devis enregistrés",
                Font = new Font("Segoe UI Semibold", 16f),
                ForeColor = Color.FromArgb(38, 49, 65),
                Location = new Point(8, 18),
                AutoSize = true
            });
            header.Controls.Add(new Label
            {
                Text = "Sélectionnez un devis pour l'imprimer à nouveau.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(133, 144, 159),
                Location = new Point(290, 26),
                AutoSize = true
            });

            var printButton = new Guna2Button
            {
                Text = "Imprimer le devis",
                Size = new Size(170, 42),
                Location = new Point(Width - 210, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 21,
                FillColor = Color.FromArgb(65, 85, 115),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9f),
                Cursor = Cursors.Hand
            };
            printButton.HoverState.FillColor = Color.FromArgb(79, 101, 133);
            printButton.Click += (s, e) => ImprimerSelection();
            header.Controls.Add(printButton);

            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(242, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 112, 128);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.5f);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(38, 49, 65);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 248);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(38, 49, 65);
            grid.DoubleClick += (s, e) => ImprimerSelection();

            Controls.Add(grid);
            Controls.Add(header);
            LoadDevis();
        }

        private void LoadDevis()
        {
            try
            {
                grid.DataSource = controller.GetAllDevis();
                HideColumn("ClientId");
                HideColumn("Telephone");
                HideColumn("Adresse");
                HideColumn("TVAId");
                HideColumn("TotalHT");
                HideColumn("TauxTVA");
                HideColumn("MontantTVA");
                SetColumn("Numero", "N° DEVIS", 150);
                SetColumn("DateCreation", "DATE", 100, "dd/MM/yyyy");
                SetColumn("ClientNom", "CLIENT", 160);
                SetColumn("Total", "TOTAL TTC (DT)", 120, "N2");
                SetColumn("Utilisateur", "UTILISATEUR", 150);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Impossible de charger les devis. Vérifiez que la migration SQL CreateDevisTables.sql a été exécutée.\n\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HideColumn(string name)
        {
            if (grid.Columns.Contains(name)) grid.Columns[name].Visible = false;
        }

        private void SetColumn(string name, string title, int fillWeight, string? format = null)
        {
            if (!grid.Columns.Contains(name)) return;
            grid.Columns[name].HeaderText = title;
            grid.Columns[name].FillWeight = fillWeight;
            if (format != null) grid.Columns[name].DefaultCellStyle.Format = format;
        }

        private void ImprimerSelection()
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un devis à imprimer.", "Impression");
                return;
            }

            try
            {
                DataGridViewRow row = grid.CurrentRow;
                string numero = Convert.ToString(row.Cells["Numero"].Value) ?? "";
                DataTable lignes = controller.GetLignesDevis(numero);
                var document = new DocumentVente
                {
                    Titre = "Devis",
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
                MessageBox.Show("Impossible d'imprimer ce devis : " + ex.Message,
                    "Erreur d'impression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
