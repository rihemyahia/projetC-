using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace projetGestionVente.Controller
{
    public class FournisseurController
    {
        public List<Fournisseur> GetAll()
        {
            List<Fournisseur> list = new List<Fournisseur>();
            var dt = Connexion.Rdd("SELECT Id, Nom, Telephone, Email FROM Fournisseur ORDER BY Nom");

            foreach (System.Data.DataRow row in dt.Rows)
            {
                list.Add(new Fournisseur
                {
                    Id = (int)row["Id"],
                    Nom = row["Nom"]?.ToString() ?? "",
                    Telephone = row["Telephone"]?.ToString() ?? "",
                    Email = row["Email"]?.ToString() ?? ""
                });
            }
            return list;
        }

        // ADDED: Method to insert a new fournisseur safely using parameters
        public void Ajouter(Fournisseur f)
        {
            string query = "INSERT INTO Fournisseur (Nom, Telephone, Email) VALUES (@Nom, @Telephone, @Email)";

            SqlParameter[] parameters = {
                new SqlParameter("@Nom", f.Nom ?? (object)DBNull.Value),
                new SqlParameter("@Telephone", f.Telephone ?? (object)DBNull.Value),
                new SqlParameter("@Email", f.Email ?? (object)DBNull.Value)
            };

            Connexion.ExecuteReq(query, parameters);
        }

        // Optional: Update method if needed
        public void Modifier(Fournisseur f)
        {
            string query = "UPDATE Fournisseur SET Nom = @Nom, Telephone = @Telephone, Email = @Email WHERE Id = @Id";

            SqlParameter[] parameters = {
                new SqlParameter("@Id", f.Id),
                new SqlParameter("@Nom", f.Nom ?? (object)DBNull.Value),
                new SqlParameter("@Telephone", f.Telephone ?? (object)DBNull.Value),
                new SqlParameter("@Email", f.Email ?? (object)DBNull.Value)
            };

            Connexion.ExecuteReq(query, parameters);
        }

        // Optional: Delete method if needed
        public void Supprimer(int id)
        {
            string query = "DELETE FROM Fournisseur WHERE Id = @Id";
            SqlParameter[] parameters = { new SqlParameter("@Id", id) };
            Connexion.ExecuteReq(query, parameters);
        }
    }
}