using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Command
{
	public interface ICommand
	{
		void Execute();

		void Undo();
	}
}
