using System;

namespace SimpleBankingSystem
{
    public class Account
    {
        public string AccountNumber { get; }
        public string Name { get; set; }
        public double Balance { get; private set; }

        public Account(string accountNumber, string name)
        {
            AccountNumber = accountNumber;
            Name = name;
            Balance = 0;
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
                Balance += amount;
        }

        public bool Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Account: {AccountNumber}\nName: {Name}\nBalance: {Balance:C}");
        }
    }
}
