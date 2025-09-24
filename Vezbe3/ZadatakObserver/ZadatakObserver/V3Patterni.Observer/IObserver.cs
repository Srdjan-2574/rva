using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.Observer
{
	public interface IObserver
	{
		void Update(WeatherData data);
	}
}
