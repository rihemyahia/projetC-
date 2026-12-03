namespace Model
{
    public class Client
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;

        // Helper for ComboBox display
        public override string ToString()
        {
            return Nom;
        }
    }
}