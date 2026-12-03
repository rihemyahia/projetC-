using System;
using System.Data;
using System.Threading.Tasks;
using Model;
using projetGestionVente;

namespace Controller
{
    public class DashboardController
    {
        // FIXED: Updated column names to match your schema exactly!
        private const string Sql = @"
            SELECT
              (SELECT COUNT(*) FROM Produit)                                  AS TotalProduits,
              (SELECT COUNT(*) FROM Produit WHERE Quantite <= SeuilMinimum)   AS Alertes,
              (SELECT COUNT(*) FROM Facture
                 WHERE CAST(DateCreation AS date) = CAST(GETDATE() AS date))  AS VentesDuJour;";

        public Task<DashboardStats> GetStatsAsync()
        {
            return Task.Run(() =>
            {
                try
                {
                    DataTable dt = Connexion.Rdd(Sql);
                    if (dt == null || dt.Rows.Count == 0)
                        return new DashboardStats(0, 0, 0);

                    DataRow r = dt.Rows[0];
                    return new DashboardStats(
                        Convert.ToInt32(r["TotalProduits"]),
                        Convert.ToInt32(r["Alertes"]),
                        Convert.ToInt32(r["VentesDuJour"]));
                }
                catch (Exception ex)
                {
                    // Helpful for debugging: If this fails, you'll see why in the console.
                    System.Diagnostics.Debug.WriteLine("Dashboard SQL Error: " + ex.Message);
                    return new DashboardStats(0, 0, 0);
                }
            });
        }
    }

    public class DashboardStats
    {
        public int TotalProduits { get; }
        public int Alertes { get; }
        public int VentesDuJour { get; }

        public DashboardStats(int totalProduits, int alertes, int ventesDuJour)
        {
            TotalProduits = totalProduits;
            Alertes = alertes;
            VentesDuJour = ventesDuJour;
        }
    }
}