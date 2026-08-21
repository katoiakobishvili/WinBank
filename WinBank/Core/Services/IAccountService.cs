using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinBank.Core.Models;

namespace WinBank.Core.Services
{
    public interface IAccountService
    {
        List<Account> GetAccounts();
        void CreateAccount(Account account);
        void DeleteAccount(int id);
        List<Account> GetAccountsByUserId(int userId);
    }
}
