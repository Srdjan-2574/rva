using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Strategy
{
	public class Employee
	{
		private readonly ISalaryStrategy salaryStrategy;
		private readonly IJobRole jobRole;
		private readonly string name;

		private const decimal WorkingHours = 8;
		private const decimal TopliObrok = 500;

		public Employee(string name, ISalaryStrategy salaryStrategy, IJobRole jobRole)
		{
			this.name = name;
			this.salaryStrategy = salaryStrategy;
			this.jobRole = jobRole;
		}

		public decimal CalculateNetSalary(int hoursWorked)
		{
			decimal baseSalary = salaryStrategy.CalculateSalary(hoursWorked);
			decimal topliObrok = (hoursWorked / WorkingHours) * TopliObrok;

			decimal totalSalary = baseSalary + topliObrok;

			decimal tax = totalSalary * 0.1m;
			decimal pio = totalSalary * 0.14m;
			decimal health = totalSalary * 0.0515m;
			decimal nezaposlenost = totalSalary * 0.0075m;

			decimal netSalary = totalSalary - tax - pio - health - nezaposlenost;
			return Math.Round(netSalary, 2);
		}

		public void Report(int hoursWorked)
		{
			Console.WriteLine($"\nEmployee: {name}");
			PerformDuties();
			Console.WriteLine($"Net salary for {hoursWorked} hours: {CalculateNetSalary(hoursWorked)} RSD");
		}

		public void PerformDuties()
		{
			jobRole.PerformDuties();
		}
	}
}
