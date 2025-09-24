using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.Observer
{
    public class TextDisplay : IObserver
    {
        public void Update(WeatherData data)
        {
            Console.WriteLine($"[TEXT UPDATE] Currenty {data.Condition}, Temp: {data.CurrentTemp}C (Min: {data.MinTemp}, Max: {data.MaxTemp})");
        }
    }
}
