namespace WinBank
{
    partial class PersonalPageForm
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
            lblNameHeader = new Label();
            lblFullName = new Label();
            lblContactHeader = new Label();
            lblEmail = new Label();
            lblPhone = new Label();
            lblUsername = new Label();
            lblJoinDate = new Label();
            lblActivityHeader = new Label();
            panelAccounts = new Panel();
            lblAccountCount = new Label();
            lblAccountsText = new Label();
            panelTransactions = new Panel();
            lblTransactionCount = new Label();
            lblTransactionsText = new Label();
            Logout = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            navPersonalPage = new PictureBox();
            navSettingsPage = new PictureBox();
            navMainPage = new PictureBox();
            navTransactionsHistoryPage = new PictureBox();
            navTransactionPage = new PictureBox();
            pictureBox4 = new PictureBox();
            panelAccounts.SuspendLayout();
            panelTransactions.SuspendLayout();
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
            // lblNameHeader
            // 
            lblNameHeader.AutoSize = true;
            lblNameHeader.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblNameHeader.ForeColor = SystemColors.Window;
            lblNameHeader.Location = new Point(12, 109);
            lblNameHeader.Name = "lblNameHeader";
            lblNameHeader.Size = new Size(66, 25);
            lblNameHeader.TabIndex = 1;
            lblNameHeader.Text = "Name:";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblFullName.ForeColor = SystemColors.Window;
            lblFullName.Location = new Point(139, 109);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(155, 25);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Elene Akhalkatsi";
            // 
            // lblContactHeader
            // 
            lblContactHeader.AutoSize = true;
            lblContactHeader.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblContactHeader.ForeColor = SystemColors.Window;
            lblContactHeader.Location = new Point(12, 155);
            lblContactHeader.Name = "lblContactHeader";
            lblContactHeader.Size = new Size(119, 25);
            lblContactHeader.TabIndex = 3;
            lblContactHeader.Text = "Contact info:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblEmail.ForeColor = SystemColors.Window;
            lblEmail.Location = new Point(139, 155);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(195, 21);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "elenakhalkatsi@gmail.com";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblPhone.ForeColor = SystemColors.Window;
            lblPhone.Location = new Point(139, 187);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(129, 21);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "+995579286042";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblUsername.ForeColor = SystemColors.Window;
            lblUsername.Location = new Point(20, 253);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(137, 25);
            lblUsername.TabIndex = 6;
            lblUsername.Text = "Elenakhalkatsi";
            // 
            // lblJoinDate
            // 
            lblJoinDate.AutoSize = true;
            lblJoinDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblJoinDate.ForeColor = SystemColors.Window;
            lblJoinDate.Location = new Point(182, 257);
            lblJoinDate.Name = "lblJoinDate";
            lblJoinDate.Size = new Size(166, 21);
            lblJoinDate.TabIndex = 7;
            lblJoinDate.Text = "user from 01/06/2025";
            // 
            // lblActivityHeader
            // 
            lblActivityHeader.AutoSize = true;
            lblActivityHeader.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            lblActivityHeader.ForeColor = SystemColors.Window;
            lblActivityHeader.Location = new Point(23, 292);
            lblActivityHeader.Name = "lblActivityHeader";
            lblActivityHeader.Size = new Size(78, 25);
            lblActivityHeader.TabIndex = 8;
            lblActivityHeader.Text = "Activity";
            // 
            // panelAccounts
            // 
            panelAccounts.BackColor = Color.WhiteSmoke;
            panelAccounts.BorderStyle = BorderStyle.FixedSingle;
            panelAccounts.Controls.Add(lblAccountCount);
            panelAccounts.Controls.Add(lblAccountsText);
            panelAccounts.Location = new Point(23, 320);
            panelAccounts.Name = "panelAccounts";
            panelAccounts.Size = new Size(163, 90);
            panelAccounts.TabIndex = 9;
            // 
            // lblAccountCount
            // 
            lblAccountCount.AutoSize = true;
            lblAccountCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblAccountCount.Location = new Point(15, 20);
            lblAccountCount.Name = "lblAccountCount";
            lblAccountCount.Size = new Size(26, 30);
            lblAccountCount.TabIndex = 1;
            lblAccountCount.Text = "4";
            // 
            // lblAccountsText
            // 
            lblAccountsText.AutoSize = true;
            lblAccountsText.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblAccountsText.Location = new Point(15, 60);
            lblAccountsText.Name = "lblAccountsText";
            lblAccountsText.Size = new Size(65, 19);
            lblAccountsText.TabIndex = 0;
            lblAccountsText.Text = "Accounts";
            // 
            // panelTransactions
            // 
            panelTransactions.BackColor = Color.WhiteSmoke;
            panelTransactions.BorderStyle = BorderStyle.FixedSingle;
            panelTransactions.Controls.Add(lblTransactionCount);
            panelTransactions.Controls.Add(lblTransactionsText);
            panelTransactions.Location = new Point(192, 320);
            panelTransactions.Name = "panelTransactions";
            panelTransactions.Size = new Size(156, 90);
            panelTransactions.TabIndex = 10;
            // 
            // lblTransactionCount
            // 
            lblTransactionCount.AutoSize = true;
            lblTransactionCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblTransactionCount.Location = new Point(15, 20);
            lblTransactionCount.Name = "lblTransactionCount";
            lblTransactionCount.Size = new Size(52, 30);
            lblTransactionCount.TabIndex = 1;
            lblTransactionCount.Text = "102";
            // 
            // lblTransactionsText
            // 
            lblTransactionsText.AutoSize = true;
            lblTransactionsText.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblTransactionsText.Location = new Point(15, 60);
            lblTransactionsText.Name = "lblTransactionsText";
            lblTransactionsText.Size = new Size(84, 19);
            lblTransactionsText.TabIndex = 0;
            lblTransactionsText.Text = "Transactions";
            // 
            // Logout
            // 
            Logout.Image = Properties.Resources.BackIcon;
            Logout.Location = new Point(303, 19);
            Logout.Name = "Logout";
            Logout.Size = new Size(61, 54);
            Logout.SizeMode = PictureBoxSizeMode.StretchImage;
            Logout.TabIndex = 13;
            Logout.TabStop = false;
            Logout.Click += nav_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.LogoIcon;
            pictureBox2.Location = new Point(20, 19);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(64, 54);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Background;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(362, 70);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // navPersonalPage
            // 
            navPersonalPage.Image = Properties.Resources.PersonalPageIcon;
            navPersonalPage.Location = new Point(318, 494);
            navPersonalPage.Name = "navPersonalPage";
            navPersonalPage.Size = new Size(56, 55);
            navPersonalPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navPersonalPage.TabIndex = 21;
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
            navSettingsPage.TabIndex = 20;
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
            navMainPage.TabIndex = 19;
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
            navTransactionsHistoryPage.TabIndex = 18;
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
            navTransactionPage.TabIndex = 17;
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
            pictureBox4.TabIndex = 16;
            pictureBox4.TabStop = false;
            // 
            // PersonalPageForm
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
            Controls.Add(panelTransactions);
            Controls.Add(panelAccounts);
            Controls.Add(lblActivityHeader);
            Controls.Add(lblJoinDate);
            Controls.Add(lblUsername);
            Controls.Add(lblPhone);
            Controls.Add(lblEmail);
            Controls.Add(lblContactHeader);
            Controls.Add(lblFullName);
            Controls.Add(lblNameHeader);
            Name = "PersonalPageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Page";
            panelAccounts.ResumeLayout(false);
            panelAccounts.PerformLayout();
            panelTransactions.ResumeLayout(false);
            panelTransactions.PerformLayout();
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
        private Label lblNameHeader;
        private Label lblFullName;
        private Label lblContactHeader;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblUsername;
        private Label lblJoinDate;
        private Label lblActivityHeader;
        private Panel panelAccounts;
        private Label lblAccountCount;
        private Label lblAccountsText;
        private Panel panelTransactions;
        private Label lblTransactionCount;
        private Label lblTransactionsText;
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