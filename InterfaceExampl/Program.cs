using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceExampl
{
    interface Iaccount
    {
        void OpenAccount(double initialamount);
        void withdraw(double amount);
    }
    class Currentaccoun : Iaccount
    {
        int accountnumber;
        string accountname;
        double balance;
        internal Currentaccoun(int accountnumber, string accountname)
        {
            this.accountnumber = accountnumber;
            this.accountname = accountname;
        }
        // Implementation of OpenAccount method
        public void OpenAccount(double initialamount)
        {
            this.balance = initialamount;
            Console.WriteLine("your account created sucessfully");
            Console.WriteLine($"Account Number: {accountnumber}");
            Console.WriteLine($"Account Name: {accountname}");
            Console.WriteLine($"Account opened with initial balance: {balance}");
        }
        // Implementation of withdraw method
        public void withdraw(double amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Insufficient balance");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}");
                Console.WriteLine($"Remaining Balance: {balance}");
            }
        }
    }
    class Savingsaccount : Iaccount
    {
        int accountnumber;
        string accountname;
        double balance;
        internal Savingsaccount(int accountnumber, string accountname)
        {
            this.accountnumber = accountnumber;
            this.accountname = accountname;
        }
        // Implementation of OpenAccount method
        public void OpenAccount(double initialamount)
        {
            this.balance = initialamount;
            Console.WriteLine("your Saving account created sucessfully");
            Console.WriteLine($"Account Number: {accountnumber}");
            Console.WriteLine($"Account Name: {accountname}");
            Console.WriteLine($"Account opened with initial balance: {balance}");
        }
        // Implementation of withdraw method
        public void withdraw(double amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Insufficient balance");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}");
                Console.WriteLine($"Remaining Balance: {balance}");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Iaccount currentAccount = new Currentaccoun(101, "John Doe");
            currentAccount.OpenAccount(1000);
            currentAccount.withdraw(200);
            Console.WriteLine();
            Iaccount savingsAccount = new Savingsaccount(102, "Jane Smith");
            savingsAccount.OpenAccount(500);
            savingsAccount.withdraw(100);
            Console.ReadLine();
        }
    }
}
