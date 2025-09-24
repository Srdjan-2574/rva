using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Command
{
    public class SubtractCommand : CalculatorCommand
    {
        public SubtractCommand(Calculator calculator, double operand) : base(calculator, operand)
        {

        }

        public override void Execute()
        {
            calculator.Subtract(operand);
        }

        public override void Undo()
        {
            calculator.Add(operand);
        }
    }
}
