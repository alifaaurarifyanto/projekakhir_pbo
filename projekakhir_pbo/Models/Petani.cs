using System;
using System.Collections.Generic;
using System.Text;

namespace projekakhir_pbo.Models
{
    public class Petani
    {
        public int IdPetani { get; set; }
        public string NamaPetani { get; set; }
        public string NoHp { get; set; }
        public string Jalan { get; set; }
        public string Kelurahan { get; set; }
        public string Kecamatan { get; set; }
        public int IdAlamat { get; set; }
        public int IdKelurahan { get; set; }
        public int IdKecamatan { get; set; }
    }
}

