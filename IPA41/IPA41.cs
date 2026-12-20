using System;
using System.Globalization;

namespace IPA41
{
    public class Solution
    {
        private static readonly Scanner sc = new Scanner();

        public static void Main(string[] args)
        {
            BankAccount[] accounts = new BankAccount[3];
            for (int i = 0; i < accounts.Length; i++)
            {
                int number = sc.nextInt(); sc.nextLine();
                string name = sc.nextLine();
                double balance = sc.nextDouble();
                accounts[i] = new BankAccount(number, name, balance);
            }

            int withdrawAccount = sc.nextInt(); sc.nextLine();
            double withdrawResult = Withdraw(accounts, withdrawAccount);

            if (withdrawResult == -2)
                Console.WriteLine("Sorry - Account not found");

            int depositAccount = sc.nextInt(); sc.nextLine();
            double depositResult = Deposit(accounts, depositAccount);

            if (withdrawResult >= 0)
                Console.WriteLine(withdrawResult.ToString("0.0################", CultureInfo.InvariantCulture));
            else if (withdrawResult == -1)
                Console.WriteLine("Sorry - Insufficient balance");

            if (depositResult == -1)
                Console.WriteLine("Sorry - Account not found");
            else
                Console.WriteLine(depositResult.ToString("0.0################", CultureInfo.InvariantCulture));
        }

        public static double Withdraw(BankAccount[] accounts, int accountNumber)
        {
            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i].AccountNumber == accountNumber)
                {
                    double amount = sc.nextDouble(); sc.nextLine();
                    if (accounts[i].Balance >= amount)
                    {
                        accounts[i].Balance -= amount;
                        return accounts[i].Balance;
                    }
                    return -1;
                }
            }
            return -2;
        }

        public static double Deposit(BankAccount[] accounts, int accountNumber)
        {
            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i].AccountNumber == accountNumber)
                {
                    double amount = sc.nextDouble();
                    accounts[i].Balance += amount;
                    return accounts[i].Balance;
                }
            }
            return -1;
        }
    }

    public class BankAccount
    {
        private int accountNumber;
        private string accountHolderName;
        private double balance;

        public BankAccount(int accountNumber, string accountHolderName, double balance)
        {
            this.accountNumber = accountNumber;
            this.accountHolderName = accountHolderName;
            this.balance = balance;
        }

        public int AccountNumber { get { return accountNumber; } set { accountNumber = value; } }
        public string AccountHolderName { get { return accountHolderName; } set { accountHolderName = value; } }
        public double Balance { get { return balance; } set { balance = value; } }
    }

    internal class Scanner
    {
        private static readonly string input = Console.In.ReadToEnd();
        private static int position = 0;

        private void SkipWhiteSpace()
        {
            while (position < input.Length && char.IsWhiteSpace(input[position])) position++;
        }

        public string next()
        {
            SkipWhiteSpace();
            int start = position;
            while (position < input.Length && !char.IsWhiteSpace(input[position])) position++;
            return input.Substring(start, position - start);
        }

        public string nextLine()
        {
            if (position >= input.Length) return "";
            if (input[position] == '\r' || input[position] == '\n')
            {
                if (input[position++] == '\r' && position < input.Length && input[position] == '\n') position++;
                else if (position < input.Length && input[position] == '\n') position++;
                return "";
            }
            int start = position;
            while (position < input.Length && input[position] != '\r' && input[position] != '\n') position++;
            string value = input.Substring(start, position - start);
            if (position < input.Length && input[position] == '\r') position++;
            if (position < input.Length && input[position] == '\n') position++;
            return value;
        }

        public int nextInt() => int.Parse(next(), CultureInfo.InvariantCulture);
        public double nextDouble() => double.Parse(next(), CultureInfo.InvariantCulture);
    }
}
