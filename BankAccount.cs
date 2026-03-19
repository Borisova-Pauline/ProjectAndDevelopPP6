using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAndDevelopPP6
{
    internal class BankAccount
    {
        public string accountNumber;
        public double balance=0;

        public BankAccount(string accountNumber)
        {
            this.accountNumber = accountNumber;
        }

        public string Deposit(double amount)
        {
            this.balance += amount;
            return $"Внесено {amount}. Текущий баланс: {this.balance}";
        }

        public string Withdraw(double amount) {
            if (amount > balance) {
                return "Недостаточно средств";
            }
            else
            {
                this.balance -= amount;
                return $"Снято {amount}. Текущий баланс: {this.balance}";
            }
        }
    }
}
