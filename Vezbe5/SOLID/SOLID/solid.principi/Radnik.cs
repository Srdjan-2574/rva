using System;
using System.Collections.Generic;
using System.Text;

namespace solid.principi
{
	public class Radnik: IOsnovneInfo, IKljuc
	{
		string ime;
		string prezime;
		string jmbg;
		int radniStaz;

        public Radnik(string ime, string prezime, string jmbg, int radniStaz)
        {
            this.ime = ime;
            this.prezime = prezime;
            this.jmbg = jmbg;
            this.radniStaz = radniStaz;
        }

        public string Ime { get => ime; set => ime = value; }
        public string Prezime { get => prezime; set => prezime = value; }
        public string Jmbg { get => jmbg; set => jmbg = value; }
        public int RadniStaz { get => radniStaz; set => radniStaz = value; }

        public void Otkljucaj()
        {
            Console.WriteLine("Radnik otkljucava");
        }

        public void Otvori()
        {
            Console.WriteLine("Radnik otvara");
        }

        public void Zakljucaj()
        {
            Console.WriteLine("Radnik zakljucava");
        }

        public void Zatvori()
        {
            Console.WriteLine("Radnik zatvara");
        }
    }
}
