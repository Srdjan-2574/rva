using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Command
{
    public class AddCommand : CalculatorCommand
    {
        public AddCommand(Calculator calculator, double operand) : base(calculator, operand)
        {
        }

        public override void Execute()
        {
            calculator.Add(operand);
        }

        public override void Undo()
        {
            calculator.Subtract(operand);
        }
    }
}
