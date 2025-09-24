using System;
using System.Collections.Generic;
using System.Text;

namespace PSI.RVA
{
	public class Prodavnica
	{
		public string adresa;
		public String ime;
		public List<Proizvod> proizvodi;
		public List<Porudzbina> porudzbine;

		public Prodavnica()
		{
			throw new NotImplementedException();
		}

        public Prodavnica(string adresa, string ime)
        {
            this.adresa = adresa;
            this.ime = ime;
            this.proizvodi = new List<Proizvod>();
            this.porudzbine = new List<Porudzbina>();
        }
        public void DodajProizvod(Proizvod p)
        {
            proizvodi.Add(p);
        }

        public void DodajPorudzbinu(Porudzbina p)
        {
            porudzbine.Add(p);
        }
    }
}
