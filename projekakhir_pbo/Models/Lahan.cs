using System;
using System.Collections.Generic;
using System.Text;

namespace projekakhir_pbo.Models
{
    public class Lahan
    {
        public int IdLahan { get; set; }
        public int IdPetani { get; set; }
        public int IdAlamat { get; set; }
        public string NamaPetani { get; set; }
        public string Kelurahan { get; set; }
        public string NamaLahan { get; set; }
        public decimal LuasLahan { get; set; }
        public string Jalan { get; set; }

    }
}

