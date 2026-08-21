using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinBank.Core.Models;
using WinBank.Infrastructure;

namespace WinBank.Core.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    public AccountService(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }
    public List<Account> GetAccounts()
    {
        return _accountRepository.GetAccounts();
    }
    public void CreateAccount(Account account)
    {
        _accountRepository.CreateAccount(account);
    }
    public void DeleteAccount(int id)
    {
        _accountRepository.DeleteAccount(id);
    }
    public List<Account> GetAccountsByUserId(int userId)
    {
        return _accountRepository.GetAccountsByUserId(userId);
    }
}
