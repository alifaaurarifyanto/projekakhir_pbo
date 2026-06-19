using System;
using System.Collections.Generic;
using System.Text;

namespace projekakhir_pbo.Models
{
    public class User
    {
        public int IdUser { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int IdRole { get; set; }
        public string NamaRole { get; set; }
        public string NamaLengkap { get; set; }
    }
}

