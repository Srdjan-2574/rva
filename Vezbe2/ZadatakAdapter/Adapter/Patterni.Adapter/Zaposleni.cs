using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Adapter
{
	public abstract class Zaposleni
	{
		protected string ime;
		protected string prezime;

		public virtual void Ispisi()
		{
			Console.WriteLine($"{ime} {prezime}\n");
		}
	}
}
