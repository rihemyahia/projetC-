using System;
using System.Collections.Generic;

namespace Model
{
    public class DocumentVente
    {
        public string Titre { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public DateTime DateCreation { get; set; }
        public string Client { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string Utilisateur { get; set; } = string.Empty;
        public decimal TotalHT { get; set; }
        public decimal TauxTVA { get; set; }
        public decimal MontantTVA { get; set; }
        public decimal Total { get; set; }
        public List<DocumentVenteLigne> Lignes { get; set; } = new();
    }

    public class DocumentVenteLigne
    {
        public string Reference { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public decimal PrixVente { get; set; }
        public decimal SousTotal => Quantite * PrixVente;
    }
}
