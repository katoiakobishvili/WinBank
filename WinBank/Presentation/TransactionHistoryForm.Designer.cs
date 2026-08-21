namespace WinBank.Presentation
{
    partial class TransactionsHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel panelReport;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.Label lblMonths;
        private System.Windows.Forms.ComboBox cmbMonths;
        private System.Windows.Forms.Label lblIncomeTitle;
        private System.Windows.Forms.Label lblIncome;
        private System.Windows.Forms.Label lblExpenseTitle;
        private System.Windows.Forms.Label lblExpense;
        private System.Windows.Forms.Label lblLastTransactions;
        private System.Windows.Forms.Label lblSortBy;
        private System.Windows.Forms.ComboBox cmbSortBy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblSubtitle = new Label();
            panelReport = new Panel();
            lblReport = new Label();
            lblMonths = new Label();
            cmbMonths = new ComboBox();
            lblIncomeTitle = new Label();
            lblIncome = new Label();
            lblExpenseTitle = new Label();
            lblExpense = new Label();
            lblLastTransactions = new Label();
            lblSortBy = new Label();
            cmbSortBy = new ComboBox();
            Logout = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            navPersonalPage = new PictureBox();
            navSettingsPage = new PictureBox();
            navMainPage = new PictureBox();
            navTransactionsHistoryPage = new PictureBox();
            navTransactionPage = new PictureBox();
            pictureBox4 = new PictureBox();
            panelReport.SuspendLayout();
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
            lblSubtitle.Font = new Font("Arial Black", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblSubtitle.ForeColor = SystemColors.Window;
            lblSubtitle.Location = new Point(68, 178);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(564, 54);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "TRANSACTIONS HISTORY";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // panelReport
            // 
            panelReport.BackColor = Color.LightSteelBlue;
            panelReport.BorderStyle = BorderStyle.FixedSingle;
            panelReport.Controls.Add(lblLastTransactions);
            panelReport.Controls.Add(lblExpense);
            panelReport.Controls.Add(lblExpenseTitle);
            panelReport.Controls.Add(lblIncome);
            panelReport.Controls.Add(lblIncomeTitle);
            panelReport.Location = new Point(53, 419);
            panelReport.Name = "panelReport";
            panelReport.Size = new Size(592, 241);
            panelReport.TabIndex = 2;
            panelReport.Paint += panelReport_Paint;
            // 
            // lblReport
            // 
            lblReport.AutoSize = true;
            lblReport.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblReport.ForeColor = SystemColors.Window;
            lblReport.Location = new Point(162, 248);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(362, 45);
            lblReport.TabIndex = 0;
            lblReport.Text = "Report for last months";
            // 
            // lblMonths
            // 
            lblMonths.AutoSize = true;
            lblMonths.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblMonths.ForeColor = SystemColors.Window;
            lblMonths.Location = new Point(46, 337);
            lblMonths.Name = "lblMonths";
            lblMonths.Size = new Size(142, 45);
            lblMonths.TabIndex = 1;
            lblMonths.Text = "months:";
            // 
            // cmbMonths
            // 
            cmbMonths.BackColor = Color.AliceBlue;
            cmbMonths.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMonths.FormattingEnabled = true;
            cmbMonths.Items.AddRange(new object[] { "1", "3", "6", "12" });
            cmbMonths.Location = new Point(209, 334);
            cmbMonths.Name = "cmbMonths";
            cmbMonths.Size = new Size(284, 53);
            cmbMonths.TabIndex = 2;
            // 
            // lblIncomeTitle
            // 
            lblIncomeTitle.AutoSize = true;
            lblIncomeTitle.Font = new Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblIncomeTitle.ForeColor = Color.Green;
            lblIncomeTitle.Location = new Point(63, 72);
            lblIncomeTitle.Name = "lblIncomeTitle";
            lblIncomeTitle.Size = new Size(112, 32);
            lblIncomeTitle.TabIndex = 3;
            lblIncomeTitle.Text = "Income";
            // 
            // lblIncome
            // 
            lblIncome.AutoSize = true;
            lblIncome.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblIncome.Location = new Point(63, 126);
            lblIncome.Name = "lblIncome";
            lblIncome.Size = new Size(151, 36);
            lblIncome.TabIndex = 4;
            lblIncome.Text = "0.00 GEL";
            // 
            // lblExpenseTitle
            // 
            lblExpenseTitle.AutoSize = true;
            lblExpenseTitle.Font = new Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblExpenseTitle.ForeColor = Color.Red;
            lblExpenseTitle.Location = new Point(305, 72);
            lblExpenseTitle.Name = "lblExpenseTitle";
            lblExpenseTitle.Size = new Size(126, 32);
            lblExpenseTitle.TabIndex = 5;
            lblExpenseTitle.Text = "Expense";
            // 
            // lblExpense
            // 
            lblExpense.AutoSize = true;
            lblExpense.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblExpense.Location = new Point(305, 126);
            lblExpense.Name = "lblExpense";
            lblExpense.Size = new Size(151, 36);
            lblExpense.TabIndex = 6;
            lblExpense.Text = "0.00 GEL";
            // 
            // lblLastTransactions
            // 
            lblLastTransactions.AutoSize = true;
            lblLastTransactions.Font = new Font("Arial", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblLastTransactions.ForeColor = SystemColors.Window;
            lblLastTransactions.Location = new Point(136, 12);
            lblLastTransactions.Name = "lblLastTransactions";
            lblLastTransactions.Size = new Size(264, 35);
            lblLastTransactions.TabIndex = 3;
            lblLastTransactions.Text = "Last transactions";
            lblLastTransactions.Click += lblLastTransactions_Click;
            // 
            // lblSortBy
            // 
            lblSortBy.AutoSize = true;
            lblSortBy.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblSortBy.ForeColor = SystemColors.Window;
            lblSortBy.Location = new Point(46, 701);
            lblSortBy.Name = "lblSortBy";
            lblSortBy.Size = new Size(127, 45);
            lblSortBy.TabIndex = 4;
            lblSortBy.Text = "Sort By";
            // 
            // cmbSortBy
            // 
            cmbSortBy.BackColor = SystemColors.ActiveCaption;
            cmbSortBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSortBy.FormattingEnabled = true;
            cmbSortBy.Location = new Point(190, 695);
            cmbSortBy.Name = "cmbSortBy";
            cmbSortBy.Size = new Size(303, 53);
            cmbSortBy.TabIndex = 5;
            cmbSortBy.SelectedIndexChanged += cmbSortBy_SelectedIndexChanged;
            // 
            // Logout
            // 
            Logout.Image = Properties.Resources.BackIcon;
            Logout.Location = new Point(559, 41);
            Logout.Name = "Logout";
            Logout.Size = new Size(113, 115);
            Logout.SizeMode = PictureBoxSizeMode.StretchImage;
            Logout.TabIndex = 25;
            Logout.TabStop = false;
            Logout.Click += nav_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.LogoIcon;
            pictureBox2.Location = new Point(33, 41);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(119, 115);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 24;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Background;
            pictureBox1.Location = new Point(22, 26);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(672, 149);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 23;
            pictureBox1.TabStop = false;
            // 
            // navPersonalPage
            // 
            navPersonalPage.Image = Properties.Resources.PersonalPageIcon;
            navPersonalPage.Location = new Point(591, 1054);
            navPersonalPage.Name = "navPersonalPage";
            navPersonalPage.Size = new Size(104, 117);
            navPersonalPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navPersonalPage.TabIndex = 31;
            navPersonalPage.TabStop = false;
            navPersonalPage.Click += nav_Click;
            // 
            // navSettingsPage
            // 
            navSettingsPage.Image = Properties.Resources.SettingsPageIcon;
            navSettingsPage.Location = new Point(446, 1054);
            navSettingsPage.Name = "navSettingsPage";
            navSettingsPage.Size = new Size(104, 117);
            navSettingsPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navSettingsPage.TabIndex = 30;
            navSettingsPage.TabStop = false;
            navSettingsPage.Click += nav_Click;
            // 
            // navMainPage
            // 
            navMainPage.Image = Properties.Resources.MainPageIcon;
            navMainPage.Location = new Point(301, 1054);
            navMainPage.Name = "navMainPage";
            navMainPage.Size = new Size(104, 117);
            navMainPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navMainPage.TabIndex = 29;
            navMainPage.TabStop = false;
            navMainPage.Click += nav_Click;
            // 
            // navTransactionsHistoryPage
            // 
            navTransactionsHistoryPage.Image = Properties.Resources.TransactionsHistoryPageIcon;
            navTransactionsHistoryPage.Location = new Point(162, 1054);
            navTransactionsHistoryPage.Name = "navTransactionsHistoryPage";
            navTransactionsHistoryPage.Size = new Size(104, 117);
            navTransactionsHistoryPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionsHistoryPage.TabIndex = 28;
            navTransactionsHistoryPage.TabStop = false;
            navTransactionsHistoryPage.Click += nav_Click;
            // 
            // navTransactionPage
            // 
            navTransactionPage.Image = Properties.Resources.TransactionPageIcon;
            navTransactionPage.Location = new Point(22, 1054);
            navTransactionPage.Name = "navTransactionPage";
            navTransactionPage.Size = new Size(104, 117);
            navTransactionPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionPage.TabIndex = 27;
            navTransactionPage.TabStop = false;
            navTransactionPage.Click += nav_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Background;
            pictureBox4.Location = new Point(-2, 1022);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(713, 177);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 26;
            pictureBox4.TabStop = false;
            // 
            // TransactionsHistoryForm
            // 
            BackColor = Color.SteelBlue;
            ClientSize = new Size(713, 1197);
            Controls.Add(cmbMonths);
            Controls.Add(cmbSortBy);
            Controls.Add(lblReport);
            Controls.Add(pictureBox2);
            Controls.Add(lblMonths);
            Controls.Add(navPersonalPage);
            Controls.Add(navSettingsPage);
            Controls.Add(navMainPage);
            Controls.Add(navTransactionsHistoryPage);
            Controls.Add(navTransactionPage);
            Controls.Add(pictureBox4);
            Controls.Add(Logout);
            Controls.Add(pictureBox1);
            Controls.Add(lblSortBy);
            Controls.Add(panelReport);
            Controls.Add(lblSubtitle);
            Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "TransactionsHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WinBank - Transactions History";
            panelReport.ResumeLayout(false);
            panelReport.PerformLayout();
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