using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Template
{
    public class IzletUBudimpestu : Izlet
    {
        protected override void AktivnostiDan1()
        {
            Console.WriteLine("Dan 1: Setnja Vaci ulicom i voznja brodom po Dunavu.");
        }

        protected override void AktivnostiDan2()
        {
            Console.WriteLine("Dan 2: Obilazak Parlamenta i Budimskog dvorca.");
        }

        protected override void AktivnostiDan3()
        {
            Console.WriteLine("Dan 3: Obilazak Trga heroja i Andrasi bulevara.");
        }

        protected override void Polazak()
        {
            Console.WriteLine("Putovanje kolima do Budimpeste");
        }

        protected override void Povratak()
        {
            Console.WriteLine("Povratak kuci kolima");
        }
    }
}
