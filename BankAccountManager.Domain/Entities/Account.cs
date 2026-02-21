using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountManager.Domain.Entities
{
    public class Account
    {
        public int Id { get; private set; }
        public decimal Balance { get; private set; }
        public int UserId { get; private set; }
        public User User { get; private set; }

        public Account() { }

        public Account(int userId)
        {
            UserId = userId;
            Balance = 0;
        }

        public void Deposit(decimal amount)
        {
            if(amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than zero.");
                Balance += amount;
            }
        }
    }
}
