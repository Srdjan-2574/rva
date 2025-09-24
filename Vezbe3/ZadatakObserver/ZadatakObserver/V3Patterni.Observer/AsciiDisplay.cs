using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.Observer
{
    public class AsciiDisplay : IObserver
    {
        public void Update(WeatherData data)
        {
            Console.Write("[VISUAL] ");

            switch(data.Condition)
            {
                case WeatherCondition.SUNNY:
                    Console.WriteLine("☀️ Sunny");
                    break;
                case WeatherCondition.FOGGY:
                    Console.WriteLine("🌫 Foggy");
                    break;
                case WeatherCondition.OVERCAST:
                    Console.WriteLine("☁️ Overcast");
                    break;
                case WeatherCondition.RAINY:
                    Console.WriteLine("🌧 Raining");
                    break;
                case WeatherCondition.SNOWY:
                    Console.WriteLine("❄️ Snow");
                    break;
                case WeatherCondition.STORMY:
                    Console.WriteLine("⛈️ Storm");
                    break;
            }
        }
    }
}
