using System;
using System.Collections.Generic;
using System.Text;

namespace solid.principi
{
	public interface IKljuc : IVrata
	{
		void Otkljucaj();

		void Zakljucaj();
	}
}
