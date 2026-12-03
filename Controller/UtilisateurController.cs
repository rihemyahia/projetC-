using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace projetGestionVente.Controller
{
    public class UtilisateurController
    {
        private string chaine = @"Data Source=localhost;Initial Catalog=VenteGestionDB;Integrated Security=True;TrustServerCertificate=True";

        public Utilisateur? Login(string username, string password)
        {
            using var conn = new SqlConnection(chaine);
            conn.Open();

            const string sql =
                "SELECT Id, Username, Role, PasswordHash FROM Utilisateur WHERE Username = @user";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", username);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            string dbHash = reader["PasswordHash"].ToString()!;
            if (!BCrypt.Net.BCrypt.Verify(password, dbHash)) return null;

            return new Utilisateur
            {
                Id = (int)reader["Id"],
                Username = reader["Username"].ToString()!,
                Role = Role.FromCode(reader["Role"].ToString()),   // ← the only place string→Role
                PasswordHash = dbHash
            };
        }

        public DataTable GetAllUsers() =>
            Connexion.Rdd("SELECT Id, Username, Role FROM Utilisateur ORDER BY Id");

        public void AjouterUtilisateur(string username, string password, Role role)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new Exception("Tous les champs sont obligatoires.");
            if (role is null) throw new Exception("Le rôle est obligatoire.");

            string hash = BCrypt.Net.BCrypt.HashPassword(password);

            Connexion.ExecuteReq(
                @"INSERT INTO Utilisateur (Username, PasswordHash, Role)
                  VALUES (@username, @password, @role)",
                new SqlParameter("@username", username),
                new SqlParameter("@password", hash),
                new SqlParameter("@role", role.Code));                       // ← the only place Role→string
        }

        public void ModifierUtilisateur(int id, string username, string password, Role role)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new Exception("Username obligatoire.");
            if (role is null) throw new Exception("Rôle obligatoire.");

            if (string.IsNullOrWhiteSpace(password))
            {
                Connexion.ExecuteReq(
                    @"UPDATE Utilisateur SET Username = @username, Role = @role WHERE Id = @id",
                    new SqlParameter("@username", username),
                    new SqlParameter("@role", role.Code),
                    new SqlParameter("@id", id));
            }
            else
            {
                string hash = BCrypt.Net.BCrypt.HashPassword(password);
                Connexion.ExecuteReq(
                    @"UPDATE Utilisateur SET Username = @username, PasswordHash = @password, Role = @role WHERE Id = @id",
                    new SqlParameter("@username", username),
                    new SqlParameter("@password", hash),
                    new SqlParameter("@role", role.Code),
                    new SqlParameter("@id", id));
            }
        }

        public void SupprimerUtilisateur(int id, int currentUserId)
        {
            if (id == currentUserId)
                throw new Exception("Vous ne pouvez pas supprimer votre propre compte.");

            Connexion.ExecuteReq("DELETE FROM Utilisateur WHERE Id = @id",
                new SqlParameter("@id", id));
        }
    }
}