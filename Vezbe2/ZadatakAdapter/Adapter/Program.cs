using Patterni.Adapter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Zaposleni> zaposleni = new List<Zaposleni>
            {
                new Profesor("Darko", "Capko"),
                new Portir("Imenko", "Prezimic"),
                new Cistacica("Ana","Anic"),
                new StudentAdapter(new Student("Petar", "Petrovic")),
                new StudentAdapter(new Student("Marko", "Markovic"))
            };

            foreach(Zaposleni z in zaposleni)
            {
                z.Ispisi();
            }

            Console.ReadKey();
        }
    }
}
