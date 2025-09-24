using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Command
{
	public class Calculator
	{
		public double Value
		{
			get;
			private set;
		}

		public Calculator(double initialValue = 0)
		{
			Value = initialValue;
		}

		public void Add(double number)
		{
			Value += number;
		}

		public void Subtract(double number)
		{
			Value -= number;
		}

		public void Multiply(double number)
		{
			Value *= number;
		}

		public void Divide(double number)
		{
			if(number == 0)
            {
				throw new DivideByZeroException("Division by zero is not permitted");
            }
			Value /= number;
		}
	}
}
