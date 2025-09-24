using System;
using System.Collections.Generic;
using System.Text;

namespace PSI.RVA
{
	public class Klijent
	{
		public string ime;
		public string prezime;
		public List<Porudzbina> porudzbine;

        public Klijent(string ime, string prezime)
        {
            this.ime = ime;
            this.prezime = prezime;
            porudzbine = new List<Porudzbina>();
        }
        public void DodajPorudzbinu(Porudzbina p)
        {
            porudzbine.Add(p);
        }
    }
}
