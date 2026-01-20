namespace Management
{
    partial class SalesData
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
            lblSalseManagement = new Label();
            gbxSalesSearchCriteria = new GroupBox();
            lblSalesPeriodWave = new Label();
            numSalesPeriodTo = new DateTimePicker();
            numSalesPeriodFrom = new DateTimePicker();
            chkSalesCategoryDaily = new CheckBox();
            chkSalesCategoryOther = new CheckBox();
            chkSalesCategoryEquipment = new CheckBox();
            chkSalesCategoryFood = new CheckBox();
            txtSalesProductName = new TextBox();
            txtSalesProductId = new TextBox();
            lblSalesProductName = new Label();
            lblSalesProductId = new Label();
            lblSalesCategory = new Label();
            lblSalesPeriod = new Label();
            btnSalesSearch = new Button();
            btnSalesClear = new Button();
            BtnSendData = new Button();
            btnSalesUpdate = new Button();
            btnSalesClose = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            gbxSalesSearchCriteria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblSalseManagement
            // 
            lblSalseManagement.AutoSize = true;
            lblSalseManagement.Font = new Font("Yu Gothic UI", 12F);
            lblSalseManagement.Location = new Point(23, 25);
            lblSalseManagement.Name = "lblSalseManagement";
            lblSalseManagement.Size = new Size(74, 21);
            lblSalseManagement.TabIndex = 0;
            lblSalseManagement.Text = "売上管理";
            // 
            // gbxSalesSearchCriteria
            // 
            gbxSalesSearchCriteria.Controls.Add(lblSalesPeriodWave);
            gbxSalesSearchCriteria.Controls.Add(numSalesPeriodTo);
            gbxSalesSearchCriteria.Controls.Add(numSalesPeriodFrom);
            gbxSalesSearchCriteria.Controls.Add(chkSalesCategoryDaily);
            gbxSalesSearchCriteria.Controls.Add(chkSalesCategoryOther);
            gbxSalesSearchCriteria.Controls.Add(chkSalesCategoryEquipment);
            gbxSalesSearchCriteria.Controls.Add(chkSalesCategoryFood);
            gbxSalesSearchCriteria.Controls.Add(txtSalesProductName);
            gbxSalesSearchCriteria.Controls.Add(txtSalesProductId);
            gbxSalesSearchCriteria.Controls.Add(lblSalesProductName);
            gbxSalesSearchCriteria.Controls.Add(lblSalesProductId);
            gbxSalesSearchCriteria.Controls.Add(lblSalesCategory);
            gbxSalesSearchCriteria.Controls.Add(lblSalesPeriod);
            gbxSalesSearchCriteria.Font = new Font("Yu Gothic UI", 12F);
            gbxSalesSearchCriteria.Location = new Point(42, 74);
            gbxSalesSearchCriteria.Name = "gbxSalesSearchCriteria";
            gbxSalesSearchCriteria.Size = new Size(509, 213);
            gbxSalesSearchCriteria.TabIndex = 1;
            gbxSalesSearchCriteria.TabStop = false;
            gbxSalesSearchCriteria.Text = "検索条件";
            gbxSalesSearchCriteria.Enter += groupBox1_Enter;
            // 
            // lblSalesPeriodWave
            // 
            lblSalesPeriodWave.AutoSize = true;
            lblSalesPeriodWave.Location = new Point(287, 41);
            lblSalesPeriodWave.Name = "lblSalesPeriodWave";
            lblSalesPeriodWave.Size = new Size(26, 21);
            lblSalesPeriodWave.TabIndex = 6;
            lblSalesPeriodWave.Text = "～";
            // 
            // numSalesPeriodTo
            // 
            numSalesPeriodTo.CustomFormat = "yyyy/MM";
            numSalesPeriodTo.Font = new Font("Yu Gothic UI", 9F);
            numSalesPeriodTo.Format = DateTimePickerFormat.Custom;
            numSalesPeriodTo.Location = new Point(319, 40);
            numSalesPeriodTo.Name = "numSalesPeriodTo";
            numSalesPeriodTo.ShowUpDown = true;
            numSalesPeriodTo.Size = new Size(124, 23);
            numSalesPeriodTo.TabIndex = 5;
            // 
            // numSalesPeriodFrom
            // 
            numSalesPeriodFrom.CustomFormat = "yyyy/MM";
            numSalesPeriodFrom.Font = new Font("Yu Gothic UI", 9F);
            numSalesPeriodFrom.Format = DateTimePickerFormat.Custom;
            numSalesPeriodFrom.Location = new Point(153, 40);
            numSalesPeriodFrom.Name = "numSalesPeriodFrom";
            numSalesPeriodFrom.ShowUpDown = true;
            numSalesPeriodFrom.Size = new Size(124, 23);
            numSalesPeriodFrom.TabIndex = 5;
            // 
            // chkSalesCategoryDaily
            // 
            chkSalesCategoryDaily.AutoSize = true;
            chkSalesCategoryDaily.Font = new Font("Yu Gothic UI", 10F);
            chkSalesCategoryDaily.Location = new Point(292, 86);
            chkSalesCategoryDaily.Name = "chkSalesCategoryDaily";
            chkSalesCategoryDaily.Size = new Size(84, 23);
            chkSalesCategoryDaily.TabIndex = 5;
            chkSalesCategoryDaily.Text = "生活用品";
            chkSalesCategoryDaily.UseVisualStyleBackColor = true;
            // 
            // chkSalesCategoryOther
            // 
            chkSalesCategoryOther.AutoSize = true;
            chkSalesCategoryOther.Font = new Font("Yu Gothic UI", 10F);
            chkSalesCategoryOther.Location = new Point(382, 86);
            chkSalesCategoryOther.Name = "chkSalesCategoryOther";
            chkSalesCategoryOther.Size = new Size(91, 23);
            chkSalesCategoryOther.TabIndex = 4;
            chkSalesCategoryOther.Text = "その他用品";
            chkSalesCategoryOther.UseVisualStyleBackColor = true;
            chkSalesCategoryOther.CheckedChanged += checkBox3_CheckedChanged;
            // 
            // chkSalesCategoryEquipment
            // 
            chkSalesCategoryEquipment.AutoSize = true;
            chkSalesCategoryEquipment.Font = new Font("Yu Gothic UI", 10F);
            chkSalesCategoryEquipment.Location = new Point(230, 87);
            chkSalesCategoryEquipment.Name = "chkSalesCategoryEquipment";
            chkSalesCategoryEquipment.Size = new Size(56, 23);
            chkSalesCategoryEquipment.TabIndex = 3;
            chkSalesCategoryEquipment.Text = "機器";
            chkSalesCategoryEquipment.UseVisualStyleBackColor = true;
            // 
            // chkSalesCategoryFood
            // 
            chkSalesCategoryFood.AutoSize = true;
            chkSalesCategoryFood.Font = new Font("Yu Gothic UI", 10F);
            chkSalesCategoryFood.Location = new Point(154, 86);
            chkSalesCategoryFood.Name = "chkSalesCategoryFood";
            chkSalesCategoryFood.Size = new Size(70, 23);
            chkSalesCategoryFood.TabIndex = 2;
            chkSalesCategoryFood.Text = "食料品";
            chkSalesCategoryFood.UseVisualStyleBackColor = true;
            // 
            // txtSalesProductName
            // 
            txtSalesProductName.BorderStyle = BorderStyle.FixedSingle;
            txtSalesProductName.Location = new Point(154, 169);
            txtSalesProductName.Name = "txtSalesProductName";
            txtSalesProductName.Size = new Size(222, 29);
            txtSalesProductName.TabIndex = 1;
            // 
            // txtSalesProductId
            // 
            txtSalesProductId.BorderStyle = BorderStyle.FixedSingle;
            txtSalesProductId.Location = new Point(154, 127);
            txtSalesProductId.Name = "txtSalesProductId";
            txtSalesProductId.Size = new Size(222, 29);
            txtSalesProductId.TabIndex = 1;
            // 
            // lblSalesProductName
            // 
            lblSalesProductName.BackColor = SystemColors.ControlDark;
            lblSalesProductName.Location = new Point(26, 169);
            lblSalesProductName.Name = "lblSalesProductName";
            lblSalesProductName.Size = new Size(97, 29);
            lblSalesProductName.TabIndex = 0;
            lblSalesProductName.Text = "商品名";
            lblSalesProductName.TextAlign = ContentAlignment.MiddleLeft;
            lblSalesProductName.Click += label4_Click;
            // 
            // lblSalesProductId
            // 
            lblSalesProductId.BackColor = SystemColors.ControlDark;
            lblSalesProductId.Location = new Point(26, 127);
            lblSalesProductId.Name = "lblSalesProductId";
            lblSalesProductId.Size = new Size(97, 29);
            lblSalesProductId.TabIndex = 0;
            lblSalesProductId.Text = "商品番号";
            lblSalesProductId.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSalesCategory
            // 
            lblSalesCategory.BackColor = SystemColors.ControlDark;
            lblSalesCategory.Location = new Point(26, 82);
            lblSalesCategory.Name = "lblSalesCategory";
            lblSalesCategory.Size = new Size(97, 29);
            lblSalesCategory.TabIndex = 0;
            lblSalesCategory.Text = "商品分類";
            lblSalesCategory.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSalesPeriod
            // 
            lblSalesPeriod.BackColor = SystemColors.ControlDark;
            lblSalesPeriod.Location = new Point(26, 37);
            lblSalesPeriod.Name = "lblSalesPeriod";
            lblSalesPeriod.Size = new Size(97, 29);
            lblSalesPeriod.TabIndex = 0;
            lblSalesPeriod.Text = "期間";
            lblSalesPeriod.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSalesSearch
            // 
            btnSalesSearch.Font = new Font("Yu Gothic UI", 11F);
            btnSalesSearch.Location = new Point(593, 222);
            btnSalesSearch.Name = "btnSalesSearch";
            btnSalesSearch.Size = new Size(103, 65);
            btnSalesSearch.TabIndex = 2;
            btnSalesSearch.Text = "検索";
            btnSalesSearch.UseVisualStyleBackColor = true;
            // 
            // btnSalesClear
            // 
            btnSalesClear.Font = new Font("Yu Gothic UI", 11F);
            btnSalesClear.Location = new Point(720, 222);
            btnSalesClear.Name = "btnSalesClear";
            btnSalesClear.Size = new Size(103, 65);
            btnSalesClear.TabIndex = 2;
            btnSalesClear.Text = "条件クリア";
            btnSalesClear.UseVisualStyleBackColor = true;
            btnSalesClear.Click += button2_Click;
            // 
            // BtnSendData
            // 
            BtnSendData.Font = new Font("Yu Gothic UI", 11F);
            BtnSendData.Location = new Point(42, 637);
            BtnSendData.Name = "BtnSendData";
            BtnSendData.Size = new Size(195, 54);
            BtnSendData.TabIndex = 3;
            BtnSendData.Text = "売上データ送信";
            BtnSendData.UseVisualStyleBackColor = true;
            // 
            // btnSalesUpdate
            // 
            btnSalesUpdate.Font = new Font("Yu Gothic UI", 11F);
            btnSalesUpdate.Location = new Point(623, 638);
            btnSalesUpdate.Name = "btnSalesUpdate";
            btnSalesUpdate.Size = new Size(89, 53);
            btnSalesUpdate.TabIndex = 4;
            btnSalesUpdate.Text = "更新";
            btnSalesUpdate.UseVisualStyleBackColor = true;
            // 
            // btnSalesClose
            // 
            btnSalesClose.Font = new Font("Yu Gothic UI", 11F);
            btnSalesClose.Location = new Point(734, 638);
            btnSalesClose.Name = "btnSalesClose";
            btnSalesClose.Size = new Size(89, 53);
            btnSalesClose.TabIndex = 4;
            btnSalesClose.Text = "閉じる";
            btnSalesClose.UseVisualStyleBackColor = true;
            btnSalesClose.Click += BtnClose_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            dataGridView1.Location = new Point(42, 306);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(776, 304);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "販売日時";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "分類";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "商品番号";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "商品名";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "販売数量";
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "割引適応額";
            Column6.Name = "Column6";
            // 
            // Column7
            // 
            Column7.HeaderText = "売上額";
            Column7.Name = "Column7";
            // 
            // SalesData
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(849, 718);
            Controls.Add(dataGridView1);
            Controls.Add(btnSalesClose);
            Controls.Add(btnSalesUpdate);
            Controls.Add(BtnSendData);
            Controls.Add(btnSalesClear);
            Controls.Add(btnSalesSearch);
            Controls.Add(gbxSalesSearchCriteria);
            Controls.Add(lblSalseManagement);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SalesData";
            Text = "売上管理";
            gbxSalesSearchCriteria.ResumeLayout(false);
            gbxSalesSearchCriteria.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSalseManagement;
        private GroupBox gbxSalesSearchCriteria;
        private Button btnSalesSearch;
        private Button btnSalesClear;
        private Button BtnSendData;
        private Button btnSalesUpdate;
        private Button btnSalesClose;
        private Label lblSalesProductName;
        private Label lblSalesProductId;
        private Label lblSalesCategory;
        private Label lblSalesPeriod;
        private TextBox txtSalesProductName;
        private TextBox txtSalesProductId;
        private CheckBox chkSalesCategoryOther;
        private CheckBox chkSalesCategoryEquipment;
        private CheckBox chkSalesCategoryFood;
        private CheckBox chkSalesCategoryDaily;
        private Label lblSalesPeriodWave;
        private DateTimePicker numSalesPeriodTo;
        private DateTimePicker numSalesPeriodFrom;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
    }
}