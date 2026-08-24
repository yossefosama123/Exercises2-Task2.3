using System;
using System.Collections.Generic;
using System.Text;

namespace exercises2
{
    public class BankAccount
    {
        public BankAccount()
        {
            
        }

        public string AccountNumber { get; set; }
        public double Balance { get; set; } = 0;
        public string AccountHolder { get; set; }
        public string Name { get; set; }

        public void Deposit(double deposit)
        {
            Balance += deposit;
        }

        public void Withdraw(double withDrawal)
        {
            Balance -= withDrawal;
        }
    }
}
