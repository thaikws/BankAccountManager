using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace BankAccountManager.Domain.Entities
{
    public class User
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }

        private User() { }

        public User(string name, string email)
        {
            Name = name;
            Email = email;
        }
        public void Update(string name, string email)
        {
            Name = name;
            Email = email;
        }
    }
}
