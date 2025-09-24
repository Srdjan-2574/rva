using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.Observer
{
	public class WeatherStation
	{
		private WeatherData currentData;
		private List<IObserver> observers = new List<IObserver>();

		public void MeasureWeather()
		{
			Random rand = new Random();
			WeatherCondition condition = (WeatherCondition)rand.Next(0, 6);
			int temp = rand.Next(-10, 35);
			int min = temp - rand.Next(0, 5);
			int max = temp + rand.Next(0, 5);

			currentData = new WeatherData
			{
				Condition = condition,
				CurrentTemp = temp,
				MinTemp = min,
				MaxTemp = max
			};

			NotifyObservers();
		}

		public void RegisterObserver(IObserver observer)
		{
			observers.Add(observer);
		}

		public void UnregisterObserver(IObserver observer)
		{
			observers.Remove(observer);
		}

		public void NotifyObservers()
		{
			foreach(IObserver observer in observers)
            {
				observer.Update(currentData); 
            }
		}
	}
}
