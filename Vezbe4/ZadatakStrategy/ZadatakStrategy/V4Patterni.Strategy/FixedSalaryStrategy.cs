using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Strategy
{
	public class FixedSalaryStrategy : ISalaryStrategy
	{
		private decimal fixedMonthlyBruto;

		public FixedSalaryStrategy(decimal fixedBruto)
		{
			fixedMonthlyBruto = fixedBruto;
		}

        public decimal CalculateSalary(int hoursWorked)
        {
			return fixedMonthlyBruto;
        }
    }
}
