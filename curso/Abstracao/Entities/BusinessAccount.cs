using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Abstracao.Entities
{
    class BusinessAccount : Account
    {
        public double LoanLimit { get; set; }

        public BusinessAccount()
        {

        }

        public BusinessAccount(int number, string holder, double balance, double loanLimit)
            : base(number, holder, balance)
        {
            LoanLimit = loanLimit;
        }

        public void Loan(double amount)
        {
            if (amount <= LoanLimit)
            {
                Balance += amount;
            }
            else
            {
                throw new Exception("Loan amount exceeds loan limit");
            }
        }
    }
}
