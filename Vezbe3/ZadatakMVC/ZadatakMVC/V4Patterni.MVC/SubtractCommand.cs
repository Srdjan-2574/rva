using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.MVC
{
	public class SubtractCommand : Command
	{
		public SubtractCommand(CalculatorModel model, int value)
        {
			this.model = model;
			this.value = value;
        }

        public override void Execute()
        {
            int result = model.GetValue() - value;
            model.SetValue(result);
        }

        public override void Undo()
        {
            int result = model.GetValue() + value;
            model.SetValue(result);
        }
    }
}
