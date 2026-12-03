using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Model;

namespace projetGestionVente.Controller
{
    public class ProduitController
    {
        public List<Produit> getAll()
        {
            List<Produit> list = new List<Produit>();

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT Reference, Designation, Quantite,
                                      PrixAchat, SeuilMinimum, StockCible
                               FROM Produit";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Produit p = new Produit(
                            reader["Reference"].ToString(),
                            reader["Designation"].ToString(),
                            Convert.ToInt32(reader["Quantite"]),
                            Convert.ToDecimal(reader["PrixAchat"]),
                            Convert.ToInt32(reader["SeuilMinimum"]),
                            Convert.ToInt32(reader["StockCible"])
                        );

                        list.Add(p);
                    }
                }
            }

            return list;
        }

        public void ajouter(Produit p)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO Produit
                               (Reference, Designation, Quantite, PrixAchat,
                                SeuilMinimum, StockCible)
                               VALUES
                               (@ref, @des, @qte, @prix, @seuil, @cible)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ref", p.Reference);
                    cmd.Parameters.AddWithValue("@des", p.Designation);
                    cmd.Parameters.AddWithValue("@qte", p.Quantite);
                    cmd.Parameters.AddWithValue("@prix", p.PrixAchat);
                    cmd.Parameters.AddWithValue("@seuil", p.SeuilMinimum);
                    cmd.Parameters.AddWithValue("@cible", p.StockCible);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void update(Produit p)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                // Quantite is deliberately not updated here.
                // Stock is managed by stock movements.
                string sql = @"UPDATE Produit
                               SET Designation = @des,
                                   PrixAchat = @prix,
                                   SeuilMinimum = @seuil,
                                   StockCible = @cible
                               WHERE Reference = @ref";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@des", p.Designation);
                    cmd.Parameters.AddWithValue("@prix", p.PrixAchat);
                    cmd.Parameters.AddWithValue("@seuil", p.SeuilMinimum);
                    cmd.Parameters.AddWithValue("@cible", p.StockCible);
                    cmd.Parameters.AddWithValue("@ref", p.Reference);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Produit> getProduitsEnAlerte()
        {
            List<Produit> list = new List<Produit>();

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT Reference, Designation, Quantite,
                                      PrixAchat, SeuilMinimum, StockCible
                               FROM Produit
                               WHERE Quantite <= SeuilMinimum
                               ORDER BY Quantite ASC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Produit p = new Produit(
                            reader["Reference"].ToString(),
                            reader["Designation"].ToString(),
                            Convert.ToInt32(reader["Quantite"]),
                            Convert.ToDecimal(reader["PrixAchat"]),
                            Convert.ToInt32(reader["SeuilMinimum"]),
                            Convert.ToInt32(reader["StockCible"])
                        );

                        list.Add(p);
                    }
                }
            }

            return list;
        }

        public void delete(string reference)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM Produit WHERE Reference = @ref";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ref", reference);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}