using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Windows.Forms;
using WinBank.Core.Models;
using WinBank.Core.Services;
using WinBank.Presentation.BottomMenu;
using User = WinBank.Core.Models.User;

namespace WinBank
{
    public partial class PersonalPageForm : Form
    {
        private readonly User _currentUser;
        private readonly ITransactionService _transactionService;
        private readonly IFormsNavigator _formsNavigator;
        public PersonalPageForm(User user, ITransactionService transactionService, IFormsNavigator formsNavigator)
        {
            _currentUser = user;
            _transactionService = transactionService;
            _formsNavigator = formsNavigator;
            InitializeComponent();
            SetUserData();
        }

        public void SetUserData()
        {
            lblFullName.Text = _currentUser.Name;
            lblEmail.Text = _currentUser.Email;
            lblPhone.Text = _currentUser.Phone;
            lblUsername.Text = _currentUser.UserName;
            lblJoinDate.Text = $"user from {_currentUser.CreatedOn:dd/MM/yyyy}";
            lblAccountCount.Text = _currentUser.Accounts != null ? 
                _currentUser.Accounts.Count().ToString() 
                : "0";

            var transactionsCount = _transactionService.GetTransactionsCount(_currentUser);
            lblTransactionCount.Text = transactionsCount.ToString();
        }
        private void nav_Click(object sender, EventArgs e) => _formsNavigator.Navigate(_currentUser, sender, this);
    }
}