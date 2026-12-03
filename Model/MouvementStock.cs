using System;

namespace Model
{
    public class MouvementStock
    {
        public int Id { get; set; }
        public string ProduitRef { get; set; } = string.Empty;
        public string TypeMouvement { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }
        public DateTime DateMouvement { get; set; }
        public string Utilisateur { get; set; } = string.Empty;
    }
}