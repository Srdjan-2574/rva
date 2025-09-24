using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using V3Patterni.Observer;

namespace ZadatakObserver
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            WeatherStation station = new WeatherStation();
            IObserver textDisplay = new TextDisplay();
            IObserver asciiDisplay = new AsciiDisplay();

            station.RegisterObserver(textDisplay);
            station.RegisterObserver(asciiDisplay);

            for(int i = 0; i < 5; i++)
            {
                station.MeasureWeather();
                Console.WriteLine("*********************");
                Thread.Sleep(1000);
            }

            station.UnregisterObserver(textDisplay);
            station.MeasureWeather();
            Console.ReadKey();
        }
    }
}
