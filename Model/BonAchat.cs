using System;
using System.Collections.Generic;

namespace Model
{
    public class BonAchat
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public int FournisseurId { get; set; }
        public string NomFournisseur { get; set; } = string.Empty;
        public DateTime DateAchat { get; set; }
        public string Utilisateur { get; set; } = string.Empty;
        public string Statut { get; set; } = "En attente";

        public List<LigneBonAchat> Lignes { get; set; }
            = new List<LigneBonAchat>();
    }

    public class LigneBonAchat
    {
        public string ProduitRef { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public decimal PrixAchat { get; set; }
    }
}