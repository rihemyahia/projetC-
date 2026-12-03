using System;
using System.Collections.Generic;

namespace Model
{
    public class Inventaire
    {
        public int Id { get; set; }
        public DateTime DateInventaire { get; set; }
        public string Utilisateur { get; set; } = string.Empty;
        public string Statut { get; set; } = "En cours";

        public List<LigneInventaire> Lignes { get; set; }
            = new List<LigneInventaire>();

        public override string ToString()
        {
            return "Inventaire #" + Id + " - " +
                   DateInventaire.ToString("dd/MM/yyyy HH:mm") +
                   " - " + Statut;
        }
    }
}