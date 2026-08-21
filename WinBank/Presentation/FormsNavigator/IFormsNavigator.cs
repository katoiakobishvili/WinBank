using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinBank.Core.Models;

namespace WinBank.Presentation.BottomMenu;

public interface IFormsNavigator
{
    void Navigate(User user, object sender, Form fromForm);
    void NavigateToMainPage(Form fromForm, User user);
    void NavigateToLoginPage(Form fromForm);
    void NavigateToRegisterPage(Form fromForm);
    void NavigateToAddAccountPage(Form fromForm, User user);
}
