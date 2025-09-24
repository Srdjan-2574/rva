using System;
using System.Collections.Generic;
using System.Text;

namespace PSI.RVA
{
	public class Porudzbina
	{
		public DateTime datum;
		public List<Stavka> stavke;
		public Klijent klijent;
		public Prodavnica prodavnica;

        public Porudzbina(DateTime datum, List<Stavka> stavke, Klijent klijent, Prodavnica prodavnica)
        {
            this.datum = datum;
            this.stavke = stavke;
            this.klijent = klijent;
            this.prodavnica = prodavnica;
        }
    }
}
