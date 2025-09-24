using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Template
{
    public class IzletUBec : Izlet
    {
        protected override void AktivnostiDan1()
        {
            Console.WriteLine("Dan 1: Obilazak palate Hofburg i Ringstrasse");
        }

        protected override void AktivnostiDan2()
        {
            Console.WriteLine("Dan 2: Poseta muzeju umetnosti i dvorcu Belvedere.");
        }

        protected override void AktivnostiDan3()
        {
            Console.WriteLine("Dan 3: Odlazak na kafu i kolace u poslasticarnicu.");
        }

        protected override void Polazak()
        {
            Console.WriteLine("Putovanje vozom do Beca");
        }

        protected override void Povratak()
        {
            Console.WriteLine("Povratak kuci vozom");
        }
    }
}
