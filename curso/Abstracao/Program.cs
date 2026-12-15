/*using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp1.Abstracao.Entities;

namespace ConsoleApp1.Abstracao
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Account> list = new List<Account>();
            list.Add(new BusinessAccount(1001, "Alex", 500.0, 1000.0));
            list.Add(new SavingAccount(1002, "Maria", 500.0, 0.1));
            list.Add(new BusinessAccount(1003, "Bob", 500.0, 500.0));
            list.Add(new SavingAccount(1004, "Anna", 500.0, 0.1));

            double sum = 0.0;

            foreach (Account acc in list)
            {
                sum += acc.Balance;
            }

            Console.WriteLine($"Total balance: {sum.ToString("F2")}");

            foreach (Account acc in list)
            {
                acc.Withdraw(10.0);
            }

            foreach (Account acc in list)
            {
                Console.WriteLine($"Balance: {acc.Balance.ToString("F2")}");
            }
        }
    }
}
*/