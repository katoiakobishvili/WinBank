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
            AccountNoInput.Location = new Point(18, 181);
            AccountNoInput.Margin = new Padding(3, 2, 3, 2);
            AccountNoInput.Name = "AccountNoInput";
            AccountNoInput.Size = new Size(337, 40);
            AccountNoInput.TabIndex = 2;
            AccountNoInput.Text = "";
            // 
            // AccountNameInput
            // 
            AccountNameInput.BorderStyle = BorderStyle.None;
            AccountNameInput.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            AccountNameInput.Location = new Point(18, 259);
            AccountNameInput.Margin = new Padding(3, 2, 3, 2);
            AccountNameInput.Name = "AccountNameInput";
            AccountNameInput.Size = new Size(337, 40);
            AccountNameInput.TabIndex = 3;
            AccountNameInput.Text = "";
            // 
            // richTextBox3
            // 
            richTextBox3.BackColor = Color.SteelBlue;
            richTextBox3.BorderStyle = BorderStyle.None;
            richTextBox3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            richTextBox3.ForeColor = SystemColors.Window;
            richTextBox3.Location = new Point(18, 150);
            richTextBox3.Margin = new Padding(3, 2, 3, 2);
            richTextBox3.Name = "richTextBox3";
            richTextBox3.Size = new Size(164, 27);
            richTextBox3.TabIndex = 4;
            richTextBox3.Text = "Account NO:";
            // 
            // richTextBox4
            // 
            richTextBox4.BackColor = Color.SteelBlue;
            richTextBox4.BorderStyle = BorderStyle.None;
            richTextBox4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            richTextBox4.ForeColor = SystemColors.Window;
            richTextBox4.Location = new Point(18, 225);
            richTextBox4.Margin = new Padding(3, 2, 3, 2);
            richTextBox4.Name = "richTextBox4";
            richTextBox4.Size = new Size(178, 30);
            richTextBox4.TabIndex = 5;
            richTextBox4.Text = "Account Name:";
            // 
            // CreateAccountButton
            // 
            CreateAccountButton.BackColor = Color.SteelBlue;
            CreateAccountButton.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            CreateAccountButton.ForeColor = Color.White;
            CreateAccountButton.Location = new Point(18, 313);
            CreateAccountButton.Margin = new Padding(3, 2, 3, 2);
            CreateAccountButton.Name = "CreateAccountButton";
            CreateAccountButton.Size = new Size(337, 56);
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
            richTextBox5.Location = new Point(95, 87);
            richTextBox5.Margin = new Padding(3, 2, 3, 2);
            richTextBox5.Name = "richTextBox5";
            richTextBox5.Size = new Size(195, 36);
            richTextBox5.TabIndex = 7;
            richTextBox5.Text = "Add New Account";
            // 
            // Logout
            // 
            Logout.Image = Properties.Resources.BackIcon;
            Logout.Location = new Point(301, 19);
            Logout.Name = "Logout";
            Logout.Size = new Size(61, 54);
            Logout.SizeMode = PictureBoxSizeMode.StretchImage;
            Logout.TabIndex = 12;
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
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Background;
            pictureBox1.Location = new Point(10, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(362, 70);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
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
            // AddAccountForm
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
            Controls.Add(richTextBox5);
            Controls.Add(CreateAccountButton);
            Controls.Add(richTextBox4);
            Controls.Add(richTextBox3);
            Controls.Add(AccountNameInput);
            Controls.Add(AccountNoInput);
            Margin = new Padding(3, 2, 3, 2);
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