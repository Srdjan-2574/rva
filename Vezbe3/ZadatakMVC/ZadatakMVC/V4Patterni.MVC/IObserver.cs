using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.MVC
{
	public interface IObserver
	{
		void Update(int currentValue);
	}
}
