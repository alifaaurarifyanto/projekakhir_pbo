namespace projekakhir_pbo.Models
{
    public class Panen
    {
        public int IdPanen { get; set; }
        public int IdPetani { get; set; }
        public int? IdTanaman { get; set; }   
        public DateTime TanggalPanen { get; set; }
        public decimal HasilPanenKg { get; set; }
        public string Kualitas { get; set; }
        public string NamaPetani { get; set; }
        public string NamaTanaman { get; set; }

    }
}
