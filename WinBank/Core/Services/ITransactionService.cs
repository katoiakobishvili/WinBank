using System.Collections.Generic;
using WinBank.Core.Models;

namespace WinBank.Core.Services
{
    public interface ITransactionService
    {
        int GetTransactionsCount(User user);
        Result TransferMoney(Transaction transaction, int userId);
        IEnumerable<Transaction> GetTransactionHistory(int userId);
        (decimal income, decimal expense) GetFinancialSummary(int userId);
    }

    public class Result
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
}