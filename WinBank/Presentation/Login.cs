using WinBank.Core.Services;
using WinBank.Presentation.BottomMenu;

namespace WinBank
{
    public partial class Login : Form
    {
        private readonly IUserService _userService;
        private readonly IFormsNavigator _formsNavigator;

        public Login(IUserService userService, IFormsNavigator formsNavigator)
        {
            _userService = userService;
            _formsNavigator = formsNavigator;
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            var user = _userService.GetUserByUsername(username);
            if (user == null)
            {
                MessageBox.Show("User not found.");
                return;
            }

            if (!_userService.VerifyPassword(password, user.Password))
            {
                MessageBox.Show("Incorrect password.");
                return;
            }

            _formsNavigator.NavigateToMainPage(this, user);
        }

        private void btnRegister_Click(object sender, EventArgs e) => _formsNavigator.NavigateToRegisterPage(this);
    }
}
