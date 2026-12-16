using System;
using Bank.Accounts;
using Bank.Transactions;

namespace Bank.App
{
    public class Program
    {
        public static void Main()
        {
            BankAccount account = new BankAccount("123456", "Депозит", "Иванов И.И.");

            account.AddTransaction(new BankTransaction(1500m));
            account.AddTransaction(new BankTransaction(300m));
            account.AddTransaction(new BankTransaction(700m));

            Console.WriteLine("Номер счёта: " + account.AccountNumber);
            Console.WriteLine("Тип счёта:   " + account.AccountType);
            Console.WriteLine("Держатель:   " + account.Holder);

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Операция " + i + ": " + account[i].Date + " — " + account[i].Amount);
            }

            account.Holder = "Петров П.П.";
            Console.WriteLine("Новый держатель: " + account.Holder);
        }
    }
}