using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Model;

namespace projetGestionVente.Controller
{
    public class ClientController
    {
        // READ ALL
        public List<Client> GetAll()
        {
            List<Client> list = new List<Client>();
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, Nom, Telephone, Adresse FROM Client";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Client
                        {
                            Id = (int)reader["Id"],
                            Nom = reader["Nom"].ToString() ?? "",
                            Telephone = reader["Telephone"].ToString() ?? "",
                            Adresse = reader["Adresse"].ToString() ?? ""
                        });
                    }
                }
            }
            return list;
        }

        // CREATE
        public void Ajouter(Client c)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Client (Nom, Telephone, Adresse) VALUES (@nom, @tel, @adr)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", c.Nom);
                    cmd.Parameters.AddWithValue("@tel", c.Telephone);
                    cmd.Parameters.AddWithValue("@adr", c.Adresse);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // UPDATE
        public void Update(Client c)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Client SET Nom = @nom, Telephone = @tel, Adresse = @adr WHERE Id = @id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", c.Nom);
                    cmd.Parameters.AddWithValue("@tel", c.Telephone);
                    cmd.Parameters.AddWithValue("@adr", c.Adresse);
                    cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // DELETE
        public void Delete(int id)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Client WHERE Id = @id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}