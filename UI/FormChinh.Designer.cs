using static System.Net.Mime.MediaTypeNames;

namespace UI
{
    partial class Form1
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
            grpThongTin = new GroupBox();
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            lblDiemTB = new Label();
            txtDiemTB = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvSinhVien = new DataGridView();
            btnQuanLyKhoa = new Button();
            btnTimKiem = new Button();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(500, 33);
            lblTieuDe.Margin = new Padding(4, 0, 4, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(174, 25);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ SINH VIÊN";
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(cboGioiTinh);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(lblDiemTB);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Location = new Point(36, 125);
            grpThongTin.Margin = new Padding(4, 5, 4, 5);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(4, 5, 4, 5);
            grpThongTin.Size = new Size(1357, 317);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sinh viên";
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(29, 58);
            lblMaSV.Margin = new Padding(4, 0, 4, 0);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(115, 25);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã sinh viên:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(186, 50);
            txtMaSV.Margin = new Padding(4, 5, 4, 5);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(398, 31);
            txtMaSV.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(29, 133);
            lblHoTen.Margin = new Padding(4, 0, 4, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(70, 25);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(186, 125);
            txtHoTen.Margin = new Padding(4, 5, 4, 5);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(398, 31);
            txtHoTen.TabIndex = 3;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(29, 208);
            lblNgaySinh.Margin = new Padding(4, 0, 4, 0);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(95, 25);
            lblNgaySinh.TabIndex = 4;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(186, 200);
            dtpNgaySinh.Margin = new Padding(4, 5, 4, 5);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(398, 31);
            dtpNgaySinh.TabIndex = 5;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(700, 58);
            lblGioiTinh.Margin = new Padding(4, 0, 4, 0);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(82, 25);
            lblGioiTinh.TabIndex = 6;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cboGioiTinh.Location = new Point(857, 50);
            cboGioiTinh.Margin = new Padding(4, 5, 4, 5);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(398, 33);
            cboGioiTinh.TabIndex = 7;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(700, 133);
            lblKhoa.Margin = new Padding(4, 0, 4, 0);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(56, 25);
            lblKhoa.TabIndex = 8;
            lblKhoa.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Location = new Point(857, 125);
            cboKhoa.Margin = new Padding(4, 5, 4, 5);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(398, 33);
            cboKhoa.TabIndex = 9;
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Location = new Point(700, 208);
            lblDiemTB.Margin = new Padding(4, 0, 4, 0);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(82, 25);
            lblDiemTB.TabIndex = 10;
            lblDiemTB.Text = "Điểm TB:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(857, 200);
            txtDiemTB.Margin = new Padding(4, 5, 4, 5);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(398, 31);
            txtDiemTB.TabIndex = 11;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(36, 467);
            btnThem.Margin = new Padding(4, 5, 4, 5);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(143, 58);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(200, 467);
            btnSua.Margin = new Padding(4, 5, 4, 5);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(143, 58);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click_1;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(364, 467);
            btnXoa.Margin = new Padding(4, 5, 4, 5);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(143, 58);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(529, 467);
            btnLamMoi.Margin = new Padding(4, 5, 4, 5);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(143, 58);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeight = 34;
            dgvSinhVien.Location = new Point(36, 558);
            dgvSinhVien.Margin = new Padding(4, 5, 4, 5);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowHeadersWidth = 62;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(1357, 475);
            dgvSinhVien.TabIndex = 8;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // btnQuanLyKhoa
            // 
            btnQuanLyKhoa.Location = new Point(1000, 467);
            btnQuanLyKhoa.Margin = new Padding(4, 5, 4, 5);
            btnQuanLyKhoa.Name = "btnQuanLyKhoa";
            btnQuanLyKhoa.Size = new Size(179, 58);
            btnQuanLyKhoa.TabIndex = 6;
            btnQuanLyKhoa.Text = "Quản lý khoa";
            btnQuanLyKhoa.Click += btnQuanLyKhoa_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(1200, 467);
            btnTimKiem.Margin = new Padding(4, 5, 4, 5);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(193, 58);
            btnTimKiem.TabIndex = 7;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1429, 1050);
            Controls.Add(lblTieuDe);
            Controls.Add(grpThongTin);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnQuanLyKhoa);
            Controls.Add(btnTimKiem);
            Controls.Add(dgvSinhVien);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ SINH VIÊN";
            Load += Form1_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private ComboBox cboGioiTinh;
        private Label lblKhoa;
        private ComboBox cboKhoa;
        private Label lblDiemTB;
        private TextBox txtDiemTB;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvSinhVien;
        private Button btnQuanLyKhoa;
        private Button btnTimKiem;
    }
}
