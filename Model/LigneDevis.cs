namespace Model
{
    public class LigneDevis
    {
        public string ProduitRef { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public decimal PrixVente { get; set; }
        public decimal SousTotal => Quantite * PrixVente;
    }
}
