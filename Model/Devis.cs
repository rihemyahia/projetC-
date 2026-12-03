using System;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class Devis
    {
        public string Numero { get; set; } = string.Empty;
        public DateTime DateCreation { get; set; }
        public int ClientId { get; set; }
        public int TVAId { get; set; }
        public decimal TotalHT { get; set; }
        public decimal TauxTVA { get; set; }
        public decimal MontantTVA { get; set; }
        public decimal Total { get; set; }
        public string Utilisateur { get; set; } = string.Empty;
        public List<LigneDevis> Lignes { get; set; } = new();

        public void CalculerTotaux()
        {
            TotalHT = Math.Round(Lignes.Sum(l => l.SousTotal), 3);
            MontantTVA = Math.Round(TotalHT * TauxTVA / 100m, 3);
            Total = TotalHT + MontantTVA;
        }
    }
}
