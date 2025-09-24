using System;
using System.Collections.Generic;
using System.Text;

namespace solid.principi
{
	public class GeneratorXml : IGenerator
	{
		string putanja;

        public GeneratorXml(string putanja)
        {
            this.putanja = putanja;
            File.WriteAllText(putanja, String.Empty);
        }

        public void Upisi(IOsnovneInfo r)
		{
            StringBuilder sb = new StringBuilder();
            sb.Append("<Radnik>");
            sb.Append("<Ime>").Append(r.Ime).Append("</Ime>");
            sb.Append("<Prezime>").Append(r.Prezime).Append("</Prezime>");
            sb.Append("<Jmbg>").Append(r.Jmbg).Append("</Jmbg>");
            sb.Append("</Radnik>");
            sb.Append("\n");
            File.AppendAllText(putanja, sb.ToString());
        }

		public void Ispisi()
		{
            String text = File.ReadAllText(putanja);
            Console.WriteLine(text);
        }
	}
}
