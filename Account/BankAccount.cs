public class BankAccount
{
    public string name = "Empty";
    public decimal balance = 0.00m;
    public string accountNumber = "000000";


    public BankAccount(string name = "Empty", decimal balance = 0.00m, string accountNumber = "000000")
    {
        this.name = name;
        this.balance = balance;
        this.accountNumber = accountNumber;
        DisplayAccount();
    }

    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            if (name.Length > 2)
            {
                name = value;
            }
            else
            {
                name = "Empty";
            }
        }
    }

    public decimal Balance
    {
        get
        {
            return balance;
        }
    }

    public virtual decimal Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
        return balance;
    }

    public virtual decimal Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
        }
        else
        {
            Console.WriteLine("Insufficient funds");
        }
            return balance;
    }

    public virtual void DisplayAccount()
    {
        Console.WriteLine($"Account Name: {name}. Account Number: {accountNumber}. Balance: £{balance}");
    }
}
