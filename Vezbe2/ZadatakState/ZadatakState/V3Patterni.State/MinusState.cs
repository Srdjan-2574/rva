using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.State
{
	public class MinusState : AccountState
	{
		public MinusState(Account account)
        {
			this.account = account;
        }

        public override void Deposit(double amount)
        {
            account.balance += amount;
            Console.WriteLine($"Deposit: {amount}. New balance: {account.balance}");
            StateChangeCheck();
        }

        public override void Withdraw(double amount)
        {
            account.balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}. New balance: {account.balance}");
            StateChangeCheck();
        }

        protected override void StateChangeCheck()
        {
            if (account.balance >= account.lowLimit && account.balance <= account.highLimit)
            {
                account.SetState(new StandardState(account));
            }
            else if (account.balance > account.highLimit)
            {
                account.SetState(new BonusState(account));
            }
        }
    }
}
