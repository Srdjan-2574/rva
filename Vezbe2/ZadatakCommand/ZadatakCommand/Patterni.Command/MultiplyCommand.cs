using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Command
{
    public class MultiplyCommand : CalculatorCommand
    {
        public MultiplyCommand(Calculator calculator, double operand) : base(calculator, operand)
        {
        }

        public override void Execute()
        {
            throw new NotImplementedException();
        }

        public override void Undo()
        {
            throw new NotImplementedException();
        }
    }
}
