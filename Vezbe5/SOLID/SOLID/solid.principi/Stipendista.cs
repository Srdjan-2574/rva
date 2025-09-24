using System;
using System.Collections.Generic;
using System.Text;

namespace solid.principi
{
	public class Stipendista : IOsnovneInfo, IVrata
	{
		string ime;
		string prezime;
		string jmbg;

        public Stipendista(string ime, string prezime, string jmbg)
        {
            this.ime = ime;
            this.prezime = prezime;
            this.jmbg = jmbg;
        }

        public string Ime { get => ime; set => ime = value; }
        public string Prezime { get => prezime; set => prezime = value; }
        public string Jmbg { get => jmbg; set => jmbg = value; }

        public void Otvori()
        {
            Console.WriteLine("Stipendista otvara");
        }

        public void Zatvori()
        {
            Console.WriteLine("Stipendista zatvara");
        }
    }
}
