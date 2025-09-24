using Patterni.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadatakCommand
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            CommandManager manager = new CommandManager();

            SubtractCommand command1 = new SubtractCommand(calculator, 7);
            DivideCommand command2 = new DivideCommand(calculator, 2);

            try
            {
                manager.ExecuteCommand(command1);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine($"\nTrenutna vrednost: {calculator.Value}");

            try
            {
                manager.ExecuteCommand(command2);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine($"\nTrenutna vrednost: {calculator.Value}");

            manager.Undo();

            Console.WriteLine($"\nTrenutna vrednost: {calculator.Value}");

            manager.Redo();

            Console.WriteLine($"\nTrenutna vrednost: {calculator.Value}");

            Console.ReadKey();
        }
    }
}
