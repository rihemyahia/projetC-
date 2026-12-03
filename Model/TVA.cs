using System;

namespace Model
{
    public class TVA
    {
        public int IdTVA { get; set; }
        public decimal Taux { get; set; }
        public bool Actif { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
    }
}
