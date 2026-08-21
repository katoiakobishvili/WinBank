using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinBank.Core.Models;
using WinBank.Core.Services;
using WinBank.Infrastructure;
using WinBank.Presentation.BottomMenu;
using User = WinBank.Core.Models.User;

namespace WinBank.Presentation
{
    public partial class MainPage : Form
    {
        private readonly User _user;
        private readonly IAccountService _accountService;
        private readonly IFormsNavigator _formsNavigator;
        public MainPage(User user, IAccountService accountService, IFormsNavigator formsNavigator)
        {
            _user = user;
            _accountService = accountService;
            _formsNavigator = formsNavigator;
            InitializeComponent();
            LoadAccounts();
            if (user.Accounts != null) DisplayTotalBalance();
        }

        private void DisplayTotalBalance()
        {
            decimal totalBalance = _user.Accounts.Sum(acc => acc.Balance);
            Balance.Text = $"Total Balance: {totalBalance} GEL";
        }

        private void LoadAccounts()
        {
            MainSection.Controls.Clear();
            var accounts = _user.Accounts;

            if (accounts == null) return;

            foreach (var account in accounts)
            {
                var panel = new Panel
                {
                    Width = 350,
                    Height = 50,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(10),
                    Margin = new Padding(5)
                };

                var nameLabel = new Label
                {
                    Text = account.Name,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    AutoSize = true
                };

                var accountNoLabel = new Label
                {
                    Text = $"{account.AccountNo}          {account.Balance} GEL",
                    AutoSize = true
                };

                var deleteLabel = new Label
                {
                    Text = "x",
                    ForeColor = Color.Red,
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    AutoSize = true,
                    Cursor = Cursors.Hand,
                    Left = panel.Width - 30,
                    Top = 5
                };
                deleteLabel.Click += (s, e) =>
                {
                    var confirm = MessageBox.Show("Are you sure you want to delete this account?", "Confirm Delete", MessageBoxButtons.YesNo);
                    if (confirm == DialogResult.Yes)
                    {
                        _accountService.DeleteAccount(account.Id);
                        LoadAccounts();
                        DisplayTotalBalance();
                    }
                };

                panel.Controls.Add(nameLabel);
                panel.Controls.Add(accountNoLabel);
                panel.Controls.Add(deleteLabel);
                accountNoLabel.Top = nameLabel.Bottom + 5;

                MainSection.Controls.Add(panel);
            }
        }
        private void AddAccountButton_Click(object sender, EventArgs e) => _formsNavigator.NavigateToAddAccountPage(this, _user);
        private void nav_Click(object sender, EventArgs e) => _formsNavigator.Navigate(_user, sender, this);
    }
}