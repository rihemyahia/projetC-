namespace Model
{
    public class LigneBonEntree
    {
        public int Id { get; set; }
        public int BonEntreeId { get; set; }
        public string ProduitRef { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }
    }
}