namespace BTL
{
    partial class FormDoiMatKhau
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
            txtOldPass = new TextBox();
            txtNewPass = new TextBox();
            txtConfirmPass = new TextBox();
            btnConfirmChange = new Button();
            lblMessage = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // txtOldPass
            // 
            txtOldPass.Location = new Point(412, 105);
            txtOldPass.Name = "txtOldPass";
            txtOldPass.Size = new Size(188, 23);
            txtOldPass.TabIndex = 0;
            // 
            // txtNewPass
            // 
            txtNewPass.Location = new Point(412, 152);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(188, 23);
            txtNewPass.TabIndex = 1;
            // 
            // txtConfirmPass
            // 
            txtConfirmPass.Location = new Point(412, 200);
            txtConfirmPass.Name = "txtConfirmPass";
            txtConfirmPass.Size = new Size(188, 23);
            txtConfirmPass.TabIndex = 2;
            // 
            // btnConfirmChange
            // 
            btnConfirmChange.BackColor = Color.FromArgb(255, 192, 192);
            btnConfirmChange.Location = new Point(200, 322);
            btnConfirmChange.Name = "btnConfirmChange";
            btnConfirmChange.Size = new Size(141, 61);
            btnConfirmChange.TabIndex = 3;
            btnConfirmChange.Text = "Đổi MK";
            btnConfirmChange.UseVisualStyleBackColor = false;
            btnConfirmChange.Click += btnConfirmChange_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(303, 266);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(255, 192, 192);
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(139, 103);
            label2.Name = "label2";
            label2.Size = new Size(121, 25);
            label2.TabIndex = 5;
            label2.Text = "Mật Khẩu Cũ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(255, 192, 192);
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(139, 152);
            label3.Name = "label3";
            label3.Size = new Size(131, 25);
            label3.TabIndex = 6;
            label3.Text = "Mật Khẩu Mới";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(255, 192, 192);
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(139, 200);
            label4.Name = "label4";
            label4.Size = new Size(211, 25);
            label4.TabIndex = 7;
            label4.Text = "Nhập Lại Mật Khẩu Mới";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 192, 192);
            button1.Location = new Point(412, 322);
            button1.Name = "button1";
            button1.Size = new Size(141, 61);
            button1.TabIndex = 8;
            button1.Text = "Quay Lại";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // FormDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.DangNhap1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblMessage);
            Controls.Add(btnConfirmChange);
            Controls.Add(txtConfirmPass);
            Controls.Add(txtNewPass);
            Controls.Add(txtOldPass);
            Name = "FormDoiMatKhau";
            Text = "FormDoiMatKhau";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtOldPass;
        private TextBox txtNewPass;
        private TextBox txtConfirmPass;
        private Button btnConfirmChange;
        private Label lblMessage;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button1;
    }
}