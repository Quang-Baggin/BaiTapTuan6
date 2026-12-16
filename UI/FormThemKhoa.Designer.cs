namespace UI
{
    partial class FormThemKhoa
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.Location = new Point(179, 33);
            lblTieuDe.Margin = new Padding(4, 0, 4, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(260, 38);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THÔNG TIN KHOA";
            // 
            // lblTenKhoa
            // 
            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Location = new Point(43, 142);
            lblTenKhoa.Margin = new Padding(4, 0, 4, 0);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(86, 25);
            lblTenKhoa.TabIndex = 1;
            lblTenKhoa.Text = "Tên khoa:";
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(164, 133);
            txtTenKhoa.Margin = new Padding(4, 5, 4, 5);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(398, 31);
            txtTenKhoa.TabIndex = 2;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(164, 225);
            btnLuu.Margin = new Padding(4, 5, 4, 5);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(143, 58);
            btnLuu.TabIndex = 3;
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Location = new Point(329, 225);
            btnHuy.Margin = new Padding(4, 5, 4, 5);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(143, 58);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Hủy";
            btnHuy.Click += btnHuy_Click;
            // 
            // FormThemKhoa
            // 
            AcceptButton = btnLuu;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnHuy;
            ClientSize = new Size(614, 333);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTenKhoa);
            Controls.Add(txtTenKhoa);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThemKhoa";
            StartPosition = FormStartPosition.CenterParent;
            Text = "THÔNG TIN KHOA";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private Label lblTenKhoa;
        private TextBox txtTenKhoa;
        private Button btnLuu;
        private Button btnHuy;
    }
}