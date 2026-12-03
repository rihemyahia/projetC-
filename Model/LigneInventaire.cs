namespace Model
{
    public class LigneInventaire
    {
        public int Id { get; set; }
        public int InventaireId { get; set; }
        public string ProduitRef { get; set; } = string.Empty;
        public int StockTheorique { get; set; }
        public int StockReel { get; set; }

        public int Difference
        {
            get { return StockReel - StockTheorique; }
        }
    }
}