using System;
using System.Collections.Generic;
using System.Text;

namespace solid.principi
{
	public class RadnikMenadzer
	{
		public List<IOsnovneInfo> radnici;
		public IGenerator generator;

        public RadnikMenadzer(List<IOsnovneInfo> radnici, IGenerator generator)
        {
            this.radnici = radnici;
            this.generator = generator;
        }
        public void UpisiSve()
        {
            foreach(IOsnovneInfo radnik in radnici)
            {
                generator.Upisi(radnik);
            }
        }

        public void Ispisi()
		{
			generator.Ispisi();
		}
	}
}
