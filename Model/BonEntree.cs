using System;

namespace Model
{
    public class BonEntree
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public int BonAchatId { get; set; }
        public string Fournisseur { get; set; } = string.Empty;
        public DateTime DateDoc { get; set; }
        public string Utilisateur { get; set; } = string.Empty;
        public string Statut { get; set; } = "Reçu";

        public System.Collections.Generic.List<LigneBonEntree> Lignes
        { get; set; } = new System.Collections.Generic.List<LigneBonEntree>();
    }
}