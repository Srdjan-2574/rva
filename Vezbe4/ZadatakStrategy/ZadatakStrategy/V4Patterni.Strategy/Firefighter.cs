using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Strategy
{
    public class Firefighter : IJobRole
    {
        public void PerformDuties()
        {
            Console.WriteLine("Firefighter puts out fires");
        }
    }
}
