using System.Collections.Generic;
using System.Linq;

namespace SimpleBankingSystem
{
    public class Bank
    {
        private List<Account> accounts = new List<Account>();

        public void CreateAccount(string accNo, string name)
        {
            accounts.Add(new Account(accNo, name));
        }

        public Account? Login(string accNo)
        {
            return accounts.FirstOrDefault(a => a.AccountNumber == accNo);
        }
    }
}
