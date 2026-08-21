using System.Collections.Generic;
using WinBank.Core.Models;

namespace WinBank.Infrastructure
{
    public interface IAccountRepository
    {
        List<Account> GetAccountsByUserId(int userId);
        void CreateAccount(Account account);
        void DeleteAccount(int id);
        List<Account> GetAccounts();
        Account? GetAccountByAccountNO(string accountNo);
        void UpdateAccount(Account account);
    }
}