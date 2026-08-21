namespace WinBank
{
    partial class SettingsPageForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblSubtitle = new Label();
            lblName = new Label();
            lblEmail = new Label();
            lblPhone = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            lblConfirmInfo = new Label();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            btnConfirm = new Button();
            btnUpdate = new Button();
            Logout = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            navPersonalPage = new PictureBox();
            navSettingsPage = new PictureBox();
            navMainPage = new PictureBox();
            navTransactionsHistoryPage = new PictureBox();
            navTransactionPage = new PictureBox();
            pictureBox4 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Logout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navPersonalPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navSettingsPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navMainPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navTransactionsHistoryPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navTransactionPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblSubtitle.ForeColor = SystemColors.Window;
            lblSubtitle.Location = new Point(88, 85);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(200, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Update Personal Info";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblName.ForeColor = SystemColors.Window;
            lblName.Location = new Point(25, 120);
            lblName.Name = "lblName";
            lblName.Size = new Size(48, 19);
            lblName.TabIndex = 2;
            lblName.Text = "Name:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblEmail.ForeColor = SystemColors.Window;
            lblEmail.Location = new Point(26, 151);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(44, 19);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email:";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblPhone.ForeColor = SystemColors.Window;
            lblPhone.Location = new Point(22, 182);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(51, 19);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone:";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblUsername.ForeColor = SystemColors.Window;
            lblUsername.Location = new Point(22, 213);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(76, 19);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "UserName:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblPassword.ForeColor = SystemColors.Window;
            lblPassword.Location = new Point(22, 243);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 19);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password:";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtName.Location = new Point(112, 117);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(250, 25);
            txtName.TabIndex = 7;
            txtName.Text = "Elene Akhalkatsi";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtEmail.Location = new Point(112, 148);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(250, 25);
            txtEmail.TabIndex = 8;
            txtEmail.Text = "elenakhalkatsi@gmail.com";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtPhone.Location = new Point(112, 179);
            txtPhone.Name = "txtPhone";
            txtPhone.ReadOnly = true;
            txtPhone.Size = new Size(250, 25);
            txtPhone.TabIndex = 9;
            txtPhone.Text = "+995579286042";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtUsername.Location = new Point(112, 210);
            txtUsername.Name = "txtUsername";
            txtUsername.ReadOnly = true;
            txtUsername.Size = new Size(250, 25);
            txtUsername.TabIndex = 10;
            txtUsername.Text = "elenakhalkatsi";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.Location = new Point(112, 240);
            txtPassword.Name = "txtPassword";
            txtPassword.ReadOnly = true;
            txtPassword.Size = new Size(250, 25);
            txtPassword.TabIndex = 11;
            txtPassword.Text = "********";
            // 
            // lblConfirmInfo
            // 
            lblConfirmInfo.AutoSize = true;
            lblConfirmInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblConfirmInfo.ForeColor = SystemColors.Window;
            lblConfirmInfo.Location = new Point(22, 344);
            lblConfirmInfo.Name = "lblConfirmInfo";
            lblConfirmInfo.Size = new Size(315, 19);
            lblConfirmInfo.TabIndex = 12;
            lblConfirmInfo.Text = "Confirm current password to update personal info";
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblConfirmPassword.ForeColor = SystemColors.Window;
            lblConfirmPassword.Location = new Point(22, 381);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(70, 19);
            lblConfirmPassword.TabIndex = 13;
            lblConfirmPassword.Text = "Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtConfirmPassword.Location = new Point(112, 375);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(250, 25);
            txtConfirmPassword.TabIndex = 14;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.SteelBlue;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(22, 406);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(340, 34);
            btnConfirm.TabIndex = 15;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.SteelBlue;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(18, 285);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(344, 35);
            btnUpdate.TabIndex = 16;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Logout
            // 
            Logout.Image = Properties.Resources.BackIcon;
            Logout.Location = new Point(301, 19);
            Logout.Name = "Logout";
            Logout.Size = new Size(61, 54);
            Logout.SizeMode = PictureBoxSizeMode.StretchImage;
            Logout.TabIndex = 19;
            Logout.TabStop = false;
            Logout.Click += nav_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.LogoIcon;
            pictureBox2.Location = new Point(18, 19);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(64, 54);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 18;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Background;
            pictureBox1.Location = new Point(8, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(362, 70);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // navPersonalPage
            // 
            navPersonalPage.Image = Properties.Resources.PersonalPageIcon;
            navPersonalPage.Location = new Point(318, 494);
            navPersonalPage.Name = "navPersonalPage";
            navPersonalPage.Size = new Size(56, 55);
            navPersonalPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navPersonalPage.TabIndex = 25;
            navPersonalPage.TabStop = false;
            navPersonalPage.Click += nav_Click;
            // 
            // navSettingsPage
            // 
            navSettingsPage.Image = Properties.Resources.SettingsPageIcon;
            navSettingsPage.Location = new Point(240, 494);
            navSettingsPage.Name = "navSettingsPage";
            navSettingsPage.Size = new Size(56, 55);
            navSettingsPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navSettingsPage.TabIndex = 24;
            navSettingsPage.TabStop = false;
            navSettingsPage.Click += nav_Click;
            // 
            // navMainPage
            // 
            navMainPage.Image = Properties.Resources.MainPageIcon;
            navMainPage.Location = new Point(162, 494);
            navMainPage.Name = "navMainPage";
            navMainPage.Size = new Size(56, 55);
            navMainPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navMainPage.TabIndex = 23;
            navMainPage.TabStop = false;
            navMainPage.Click += nav_Click;
            // 
            // navTransactionsHistoryPage
            // 
            navTransactionsHistoryPage.Image = Properties.Resources.TransactionsHistoryPageIcon;
            navTransactionsHistoryPage.Location = new Point(87, 494);
            navTransactionsHistoryPage.Name = "navTransactionsHistoryPage";
            navTransactionsHistoryPage.Size = new Size(56, 55);
            navTransactionsHistoryPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionsHistoryPage.TabIndex = 22;
            navTransactionsHistoryPage.TabStop = false;
            navTransactionsHistoryPage.Click += nav_Click;
            // 
            // navTransactionPage
            // 
            navTransactionPage.Image = Properties.Resources.TransactionPageIcon;
            navTransactionPage.Location = new Point(12, 494);
            navTransactionPage.Name = "navTransactionPage";
            navTransactionPage.Size = new Size(56, 55);
            navTransactionPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionPage.TabIndex = 21;
            navTransactionPage.TabStop = false;
            navTransactionPage.Click += nav_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Background;
            pictureBox4.Location = new Point(-1, 479);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(384, 83);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 20;
            pictureBox4.TabStop = false;
            // 
            // SettingsPageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(384, 561);
            Controls.Add(navPersonalPage);
            Controls.Add(navSettingsPage);
            Controls.Add(navMainPage);
            Controls.Add(navTransactionsHistoryPage);
            Controls.Add(navTransactionPage);
            Controls.Add(pictureBox4);
            Controls.Add(Logout);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(btnUpdate);
            Controls.Add(btnConfirm);
            Controls.Add(txtConfirmPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(lblConfirmInfo);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(txtPhone);
            Controls.Add(txtEmail);
            Controls.Add(txtName);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(lblPhone);
            Controls.Add(lblEmail);
            Controls.Add(lblName);
            Controls.Add(lblSubtitle);
            Name = "SettingsPageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Settings Page";
            ((System.ComponentModel.ISupportInitialize)Logout).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)navPersonalPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)navSettingsPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)navMainPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)navTransactionsHistoryPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)navTransactionPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblSubtitle;
        private Label lblName;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblConfirmInfo;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Button btnConfirm;
        private Button btnUpdate;
        private PictureBox Logout;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private PictureBox navPersonalPage;
        private PictureBox navSettingsPage;
        private PictureBox navMainPage;
        private PictureBox navTransactionsHistoryPage;
        private PictureBox navTransactionPage;
        private PictureBox pictureBox4;
    }
}