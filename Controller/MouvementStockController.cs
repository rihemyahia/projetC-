using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace projetGestionVente.Controller
{
    public class MouvementStockController
    {
        // =====================================================================
        // 1. STANDALONE METHOD (Used by manual forms like Inventaire)
        // =====================================================================
        public void EnregistrerMouvement(string reference, string typeMouvement, int quantite, decimal prixUnitaire, string utilisateur)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        EnregistrerMouvementInterne(reference, typeMouvement, quantite, prixUnitaire, utilisateur, conn, trans);
                        trans.Commit();
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // =====================================================================
        // 2. OVERLOAD METHOD (Used by BonAchatController & FactureController)
        // =====================================================================
        public void EnregistrerMouvement(string reference, string typeMouvement, int quantite, decimal prixUnitaire, string utilisateur, SqlConnection conn, SqlTransaction trans)
        {
            // Just pass it to the internal engine. 
            // The caller (BonAchatController) handles the Commit/Rollback!
            EnregistrerMouvementInterne(reference, typeMouvement, quantite, prixUnitaire, utilisateur, conn, trans);
        }

        // =====================================================================
        // 3. THE INTERNAL ENGINE (Do not call this directly from Forms)
        // =====================================================================

        public DataTable GetAllMouvements(string type = "Tous")
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = Connexion.GetConnection())
            {
                string sql = @"
            SELECT 
                m.*,
                p.Designation
            FROM MouvementStock m
            INNER JOIN Produit p ON m.ProduitRef = p.Reference
            WHERE (@type = 'Tous' OR m.TypeMouvement = @type)
            ORDER BY m.DateMouvement DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@type", type);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        private void EnregistrerMouvementInterne(string reference, string typeMouvement, int quantite, decimal prixUnitaire, string utilisateur, SqlConnection conn, SqlTransaction trans)
        {
            decimal ancienPrixAchat = 0;
            int ancienneQte = 0;

            // 1. Get current stock and average purchase price
            string sqlGet = "SELECT Quantite, PrixAchat FROM Produit WHERE Reference = @ref";
            using (SqlCommand cmdGet = new SqlCommand(sqlGet, conn, trans))
            {
                cmdGet.Parameters.AddWithValue("@ref", reference);
                using (SqlDataReader reader = cmdGet.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ancienneQte = (int)reader["Quantite"];
                        ancienPrixAchat = (decimal)reader["PrixAchat"];
                    }
                    else
                    {
                        throw new Exception("Produit introuvable : " + reference);
                    }
                }
            }

            int nouvelleQte = ancienneQte;
            decimal nouveauPrixAchat = ancienPrixAchat;

            if (typeMouvement == "Entree")
            {
                // BUSINESS LOGIC: CMP Formula
                decimal valeurTotale = (ancienneQte * ancienPrixAchat) + (quantite * prixUnitaire);
                nouvelleQte = ancienneQte + quantite;

                if (nouvelleQte > 0)
                {
                    nouveauPrixAchat = valeurTotale / nouvelleQte;
                }
            }
            else if (typeMouvement == "Sortie")
            {
                // BUSINESS LOGIC: Cannot sell more than we have!
                if (quantite > ancienneQte)
                {
                    throw new Exception($"Stock insuffisant pour {reference} ! Il ne reste que {ancienneQte} unités.");
                }

                nouvelleQte = ancienneQte - quantite;
            }

            // 2. Update the Produit table with the correct new quantity and average cost
            string sqlUpdate = "UPDATE Produit SET Quantite = @qte, PrixAchat = @prix WHERE Reference = @ref";
            using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, trans))
            {
                cmdUpdate.Parameters.AddWithValue("@qte", nouvelleQte);
                cmdUpdate.Parameters.AddWithValue("@prix", nouveauPrixAchat);
                cmdUpdate.Parameters.AddWithValue("@ref", reference);
                cmdUpdate.ExecuteNonQuery();
            }

            // 3. Insert into MouvementStock history
            string sqlInsert = "INSERT INTO MouvementStock (ProduitRef, TypeMouvement, Quantite, PrixUnitaire, Utilisateur) VALUES (@ref, @type, @qte, @prix, @user)";
            using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn, trans))
            {
                cmdInsert.Parameters.AddWithValue("@ref", reference);
                cmdInsert.Parameters.AddWithValue("@type", typeMouvement);
                cmdInsert.Parameters.AddWithValue("@qte", quantite);
                cmdInsert.Parameters.AddWithValue("@prix", prixUnitaire);
                cmdInsert.Parameters.AddWithValue("@user", utilisateur);
                cmdInsert.ExecuteNonQuery();
            }
        }
    }
}