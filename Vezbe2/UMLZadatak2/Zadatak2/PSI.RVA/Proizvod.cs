using System;
using System.Collections.Generic;
using System.Text;

namespace PSI.RVA
{
	public abstract class Proizvod
	{
		public string ime;
		public double cena;

        protected Proizvod(string ime, double cena)
        {
            this.ime = ime;
            this.cena = cena;
        }
    }
}
