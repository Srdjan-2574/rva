using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.State
{
	public abstract class AccountState
	{
		protected Account account;

		public abstract void Deposit(double amount);

		public abstract void Withdraw(double amount);

		protected abstract void StateChangeCheck();
	}
}
