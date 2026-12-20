using System;
using System.Globalization;

namespace IPA50
{
    public class Answer
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Account 1:");
            Console.Write("Account Number: ");
            string number1 = Console.ReadLine();
            Console.Write("Account Holder Name: ");
            string name1 = Console.ReadLine();
            Console.Write("Balance: ");
            double balance1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine();
            Console.WriteLine("Account 2:");
            Console.Write("Account Number: ");
            string number2 = Console.ReadLine();
            Console.Write("Account Holder Name: ");
            string name2 = Console.ReadLine();
            Console.Write("Balance: ");
            double balance2 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            BankAccount from = new BankAccount(number1, name1, balance1);
            BankAccount to = new BankAccount(number2, name2, balance2);

            Console.WriteLine();
            Console.WriteLine("Transfer Details:");
            Console.Write("Amount: ");
            double amount = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Transaction Code: ");
            string code = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine("Before Transfer:");
            Console.WriteLine("Account 1: " + from.AccountHolderName + " - " + from.AccountNumber + " - " + FormatAmount(from.Balance));
            Console.WriteLine("Account 2: " + to.AccountHolderName + " - " + to.AccountNumber + " - " + FormatAmount(to.Balance));

            try
            {
                Transaction transaction = BankUtils.transferFunds(from, to, amount, code);

                Console.WriteLine();
                Console.WriteLine("After Transfer:");
                Console.WriteLine("Account 1: " + from.AccountHolderName + " - " + from.AccountNumber + " - " + FormatAmount(from.Balance));
                Console.WriteLine("Account 2: " + to.AccountHolderName + " - " + to.AccountNumber + " - " + FormatAmount(to.Balance));

                Console.WriteLine();
                Console.WriteLine("Transaction Details:");
                Console.WriteLine("Transaction Code: " + transaction.TransactionCode);
                Console.WriteLine("Amount Transferred: " + FormatAmount(transaction.Amount));
                Console.WriteLine("Timestamp: " + transaction.Timestamp);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private static string FormatAmount(double value)
        {
            return value.ToString("0.0################", CultureInfo.InvariantCulture);
        }
    }

    class BankUtils
    {
        public static Transaction transferFunds(BankAccount fromAccount, BankAccount toAccount,
            double amount, string transactionCode)
        {
            if (amount <= 0)
                throw new ArgumentException("Transfer amount must be positive.");

            if (fromAccount.Balance < amount)
                throw new InsufficientBalanceException("Insufficient Balance in Account 1");

            fromAccount.Balance -= amount;
            toAccount.Balance += amount;

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            return new Transaction(transactionCode, amount, timestamp);
        }
    }

    class BankAccount
    {
        private string accountNumber;
        private string accountHolderName;
        private double balance;

        public BankAccount(string accountNumber, string accountHolderName, double balance)
        {
            this.accountNumber = accountNumber;
            this.accountHolderName = accountHolderName;
            this.balance = balance;
        }

        public string AccountNumber { get { return accountNumber; } set { accountNumber = value; } }
        public string AccountHolderName { get { return accountHolderName; } set { accountHolderName = value; } }
        public double Balance { get { return balance; } set { balance = value; } }
    }

    class Transaction
    {
        private string transactionCode;
        private double amount;
        private string timestamp;

        public Transaction(string transactionCode, double amount, string timestamp)
        {
            this.transactionCode = transactionCode;
            this.amount = amount;
            this.timestamp = timestamp;
        }

        public string TransactionCode { get { return transactionCode; } }
        public double Amount { get { return amount; } }
        public string Timestamp { get { return timestamp; } }
    }

    class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message) { }
    }
}
