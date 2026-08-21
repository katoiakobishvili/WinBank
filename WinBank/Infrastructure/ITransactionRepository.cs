using System.Collections.Generic;
using WinBank.Core.Models;

namespace WinBank.Infrastructure
{
    public interface ITransactionRepository
    {
        int GetUserTransactions(User user);
        void AddTransaction(Transaction transaction);
        IEnumerable<Transaction> GetUserTransactions(int userId);
        (decimal income, decimal expense) GetUserFinancialSummary(int userId);
    }
}