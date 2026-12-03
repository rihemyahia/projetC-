using System.Data.SqlClient;

namespace projetGestionVente
{
    public class Connexion
    {
        private static string chaine = @"Data Source=DESKTOP-53HV772\rihem;Initial Catalog=VenteGestionDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(chaine);
        }
    }
}