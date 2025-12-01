using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vjezba_5_6_datoteke
{
    public class Ucenik
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }

        public string Razred { get; set; }
        public string Uspijeh { get; set; }
        public Ucenik(string ime, string prezime, string razred, string uspijeh)
        {
            Ime = ime;
            Prezime = prezime;
            Razred = razred;
            Uspijeh = uspijeh;
        }    
    }
}
