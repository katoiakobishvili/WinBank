namespace WinBank.Presentation
{
    partial class TransactionForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label SubtitleLabel;
        private Label FromLabel;
        private Label ToLabel;
        public TextBox ToTextBox;
        private Label AmountLabel;
        public TextBox AmountTextBox;
        private Label ValLabel;
        public TextBox ValTextBox;
        private Label CommentLabel;
        public TextBox CommentTextBox;
        private Button TransferButton;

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
            SubtitleLabel = new Label();
            FromLabel = new Label();
            ToLabel = new Label();
            ToTextBox = new TextBox();
            AmountLabel = new Label();
            AmountTextBox = new TextBox();
            ValLabel = new Label();
            ValTextBox = new TextBox();
            CommentLabel = new Label();
            CommentTextBox = new TextBox();
            TransferButton = new Button();
            Logout = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            navPersonalPage = new PictureBox();
            navSettingsPage = new PictureBox();
            navMainPage = new PictureBox();
            navTransactionsHistoryPage = new PictureBox();
            navTransactionPage = new PictureBox();
            pictureBox4 = new PictureBox();
            AccountsComboBox = new ComboBox();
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
            // SubtitleLabel
            // 
            SubtitleLabel.AutoSize = true;
            SubtitleLabel.Font = new Font("Arial", 14F, FontStyle.Regular, GraphicsUnit.Point);
            SubtitleLabel.ForeColor = SystemColors.Window;
            SubtitleLabel.Location = new Point(117, 85);
            SubtitleLabel.Name = "SubtitleLabel";
            SubtitleLabel.Size = new Size(142, 22);
            SubtitleLabel.TabIndex = 1;
            SubtitleLabel.Text = "Transfer money";
            // 
            // FromLabel
            // 
            FromLabel.AutoSize = true;
            FromLabel.Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FromLabel.ForeColor = SystemColors.Window;
            FromLabel.Location = new Point(12, 119);
            FromLabel.Name = "FromLabel";
            FromLabel.Size = new Size(43, 17);
            FromLabel.TabIndex = 2;
            FromLabel.Text = "From";
            // 
            // ToLabel
            // 
            ToLabel.AutoSize = true;
            ToLabel.Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            ToLabel.ForeColor = SystemColors.Window;
            ToLabel.Location = new Point(12, 167);
            ToLabel.Name = "ToLabel";
            ToLabel.Size = new Size(23, 17);
            ToLabel.TabIndex = 4;
            ToLabel.Text = "To";
            // 
            // ToTextBox
            // 
            ToTextBox.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            ToTextBox.Location = new Point(12, 187);
            ToTextBox.Name = "ToTextBox";
            ToTextBox.PlaceholderText = "Enter recipient's account number";
            ToTextBox.Size = new Size(362, 23);
            ToTextBox.TabIndex = 5;
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            AmountLabel.ForeColor = SystemColors.Window;
            AmountLabel.Location = new Point(12, 231);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(58, 17);
            AmountLabel.TabIndex = 6;
            AmountLabel.Text = "Amount";
            // 
            // AmountTextBox
            // 
            AmountTextBox.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            AmountTextBox.Location = new Point(12, 251);
            AmountTextBox.Name = "AmountTextBox";
            AmountTextBox.PlaceholderText = "0.00";
            AmountTextBox.Size = new Size(362, 23);
            AmountTextBox.TabIndex = 7;
            // 
            // ValLabel
            // 
            ValLabel.AutoSize = true;
            ValLabel.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            ValLabel.ForeColor = SystemColors.Window;
            ValLabel.Location = new Point(400, 240);
            ValLabel.Name = "ValLabel";
            ValLabel.Size = new Size(32, 16);
            ValLabel.TabIndex = 8;
            ValLabel.Text = "VAL";
            // 
            // ValTextBox
            // 
            ValTextBox.BackColor = SystemColors.Control;
            ValTextBox.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            ValTextBox.Location = new Point(400, 266);
            ValTextBox.Name = "ValTextBox";
            ValTextBox.ReadOnly = true;
            ValTextBox.Size = new Size(50, 23);
            ValTextBox.TabIndex = 9;
            ValTextBox.Text = "GEL";
            // 
            // CommentLabel
            // 
            CommentLabel.AutoSize = true;
            CommentLabel.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            CommentLabel.ForeColor = SystemColors.Window;
            CommentLabel.Location = new Point(12, 277);
            CommentLabel.Name = "CommentLabel";
            CommentLabel.Size = new Size(67, 16);
            CommentLabel.TabIndex = 10;
            CommentLabel.Text = "Comment";
            // 
            // CommentTextBox
            // 
            CommentTextBox.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            CommentTextBox.Location = new Point(12, 296);
            CommentTextBox.Name = "CommentTextBox";
            CommentTextBox.PlaceholderText = "Optional message";
            CommentTextBox.Size = new Size(362, 23);
            CommentTextBox.TabIndex = 11;
            // 
            // TransferButton
            // 
            TransferButton.BackColor = Color.SteelBlue;
            TransferButton.Cursor = Cursors.Hand;
            TransferButton.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point);
            TransferButton.ForeColor = Color.White;
            TransferButton.Location = new Point(12, 338);
            TransferButton.Name = "TransferButton";
            TransferButton.Size = new Size(362, 47);
            TransferButton.TabIndex = 12;
            TransferButton.Text = "Transfer";
            TransferButton.UseVisualStyleBackColor = false;
            TransferButton.Click += TransferButton_Click;
            // 
            // Logout
            // 
            Logout.Image = Properties.Resources.BackIcon;
            Logout.Location = new Point(303, 19);
            Logout.Name = "Logout";
            Logout.Size = new Size(61, 54);
            Logout.SizeMode = PictureBoxSizeMode.StretchImage;
            Logout.TabIndex = 22;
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
            pictureBox2.TabIndex = 21;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Background;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(362, 70);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // navPersonalPage
            // 
            navPersonalPage.Image = Properties.Resources.PersonalPageIcon;
            navPersonalPage.Location = new Point(319, 494);
            navPersonalPage.Name = "navPersonalPage";
            navPersonalPage.Size = new Size(56, 55);
            navPersonalPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navPersonalPage.TabIndex = 28;
            navPersonalPage.TabStop = false;
            navPersonalPage.Click += nav_Click;
            // 
            // navSettingsPage
            // 
            navSettingsPage.Image = Properties.Resources.SettingsPageIcon;
            navSettingsPage.Location = new Point(241, 494);
            navSettingsPage.Name = "navSettingsPage";
            navSettingsPage.Size = new Size(56, 55);
            navSettingsPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navSettingsPage.TabIndex = 27;
            navSettingsPage.TabStop = false;
            navSettingsPage.Click += nav_Click;
            // 
            // navMainPage
            // 
            navMainPage.Image = Properties.Resources.MainPageIcon;
            navMainPage.Location = new Point(163, 494);
            navMainPage.Name = "navMainPage";
            navMainPage.Size = new Size(56, 55);
            navMainPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navMainPage.TabIndex = 26;
            navMainPage.TabStop = false;
            navMainPage.Click += nav_Click;
            // 
            // navTransactionsHistoryPage
            // 
            navTransactionsHistoryPage.Image = Properties.Resources.TransactionsHistoryPageIcon;
            navTransactionsHistoryPage.Location = new Point(88, 494);
            navTransactionsHistoryPage.Name = "navTransactionsHistoryPage";
            navTransactionsHistoryPage.Size = new Size(56, 55);
            navTransactionsHistoryPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionsHistoryPage.TabIndex = 25;
            navTransactionsHistoryPage.TabStop = false;
            navTransactionsHistoryPage.Click += nav_Click;
            // 
            // navTransactionPage
            // 
            navTransactionPage.Image = Properties.Resources.TransactionPageIcon;
            navTransactionPage.Location = new Point(13, 494);
            navTransactionPage.Name = "navTransactionPage";
            navTransactionPage.Size = new Size(56, 55);
            navTransactionPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navTransactionPage.TabIndex = 24;
            navTransactionPage.TabStop = false;
            navTransactionPage.Click += nav_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Background;
            pictureBox4.Location = new Point(0, 479);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(384, 83);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 23;
            pictureBox4.TabStop = false;
            // 
            // AccountsComboBox
            // 
            AccountsComboBox.FormattingEnabled = true;
            AccountsComboBox.Location = new Point(12, 142);
            AccountsComboBox.Name = "AccountsComboBox";
            AccountsComboBox.Size = new Size(360, 23);
            AccountsComboBox.TabIndex = 29;
            // 
            // TransactionForm
            // 
            BackColor = Color.SteelBlue;
            ClientSize = new Size(384, 561);
            Controls.Add(AccountsComboBox);
            Controls.Add(navPersonalPage);
            Controls.Add(navSettingsPage);
            Controls.Add(navMainPage);
            Controls.Add(navTransactionsHistoryPage);
            Controls.Add(navTransactionPage);
            Controls.Add(pictureBox4);
            Controls.Add(Logout);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(SubtitleLabel);
            Controls.Add(FromLabel);
            Controls.Add(ToLabel);
            Controls.Add(ToTextBox);
            Controls.Add(AmountLabel);
            Controls.Add(AmountTextBox);
            Controls.Add(ValLabel);
            Controls.Add(ValTextBox);
            Controls.Add(CommentLabel);
            Controls.Add(CommentTextBox);
            Controls.Add(TransferButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "TransactionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WinBank - Transaction";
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
        private ComboBox AccountsComboBox;
    }
}