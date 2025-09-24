using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Strategy
{
    public class Doctor : IJobRole
    {
        public void PerformDuties()
        {
            Console.WriteLine("Doctor treats patients");
        }
    }
}
