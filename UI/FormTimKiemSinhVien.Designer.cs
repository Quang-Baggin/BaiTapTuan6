namespace UI
{
    partial class FormTimKiemSinhVien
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
            grpTieuChi = new GroupBox();
            lblTuKhoa = new Label();
            txtTuKhoa = new TextBox();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            lblDiemTu = new Label();
            nudDiemTu = new NumericUpDown();
            lblDiemDen = new Label();
            nudDiemDen = new NumericUpDown();
            chkBaoGomChuaCoDiem = new CheckBox();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            btnDong = new Button();
            dgvKetQua = new DataGridView();
            grpTieuChi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiemTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDiemDen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.Location = new Point(486, 33);
            lblTieuDe.Margin = new Padding(4, 0, 4, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(337, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "TÌM KIẾM SINH VIÊN";
            // 
            // grpTieuChi
            // 
            grpTieuChi.Controls.Add(lblTuKhoa);
            grpTieuChi.Controls.Add(txtTuKhoa);
            grpTieuChi.Controls.Add(lblKhoa);
            grpTieuChi.Controls.Add(cboKhoa);
            grpTieuChi.Controls.Add(lblDiemTu);
            grpTieuChi.Controls.Add(nudDiemTu);
            grpTieuChi.Controls.Add(lblDiemDen);
            grpTieuChi.Controls.Add(nudDiemDen);
            grpTieuChi.Controls.Add(chkBaoGomChuaCoDiem);
            grpTieuChi.Controls.Add(btnTimKiem);
            grpTieuChi.Controls.Add(btnLamMoi);
            grpTieuChi.Controls.Add(btnDong);
            grpTieuChi.Location = new Point(36, 117);
            grpTieuChi.Margin = new Padding(4, 5, 4, 5);
            grpTieuChi.Name = "grpTieuChi";
            grpTieuChi.Padding = new Padding(4, 5, 4, 5);
            grpTieuChi.Size = new Size(1286, 333);
            grpTieuChi.TabIndex = 1;
            grpTieuChi.TabStop = false;
            grpTieuChi.Text = "Tiêu chí tìm kiếm";
            // 
            // lblTuKhoa
            // 
            lblTuKhoa.AutoSize = true;
            lblTuKhoa.Location = new Point(29, 67);
            lblTuKhoa.Margin = new Padding(4, 0, 4, 0);
            lblTuKhoa.Name = "lblTuKhoa";
            lblTuKhoa.Size = new Size(138, 25);
            lblTuKhoa.TabIndex = 0;
            lblTuKhoa.Text = "Mã SV / Họ tên:";
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Location = new Point(207, 58);
            txtTuKhoa.Margin = new Padding(4, 5, 4, 5);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.Size = new Size(427, 31);
            txtTuKhoa.TabIndex = 1;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(700, 67);
            lblKhoa.Margin = new Padding(4, 0, 4, 0);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(56, 25);
            lblKhoa.TabIndex = 2;
            lblKhoa.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Location = new Point(807, 58);
            cboKhoa.Margin = new Padding(4, 5, 4, 5);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(427, 33);
            cboKhoa.TabIndex = 3;
            // 
            // lblDiemTu
            // 
            lblDiemTu.AutoSize = true;
            lblDiemTu.Location = new Point(29, 150);
            lblDiemTu.Margin = new Padding(4, 0, 4, 0);
            lblDiemTu.Name = "lblDiemTu";
            lblDiemTu.Size = new Size(80, 25);
            lblDiemTu.TabIndex = 4;
            lblDiemTu.Text = "Điểm từ:";
            // 
            // nudDiemTu
            // 
            nudDiemTu.DecimalPlaces = 1;
            nudDiemTu.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudDiemTu.Location = new Point(207, 142);
            nudDiemTu.Margin = new Padding(4, 5, 4, 5);
            nudDiemTu.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudDiemTu.Name = "nudDiemTu";
            nudDiemTu.Size = new Size(171, 31);
            nudDiemTu.TabIndex = 5;
            // 
            // lblDiemDen
            // 
            lblDiemDen.AutoSize = true;
            lblDiemDen.Location = new Point(429, 150);
            lblDiemDen.Margin = new Padding(4, 0, 4, 0);
            lblDiemDen.Name = "lblDiemDen";
            lblDiemDen.Size = new Size(93, 25);
            lblDiemDen.TabIndex = 6;
            lblDiemDen.Text = "Điểm đến:";
            // 
            // nudDiemDen
            // 
            nudDiemDen.DecimalPlaces = 1;
            nudDiemDen.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudDiemDen.Location = new Point(557, 142);
            nudDiemDen.Margin = new Padding(4, 5, 4, 5);
            nudDiemDen.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudDiemDen.Name = "nudDiemDen";
            nudDiemDen.Size = new Size(171, 31);
            nudDiemDen.TabIndex = 7;
            nudDiemDen.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // chkBaoGomChuaCoDiem
            // 
            chkBaoGomChuaCoDiem.AutoSize = true;
            chkBaoGomChuaCoDiem.Location = new Point(29, 233);
            chkBaoGomChuaCoDiem.Margin = new Padding(4, 5, 4, 5);
            chkBaoGomChuaCoDiem.Name = "chkBaoGomChuaCoDiem";
            chkBaoGomChuaCoDiem.Size = new Size(297, 29);
            chkBaoGomChuaCoDiem.TabIndex = 8;
            chkBaoGomChuaCoDiem.Text = "Bao gồm sinh viên chưa có điểm";
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(807, 217);
            btnTimKiem.Margin = new Padding(4, 5, 4, 5);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(143, 58);
            btnTimKiem.TabIndex = 9;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(971, 217);
            btnLamMoi.Margin = new Padding(4, 5, 4, 5);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(143, 58);
            btnLamMoi.TabIndex = 10;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnDong
            // 
            btnDong.Location = new Point(1136, 217);
            btnDong.Margin = new Padding(4, 5, 4, 5);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(114, 58);
            btnDong.TabIndex = 11;
            btnDong.Text = "Đóng";
            btnDong.Click += btnDong_Click;
            // 
            // dgvKetQua
            // 
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.ColumnHeadersHeight = 34;
            dgvKetQua.Location = new Point(36, 492);
            dgvKetQua.Margin = new Padding(4, 5, 4, 5);
            dgvKetQua.MultiSelect = false;
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.ReadOnly = true;
            dgvKetQua.RowHeadersVisible = false;
            dgvKetQua.RowHeadersWidth = 62;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.Size = new Size(1286, 458);
            dgvKetQua.TabIndex = 2;
            // 
            // FormTimKiemSinhVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1357, 1000);
            Controls.Add(lblTieuDe);
            Controls.Add(grpTieuChi);
            Controls.Add(dgvKetQua);
            Margin = new Padding(4, 5, 4, 5);
            Name = "FormTimKiemSinhVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "TÌM KIẾM SINH VIÊN";
            Load += FormTimKiemSinhVien_Load;
            grpTieuChi.ResumeLayout(false);
            grpTieuChi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiemTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDiemDen).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private GroupBox grpTieuChi;
        private Label lblTuKhoa;
        private TextBox txtTuKhoa;
        private Label lblKhoa;
        private ComboBox cboKhoa;
        private Label lblDiemTu;
        private NumericUpDown nudDiemTu;
        private Label lblDiemDen;
        private NumericUpDown nudDiemDen;
        private CheckBox chkBaoGomChuaCoDiem;
        private Button btnTimKiem;
        private Button btnLamMoi;
        private Button btnDong;
        private DataGridView dgvKetQua;
    }
}