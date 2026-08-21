using WinBank.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace WinBank.Infrastructure
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Account> GetAccountsByUserId(int userId)
        {
            return _context.Accounts.Where(a => a.UserId == userId).ToList();
        }

        public void CreateAccount(Account account)
        {
            _context.Accounts.Add(account);
            _context.SaveChanges();
        }

        public void DeleteAccount(int id)
        {
            var acc = _context.Accounts.Find(id);
            if (acc != null)
            {
                _context.Accounts.Remove(acc);
                _context.SaveChanges();
            }
        }

        public List<Account> GetAccounts()
        {
            return _context.Accounts.ToList();
        }

        public Account? GetAccountByAccountNO(string accountNo)
        {
            return _context.Accounts.FirstOrDefault(x => x.AccountNo == accountNo);
        }

        public void UpdateAccount(Account account)
        {
            _context.Accounts.Update(account);
            _context.SaveChanges();
        }
    }
}