using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Template
{
	public abstract class Izlet
	{
		public void RealizujPutovanje()
		{
			Polazak();
			AktivnostiDan1();
			AktivnostiDan2();
			AktivnostiDan3();
			Povratak();
		}

		protected abstract void Polazak();

		protected abstract void AktivnostiDan1();

		protected abstract void AktivnostiDan2();

		protected abstract void AktivnostiDan3();

		protected abstract void Povratak();
	}
}
