using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V4Patterni.Strategy;

namespace ZadatakStrategy
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee professor = new Employee("Imenko Prezimic", new FixedSalaryStrategy(100000), new Professor());
            Employee firefighter = new Employee("Petar Petrovic", new HourlySalaryStrategy(8000), new Firefighter());
            Employee doctor = new Employee("Marko Markovic", new HourlySalaryStrategy(2000), new Doctor());

            professor.Report(150);
            firefighter.Report(250);
            doctor.Report(180);

            Console.ReadKey();
        }
    }
}
