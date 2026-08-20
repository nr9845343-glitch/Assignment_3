using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    internal class BankAccount
    {
        private string accountNumber;
        private string accountHolderName;
        private double balance;
        public BankAccount(string accountNumber, string accountHolderName, double balance)
        {
            this.accountNumber= accountNumber;
            this.accountHolderName= accountHolderName;
            this.balance = balance;
        }


        public void Deposit(double amount)
        {
            balance = balance + amount;
            Console.WriteLine("Ammount deposite successfully:" + balance);
        }
        public void Withdrawal(double amount)
        {
            if (amount <= balance)
            {
                balance = balance - amount;
            }
            else
            {
                 Console.WriteLine("Insufficient Balance" + balance);
            }
        }
        public void displayaccount()
        {
            Console.WriteLine("Account_Number:"+accountNumber);
            Console.WriteLine("Account_Holder_Name:" + accountHolderName);
            Console.WriteLine("Total_Balance:" + balance);
        }
    }
}
