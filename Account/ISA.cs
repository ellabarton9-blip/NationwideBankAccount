using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Account
{
    public class ISA:BankAccount
    {  
        public override decimal Deposit(decimal amount)
        {
            if (amount > 0 && (Balance + amount) <= 20000.00m)
            {
                balance += amount;
            }
            else
            {
                Console.WriteLine("Deposit exceeds ISA limit of £20,000");
            }
            return balance;
        }
    }
}
