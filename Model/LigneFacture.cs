namespace Model
{
    public class LigneFacture
    {
        public string ProduitRef { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty; // Helpful for display
        public int Quantite { get; set; }
        public decimal PrixVente { get; set; }
        public decimal SousTotal => Quantite * PrixVente; // Auto-calculated
    }
}