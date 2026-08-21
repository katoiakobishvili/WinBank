using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinBank.Core.Models;
using WinBank.Core.Services;
using WinBank.Infrastructure;
using User = WinBank.Core.Models.User;

namespace WinBank.Presentation.BottomMenu;

public class FormsNavigator : IFormsNavigator
{
    private readonly IUserService _userService;
    private readonly ITransactionService _transactionService;
    private readonly IAccountService _accountService;
    public FormsNavigator(IUserService userService, ITransactionService transactionService, IAccountService accountService)
    {
        _userService = userService;
        _transactionService = transactionService;
        _accountService = accountService;
    }

    public void Navigate(User user, object sender, Form fromForm)
    {
        if (sender is PictureBox clickedPictureBox)
        {
            fromForm.Hide();
            var toPage = new Form();
            string pictureBoxName = clickedPictureBox.Name;

            switch (pictureBoxName)
            {
                case "navTransactionPage":
                    toPage = new TransactionForm(user, _transactionService, this);
                    break;
                case "navTransactionsHistoryPage":
                    toPage = new TransactionsHistoryForm(user, _transactionService, this);
                    break;
                case "navMainPage":
                    toPage = new MainPage(user, _accountService, this);
                    break;
                case "navSettingsPage":
                    toPage = new SettingsPageForm(user, _userService, this);
                    break;
                case "navPersonalPage":
                    toPage = new PersonalPageForm(user, _transactionService, this);
                    break;
                case "Logout":
                    toPage = new Login(_userService, this);
                    break;
                default:
                    break;
            }

            toPage.ShowDialog();
            fromForm.Close();
        }
    }
    public void NavigateToMainPage(Form fromForm, User user)
    {
        fromForm.Hide();
        var mainPageForm = new MainPage(user, _accountService, this);
        mainPageForm.ShowDialog();
        fromForm.Close();
    }
    public void NavigateToAddAccountPage(Form fromForm, Core.Models.User user)
    {
        fromForm.Hide();
        var addAccountForm = new AddAccountForm(user, _accountService, this);
        addAccountForm.ShowDialog();
        fromForm.Close();
    }

    public void NavigateToLoginPage(Form fromForm)
    {
        fromForm.Hide();
        var loginForm = new Login(_userService, this);
        loginForm.ShowDialog();
        fromForm.Close();
    }

    public void NavigateToRegisterPage(Form fromForm)
    {
        fromForm.Hide();
        var registerPage = new RegisterForm(_userService, this);
        registerPage.ShowDialog();
        fromForm.Close();
    }
}