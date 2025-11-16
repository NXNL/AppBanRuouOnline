namespace BTL
{
    partial class FormThanhToan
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
            dgvOrderSummary = new DataGridView();
            lblTotalAmount = new Label();
            rbOnlinePayment = new RadioButton();
            rbCOD = new RadioButton();
            lblWarningPayment = new Label();
            btnPlaceOrder = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrderSummary).BeginInit();
            SuspendLayout();
            // 
            // dgvOrderSummary
            // 
            dgvOrderSummary.BackgroundColor = Color.FromArgb(255, 192, 192);
            dgvOrderSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderSummary.Location = new Point(272, 12);
            dgvOrderSummary.Name = "dgvOrderSummary";
            dgvOrderSummary.RowTemplate.Height = 25;
            dgvOrderSummary.Size = new Size(541, 388);
            dgvOrderSummary.TabIndex = 0;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.BackColor = Color.FromArgb(255, 192, 192);
            lblTotalAmount.Location = new Point(28, 106);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(38, 15);
            lblTotalAmount.TabIndex = 1;
            lblTotalAmount.Text = "label1";
            // 
            // rbOnlinePayment
            // 
            rbOnlinePayment.AutoSize = true;
            rbOnlinePayment.BackColor = Color.FromArgb(255, 192, 192);
            rbOnlinePayment.Location = new Point(28, 136);
            rbOnlinePayment.Name = "rbOnlinePayment";
            rbOnlinePayment.Size = new Size(123, 19);
            rbOnlinePayment.TabIndex = 2;
            rbOnlinePayment.TabStop = true;
            rbOnlinePayment.Text = "Thanh toán Online";
            rbOnlinePayment.UseVisualStyleBackColor = false;
            // 
            // rbCOD
            // 
            rbCOD.AutoSize = true;
            rbCOD.BackColor = Color.FromArgb(255, 192, 192);
            rbCOD.Location = new Point(28, 161);
            rbCOD.Name = "rbCOD";
            rbCOD.Size = new Size(76, 19);
            rbCOD.TabIndex = 3;
            rbCOD.TabStop = true;
            rbCOD.Text = "Ship COD";
            rbCOD.UseVisualStyleBackColor = false;
            // 
            // lblWarningPayment
            // 
            lblWarningPayment.AutoSize = true;
            lblWarningPayment.BackColor = Color.FromArgb(255, 192, 192);
            lblWarningPayment.Location = new Point(12, 423);
            lblWarningPayment.Name = "lblWarningPayment";
            lblWarningPayment.Size = new Size(38, 15);
            lblWarningPayment.TabIndex = 4;
            lblWarningPayment.Text = "label1";
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.BackColor = Color.FromArgb(255, 192, 192);
            btnPlaceOrder.Location = new Point(85, 266);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(75, 23);
            btnPlaceOrder.TabIndex = 5;
            btnPlaceOrder.Text = "Đặt hàng";
            btnPlaceOrder.UseVisualStyleBackColor = false;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // FormThanhToan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.DangNhap4;
            ClientSize = new Size(825, 450);
            Controls.Add(btnPlaceOrder);
            Controls.Add(lblWarningPayment);
            Controls.Add(rbCOD);
            Controls.Add(rbOnlinePayment);
            Controls.Add(lblTotalAmount);
            Controls.Add(dgvOrderSummary);
            Name = "FormThanhToan";
            Text = "FormThanhToan";
            ((System.ComponentModel.ISupportInitialize)dgvOrderSummary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrderSummary;
        private Label lblTotalAmount;
        private RadioButton rbOnlinePayment;
        private RadioButton rbCOD;
        private Label lblWarningPayment;
        private Button btnPlaceOrder;
    }
}