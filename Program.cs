using System;

namespace SimpleBankingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Simple Banking System ===");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Account Number: ");
                        string accNo = Console.ReadLine();
                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine();
                        bank.CreateAccount(accNo, name);
                        Console.WriteLine("Account created successfully!");
                        Pause();
                        break;

                    case "2":
                        Console.Write("Enter Account Number: ");
                        string loginAccNo = Console.ReadLine();
                        var account = bank.Login(loginAccNo);

                        if (account != null)
                        {
                            Console.WriteLine($"\nWelcome {account.Name}!");
                            bool loggedIn = true;

                            while (loggedIn)
                            {
                                Console.WriteLine("\n1. Deposit");
                                Console.WriteLine("2. Withdraw");
                                Console.WriteLine("3. Check Balance");
                                Console.WriteLine("4. Logout");
                                Console.Write("Choose an option: ");
                                string opt = Console.ReadLine();

                                switch (opt)
                                {
                                    case "1":
                                        Console.Write("Enter amount to deposit: ");
                                        double deposit = double.Parse(Console.ReadLine());
                                        account.Deposit(deposit);
                                        Console.WriteLine("Amount deposited!");
                                        break;

                                    case "2":
                                        Console.Write("Enter amount to withdraw: ");
                                        double withdraw = double.Parse(Console.ReadLine());
                                        if (!account.Withdraw(withdraw))
                                            Console.WriteLine("Insufficient balance.");
                                        else
                                            Console.WriteLine("Withdrawal successful.");
                                        break;

                                    case "3":
                                        account.ShowInfo();
                                        break;

                                    case "4":
                                        loggedIn = false;
                                        Console.WriteLine("Logged out.");
                                        break;
                                }

                                Pause();
                            }
                        }
                        else
                        {
                            Console.WriteLine("Account not found!");
                            Pause();
                        }

                        break;

                    case "3":
                        Console.WriteLine("Exiting... Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid option!");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
