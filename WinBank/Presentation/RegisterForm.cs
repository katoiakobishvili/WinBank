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
using WinBank.Core.Services;
using WinBank.Presentation.BottomMenu;

namespace WinBank.Presentation
{
    public partial class RegisterForm : Form
    {
        private readonly IUserService _userService;
        private readonly IFormsNavigator _formsNavigator;
        public RegisterForm(IUserService userService, IFormsNavigator formsNavigator)
        {
            _userService = userService;
            _formsNavigator = formsNavigator;
            InitializeComponent();
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                var user = _userService.CreateUser(
                    txtName.Text,
                    txtLastName.Text,
                    txtEmail.Text,
                    txtPhone.Text,
                    txtUsername.Text,
                    txtPassword.Text
                );

                MessageBox.Show("User registered successfully!");

                _formsNavigator.NavigateToLoginPage(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            _formsNavigator.NavigateToLoginPage(this);
        }
    }
}