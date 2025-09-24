using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.MVC
{
	public abstract class Command
	{
		protected CalculatorModel model;
		protected int value;

		public abstract void Execute();

		public abstract void Undo();
	}
}
