using System;

namespace Bank.Transactions
{
    public class BankTransaction
    {
        private readonly DateTime _date;
        private readonly decimal _amount;

        public DateTime Date
        {
            get { return _date; }
        }

        public decimal Amount
        {
            get { return _amount; }
        }

        public BankTransaction(decimal amount)
        {
            _date = DateTime.Now;
            _amount = amount;
        }
    }
}