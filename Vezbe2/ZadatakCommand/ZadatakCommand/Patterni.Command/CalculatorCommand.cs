using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Command
{
	public abstract class CalculatorCommand : ICommand
	{
		protected Calculator calculator;
		protected double operand;

		protected CalculatorCommand(Calculator calculator, double operand)
        {
            this.calculator = calculator;
            this.operand = operand;
        }

        public abstract void Execute();
        public abstract void Undo();
    }
}
