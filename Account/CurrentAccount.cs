using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Account
{
    public class CurrentAccount:BankAccount
    {
        public decimal OverdraftLimit { get; set; } = 500.00m;

        public override decimal Withdraw(decimal amount)
         {
            if (amount > 0 && amount <= (Balance + OverdraftLimit))
            {
                balance -= amount;
            }
            else
            {
                Console.WriteLine("Insufficient funds");
            }
            return balance;
        }

        public override void DisplayAccount()
        {
            Console.WriteLine($"Account Name: {name}. Account Number: {accountNumber}. Balance: £{balance}. Overdraft limit {OverdraftLimit}");
        }
    }
}
