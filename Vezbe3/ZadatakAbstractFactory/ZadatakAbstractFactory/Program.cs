using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V3Patterni.AbstractFactory;

namespace ZadatakAbstractFactory
{
    class Program
    {
        static void Main(string[] args)
        {
            IShoeFactory euFactory = new EUFactory();
            IShoeFactory usaFactory = new USAFactory();

            Console.WriteLine("Shoes made in EU");
            IBoots euChildBoots = euFactory.ManufactureBoots("child");
            ISneakers euAdultSneakers = euFactory.ManufactureSneakers("adult");
            euChildBoots.DisplayInfo();
            euAdultSneakers.DisplayInfo();

            Console.WriteLine("Shoes made in USA");
            IBoots usaAdultBoots = usaFactory.ManufactureBoots("adult");
            ISneakers usaChildSneakers = usaFactory.ManufactureSneakers("child");
            usaAdultBoots.DisplayInfo();
            usaChildSneakers.DisplayInfo();

            Console.ReadKey();
        }
    }
}
