using System;
using System.Collections.Generic;
using System.Text;

namespace projekakhir_pbo.Models
{
    public class Panen
    {
        public int IdPanen { get; set; }
        public int IdTanaman { get; set; }
        public int IdLahan { get; set; }
        public decimal HasilPanenKg { get; set; }
        public string Kualitas { get; set; }
        public string TempatPanen { get; set; }
    }

}
