namespace BTL
{
    partial class FormKhachHang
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
            flpProductContainer = new FlowLayoutPanel();
            lblWarning = new Label();
            lblUserInfo = new Label();
            btnToCart = new Button();
            btnLogOut = new Button();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // flpProductContainer
            // 
            flpProductContainer.AutoScroll = true;
            flpProductContainer.BackColor = Color.FromArgb(255, 192, 192);
            flpProductContainer.Location = new Point(266, 12);
            flpProductContainer.Name = "flpProductContainer";
            flpProductContainer.Size = new Size(646, 435);
            flpProductContainer.TabIndex = 0;
            // 
            // lblWarning
            // 
            lblWarning.AutoSize = true;
            lblWarning.Location = new Point(333, 481);
            lblWarning.Name = "lblWarning";
            lblWarning.Size = new Size(38, 15);
            lblWarning.TabIndex = 1;
            lblWarning.Text = "label1";
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Location = new Point(12, 12);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(56, 15);
            lblUserInfo.TabIndex = 2;
            lblUserInfo.Text = "Xin chào ";
            // 
            // btnToCart
            // 
            btnToCart.Location = new Point(12, 30);
            btnToCart.Name = "btnToCart";
            btnToCart.Size = new Size(107, 45);
            btnToCart.TabIndex = 3;
            btnToCart.Text = "Giỏ hàng (0)";
            btnToCart.UseVisualStyleBackColor = true;
            btnToCart.Click += btnToCart_Click;
            // 
            // btnLogOut
            // 
            btnLogOut.Location = new Point(12, 492);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(75, 23);
            btnLogOut.TabIndex = 4;
            btnLogOut.Text = "Đăng Xuất";
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // button1
            // 
            button1.Location = new Point(12, 463);
            button1.Name = "button1";
            button1.Size = new Size(107, 23);
            button1.TabIndex = 5;
            button1.Text = "Đổi Mật Khẩu";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(12, 81);
            button2.Name = "button2";
            button2.Size = new Size(107, 45);
            button2.TabIndex = 6;
            button2.Text = "Lịch sử đơn hàng";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // FormKhachHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.DangNhap;
            ClientSize = new Size(924, 527);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnLogOut);
            Controls.Add(btnToCart);
            Controls.Add(lblUserInfo);
            Controls.Add(lblWarning);
            Controls.Add(flpProductContainer);
            Name = "FormKhachHang";
            Text = "FormKhachHang";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flpProductContainer;
        private Label lblWarning;
        private Label lblUserInfo;
        private Button btnToCart;
        private Button btnLogOut;
        private Button button1;
        private Button button2;
    }
}