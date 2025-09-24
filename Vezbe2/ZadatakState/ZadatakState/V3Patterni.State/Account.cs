using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.State
{
	public class Account
	{
		AccountState state;
		public double lowLimit;
		public double highLimit;
		public double balance;

		public Account(double initialAmount, double lowLimit, double highLimit)
		{
			this.balance = initialAmount;
			this.lowLimit = lowLimit;
			this.highLimit = highLimit;
			SetStateForBalance();
		}

		public void SetState(AccountState newState)
		{
			state = newState;
		}

		private void SetStateForBalance()
		{
			if(balance < lowLimit)
            {
				state = new MinusState(this);
            }
			else if(balance <= highLimit)
            {
				state = new StandardState(this);
            }
			else
            {
				state = new BonusState(this);
            }
		}

		public void Deposit(double amount)
		{
			state.Deposit(amount);
		}

		public void Withdraw(double amount)
		{
			state.Withdraw(amount);
		}

		public void PrintState()
		{
			Console.WriteLine($"Balance: {balance}, Account state: {state.GetType().Name}");
		}
	}
}
