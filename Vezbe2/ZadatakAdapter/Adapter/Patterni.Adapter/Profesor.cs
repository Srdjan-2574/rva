using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Adapter
{
    public class Profesor : Zaposleni
    {
        public Profesor(string ime, string prezime) 
        {
            this.ime = ime;
            this.prezime = prezime;
        }
    }
}
