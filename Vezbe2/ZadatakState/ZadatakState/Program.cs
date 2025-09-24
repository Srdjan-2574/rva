using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V3Patterni.State;

namespace ZadatakState
{
    class Program
    {
        static void Main(string[] args)
        {
            Account account = new Account(500, 0, 1000);
            account.PrintState();

            account.Deposit(600);
            account.PrintState();

            account.Withdraw(1500);
            account.PrintState();

            account.Deposit(500);
            account.PrintState();

            Console.ReadKey();
        }
    }
}
