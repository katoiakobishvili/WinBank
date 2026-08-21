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
            lblSubtitle.Font = new Font("Arial Black", 13.875F, FontStyle.Bold, GraphicsUnit.Point);
            lblSubtitle.ForeColor = SystemColors.Window;
            lblSubtitle.Location = new Point(143, 181);
            lblSubtitle.Margin = new Padding(6, 0, 6, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(447, 52);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Update Personal Info";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI Historic", 10.125F, FontStyle.Bold, GraphicsUnit.Point);
            lblName.ForeColor = SystemColors.Window;
            lblName.Location = new Point(46, 256);
            lblName.Margin = new Padding(6, 0, 6, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(99, 37);
            lblName.TabIndex = 2;
            lblName.Text = "Name:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Historic", 10.125F, FontStyle.Bold, GraphicsUnit.Point);
            lblEmail.ForeColor = SystemColors.Window;
            lblEmail.Location = new Point(48, 322);
            lblEmail.Margin = new Padding(6, 0, 6, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(94, 37);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email:";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI Historic", 10.125F, FontStyle.Bold, GraphicsUnit.Point);
            lblPhone.ForeColor = SystemColors.Window;
            lblPhone.Location = new Point(41, 388);
            lblPhone.Margin = new Padding(6, 0, 6, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(104, 37);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone:";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Historic", 10.125F, FontStyle.Bold, GraphicsUnit.Point);
            lblUsername.ForeColor = SystemColors.Window;
            lblUsername.Location = new Point(41, 454);
            lblUsername.Margin = new Padding(6, 0, 6, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(156, 37);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "UserName:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Historic", 10.125F, FontStyle.Bold, GraphicsUnit.Point);
            lblPassword.ForeColor = SystemColors.Window;
            lblPassword.Location = new Point(41, 518);
            lblPassword.Margin = new Padding(6, 0, 6, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(144, 37);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password:";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtName.Location = new Point(208, 250);
            txtName.Margin = new Padding(6, 6, 6, 6);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(461, 43);
            txtName.TabIndex = 7;
            txtName.Text = "Elene Akhalkatsi";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtEmail.Location = new Point(208, 316);
            txtEmail.Margin = new Padding(6, 6, 6, 6);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(461, 43);
            txtEmail.TabIndex = 8;
            txtEmail.Text = "elenakhalkatsi@gmail.com";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtPhone.Location = new Point(208, 382);
            txtPhone.Margin = new Padding(6, 6, 6, 6);
            txtPhone.Name = "txtPhone";
            txtPhone.ReadOnly = true;
            txtPhone.Size = new Size(461, 43);
            txtPhone.TabIndex = 9;
            txtPhone.Text = "+995579286042";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtUsername.Location = new Point(208, 448);
            txtUsername.Margin = new Padding(6, 6, 6, 6);
            txtUsername.Name = "txtUsername";
            txtUsername.ReadOnly = true;
            txtUsername.Size = new Size(461, 43);
            txtUsername.TabIndex = 10;
            txtUsername.Text = "elenakhalkatsi";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.Location = new Point(208, 512);
            txtPassword.Margin = new Padding(6, 6, 6, 6);
            txtPassword.Name = "txtPassword";
            txtPassword.ReadOnly = true;
            txtPassword.Size = new Size(461, 43);
            txtPassword.TabIndex = 11;
            txtPassword.Text = "********";
            // 
            // lblConfirmInfo
            // 
            lblConfirmInfo.AutoSize = true;
            lblConfirmInfo.Font = new Font("Segoe UI Historic", 10.125F, FontStyle.Bold, GraphicsUnit.Point);
            lblConfirmInfo.ForeColor = SystemColors.Window;
            lblConfirmInfo.Location = new Point(41, 734);
            lblConfirmInfo.Margin = new Padding(6, 0, 6, 0);
            lblConfirmInfo.Name = "lblConfirmInfo";
            lblConfirmInfo.Size = new Size(655, 37);
            lblConfirmInfo.TabIndex = 12;
            lblConfirmInfo.Text = "Confirm current password to update personal info";
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI Historic", 10.125F, FontStyle.Bold, GraphicsUnit.Point);
            lblConfirmPassword.ForeColor = SystemColors.Window;
            lblConfirmPassword.Location = new Point(41, 813);
            lblConfirmPassword.Margin = new Padding(6, 0, 6, 0);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(144, 37);
            lblConfirmPassword.TabIndex = 13;
            lblConfirmPassword.Text = "Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtConfirmPassword.Location = new Point(208, 800);
            txtConfirmPassword.Margin = new Padding(6, 6, 6, 6);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(461, 43);
            txtConfirmPassword.TabIndex = 14;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.SteelBlue;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(41, 866);
            btnConfirm.Margin = new Padding(6, 6, 6, 6);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(631, 73);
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
            btnUpdate.Location = new Point(33, 608);
            btnUpdate.Margin = new Padding(6, 6, 6, 6);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(639, 75);
            btnUpdate.TabIndex = 16;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Logout
            // 
            Logout.Image = Properties.Resources.BackIcon;
            Logout.Location = new Point(559, 41);
            Logout.Margin = new Padding(6, 6, 6, 6);
            Logout.Name = "Logout";
            Logout.Size = new Size(113, 115);
            Logout.SizeMode = PictureBoxSizeMode.StretchImage;
            Logout.TabIndex = 19;
            Logout.TabStop = false;
            Logout.Click += nav_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.LogoIcon;
            pictureBox2.Location = new Point(33, 41);
            pictureBox2.Margin = new Padding(6, 6, 6, 6);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(119, 115);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 18;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Background;
            pictureBox1.Location = new Point(15, 26);
            pictureBox1.Margin = new Padding(6, 6, 6, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(672, 149);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // navPersonalPage
            // 
            navPersonalPage.Image = Properties.Resources.PersonalPageIcon;
            navPersonalPage.Location = new Point(591, 1054);
            navPersonalPage.Margin = new Padding(6, 6, 6, 6);
            navPersonalPage.Name = "navPersonalPage";
            navPersonalPage.Size = new Size(104, 117);
            navPersonalPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navPersonalPage.TabIndex = 25;
            navPersonalPage.TabStop = false;
            navPersonalPage.Click += nav_Click;
            // 
            // navSettingsPage
            // 
            navSettingsPage.Image = Properties.Resources.SettingsPageIcon;
            navSettingsPage.Location = new Point(446, 1054);
            navSettingsPage.Margin = new Padding(6, 6, 6, 6);
            navSettingsPage.Name = "navSettingsPage";
            navSettingsPage.Size = new Size(104, 117);
            navSettingsPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navSettingsPage.TabIndex = 24;
            navSettingsPage.TabStop = false;
            navSettingsPage.Click += nav_Click;
            // 
            // navMainPage
            // 
            navMainPage.Image = Properties.Resources.MainPageIcon;
            navMainPage.Location = new Point(301, 1054);
            navMainPage.Margin = new Padding(6, 6, 6, 6);
            navMainPage.Name = "navMainPage";
            navMainPage.Size = new Size(104, 117);
            navMainPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navMainPage.TabIndex = 23;
            navMainPage.TabStop = false;
            navMainPage.Click += nav_Click;
            // 
            // navTransactionsHistoryPage
            // 
            navTransactionsHistoryPage.Image = Properties.Resources.TransactionsHistoryPageIcon;
            navTransactionsHistoryPage.Location = new Point(162, 1054);
            navTransactionsHistoryPage.Margin = new Padding(6, 6, 6, 6);
            navTransactionsHistoryPage.Name = "navTransactionsHistoryPage";
            navTransactionsHistoryPage.Size = new Size(104, 117);
            navTransactionsHistoryPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionsHistoryPage.TabIndex = 22;
            navTransactionsHistoryPage.TabStop = false;
            navTransactionsHistoryPage.Click += nav_Click;
            // 
            // navTransactionPage
            // 
            navTransactionPage.Image = Properties.Resources.TransactionPageIcon;
            navTransactionPage.Location = new Point(22, 1054);
            navTransactionPage.Margin = new Padding(6, 6, 6, 6);
            navTransactionPage.Name = "navTransactionPage";
            navTransactionPage.Size = new Size(104, 117);
            navTransactionPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionPage.TabIndex = 21;
            navTransactionPage.TabStop = false;
            navTransactionPage.Click += nav_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Background;
            pictureBox4.Location = new Point(-2, 1022);
            pictureBox4.Margin = new Padding(6, 6, 6, 6);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(713, 177);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 20;
            pictureBox4.TabStop = false;
            // 
            // SettingsPageForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(713, 1197);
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
            Margin = new Padding(6, 6, 6, 6);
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