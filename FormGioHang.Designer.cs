namespace BTL
{
    partial class FormGioHang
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
            dgvCart = new DataGridView();
            lblTongTien = new Label();
            btnCapNhat = new Button();
            btnThanhToan = new Button();
            btnTiepTucMuaSam = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // dgvCart
            // 
            dgvCart.BackgroundColor = Color.FromArgb(255, 192, 192);
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(248, 12);
            dgvCart.Name = "dgvCart";
            dgvCart.RowTemplate.Height = 25;
            dgvCart.Size = new Size(636, 426);
            dgvCart.TabIndex = 0;
            dgvCart.CellContentClick += dgvCart_CellContentClick;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(12, 331);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(38, 15);
            lblTongTien.TabIndex = 1;
            lblTongTien.Text = "label1";
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(43, 154);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(98, 23);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Location = new Point(43, 207);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(98, 23);
            btnThanhToan.TabIndex = 3;
            btnThanhToan.Text = "Thanh Toán";
            btnThanhToan.UseVisualStyleBackColor = true;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // btnTiepTucMuaSam
            // 
            btnTiepTucMuaSam.Location = new Point(43, 264);
            btnTiepTucMuaSam.Name = "btnTiepTucMuaSam";
            btnTiepTucMuaSam.Size = new Size(98, 23);
            btnTiepTucMuaSam.TabIndex = 4;
            btnTiepTucMuaSam.Text = "Quay lại menu";
            btnTiepTucMuaSam.UseVisualStyleBackColor = true;
            btnTiepTucMuaSam.Click += btnTiepTucMuaSam_Click;
            // 
            // FormGioHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.DangNhap;
            ClientSize = new Size(896, 450);
            Controls.Add(btnTiepTucMuaSam);
            Controls.Add(btnThanhToan);
            Controls.Add(btnCapNhat);
            Controls.Add(lblTongTien);
            Controls.Add(dgvCart);
            Name = "FormGioHang";
            Text = "FormGioHang";
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCart;
        private Label lblTongTien;
        private Button btnCapNhat;
        private Button btnThanhToan;
        private Button btnTiepTucMuaSam;
    }
}