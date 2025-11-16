namespace BTL
{
    partial class FormChiTietDonHang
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
            dgvOrderHeaders = new DataGridView();
            dgvOrderDetails = new DataGridView();
            lblOrderInfo = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrderHeaders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();
            // 
            // dgvOrderHeaders
            // 
            dgvOrderHeaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderHeaders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderHeaders.Location = new Point(396, 12);
            dgvOrderHeaders.Name = "dgvOrderHeaders";
            dgvOrderHeaders.RowTemplate.Height = 25;
            dgvOrderHeaders.Size = new Size(392, 164);
            dgvOrderHeaders.TabIndex = 0;
            // 
            // dgvOrderDetails
            // 
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderDetails.Location = new Point(358, 182);
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.RowTemplate.Height = 25;
            dgvOrderDetails.Size = new Size(430, 256);
            dgvOrderDetails.TabIndex = 1;
            // 
            // lblOrderInfo
            // 
            lblOrderInfo.AutoSize = true;
            lblOrderInfo.Location = new Point(12, 22);
            lblOrderInfo.Name = "lblOrderInfo";
            lblOrderInfo.Size = new Size(0, 15);
            lblOrderInfo.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(24, 390);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 3;
            button1.Text = "Quay Lại";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FormChiTietDonHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.DangNhap1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(lblOrderInfo);
            Controls.Add(dgvOrderDetails);
            Controls.Add(dgvOrderHeaders);
            Name = "FormChiTietDonHang";
            Text = "FormChiTietDonHang";
            ((System.ComponentModel.ISupportInitialize)dgvOrderHeaders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrderHeaders;
        private DataGridView dgvOrderDetails;
        private Label lblOrderInfo;
        private Button button1;
    }
}