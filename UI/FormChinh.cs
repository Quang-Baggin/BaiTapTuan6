using BLL;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        public Form1()
        {
            InitializeComponent();

            // Gắn sự kiện cho những nút chưa được gắn trong Designer
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TaiDanhSachKhoa();
            TaiDanhSachSinhVien();
            cboGioiTinh.SelectedIndex = 0;

        }
        // Đưa danh sách khoa vào ComboBox
        private void TaiDanhSachKhoa()
        {
            cboKhoa.DataSource = khoaBLL.LayDanhSach();
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";
        }

        // Đưa danh sách sinh viên vào DataGridView
        private void TaiDanhSachSinhVien()
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = sinhVienBLL.LayDanhSach();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                sinhVienBLL.ThemMoi(
                    txtMaSV.Text,
                    txtHoTen.Text,
                    dtpNgaySinh.Value,
                    cboGioiTinh.Text,
                    Convert.ToInt32(cboKhoa.SelectedValue),
                    txtDiemTB.Text
                );

                MessageBox.Show("Thêm sinh viên thành công!");

                LamMoi();
                TaiDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        // 5. Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            try
            {
                int id = Convert.ToInt32(
                    dgvSinhVien.CurrentRow.Cells["Id"].Value
                );

                sinhVienBLL.CapNhat(
                    id,
                    txtMaSV.Text,
                    txtHoTen.Text,
                    dtpNgaySinh.Value,
                    cboGioiTinh.Text,
                    Convert.ToInt32(cboKhoa.SelectedValue),
                    txtDiemTB.Text
                );

                MessageBox.Show("Cập nhật sinh viên thành công!");

                LamMoi();
                TaiDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            try
            {
                int id = Convert.ToInt32(
                    dgvSinhVien.CurrentRow.Cells["Id"].Value
                );

                sinhVienBLL.CapNhat(
                    id,
                    txtMaSV.Text,
                    txtHoTen.Text,
                    dtpNgaySinh.Value,
                    cboGioiTinh.Text,
                    Convert.ToInt32(cboKhoa.SelectedValue),
                    txtDiemTB.Text
                );

                MessageBox.Show("Cập nhật sinh viên thành công!");

                LamMoi();
                TaiDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(
                        dgvSinhVien.CurrentRow.Cells["Id"].Value
                    );

                    sinhVienBLL.Xoa(id);

                    MessageBox.Show("Xóa sinh viên thành công!");

                    LamMoi();
                    TaiDanhSachSinhVien();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Thông báo");
                }
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];

            txtMaSV.Text = row.Cells["MaSV"].Value?.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();

            dtpNgaySinh.Value = Convert.ToDateTime(
                row.Cells["NgaySinh"].Value
            );

            cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();

            cboKhoa.SelectedValue = Convert.ToInt32(
                row.Cells["KhoaId"].Value
            );

            txtDiemTB.Text = row.Cells["DiemTB"].Value?.ToString();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }
        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();

            if (cboGioiTinh.Items.Count > 0)
                cboGioiTinh.SelectedIndex = 0;

            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;

            dtpNgaySinh.Value = DateTime.Now;

            dgvSinhVien.ClearSelection();
        }

        private void btnQuanLyKhoa_Click(object sender, EventArgs e)
        {
            using (FormQuanLyKhoa form = new FormQuanLyKhoa())
            {
                form.ShowDialog();
            }

            // Cập nhật lại danh sách khoa và sinh viên
            TaiDanhSachKhoa();
            TaiDanhSachSinhVien();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            using (FormTimKiemSinhVien form = new FormTimKiemSinhVien())
            {
                form.ShowDialog();
            }
        }
    }
}
