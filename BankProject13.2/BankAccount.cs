using System;
using System.Collections.Generic;
using Bank.Transactions;

namespace Bank.Accounts
{
    public class BankAccount
    {
        private string _accountNumber;
        private string _accountType;
        private string _holder;
        private List<BankTransaction> _transactions = new List<BankTransaction>();

        public string AccountNumber
        {
            get { return _accountNumber; }
        }

        public string AccountType
        {
            get { return _accountType; }
        }

        public string Holder
        {
            get { return _holder; }
            set { _holder = value; }
        }

        public BankAccount(string accountNumber, string accountType, string holder)
        {
            _accountNumber = accountNumber;
            _accountType = accountType;
            _holder = holder;
        }

        public void AddTransaction(BankTransaction transaction)
        {
            _transactions.Add(transaction);
        }

        public BankTransaction this[int index]
        {
            get { return _transactions[index]; }
        }
    }
}
