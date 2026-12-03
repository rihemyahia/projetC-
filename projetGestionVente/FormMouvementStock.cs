using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using projetGestionVente.Controller;

namespace projetGestionVente
{
    public class FormMouvementStock : Form
    {
        private Guna2ComboBox cbxProduits, cbxType;
        private Guna2TextBox txtQuantite, txtPrix;
        private Guna2Button btnSave;

        private ProduitController prodCtrl = new ProduitController();
        private MouvementStockController stockCtrl = new MouvementStockController();

        public FormMouvementStock()
        {
            this.Text = "Mouvement de Stock";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Label lblTitle = new Label { Text = "Entrée / Sortie de Stock", Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(30, 20), AutoSize = true };
            this.Controls.Add(lblTitle);

            Label lblProd = new Label { Text = "Produit (Référence)", Location = new Point(30, 70), AutoSize = true };
            cbxProduits = new Guna2ComboBox { Location = new Point(30, 95), Size = new Size(370, 40) };
            this.Controls.Add(lblProd); this.Controls.Add(cbxProduits);

            Label lblType = new Label { Text = "Type de Mouvement", Location = new Point(30, 150), AutoSize = true };
            cbxType = new Guna2ComboBox { Location = new Point(30, 175), Size = new Size(370, 40) };
            cbxType.Items.AddRange(new string[] { "Entree", "Sortie" });
            cbxType.SelectedIndex = 0;
            this.Controls.Add(lblType); this.Controls.Add(cbxType);

            Label lblQte = new Label { Text = "Quantité", Location = new Point(30, 230), AutoSize = true };
            txtQuantite = new Guna2TextBox { Location = new Point(30, 255), Size = new Size(370, 40) };
            this.Controls.Add(lblQte); this.Controls.Add(txtQuantite);

            Label lblPrix = new Label { Text = "Prix Unitaire (DT)", Location = new Point(30, 310), AutoSize = true };
            txtPrix = new Guna2TextBox { Location = new Point(30, 335), Size = new Size(370, 40) };
            this.Controls.Add(lblPrix); this.Controls.Add(txtPrix);

            btnSave = new Guna2Button
            {
                Text = "Enregistrer le Mouvement",
                Location = new Point(30, 400),
                Size = new Size(370, 45),
                BorderRadius = 6,
                FillColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            LoadProduits();
        }

        private void LoadProduits()
        {
            var produits = prodCtrl.getAll();
            foreach (var p in produits) cbxProduits.Items.Add(p.Reference);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cbxProduits.SelectedIndex == -1 || string.IsNullOrEmpty(txtQuantite.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs.", "Attention");
                    return;
                }

                string refProduit = cbxProduits.SelectedItem.ToString()!;
                string type = cbxType.SelectedItem.ToString()!;
                int qte = int.Parse(txtQuantite.Text);
                decimal prix = string.IsNullOrEmpty(txtPrix.Text) ? 0 : decimal.Parse(txtPrix.Text);

                // Pass the logged-in user from Session
                string user = Session.CurrentUser?.Username ?? "Inconnu";

                stockCtrl.EnregistrerMouvement(refProduit, type, qte, prix, user);

                MessageBox.Show("Mouvement enregistré avec succès !", "Succès");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur");
            }
        }
    }
}