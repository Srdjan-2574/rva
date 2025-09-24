using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.Strategy
{
	public interface ISalaryStrategy
	{
		decimal CalculateSalary(int hoursWorked);
	}
}
