
namespace Model
{
    public class Produit
    {
        public string Reference { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public decimal PrixAchat { get; set; }

        public int SeuilMinimum { get; set; } = 5;
        public int StockCible { get; set; } = 20;

        public int QuantiteSuggeree
        {
            get
            {
                return Math.Max(0, StockCible - Quantite);
            }
        }

        public Produit() { }

        public Produit(
            string reference,
            string designation,
            int quantite,
            decimal prixAchat,
            int seuilMinimum = 5,
            int stockCible = 20)
        {
            Reference = reference;
            Designation = designation;
            Quantite = quantite;
            PrixAchat = prixAchat;
            SeuilMinimum = seuilMinimum;
            StockCible = stockCible;
        }
    }
}
