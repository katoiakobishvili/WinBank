using System;
using System.Windows.Forms;
using WinBank.Core.Models;
using WinBank.Core.Services;
using WinBank.Presentation.BottomMenu;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinBank.Presentation
{
    public partial class TransactionForm : Form
    {
        private readonly User _currentUser;
        private readonly ITransactionService _transactionService;
        private readonly IFormsNavigator _formsNavigator;

        public TransactionForm(User user, ITransactionService transactionService, IFormsNavigator formsNavigator)
        {
            _currentUser = user;
            _transactionService = transactionService;
            _formsNavigator = formsNavigator;
            InitializeComponent();
            SetAccountsComboBox();
        }

        public void SetAccountsComboBox()
        {
            var accNos = _currentUser.Accounts.Select(a => a.AccountNo).ToArray();
            AccountsComboBox.Items.AddRange(accNos);

            AccountsComboBox.SelectedIndex = 0;
        }

        private void TransferButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(AccountsComboBox.Text))
                {
                    MessageBox.Show("Please enter sender account number", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(ToTextBox.Text))
                {
                    MessageBox.Show("Please enter recipient account number", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(AmountTextBox.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Please enter a valid positive amount", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var transaction = new Transaction
                {
                    From = AccountsComboBox.Text,
                    To = ToTextBox.Text,
                    Amount = amount,
                    Comment = CommentTextBox.Text,
                    VAL = ValTextBox.Text,
                    CreatedOn = DateTime.Now
                };

                var result = _transactionService.TransferMoney(transaction, _currentUser.Id);

                if (result.IsSuccess)
                {
                    MessageBox.Show($"Transfer of {amount} {ValTextBox.Text} completed successfully!",
                        "Transaction Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ToTextBox.Clear();
                    AmountTextBox.Clear();
                    CommentTextBox.Clear();
                }
                else
                {
                    MessageBox.Show($"Transaction failed: {result.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Transaction failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void nav_Click(object sender, EventArgs e) => _formsNavigator.Navigate(_currentUser, sender, this);
    }
}