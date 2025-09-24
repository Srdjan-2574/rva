using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V4Patterni.Template;

namespace ZadatakTemplate
{
    class Program
    {
        static void Main(string[] args)
        {
            Izlet prag = new IzletUPrag();
            Izlet bec = new IzletUBec();
            Izlet budimpesta = new IzletUBudimpestu();

            Console.WriteLine("Putovanje u Prag");
            prag.RealizujPutovanje();
            
            Console.WriteLine("\nPutovanje u Bec");
            bec.RealizujPutovanje();
            
            Console.WriteLine("\nPutovanje u Budimpestu");
            budimpesta.RealizujPutovanje();

            Console.ReadKey();
        }
    }
}
