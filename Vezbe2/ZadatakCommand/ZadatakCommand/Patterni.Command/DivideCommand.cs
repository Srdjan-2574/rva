using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Command
{
    public class DivideCommand : CalculatorCommand
    {
        public DivideCommand(Calculator calculator, double operand) : base(calculator, operand)
        {
        }

        public override void Execute()
        {
            calculator.Divide(operand);
        }

        public override void Undo()
        {
            calculator.Multiply(operand);
        }
    }
}
