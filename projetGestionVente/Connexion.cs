using Microsoft.Data.SqlClient; // <-- THIS IS THE FIX

namespace projetGestionVente
{
    public class Connexion
    {
        private static string chaine = @"Data Source=localhost;Initial Catalog=VenteGestionDB;Integrated Security=True;TrustServerCertificate=True";

        public static bool IsForeignKeyViolation(Exception exception) =>
            exception is SqlException sqlException && sqlException.Number == 547;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(chaine);
        }
    }
}
