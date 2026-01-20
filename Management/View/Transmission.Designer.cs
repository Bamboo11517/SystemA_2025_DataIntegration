namespace Management
{
    partial class Transmission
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
            gbxHistorySearchCriteria = new GroupBox();
            chkStatusProcessed = new CheckBox();
            lblHistoryPeriodWave = new Label();
            numHistoryPeriodTo = new DateTimePicker();
            numHistoryPeriodFrom = new DateTimePicker();
            chkCategorySend = new CheckBox();
            chkCategoryReceive = new CheckBox();
            chkStatusError = new CheckBox();
            chkStatusRetryWait = new CheckBox();
            lblHistoryStatus = new Label();
            lblHistoryCategory = new Label();
            lblHistoryPeriod = new Label();
            lblHistoryTitle = new Label();
            btnHistoryClear = new Button();
            btnHistorySearch = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            btnHistoryClose = new Button();
            btnHistoryUpdate = new Button();
            gbxHistorySearchCriteria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // gbxHistorySearchCriteria
            // 
            gbxHistorySearchCriteria.Controls.Add(chkStatusProcessed);
            gbxHistorySearchCriteria.Controls.Add(lblHistoryPeriodWave);
            gbxHistorySearchCriteria.Controls.Add(numHistoryPeriodTo);
            gbxHistorySearchCriteria.Controls.Add(numHistoryPeriodFrom);
            gbxHistorySearchCriteria.Controls.Add(chkCategorySend);
            gbxHistorySearchCriteria.Controls.Add(chkCategoryReceive);
            gbxHistorySearchCriteria.Controls.Add(chkStatusError);
            gbxHistorySearchCriteria.Controls.Add(chkStatusRetryWait);
            gbxHistorySearchCriteria.Controls.Add(lblHistoryStatus);
            gbxHistorySearchCriteria.Controls.Add(lblHistoryCategory);
            gbxHistorySearchCriteria.Controls.Add(lblHistoryPeriod);
            gbxHistorySearchCriteria.Font = new Font("Yu Gothic UI", 12F);
            gbxHistorySearchCriteria.Location = new Point(56, 58);
            gbxHistorySearchCriteria.Name = "gbxHistorySearchCriteria";
            gbxHistorySearchCriteria.Size = new Size(509, 213);
            gbxHistorySearchCriteria.TabIndex = 2;
            gbxHistorySearchCriteria.TabStop = false;
            gbxHistorySearchCriteria.Text = "検索条件";
            // 
            // chkStatusProcessed
            // 
            chkStatusProcessed.AutoSize = true;
            chkStatusProcessed.Font = new Font("Yu Gothic UI", 10F);
            chkStatusProcessed.Location = new Point(153, 174);
            chkStatusProcessed.Name = "chkStatusProcessed";
            chkStatusProcessed.Size = new Size(82, 23);
            chkStatusProcessed.TabIndex = 7;
            chkStatusProcessed.Text = "処理済み";
            chkStatusProcessed.UseVisualStyleBackColor = true;
            // 
            // lblHistoryPeriodWave
            // 
            lblHistoryPeriodWave.AutoSize = true;
            lblHistoryPeriodWave.Location = new Point(287, 41);
            lblHistoryPeriodWave.Name = "lblHistoryPeriodWave";
            lblHistoryPeriodWave.Size = new Size(26, 21);
            lblHistoryPeriodWave.TabIndex = 6;
            lblHistoryPeriodWave.Text = "～";
            // 
            // numHistoryPeriodTo
            // 
            numHistoryPeriodTo.CustomFormat = "yyyy/MM";
            numHistoryPeriodTo.Font = new Font("Yu Gothic UI", 9F);
            numHistoryPeriodTo.Format = DateTimePickerFormat.Custom;
            numHistoryPeriodTo.Location = new Point(319, 40);
            numHistoryPeriodTo.Name = "numHistoryPeriodTo";
            numHistoryPeriodTo.ShowUpDown = true;
            numHistoryPeriodTo.Size = new Size(124, 23);
            numHistoryPeriodTo.TabIndex = 5;
            // 
            // numHistoryPeriodFrom
            // 
            numHistoryPeriodFrom.CustomFormat = "yyyy/MM";
            numHistoryPeriodFrom.Font = new Font("Yu Gothic UI", 9F);
            numHistoryPeriodFrom.Format = DateTimePickerFormat.Custom;
            numHistoryPeriodFrom.Location = new Point(153, 40);
            numHistoryPeriodFrom.Name = "numHistoryPeriodFrom";
            numHistoryPeriodFrom.ShowUpDown = true;
            numHistoryPeriodFrom.Size = new Size(124, 23);
            numHistoryPeriodFrom.TabIndex = 5;
            // 
            // chkCategorySend
            // 
            chkCategorySend.AutoSize = true;
            chkCategorySend.Font = new Font("Yu Gothic UI", 10F);
            chkCategorySend.Location = new Point(153, 110);
            chkCategorySend.Name = "chkCategorySend";
            chkCategorySend.Size = new Size(56, 23);
            chkCategorySend.TabIndex = 5;
            chkCategorySend.Text = "送信";
            chkCategorySend.UseVisualStyleBackColor = true;
            // 
            // chkCategoryReceive
            // 
            chkCategoryReceive.AutoSize = true;
            chkCategoryReceive.Font = new Font("Yu Gothic UI", 10F);
            chkCategoryReceive.Location = new Point(247, 110);
            chkCategoryReceive.Name = "chkCategoryReceive";
            chkCategoryReceive.Size = new Size(56, 23);
            chkCategoryReceive.TabIndex = 4;
            chkCategoryReceive.Text = "受信";
            chkCategoryReceive.UseVisualStyleBackColor = true;
            // 
            // chkStatusError
            // 
            chkStatusError.AutoSize = true;
            chkStatusError.Font = new Font("Yu Gothic UI", 10F);
            chkStatusError.Location = new Point(340, 174);
            chkStatusError.Name = "chkStatusError";
            chkStatusError.Size = new Size(56, 23);
            chkStatusError.TabIndex = 3;
            chkStatusError.Text = "異常";
            chkStatusError.UseVisualStyleBackColor = true;
            chkStatusError.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // chkStatusRetryWait
            // 
            chkStatusRetryWait.AutoSize = true;
            chkStatusRetryWait.Font = new Font("Yu Gothic UI", 10F);
            chkStatusRetryWait.Location = new Point(247, 174);
            chkStatusRetryWait.Name = "chkStatusRetryWait";
            chkStatusRetryWait.Size = new Size(80, 23);
            chkStatusRetryWait.TabIndex = 2;
            chkStatusRetryWait.Text = "再送待ち";
            chkStatusRetryWait.UseVisualStyleBackColor = true;
            // 
            // lblHistoryStatus
            // 
            lblHistoryStatus.BackColor = SystemColors.ControlDark;
            lblHistoryStatus.Location = new Point(26, 169);
            lblHistoryStatus.Name = "lblHistoryStatus";
            lblHistoryStatus.Size = new Size(97, 29);
            lblHistoryStatus.TabIndex = 0;
            lblHistoryStatus.Text = "ステータス";
            lblHistoryStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHistoryCategory
            // 
            lblHistoryCategory.BackColor = SystemColors.ControlDark;
            lblHistoryCategory.Location = new Point(26, 105);
            lblHistoryCategory.Name = "lblHistoryCategory";
            lblHistoryCategory.Size = new Size(97, 29);
            lblHistoryCategory.TabIndex = 0;
            lblHistoryCategory.Text = "分類";
            lblHistoryCategory.TextAlign = ContentAlignment.MiddleLeft;
            lblHistoryCategory.Click += label2_Click;
            // 
            // lblHistoryPeriod
            // 
            lblHistoryPeriod.BackColor = SystemColors.ControlDark;
            lblHistoryPeriod.Location = new Point(26, 37);
            lblHistoryPeriod.Name = "lblHistoryPeriod";
            lblHistoryPeriod.Size = new Size(97, 29);
            lblHistoryPeriod.TabIndex = 0;
            lblHistoryPeriod.Text = "期間";
            lblHistoryPeriod.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            lblHistoryTitle.Location = new Point(27, 25);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(90, 21);
            lblHistoryTitle.TabIndex = 3;
            lblHistoryTitle.Text = "送受信履歴";
            lblHistoryTitle.Click += label3_Click;
            // 
            // btnHistoryClear
            // 
            btnHistoryClear.Font = new Font("Yu Gothic UI", 11F);
            btnHistoryClear.Location = new Point(734, 206);
            btnHistoryClear.Name = "btnHistoryClear";
            btnHistoryClear.Size = new Size(103, 65);
            btnHistoryClear.TabIndex = 4;
            btnHistoryClear.Text = "条件クリア";
            btnHistoryClear.UseVisualStyleBackColor = true;
            // 
            // btnHistorySearch
            // 
            btnHistorySearch.Font = new Font("Yu Gothic UI", 11F);
            btnHistorySearch.Location = new Point(606, 206);
            btnHistorySearch.Name = "btnHistorySearch";
            btnHistorySearch.Size = new Size(103, 65);
            btnHistorySearch.TabIndex = 5;
            btnHistorySearch.Text = "検索";
            btnHistorySearch.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dataGridView1.Location = new Point(47, 298);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(776, 304);
            dataGridView1.TabIndex = 6;
            // 
            // Column1
            // 
            Column1.HeaderText = "処理日時";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "分類";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "ファイル名";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "ステータス";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "出力メッセージ";
            Column5.Name = "Column5";
            // 
            // btnHistoryClose
            // 
            btnHistoryClose.Font = new Font("Yu Gothic UI", 11F);
            btnHistoryClose.Location = new Point(734, 622);
            btnHistoryClose.Name = "btnHistoryClose";
            btnHistoryClose.Size = new Size(89, 53);
            btnHistoryClose.TabIndex = 7;
            btnHistoryClose.Text = "閉じる";
            btnHistoryClose.UseVisualStyleBackColor = true;
            // 
            // btnHistoryUpdate
            // 
            btnHistoryUpdate.Font = new Font("Yu Gothic UI", 11F);
            btnHistoryUpdate.Location = new Point(623, 622);
            btnHistoryUpdate.Name = "btnHistoryUpdate";
            btnHistoryUpdate.Size = new Size(89, 53);
            btnHistoryUpdate.TabIndex = 8;
            btnHistoryUpdate.Text = "更新";
            btnHistoryUpdate.UseVisualStyleBackColor = true;
            // 
            // Transmission
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(849, 718);
            Controls.Add(btnHistoryClose);
            Controls.Add(btnHistoryUpdate);
            Controls.Add(dataGridView1);
            Controls.Add(btnHistoryClear);
            Controls.Add(btnHistorySearch);
            Controls.Add(lblHistoryTitle);
            Controls.Add(gbxHistorySearchCriteria);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Transmission";
            Text = "送受信管理";
            gbxHistorySearchCriteria.ResumeLayout(false);
            gbxHistorySearchCriteria.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbxHistorySearchCriteria;
        private Label lblHistoryPeriodWave;
        private DateTimePicker numHistoryPeriodTo;
        private DateTimePicker numHistoryPeriodFrom;
        private CheckBox chkCategorySend;
        private CheckBox chkCategoryReceive;
        private CheckBox chkStatusError;
        private CheckBox chkStatusRetryWait;
        private Label lblHistoryStatus;
        private Label lblHistoryCategory;
        private Label lblHistoryPeriod;
        private CheckBox chkStatusProcessed;
        private Label lblHistoryTitle;
        private Button btnHistoryClear;
        private Button btnHistorySearch;
        private DataGridView dataGridView1;
        private Button btnHistoryClose;
        private Button btnHistoryUpdate;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
    }
}