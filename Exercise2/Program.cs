using System;

namespace ICE_task2_ST10473678
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Create Bank Account ===");

            Console.Write("Enter Account Holder Name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Account holder must not be empty.");
                return;
            }

            Console.Write("Enter Account Number: ");
            string accountNumber = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                Console.WriteLine("Account number must not be empty.");
                return;
            }

            Console.Write("Enter Starting Balance: ");
            if (!decimal.TryParse(Console.ReadLine(), out var startingBalance) || startingBalance < 0)
            {
                Console.WriteLine("Invalid starting balance.");
                return;
            }

            var account = new BankAccount(name, accountNumber, startingBalance);

            bool running = true;

            while (running)
            {
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Display Account Info");
                Console.WriteLine("4. Exit");

                Console.Write("Option: ");
                if (!int.TryParse(Console.ReadLine(), out var choice))
                {
                    Console.WriteLine("Invalid option.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter deposit amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out var depositAmount))
                        {
                            try
                            {
                                account.Deposit(depositAmount);
                                Console.WriteLine("Deposit successful.");
                            }
                            catch (ArgumentOutOfRangeException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }

                        break;

                    case 2:
                        Console.Write("Enter withdraw amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out var withdrawAmount))
                        {
                            try
                            {
                                account.Withdraw(withdrawAmount);
                                Console.WriteLine("Withdrawal successful.");
                            }
                            catch (Exception ex) when (ex is ArgumentOutOfRangeException || ex is InvalidOperationException)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }

                        break;

                    case 3:
                        account.DisplayAccountInfo();
                        break;

                    case 4:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }

    public class BankAccount
    {
        private decimal _balance;
        private string _accountHolder;

        public string AccountHolder
        {
            get => _accountHolder;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Account holder must not be empty.", nameof(AccountHolder));
                _accountHolder = value;
            }
        }

        public decimal Balance => _balance;

        public string AccountNumber { get; }

        public BankAccount(string accountHolder, string accountNumber, decimal initialBalance = 0m)
        {
            if (string.IsNullOrWhiteSpace(accountHolder))
                throw new ArgumentException("Account holder must not be empty.", nameof(accountHolder));
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number must not be empty.", nameof(accountNumber));
            if (initialBalance < 0) throw new ArgumentOutOfRangeException(nameof(initialBalance), "Initial balance cannot be negative.");

            _accountHolder = accountHolder;
            AccountNumber = accountNumber;
            _balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be positive.");
            _balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Withdraw amount must be positive.");
            if (amount > _balance) throw new InvalidOperationException("Insufficient funds.");
            _balance -= amount;
        }

        public void DisplayAccountInfo()
        {
            Console.WriteLine("\n=== Account Information ===");
            Console.WriteLine($"Account Holder: {AccountHolder}");
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Balance: {Balance:C}");
        }
    }
}
