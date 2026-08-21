using System.Diagnostics;

namespace WinBank.Presentation
{
    partial class MainPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ProfileIcon = new PictureBox();
            SettingsIcon = new PictureBox();
            HomeIcon = new PictureBox();
            HistoryIcon = new PictureBox();
            TrsansactionIcon = new PictureBox();
            AddAccountButton = new Button();
            MainSection = new FlowLayoutPanel();
            Balance = new GroupBox();
            BalanceValueLabel = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            Logout = new PictureBox();
            pictureBox4 = new PictureBox();
            navTransactionPage = new PictureBox();
            navTransactionsHistoryPage = new PictureBox();
            navMainPage = new PictureBox();
            navSettingsPage = new PictureBox();
            navPersonalPage = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)ProfileIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SettingsIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HomeIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HistoryIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TrsansactionIcon).BeginInit();
            Balance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Logout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navTransactionPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navTransactionsHistoryPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navMainPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navSettingsPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navPersonalPage).BeginInit();
            SuspendLayout();
            // 
            // ProfileIcon
            // 
            ProfileIcon.BackColor = Color.FromArgb(224, 224, 224);
            ProfileIcon.BorderStyle = BorderStyle.FixedSingle;
            ProfileIcon.Cursor = Cursors.Hand;
            ProfileIcon.Location = new Point(389, 1);
            ProfileIcon.Margin = new Padding(4);
            ProfileIcon.Name = "ProfileIcon";
            ProfileIcon.Size = new Size(86, 77);
            ProfileIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            ProfileIcon.TabIndex = 6;
            ProfileIcon.TabStop = false;
            // 
            // SettingsIcon
            // 
            SettingsIcon.BackColor = Color.FromArgb(224, 224, 224);
            SettingsIcon.Cursor = Cursors.Hand;
            SettingsIcon.Location = new Point(299, 0);
            SettingsIcon.Margin = new Padding(4);
            SettingsIcon.Name = "SettingsIcon";
            SettingsIcon.Size = new Size(82, 78);
            SettingsIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            SettingsIcon.TabIndex = 5;
            SettingsIcon.TabStop = false;
            // 
            // HomeIcon
            // 
            HomeIcon.BackColor = Color.FromArgb(224, 224, 224);
            HomeIcon.Cursor = Cursors.Hand;
            HomeIcon.Location = new Point(211, 1);
            HomeIcon.Margin = new Padding(4);
            HomeIcon.Name = "HomeIcon";
            HomeIcon.Size = new Size(80, 78);
            HomeIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            HomeIcon.TabIndex = 4;
            HomeIcon.TabStop = false;
            // 
            // HistoryIcon
            // 
            HistoryIcon.BackColor = Color.FromArgb(224, 224, 224);
            HistoryIcon.Cursor = Cursors.Hand;
            HistoryIcon.Location = new Point(112, 0);
            HistoryIcon.Margin = new Padding(4);
            HistoryIcon.Name = "HistoryIcon";
            HistoryIcon.Size = new Size(91, 78);
            HistoryIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            HistoryIcon.TabIndex = 3;
            HistoryIcon.TabStop = false;
            // 
            // TrsansactionIcon
            // 
            TrsansactionIcon.BackColor = Color.FromArgb(224, 224, 224);
            TrsansactionIcon.Cursor = Cursors.Hand;
            TrsansactionIcon.Location = new Point(12, 1);
            TrsansactionIcon.Margin = new Padding(4);
            TrsansactionIcon.Name = "TrsansactionIcon";
            TrsansactionIcon.Size = new Size(92, 78);
            TrsansactionIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            TrsansactionIcon.TabIndex = 0;
            TrsansactionIcon.TabStop = false;
            // 
            // AddAccountButton
            // 
            AddAccountButton.BackColor = Color.SteelBlue;
            AddAccountButton.Font = new Font("Segoe UI Historic", 13.875F, FontStyle.Bold, GraphicsUnit.Point);
            AddAccountButton.ForeColor = SystemColors.ButtonHighlight;
            AddAccountButton.Location = new Point(422, 870);
            AddAccountButton.Margin = new Padding(6, 4, 6, 4);
            AddAccountButton.Name = "AddAccountButton";
            AddAccountButton.Size = new Size(269, 87);
            AddAccountButton.TabIndex = 4;
            AddAccountButton.Text = "Add Account";
            AddAccountButton.UseVisualStyleBackColor = false;
            AddAccountButton.Click += AddAccountButton_Click;
            // 
            // MainSection
            // 
            MainSection.AutoScroll = true;
            MainSection.BackColor = Color.LightSteelBlue;
            MainSection.FlowDirection = FlowDirection.TopDown;
            MainSection.Location = new Point(19, 273);
            MainSection.Margin = new Padding(6, 4, 6, 4);
            MainSection.Name = "MainSection";
            MainSection.Size = new Size(672, 570);
            MainSection.TabIndex = 5;
            MainSection.WrapContents = false;
            // 
            // Balance
            // 
            Balance.BackColor = Color.SteelBlue;
            Balance.Controls.Add(BalanceValueLabel);
            Balance.Font = new Font("Segoe UI Historic", 13.875F, FontStyle.Bold, GraphicsUnit.Point);
            Balance.ForeColor = SystemColors.ButtonFace;
            Balance.Location = new Point(19, 171);
            Balance.Margin = new Padding(6, 4, 6, 4);
            Balance.Name = "Balance";
            Balance.Padding = new Padding(6, 4, 6, 4);
            Balance.Size = new Size(672, 94);
            Balance.TabIndex = 6;
            Balance.TabStop = false;
            Balance.Text = "Balance:";
            // 
            // BalanceValueLabel
            // 
            BalanceValueLabel.AutoSize = true;
            BalanceValueLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            BalanceValueLabel.ForeColor = Color.White;
            BalanceValueLabel.Location = new Point(15, 23);
            BalanceValueLabel.Margin = new Padding(6, 0, 6, 0);
            BalanceValueLabel.Name = "BalanceValueLabel";
            BalanceValueLabel.Size = new Size(0, 37);
            BalanceValueLabel.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Background;
            pictureBox1.Location = new Point(19, 11);
            pictureBox1.Margin = new Padding(6, 6, 6, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(672, 149);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.LogoIcon;
            pictureBox2.Location = new Point(33, 26);
            pictureBox2.Margin = new Padding(6, 6, 6, 6);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(119, 115);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // Logout
            // 
            Logout.Image = Properties.Resources.BackIcon;
            Logout.Location = new Point(559, 26);
            Logout.Margin = new Padding(6, 6, 6, 6);
            Logout.Name = "Logout";
            Logout.Size = new Size(113, 115);
            Logout.SizeMode = PictureBoxSizeMode.StretchImage;
            Logout.TabIndex = 9;
            Logout.TabStop = false;
            Logout.Click += nav_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Background;
            pictureBox4.Location = new Point(-2, 1022);
            pictureBox4.Margin = new Padding(6, 6, 6, 6);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(713, 177);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 10;
            pictureBox4.TabStop = false;
            // 
            // navTransactionPage
            // 
            navTransactionPage.Image = Properties.Resources.TransactionPageIcon;
            navTransactionPage.Location = new Point(22, 1054);
            navTransactionPage.Margin = new Padding(6, 6, 6, 6);
            navTransactionPage.Name = "navTransactionPage";
            navTransactionPage.Size = new Size(104, 117);
            navTransactionPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionPage.TabIndex = 11;
            navTransactionPage.TabStop = false;
            navTransactionPage.Click += nav_Click;
            // 
            // navTransactionsHistoryPage
            // 
            navTransactionsHistoryPage.Image = Properties.Resources.TransactionsHistoryPageIcon;
            navTransactionsHistoryPage.Location = new Point(162, 1054);
            navTransactionsHistoryPage.Margin = new Padding(6, 6, 6, 6);
            navTransactionsHistoryPage.Name = "navTransactionsHistoryPage";
            navTransactionsHistoryPage.Size = new Size(104, 117);
            navTransactionsHistoryPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionsHistoryPage.TabIndex = 12;
            navTransactionsHistoryPage.TabStop = false;
            navTransactionsHistoryPage.Click += nav_Click;
            // 
            // navMainPage
            // 
            navMainPage.Image = Properties.Resources.MainPageIcon;
            navMainPage.Location = new Point(301, 1054);
            navMainPage.Margin = new Padding(6, 6, 6, 6);
            navMainPage.Name = "navMainPage";
            navMainPage.Size = new Size(104, 117);
            navMainPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navMainPage.TabIndex = 13;
            navMainPage.TabStop = false;
            navMainPage.Click += nav_Click;
            // 
            // navSettingsPage
            // 
            navSettingsPage.Image = Properties.Resources.SettingsPageIcon;
            navSettingsPage.Location = new Point(446, 1054);
            navSettingsPage.Margin = new Padding(6, 6, 6, 6);
            navSettingsPage.Name = "navSettingsPage";
            navSettingsPage.Size = new Size(104, 117);
            navSettingsPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navSettingsPage.TabIndex = 14;
            navSettingsPage.TabStop = false;
            navSettingsPage.Click += nav_Click;
            // 
            // navPersonalPage
            // 
            navPersonalPage.Image = Properties.Resources.PersonalPageIcon;
            navPersonalPage.Location = new Point(591, 1054);
            navPersonalPage.Margin = new Padding(6, 6, 6, 6);
            navPersonalPage.Name = "navPersonalPage";
            navPersonalPage.Size = new Size(104, 117);
            navPersonalPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navPersonalPage.TabIndex = 15;
            navPersonalPage.TabStop = false;
            navPersonalPage.Click += nav_Click;
            // 
            // MainPage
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
            Controls.Add(Balance);
            Controls.Add(MainSection);
            Controls.Add(AddAccountButton);
            Margin = new Padding(6, 4, 6, 4);
            Name = "MainPage";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)ProfileIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)SettingsIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)HomeIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)HistoryIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)TrsansactionIcon).EndInit();
            Balance.ResumeLayout(false);
            Balance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)Logout).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)navTransactionPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)navTransactionsHistoryPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)navMainPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)navSettingsPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)navPersonalPage).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox TrsansactionIcon;
        private PictureBox HistoryIcon;
        private PictureBox ProfileIcon;
        private PictureBox SettingsIcon;
        private PictureBox HomeIcon;
        private Button AddAccountButton;
        private FlowLayoutPanel MainSection;
        private GroupBox Balance;
        private Label BalanceValueLabel;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox Logout;
        private PictureBox pictureBox4;
        private PictureBox navTransactionPage;
        private PictureBox navTransactionsHistoryPage;
        private PictureBox navMainPage;
        private PictureBox navSettingsPage;
        private PictureBox navPersonalPage;
    }
}
