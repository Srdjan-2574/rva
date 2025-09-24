using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Strategy
{
	public class HourlySalaryStrategy : ISalaryStrategy
	{
		private decimal hourlyRate;

		public HourlySalaryStrategy(decimal hourlyRate)
		{
			this.hourlyRate = hourlyRate;
		}

        public decimal CalculateSalary(int hoursWorked)
        {
			return hourlyRate * hoursWorked;
        }
    }
}
