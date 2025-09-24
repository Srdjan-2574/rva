using System;
using System.Collections.Generic;
using System.Text;

namespace solid.principi
{
	public class GeneratorTxt: IGenerator
	{
		string putanja;

        public GeneratorTxt(string putanja)
        {
            this.putanja = putanja;
			File.WriteAllText(putanja, String.Empty);
        }

        public void Upisi(IOsnovneInfo r)
		{
			StringBuilder sb = new StringBuilder();
			sb.Append("Ime: ").Append(r.Ime).Append("\n");
			sb.Append("Prezime: ").Append(r.Prezime).Append("\n");
			sb.Append("Jmbg: ").Append(r.Jmbg).Append("\n");
			sb.Append("*****************\n");
			File.AppendAllText(putanja, sb.ToString());
		}

		public void Ispisi()
		{
			String text = File.ReadAllText(putanja);
			Console.WriteLine(text);
		}
	}
}
