using System;
using System.Collections.Generic;
using System.Linq;
using WinBank.Core.Models;
using WinBank.Infrastructure;

namespace WinBank.Core.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;
        private readonly IAccountRepository _accountRepo;

        public TransactionService(ITransactionRepository repository, IAccountRepository accountRepo)
        {
            _repository = repository;
            _accountRepo = accountRepo;
        }
        public int GetTransactionsCount(User user)
        {
            return _repository.GetUserTransactions(user);
        }
        public Result TransferMoney(Transaction transaction, int userId)
        {
            var result = new Result();

            var fromAccount = _accountRepo.GetAccountByAccountNO(transaction.From);
            if (fromAccount == null)
            {
                result.IsSuccess = false;
                result.Message = "Sender account not found";
                return result;
            }

            if (fromAccount.UserId != userId)
            {
                result.IsSuccess = false;
                result.Message = "You don't own the sender account";
                return result;
            }

            var toAccount = _accountRepo.GetAccountByAccountNO(transaction.To);
            if (toAccount == null)
            {
                result.IsSuccess = false;
                result.Message = "Recipient account not found";
                return result;
            }

            if (fromAccount.Balance < transaction.Amount)
            {
                result.IsSuccess = false;
                result.Message = "Insufficient funds";
                return result;
            }

            fromAccount.Balance -= transaction.Amount;
            toAccount.Balance += transaction.Amount;

            transaction.TransferFromAccountId = fromAccount.Id;
            transaction.TransferToAccountId = toAccount.Id;

            _repository.AddTransaction(transaction);
            _accountRepo.UpdateAccount(fromAccount);
            _accountRepo.UpdateAccount(toAccount);

            result.IsSuccess = true;
            result.Message = "Transfer completed successfully";
            return result;
        }

        public IEnumerable<Transaction> GetTransactionHistory(int userId)
        {
            return _repository.GetUserTransactions(userId);
        }

        public (decimal income, decimal expense) GetFinancialSummary(int userId)
        {
            return _repository.GetUserFinancialSummary(userId);
        }
    }
}