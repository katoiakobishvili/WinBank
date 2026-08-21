using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using WinBank.Core.Models;
using WinBank.Core.Services;
using WinBank.Presentation.BottomMenu;

namespace WinBank.Presentation
{
    public partial class AddAccountForm : Form
    {
        private readonly User _user;
        private readonly IAccountService _accountService;
        private readonly IFormsNavigator _formsNavigator;

        public AddAccountForm(User user, IAccountService accountService, IFormsNavigator formsNavigator)
        {
            _user = user;
            _accountService = accountService;
            _formsNavigator = formsNavigator;
            InitializeComponent();
        }

        private void CreateAccountButton_Click(object sender, EventArgs e)
        {
            string accountNo = AccountNoInput.Text.Trim();
            string name = AccountNameInput.Text.Trim();

            if (!Regex.IsMatch(accountNo, @"^GE\d{20}$"))
            {
                MessageBox.Show("Account number must start with 'GE' and have 22 characters total.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name is required.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newAccount = new Account
            {
                AccountNo = accountNo,
                Name = name,
                Balance = 100,
                Val = "GEL",
                UserId = _user.Id
            };

            _accountService.CreateAccount(newAccount);
            _formsNavigator.NavigateToAddAccountPage(this, _user);
        }

        private void nav_Click(object sender, EventArgs e) => _formsNavigator.Navigate(_user, sender, this);
    }
}
