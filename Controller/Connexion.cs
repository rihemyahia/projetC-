using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace projetGestionVente
{
    public class Connexion
    {
        private static string chaine = @"Data Source=localhost;Initial Catalog=VenteGestionDB;Integrated Security=True;TrustServerCertificate=True";

        // 1. KEPT AS-IS: Returns a closed connection. Your current controllers 
        // (like FactureController) will still work perfectly with conn.Open().
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(chaine);
        }

        // 2. NEW HELPER: For quick INSERT/UPDATE/DELETE.
        // It opens the connection, runs the query, and closes it automatically.
        public static int ExecuteReq(string requete, params SqlParameter[] parametres)
        {
            using (SqlConnection conn = GetConnection()) // Calls your existing method
            {
                conn.Open(); // Opens here automatically
                using (SqlCommand commande = new SqlCommand(requete, conn))
                {
                    if (parametres != null && parametres.Length > 0)
                        commande.Parameters.AddRange(parametres);

                    return commande.ExecuteNonQuery();
                }
            }
        }

        // 3. NEW HELPER: For loading DataGridViews or DataTables quickly.
        // It opens the connection, fills the table, and closes automatically.
        public static DataTable Rdd(string requete, params SqlParameter[] parametres)
        {
            DataTable resultat = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                conn.Open(); // Opens here automatically
                using (SqlCommand commande = new SqlCommand(requete, conn))
                {
                    if (parametres != null && parametres.Length > 0)
                        commande.Parameters.AddRange(parametres);

                    using (SqlDataAdapter adaptateur = new SqlDataAdapter(commande))
                    {
                        adaptateur.Fill(resultat);
                    }
                }
            }
            return resultat;
        }
    }
}
