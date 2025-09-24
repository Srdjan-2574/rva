using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.MVC
{
    public class ConsoleView : IObserver
    {
        public void Update(int currentValue)
        {
            Console.WriteLine($"[Console] Current calculator value: {currentValue}");
        }
    }
}
