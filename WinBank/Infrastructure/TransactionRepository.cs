using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using WinBank.Core.Models;

namespace WinBank.Infrastructure
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public int GetUserTransactions(User user)
        {
            var accIds = user.Accounts.Select(x => x.Id).ToList();
            return _context.Transactions.Where(t => accIds.Contains(t.TransferFromAccountId) || accIds.Contains(t.TransferToAccountId)).Count();
        }
        public void AddTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
        }

        public IEnumerable<Transaction> GetUserTransactions(int userId)
        {
            return _context.Transactions
                .Include(t => t.TransferFromAccount)
                .Include(t => t.TransferToAccount)
                .Where(t => t.TransferFromAccount.UserId == userId ||
                            t.TransferToAccount.UserId == userId)
                .OrderByDescending(t => t.CreatedOn)
                .AsNoTracking()
                .ToList();
        }

        public (decimal income, decimal expense) GetUserFinancialSummary(int userId)
        {
            var transactions = _context.Transactions
                .Include(t => t.TransferToAccount)
                .Include(t => t.TransferFromAccount)
                .Where(t => t.TransferToAccount.UserId == userId ||
                           t.TransferFromAccount.UserId == userId)
                .AsNoTracking()
                .ToList();

            decimal income = transactions
                .Where(t => t.TransferToAccount.UserId == userId)
                .Sum(t => t.Amount);

            decimal expense = transactions
                .Where(t => t.TransferFromAccount.UserId == userId)
                .Sum(t => t.Amount);

            return (income, expense);
        }
    }
}