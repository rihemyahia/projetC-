
using Microsoft.Data.SqlClient;
using Model;
using System;
using System.Data;

namespace projetGestionVente.Controller
{
    public class FactureController
    {
        // 1. Get all invoices
        public DataTable GetAllFactures()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT f.Numero, f.DateCreation, f.ClientId,
                           c.Nom AS ClientNom, c.Telephone, c.Adresse,
                           f.TVAId, f.TotalHT, f.TauxTVA, f.MontantTVA, f.Total,
                           f.Utilisateur
                    FROM Facture f
                    INNER JOIN Client c ON c.Id = f.ClientId
                    ORDER BY f.DateCreation DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        // 2. Get invoice lines
        public DataTable GetLignesFacture(string numero)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        lf.ProduitRef,
                        p.Designation,
                        lf.Quantite,
                        lf.PrixVente,
                        (lf.Quantite * lf.PrixVente) AS SousTotal
                    FROM LigneFacture lf
                    INNER JOIN Produit p ON lf.ProduitRef = p.Reference
                    WHERE lf.NumeroFacture = @num";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@num", numero);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // 3. Get the active TVA rate for the invoice date
        private (int Id, decimal Taux) GetTVA(SqlConnection conn, SqlTransaction trans, DateTime date)
        {
            string keyColumn = TvaSchema.QuoteIdentifier(
                TvaSchema.GetPrimaryKeyColumn(conn, trans));
            string sql = $@"
                SELECT TOP 1 {keyColumn} AS TVAId, Taux
                FROM TVA
                WHERE Actif = 1
                  AND DateDebut <= @date
                  AND (DateFin IS NULL OR DateFin >= @date)
                ORDER BY DateDebut DESC, {keyColumn} DESC";

            using (SqlCommand cmd = new SqlCommand(sql, conn, trans))
            {
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = date;

                using SqlDataReader reader = cmd.ExecuteReader();
                if (!reader.Read())
                    throw new Exception("Aucun taux TVA actif pour cette date.");

                return (
                    Convert.ToInt32(reader["TVAId"]),
                    Convert.ToDecimal(reader["Taux"]));
            }
        }

        // 4. Create invoice
        public void CreerFacture(Facture f)
        {
            if (f == null)
                throw new ArgumentNullException(nameof(f));

            if (f.Lignes == null || f.Lignes.Count == 0)
                throw new Exception("La facture doit contenir au moins une ligne.");

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Get the applicable TVA rate
                        var tva = GetTVA(conn, trans, f.DateCreation);
                        f.TVAId = tva.Id;
                        f.TauxTVA = tva.Taux;

                        // Calculate HT, TVA and TTC
                        f.CalculerTotaux();

                        // Insert invoice header
                        string sqlFac = @"
                            INSERT INTO Facture
                            (Numero, DateCreation, ClientId, TVAId,
                             TotalHT, TauxTVA, MontantTVA, Total, Utilisateur)
                            VALUES
                            (@num, @date, @cliId, @tvaId,
                             @totalHT, @tauxTVA, @montantTVA, @total, @user)";

                        using (SqlCommand cmd = new SqlCommand(sqlFac, conn, trans))
                        {
                            cmd.Parameters.Add("@num", SqlDbType.NVarChar).Value = f.Numero;
                            cmd.Parameters.Add("@date", SqlDbType.DateTime).Value = f.DateCreation;
                            cmd.Parameters.Add("@cliId", SqlDbType.Int).Value = f.ClientId;
                            cmd.Parameters.Add("@tvaId", SqlDbType.Int).Value = f.TVAId;

                            cmd.Parameters.Add("@totalHT", SqlDbType.Decimal).Value = f.TotalHT;
                            cmd.Parameters["@totalHT"].Precision = 18;
                            cmd.Parameters["@totalHT"].Scale = 3;

                            cmd.Parameters.Add("@tauxTVA", SqlDbType.Decimal).Value = f.TauxTVA;
                            cmd.Parameters["@tauxTVA"].Precision = 5;
                            cmd.Parameters["@tauxTVA"].Scale = 2;

                            cmd.Parameters.Add("@montantTVA", SqlDbType.Decimal).Value = f.MontantTVA;
                            cmd.Parameters["@montantTVA"].Precision = 18;
                            cmd.Parameters["@montantTVA"].Scale = 3;

                            cmd.Parameters.Add("@total", SqlDbType.Decimal).Value = f.Total;
                            cmd.Parameters["@total"].Precision = 18;
                            cmd.Parameters["@total"].Scale = 3;

                            cmd.Parameters.Add("@user", SqlDbType.NVarChar).Value = f.Utilisateur;

                            cmd.ExecuteNonQuery();
                        }

                        // Insert invoice lines and deduct stock
                        MouvementStockController stockCtrl = new MouvementStockController();

                        foreach (var ligne in f.Lignes)
                        {
                            string sqlLigne = @"
                                INSERT INTO LigneFacture
                                (NumeroFacture, ProduitRef, Quantite, PrixVente)
                                VALUES (@num, @ref, @qte, @prix)";

                            using (SqlCommand cmd = new SqlCommand(sqlLigne, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@num", f.Numero);
                                cmd.Parameters.AddWithValue("@ref", ligne.ProduitRef);
                                cmd.Parameters.AddWithValue("@qte", ligne.Quantite);
                                cmd.Parameters.AddWithValue("@prix", ligne.PrixVente);

                                cmd.ExecuteNonQuery();
                            }

                            // Stock deduction in the same transaction
                            stockCtrl.EnregistrerMouvement(
                                ligne.ProduitRef,
                                "Sortie",
                                ligne.Quantite,
                                ligne.PrixVente,
                                f.Utilisateur,
                                conn,
                                trans
                            );
                        }

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            trans.Rollback();
                        }
                        catch
                        {
                            // Preserve the original error
                        }

                        throw new Exception(
                            "Erreur lors de la création de la facture : " + ex.Message,
                            ex
                        );
                    }
                }
            }
        }
    }
}
