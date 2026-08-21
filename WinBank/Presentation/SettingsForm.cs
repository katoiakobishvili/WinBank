using System;
using System.Windows.Forms;
using WinBank.Core.Models;
using WinBank.Core.Services;
using WinBank.Presentation.BottomMenu;

namespace WinBank
{
    public partial class SettingsPageForm : Form
    {
        private readonly User _currentUser;
        private readonly IUserService _userService;
        private readonly IFormsNavigator _formsNavigator;
        private bool isConfirmedPassword;
        public SettingsPageForm(User user, IUserService userService, IFormsNavigator formsNavigator)
        {
            _currentUser = user;
            _userService = userService;
            _formsNavigator = formsNavigator;
            InitializeComponent();
            txtPassword.PasswordChar = '*';
            txtConfirmPassword.PasswordChar = '*';
            isConfirmedPassword = false;
            SetUserData();
        }
        public void SetUserData()
        {
            txtName.Text = _currentUser.Name;
            txtEmail.Text = _currentUser.Email;
            txtPhone.Text = _currentUser.Phone;
            txtUsername.Text = _currentUser.UserName;
            txtPassword.Text = _currentUser.Password;
            txtConfirmPassword.Text = string.Empty;
        }
        private void nav_Click(object sender, EventArgs e) => _formsNavigator.Navigate(_currentUser, sender, this);

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            isConfirmedPassword = _userService.VerifyPassword(txtConfirmPassword.Text, _currentUser.Password);

            if (isConfirmedPassword)
            {
                txtName.ReadOnly = false;
                txtEmail.ReadOnly = false;
                txtPhone.ReadOnly = false;
                txtUsername.ReadOnly = false;
                txtPassword.ReadOnly = false;
                txtConfirmPassword.ReadOnly = false;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!isConfirmedPassword)
            {
                MessageBox.Show("Please confirm password to update data");
                return;
            }
            _userService.UpdateUser(_currentUser, txtName.Text, txtEmail.Text, txtPhone.Text, txtUsername.Text, txtPassword.Text);
            this.Update();
        }
    }
}