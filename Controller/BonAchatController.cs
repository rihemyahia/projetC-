
using Microsoft.Data.SqlClient;
using Model;
using System;
using System.Data;
using System.Collections.Generic;

namespace projetGestionVente.Controller
{
    public class BonAchatController
    {
        private string GenererNumeroBonAchat(
    SqlConnection conn,
    SqlTransaction trans,
    DateTime dateDoc)
        {
            string prefix = "BA-" + dateDoc.ToString("yyyy-MM-dd") + "-";

            string sql = @"
        SELECT ISNULL(
            MAX(TRY_CONVERT(INT,
                SUBSTRING(Numero, LEN(@prefix) + 1, 20)
            )), 0) + 1
        FROM BonAchat WITH (UPDLOCK, HOLDLOCK)
        WHERE Numero LIKE @pattern";

            using (SqlCommand cmd = new SqlCommand(sql, conn, trans))
            {
                cmd.Parameters.AddWithValue("@prefix", prefix);
                cmd.Parameters.AddWithValue("@pattern", prefix + "%");

                int prochainNumero = Convert.ToInt32(cmd.ExecuteScalar());

                return prefix + prochainNumero.ToString("D3");
            }
        }
        // =========================================
        // 1. GENERATE PURCHASE ORDER NUMBER
        // =========================================
        public string GetProchainNumeroBonAchat(DateTime dateDoc)
        {
            string prefix = "BA-" + dateDoc.ToString("yyyy-MM-dd") + "-";

            string sql = @"
        SELECT ISNULL(
            MAX(TRY_CONVERT(INT,
                SUBSTRING(Numero, LEN(@prefix) + 1, 20)
            )), 0) + 1
        FROM BonAchat
        WHERE Numero LIKE @pattern";

            DataTable dt = Connexion.Rdd(
                sql,
                new SqlParameter("@prefix", prefix),
                new SqlParameter("@pattern", prefix + "%")
            );

            int prochainNumero = Convert.ToInt32(dt.Rows[0][0]);

            return prefix + prochainNumero.ToString("D3");
        }
        // =========================================
        // 2. GET ALL PURCHASE ORDERS
        // =========================================
        public List<BonAchat> GetAllBons()
        {
            List<BonAchat> list = new List<BonAchat>();

            string queryBons = @"
                SELECT b.Id, b.Numero, b.DateAchat, b.FournisseurId,
                       f.Nom AS NomFournisseur, b.Utilisateur, b.Statut
                FROM BonAchat b
                LEFT JOIN Fournisseur f ON b.FournisseurId = f.Id
                ORDER BY b.DateAchat DESC";

            var dtBons = Connexion.Rdd(queryBons);

            foreach (DataRow row in dtBons.Rows)
            {
                string numeroBon = row["Numero"]?.ToString() ?? "";

                var bon = new BonAchat
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Numero = numeroBon,
                    DateAchat = Convert.ToDateTime(row["DateAchat"]),
                    FournisseurId = Convert.ToInt32(row["FournisseurId"]),
                    NomFournisseur = row["NomFournisseur"]?.ToString() ?? "",
                    Utilisateur = row["Utilisateur"]?.ToString() ?? "",
                    Statut = row["Statut"]?.ToString() ?? "En attente",
                    Lignes = new List<LigneBonAchat>()
                };

                string queryLignes = @"
                    SELECT ProduitRef, Quantite, PrixAchat
                    FROM LigneBonAchat
                    WHERE NumeroBon = @num";

                var dtLignes = Connexion.Rdd(
                    queryLignes,
                    new SqlParameter("@num", numeroBon)
                );

                foreach (DataRow ligneRow in dtLignes.Rows)
                {
                    bon.Lignes.Add(new LigneBonAchat
                    {
                        ProduitRef = ligneRow["ProduitRef"]?.ToString() ?? "",
                        Quantite = Convert.ToInt32(ligneRow["Quantite"]),
                        PrixAchat = Convert.ToDecimal(ligneRow["PrixAchat"])
                    });
                }

                list.Add(bon);
            }

            return list;
        }

        // =========================================
        // 3. CREATE PURCHASE ORDER
        // =========================================
        public void CreerBonAchat(BonAchat bon)
        {
            if (bon == null)
                throw new Exception("Bon d'achat invalide.");

            if (bon.Lignes == null || bon.Lignes.Count == 0)
                throw new Exception(
                    "Le bon d'achat doit contenir au moins un article."
                );

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Generate number automatically
                        DateTime dateAchat =
                            bon.DateAchat == DateTime.MinValue
                                ? DateTime.Now
                                : bon.DateAchat;

                        bon.Numero = GenererNumeroBonAchat(
                            conn,
                            trans,
                            dateAchat
                        );

                        // 1. Insert purchase order header
                        string sqlBon = @"
                            INSERT INTO BonAchat
                                (Numero, FournisseurId, DateAchat,
                                 Utilisateur, Statut)
                            VALUES
                                (@num, @fourId, @date, @user, @statut)";

                        using (SqlCommand cmd = new SqlCommand(sqlBon, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@num", bon.Numero);
                            cmd.Parameters.AddWithValue("@fourId", bon.FournisseurId);
                            cmd.Parameters.AddWithValue("@date", dateAchat);
                            cmd.Parameters.AddWithValue("@user", bon.Utilisateur);
                            cmd.Parameters.AddWithValue("@statut", "En attente");

                            cmd.ExecuteNonQuery();
                        }

                        // 2. Insert purchase order lines
                        foreach (var ligne in bon.Lignes)
                        {
                            if (ligne.Quantite <= 0)
                                throw new Exception(
                                    "La quantité doit être supérieure à zéro."
                                );

                            if (ligne.PrixAchat < 0)
                                throw new Exception(
                                    "Le prix d'achat ne peut pas être négatif."
                                );

                            string sqlLigne = @"
                                INSERT INTO LigneBonAchat
                                    (NumeroBon, ProduitRef, Quantite, PrixAchat)
                                VALUES
                                    (@num, @ref, @qte, @prix)";

                            using (SqlCommand cmd = new SqlCommand(sqlLigne, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@num", bon.Numero);
                                cmd.Parameters.AddWithValue("@ref", ligne.ProduitRef);
                                cmd.Parameters.AddWithValue("@qte", ligne.Quantite);
                                cmd.Parameters.AddWithValue("@prix", ligne.PrixAchat);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // IMPORTANT:
                        // No stock update here.
                        // Stock increases only when a BonEntree is recorded.

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();

                        throw new Exception(
                            "Erreur lors de la création du Bon d'Achat : "
                            + ex.Message
                        );
                    }
                }
            }
        }
    }
}
