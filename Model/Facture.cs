
using System;
using System.Collections.Generic;

namespace Model
{
    public class Facture
    {
        public string Numero { get; set; } = string.Empty;
        public DateTime DateCreation { get; set; }
        public int ClientId { get; set; }
        public int TVAId { get; set; }

        // Totals
        public decimal TotalHT { get; set; }
        public decimal TauxTVA { get; set; } = 19;
        public decimal MontantTVA { get; set; }
        public decimal Total { get; set; } // TTC

        public string Utilisateur { get; set; } = string.Empty;

        public List<LigneFacture> Lignes { get; set; } = new List<LigneFacture>();

        public void CalculerTotaux()
        {
            TotalHT = 0;

            foreach (var ligne in Lignes)
            {
                TotalHT += ligne.SousTotal;
            }

            TotalHT = Math.Round(TotalHT, 3);
            MontantTVA = Math.Round(TotalHT * TauxTVA / 100, 3);
            Total = TotalHT + MontantTVA;
        }
    }
}
