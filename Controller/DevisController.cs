using Microsoft.Data.SqlClient;
using Model;
using System;
using System.Data;

namespace projetGestionVente.Controller
{
    public class DevisController
    {
        public DataTable GetAllDevis()
        {
            var dt = new DataTable();
            using var conn = Connexion.GetConnection();
            conn.Open();
            const string sql = @"
                SELECT d.Numero, d.DateCreation, d.ClientId,
                       c.Nom AS ClientNom, c.Telephone, c.Adresse,
                       d.TVAId, d.TotalHT, d.TauxTVA, d.MontantTVA, d.Total,
                       d.Utilisateur
                FROM dbo.Devis d
                INNER JOIN dbo.Client c ON c.Id = d.ClientId
                ORDER BY d.DateCreation DESC";
            using var cmd = new SqlCommand(sql, conn);
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        public DataTable GetLignesDevis(string numero)
        {
            var dt = new DataTable();
            using var conn = Connexion.GetConnection();
            conn.Open();
            const string sql = @"
                SELECT ld.ProduitRef, p.Designation, ld.Quantite,
                       ld.PrixVente,
                       (ld.Quantite * ld.PrixVente) AS SousTotal
                FROM dbo.LigneDevis ld
                INNER JOIN dbo.Produit p ON p.Reference = ld.ProduitRef
                WHERE ld.NumeroDevis = @numero";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@numero", SqlDbType.NVarChar, 50).Value = numero;
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        public void CreerDevis(Devis devis)
        {
            if (devis == null) throw new ArgumentNullException(nameof(devis));
            if (devis.Lignes == null || devis.Lignes.Count == 0)
                throw new Exception("Le devis doit contenir au moins une ligne.");

            using var conn = Connexion.GetConnection();
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                string keyColumn = TvaSchema.QuoteIdentifier(
                    TvaSchema.GetPrimaryKeyColumn(conn, trans));
                string sqlTva = $@"
                    SELECT TOP 1 {keyColumn} AS TVAId, Taux FROM TVA
                    WHERE Actif = 1 AND DateDebut <= @date
                      AND (DateFin IS NULL OR DateFin >= @date)
                    ORDER BY DateDebut DESC, {keyColumn} DESC";
                using (var cmd = new SqlCommand(sqlTva, conn, trans))
                {
                    cmd.Parameters.Add("@date", SqlDbType.Date).Value = devis.DateCreation.Date;
                    using SqlDataReader reader = cmd.ExecuteReader();
                    if (!reader.Read())
                        throw new Exception("Aucun taux TVA actif pour cette date.");
                    devis.TVAId = Convert.ToInt32(reader["TVAId"]);
                    devis.TauxTVA = Convert.ToDecimal(reader["Taux"]);
                }
                devis.CalculerTotaux();

                const string sqlHeader = @"
                    INSERT INTO dbo.Devis
                        (Numero, DateCreation, ClientId, TVAId, TotalHT,
                         TauxTVA, MontantTVA, Total, Utilisateur)
                    VALUES
                        (@numero, @date, @client, @tvaId, @ht, @tva, @montantTva, @total, @user)";
                using (var cmd = new SqlCommand(sqlHeader, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@numero", devis.Numero);
                    cmd.Parameters.AddWithValue("@date", devis.DateCreation);
                    cmd.Parameters.AddWithValue("@client", devis.ClientId);
                    cmd.Parameters.AddWithValue("@tvaId", devis.TVAId);
                    AddDecimal(cmd, "@ht", devis.TotalHT, 18, 3);
                    AddDecimal(cmd, "@tva", devis.TauxTVA, 5, 2);
                    AddDecimal(cmd, "@montantTva", devis.MontantTVA, 18, 3);
                    AddDecimal(cmd, "@total", devis.Total, 18, 3);
                    cmd.Parameters.AddWithValue("@user", devis.Utilisateur);
                    cmd.ExecuteNonQuery();
                }

                const string sqlLine = @"
                    INSERT INTO dbo.LigneDevis
                        (NumeroDevis, ProduitRef, Quantite, PrixVente)
                    VALUES (@numero, @reference, @quantite, @prix)";
                foreach (LigneDevis ligne in devis.Lignes)
                {
                    if (ligne.Quantite <= 0 || ligne.PrixVente < 0)
                        throw new Exception("Une ligne du devis contient une quantité ou un prix invalide.");
                    using var cmd = new SqlCommand(sqlLine, conn, trans);
                    cmd.Parameters.AddWithValue("@numero", devis.Numero);
                    cmd.Parameters.AddWithValue("@reference", ligne.ProduitRef);
                    cmd.Parameters.AddWithValue("@quantite", ligne.Quantite);
                    cmd.Parameters.AddWithValue("@prix", ligne.PrixVente);
                    cmd.ExecuteNonQuery();
                }

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        private static void AddDecimal(SqlCommand cmd, string name, decimal value, byte precision, byte scale)
        {
            var parameter = cmd.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
        }
    }
}
