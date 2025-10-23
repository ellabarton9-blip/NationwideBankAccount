using Account;

BankAccount account1 = new BankAccount("E", 100, "000001");

Console.WriteLine($"Account Holder: {account1.Name}");
Console.WriteLine($"Current Balance: £{account1.Balance}");

account1.Deposit(50);
Console.WriteLine($"Updated Blance: £{account1.balance}");

account1.Withdraw(15);
Console.WriteLine($"Updated Blance: £{account1.balance}");

account1.Withdraw(200);

account1.DisplayAccount();

CurrentAccount account2 = new CurrentAccount();
account2.Name = "John Doe";
account2.OverdraftLimit = 300.00m;
account2.accountNumber = "000002";
account2.DisplayAccount();
account2.Deposit(200);
account2.DisplayAccount();
account2.Withdraw(450);
account2.DisplayAccount();
account2.Withdraw(100);
account2.DisplayAccount();

ISA account3 = new ISA();
account3.Name = "Jane Smith";
account3.accountNumber = "000003";
account3.DisplayAccount();
account3.Deposit(15000);
account3.DisplayAccount();
account3.Deposit(6000);
account3.DisplayAccount();
account3.Withdraw(25000);
account3.DisplayAccount();