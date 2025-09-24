using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V4Patterni.MVC;

namespace ZadatakMVC
{
    class Program
    {
        static void Main(string[] args)
        {
            CalculatorModel model = new CalculatorModel();
            ConsoleView view = new ConsoleView();
            CalculatorController controller = new CalculatorController(model);

            model.RegisterObserver(view);

            Console.WriteLine("Available commands: add x | sub x | undo | redo | exit");

            while(true)
            {
                Console.Write(">> ");
                string input = Console.ReadLine();
                if(input.Trim().Equals("exit"))
                {
                    break;
                }
                controller.HandleInput(input.Trim());
            }
        }
    }
}
