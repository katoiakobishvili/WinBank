namespace WinBank.Presentation
{
    partial class AddAccountForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AccountNoInput = new RichTextBox();
            AccountNameInput = new RichTextBox();
            richTextBox3 = new RichTextBox();
            richTextBox4 = new RichTextBox();
            CreateAccountButton = new Button();
            richTextBox5 = new RichTextBox();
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
            // AccountNoInput
            // 
            AccountNoInput.BorderStyle = BorderStyle.None;
            AccountNoInput.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            AccountNoInput.Location = new Point(33, 386);
            AccountNoInput.Margin = new Padding(6, 4, 6, 4);
            AccountNoInput.Name = "AccountNoInput";
            AccountNoInput.Size = new Size(626, 85);
            AccountNoInput.TabIndex = 2;
            AccountNoInput.Text = "";
            // 
            // AccountNameInput
            // 
            AccountNameInput.BorderStyle = BorderStyle.None;
            AccountNameInput.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            AccountNameInput.Location = new Point(33, 553);
            AccountNameInput.Margin = new Padding(6, 4, 6, 4);
            AccountNameInput.Name = "AccountNameInput";
            AccountNameInput.Size = new Size(626, 85);
            AccountNameInput.TabIndex = 3;
            AccountNameInput.Text = "";
            // 
            // richTextBox3
            // 
            richTextBox3.BackColor = Color.SteelBlue;
            richTextBox3.BorderStyle = BorderStyle.None;
            richTextBox3.Font = new Font("Segoe UI Historic", 13.85F, FontStyle.Bold, GraphicsUnit.Point);
            richTextBox3.ForeColor = SystemColors.Window;
            richTextBox3.Location = new Point(33, 327);
            richTextBox3.Margin = new Padding(6, 4, 6, 4);
            richTextBox3.Name = "richTextBox3";
            richTextBox3.Size = new Size(305, 58);
            richTextBox3.TabIndex = 4;
            richTextBox3.Text = "Account NO:";
            // 
            // richTextBox4
            // 
            richTextBox4.BackColor = Color.SteelBlue;
            richTextBox4.BorderStyle = BorderStyle.None;
            richTextBox4.Font = new Font("Segoe UI Historic", 13.85F, FontStyle.Bold, GraphicsUnit.Point);
            richTextBox4.ForeColor = SystemColors.Window;
            richTextBox4.Location = new Point(33, 487);
            richTextBox4.Margin = new Padding(6, 4, 6, 4);
            richTextBox4.Name = "richTextBox4";
            richTextBox4.Size = new Size(331, 64);
            richTextBox4.TabIndex = 5;
            richTextBox4.Text = "Account Name:";
            // 
            // CreateAccountButton
            // 
            CreateAccountButton.BackColor = Color.SteelBlue;
            CreateAccountButton.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            CreateAccountButton.ForeColor = Color.White;
            CreateAccountButton.Location = new Point(33, 668);
            CreateAccountButton.Margin = new Padding(6, 4, 6, 4);
            CreateAccountButton.Name = "CreateAccountButton";
            CreateAccountButton.Size = new Size(626, 119);
            CreateAccountButton.TabIndex = 6;
            CreateAccountButton.Text = "DONE";
            CreateAccountButton.UseVisualStyleBackColor = false;
            CreateAccountButton.Click += CreateAccountButton_Click;
            // 
            // richTextBox5
            // 
            richTextBox5.BackColor = Color.SteelBlue;
            richTextBox5.BorderStyle = BorderStyle.None;
            richTextBox5.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            richTextBox5.ForeColor = SystemColors.GradientInactiveCaption;
            richTextBox5.Location = new Point(176, 186);
            richTextBox5.Margin = new Padding(6, 4, 6, 4);
            richTextBox5.Name = "richTextBox5";
            richTextBox5.Size = new Size(362, 126);
            richTextBox5.TabIndex = 7;
            richTextBox5.Text = "Add New Account";
            // 
            // Logout
            // 
            Logout.Image = Properties.Resources.BackIcon;
            Logout.Location = new Point(559, 41);
            Logout.Margin = new Padding(6, 6, 6, 6);
            Logout.Name = "Logout";
            Logout.Size = new Size(113, 115);
            Logout.SizeMode = PictureBoxSizeMode.StretchImage;
            Logout.TabIndex = 12;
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
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Background;
            pictureBox1.Location = new Point(19, 26);
            pictureBox1.Margin = new Padding(6, 6, 6, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(672, 149);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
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
            navPersonalPage.TabIndex = 21;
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
            navSettingsPage.TabIndex = 20;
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
            navMainPage.TabIndex = 19;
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
            navTransactionsHistoryPage.TabIndex = 18;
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
            navTransactionPage.TabIndex = 17;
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
            pictureBox4.TabIndex = 16;
            pictureBox4.TabStop = false;
            // 
            // AddAccountForm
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
            Controls.Add(richTextBox5);
            Controls.Add(CreateAccountButton);
            Controls.Add(richTextBox4);
            Controls.Add(richTextBox3);
            Controls.Add(AccountNameInput);
            Controls.Add(AccountNoInput);
            Margin = new Padding(6, 4, 6, 4);
            Name = "AddAccountForm";
            Text = "AddAccountForm";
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
        }

        #endregion

        private RichTextBox AccountNoInput;
        private RichTextBox AccountNameInput;
        private RichTextBox richTextBox3;
        private RichTextBox richTextBox4;
        private Button CreateAccountButton;
        private RichTextBox richTextBox5;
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