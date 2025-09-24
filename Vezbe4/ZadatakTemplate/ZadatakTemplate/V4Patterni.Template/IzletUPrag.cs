using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Template
{
    public class IzletUPrag : Izlet
    {
        protected override void AktivnostiDan1()
        {
            Console.WriteLine("Dan 1: Obilazak Starog grada i Karlovog mosta.");
        }

        protected override void AktivnostiDan2()
        {
            Console.WriteLine("Dan 2: Poseta Praskom dvorcu i katedrali Svetog Vida.");
        }

        protected override void AktivnostiDan3()
        {
            Console.WriteLine("Dan 3: Slobodno vreme za setnju uz Vltavu.");
        }

        protected override void Polazak()
        {
            Console.WriteLine("Putovanje autobusom do Praga");
        }

        protected override void Povratak()
        {
            Console.WriteLine("Povratak kuci autobusom");
        }
    }
}
