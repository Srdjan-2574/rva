using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.Observer
{
	public class WeatherData
	{
		public WeatherCondition Condition;

		public int CurrentTemp
		{
			get;
			set;
		}

		public int MinTemp
		{
			get;
			set;
		}

		public int MaxTemp
		{
			get;
			set;
		}
	}
}
