using System;
using System.Collections.Generic;
using System.Text;

namespace PSI.RVA
{
	public class Stavka
	{
		public double kolicina;
		public Proizvod proizvod;

        public Stavka(double kolicina, Proizvod proizvod)
        {
            this.kolicina = kolicina;
            this.proizvod = proizvod;
        }
    }
}
