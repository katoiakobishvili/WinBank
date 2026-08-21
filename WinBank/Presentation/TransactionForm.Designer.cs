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
            SubtitleLabel.Size = new Size(284, 43);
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
            FromLabel.Size = new Size(84, 35);
            FromLabel.TabIndex = 2;
            FromLabel.Text = "From";
            // 
            // ToLabel
            // 
            ToLabel.AutoSize = true;
            ToLabel.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            ToLabel.ForeColor = SystemColors.Window;
            ToLabel.Location = new Point(83, 211);
            ToLabel.Name = "ToLabel";
            ToLabel.Size = new Size(66, 45);
            ToLabel.TabIndex = 4;
            ToLabel.Text = "To:";
            // 
            // ToTextBox
            // 
            ToTextBox.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            ToTextBox.Location = new Point(90, 273);
            ToTextBox.Name = "ToTextBox";
            ToTextBox.PlaceholderText = "Enter recipient's account number";
            ToTextBox.Size = new Size(362, 38);
            ToTextBox.TabIndex = 5;
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            AmountLabel.ForeColor = SystemColors.Window;
            AmountLabel.Location = new Point(83, 367);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(141, 45);
            AmountLabel.TabIndex = 6;
            AmountLabel.Text = "Amount";
            AmountLabel.Click += AmountLabel_Click;
            // 
            // AmountTextBox
            // 
            AmountTextBox.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            AmountTextBox.Location = new Point(90, 433);
            AmountTextBox.Name = "AmountTextBox";
            AmountTextBox.PlaceholderText = "0.00";
            AmountTextBox.Size = new Size(362, 38);
            AmountTextBox.TabIndex = 7;
            // 
            // ValTextBox
            // 
            ValTextBox.BackColor = SystemColors.Control;
            ValTextBox.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            ValTextBox.Location = new Point(471, 433);
            ValTextBox.Name = "ValTextBox";
            ValTextBox.ReadOnly = true;
            ValTextBox.Size = new Size(62, 38);
            ValTextBox.TabIndex = 9;
            ValTextBox.Text = "GEL";
            // 
            // CommentLabel
            // 
            CommentLabel.AutoSize = true;
            CommentLabel.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            CommentLabel.ForeColor = SystemColors.Window;
            CommentLabel.Location = new Point(83, 511);
            CommentLabel.Name = "CommentLabel";
            CommentLabel.Size = new Size(168, 45);
            CommentLabel.TabIndex = 10;
            CommentLabel.Text = "Comment";
            // 
            // CommentTextBox
            // 
            CommentTextBox.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            CommentTextBox.Location = new Point(90, 601);
            CommentTextBox.Name = "CommentTextBox";
            CommentTextBox.PlaceholderText = "Optional message";
            CommentTextBox.Size = new Size(362, 38);
            CommentTextBox.TabIndex = 11;
            // 
            // TransferButton
            // 
            TransferButton.BackColor = Color.SteelBlue;
            TransferButton.Cursor = Cursors.Hand;
            TransferButton.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point);
            TransferButton.ForeColor = Color.White;
            TransferButton.Location = new Point(162, 743);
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
            Logout.Location = new Point(559, 41);
            Logout.Name = "Logout";
            Logout.Size = new Size(113, 115);
            Logout.SizeMode = PictureBoxSizeMode.StretchImage;
            Logout.TabIndex = 22;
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
            pictureBox2.TabIndex = 21;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Background;
            pictureBox1.Location = new Point(22, 26);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(672, 149);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // navPersonalPage
            // 
            navPersonalPage.Image = Properties.Resources.PersonalPageIcon;
            navPersonalPage.Location = new Point(591, 1054);
            navPersonalPage.Name = "navPersonalPage";
            navPersonalPage.Size = new Size(104, 117);
            navPersonalPage.SizeMode = PictureBoxSizeMode.StretchImage;
            navPersonalPage.TabIndex = 28;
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
            navSettingsPage.TabIndex = 27;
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
            navMainPage.TabIndex = 26;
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
            navTransactionsHistoryPage.TabIndex = 25;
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
            navTransactionPage.TabIndex = 24;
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
            pictureBox4.TabIndex = 23;
            pictureBox4.TabStop = false;
            // 
            // TransactionForm
            // 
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
            Controls.Add(SubtitleLabel);
            Controls.Add(FromLabel);
            Controls.Add(ToLabel);
            Controls.Add(ToTextBox);
            Controls.Add(AmountLabel);
            Controls.Add(AmountTextBox);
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
    }
}