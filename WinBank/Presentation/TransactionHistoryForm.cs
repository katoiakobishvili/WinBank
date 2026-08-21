using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinBank.Core.Models;
using WinBank.Core.Services;
using WinBank.Presentation.BottomMenu;

namespace WinBank.Presentation
{
    public partial class TransactionsHistoryForm : Form
    {
        private readonly User _currentUser;
        private readonly ITransactionService _transactionService;
        private readonly IFormsNavigator _formsNavigator;
        private List<Transaction> _transactions;

        public TransactionsHistoryForm(User user, ITransactionService transactionService, IFormsNavigator formsNavigator)
        {
            _currentUser = user;
            _transactionService = transactionService;
            _formsNavigator = formsNavigator;
            InitializeComponent();
            LoadFinancialSummary();
            LoadTransactions();
            SetupSortComboBox();
        }
        private void LoadFinancialSummary()
        {
            var (income, expense) = _transactionService.GetFinancialSummary(_currentUser.Id);
            lblIncome.Text = $"{income:N2} GEL";
            lblExpense.Text = $"{expense:N2} GEL";
        }

        private void LoadTransactions()
        {
            _transactions = _transactionService.GetTransactionHistory(_currentUser.Id).ToList();
            DisplayTransactions();
        }

        private void SetupSortComboBox()
        {
            cmbSortBy.Items.AddRange(new object[] {
                "Date (Newest First)",
                "Date (Oldest First)",
                "Amount (High to Low)",
                "Amount (Low to High)"
            });
            cmbSortBy.SelectedIndex = 0;
        }

        private void DisplayTransactions()
        {

            foreach (var transaction in _transactions)
            {
                var isUserRecipient = transaction.TransferToAccount?.UserId == _currentUser.Id;
                var transactionType = isUserRecipient ? "INCOME" : "EXPENSE";

                var transactionItem = new Panel
                {
                    Margin = new Padding(0, 0, 0, 10),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                var typeLabel = new Label
                {
                    Text = transactionType,
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    ForeColor = isUserRecipient ? Color.Green : Color.Red,
                    Location = new Point(10, 10),
                    AutoSize = true
                };

                var amountLabel = new Label
                {
                    Text = $"{transaction.Amount:N2} {transaction.VAL}",
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    Location = new Point(100, 10),
                    AutoSize = true
                };

                var commentLabel = new Label
                {
                    Text = transaction.Comment,
                    Font = new Font("Arial", 10),
                    Location = new Point(10, 35),
                    AutoSize = true,

                };

                var dateLabel = new Label
                {
                    Text = transaction.CreatedOn.ToString("dd/MM/yyyy HH:mm"),
                    Font = new Font("Arial", 9),
                    ForeColor = Color.Gray,
                    Location = new Point(10, 70),
                    AutoSize = true
                };

                //var accountsLabel = new Label
                //{
                //    Text = $"From: {transaction.From} → To: {transaction.To}",
                //    Font = new Font("Arial", 8),
                //    ForeColor = Color.DarkGray,
                //    Location = new Point(200, 70),
                //    AutoSize = true
                //};

                transactionItem.Controls.Add(typeLabel);
                transactionItem.Controls.Add(amountLabel);
                transactionItem.Controls.Add(commentLabel);
                transactionItem.Controls.Add(dateLabel);
                //transactionItem.Controls.Add(accountsLabel);

                }
        }

        private void cmbSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbSortBy.SelectedIndex)
            {
                case 0:
                    _transactions = _transactions.OrderByDescending(t => t.CreatedOn).ToList();
                    break;
                case 1:
                    _transactions = _transactions.OrderBy(t => t.CreatedOn).ToList();
                    break;
                case 2:
                    _transactions = _transactions.OrderByDescending(t => t.Amount).ToList();
                    break;
                case 3:
                    _transactions = _transactions.OrderBy(t => t.Amount).ToList();
                    break;
            }
            DisplayTransactions();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadFinancialSummary();
            LoadTransactions();
        }
        private void nav_Click(object sender, EventArgs e) => _formsNavigator.Navigate(_currentUser, sender, this);

        private void panelReport_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowTransactions_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void lblLastTransactions_Click(object sender, EventArgs e)
        {

        }
    }
}
