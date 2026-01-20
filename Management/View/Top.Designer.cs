namespace Management
{
    partial class Top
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
            BtnSalesManagement = new Button();
            BtnTransmissionReception = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // BtnSalesManagement
            // 
            BtnSalesManagement.Font = new Font("Yu Gothic UI", 15F);
            BtnSalesManagement.Location = new Point(53, 151);
            BtnSalesManagement.Name = "BtnSalesManagement";
            BtnSalesManagement.Size = new Size(194, 64);
            BtnSalesManagement.TabIndex = 0;
            BtnSalesManagement.Text = "売上管理";
            BtnSalesManagement.UseVisualStyleBackColor = true;
            BtnSalesManagement.Click += BtnSalesManagement_Click;
            // 
            // BtnTransmissionReception
            // 
            BtnTransmissionReception.Font = new Font("Yu Gothic UI", 15F);
            BtnTransmissionReception.Location = new Point(294, 151);
            BtnTransmissionReception.Name = "BtnTransmissionReception";
            BtnTransmissionReception.Size = new Size(194, 64);
            BtnTransmissionReception.TabIndex = 1;
            BtnTransmissionReception.Text = "送受信管理";
            BtnTransmissionReception.UseVisualStyleBackColor = true;
            BtnTransmissionReception.Click += BtnTransmissionReception_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic UI", 25F);
            label1.Location = new Point(132, 56);
            label1.Name = "label1";
            label1.Size = new Size(261, 46);
            label1.TabIndex = 2;
            label1.Text = "売上管理システム\r\n";
            label1.Click += label1_Click;
            // 
            // Top
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(526, 254);
            Controls.Add(label1);
            Controls.Add(BtnTransmissionReception);
            Controls.Add(BtnSalesManagement);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Top";
            Text = "トップ画面";
            Load += Top_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnSalesManagement;
        private Button BtnTransmissionReception;
        private Label label1;
    }
}