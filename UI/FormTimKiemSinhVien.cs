using BLL;
using DAL.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class FormTimKiemSinhVien : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        public FormTimKiemSinhVien()
        {
            InitializeComponent();
        }

        private void FormTimKiemSinhVien_Load(object sender, EventArgs e)
        {
            TaiDanhSachKhoa();
        }
        private void TaiDanhSachKhoa()
        {
            var danhSachKhoa = khoaBLL.LayDanhSach();

            // Thêm lựa chọn tất cả khoa
            danhSachKhoa.Insert(0, new Khoa
            {
                Id = 0,
                TenKhoa = "Tất cả khoa"
            });

            cboKhoa.DataSource = danhSachKhoa;
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy từ khóa
                string tuKhoa = txtTuKhoa.Text.Trim();

                // Lấy khoa được chọn
                int? khoaId = null;

                if (cboKhoa.SelectedValue != null)
                {
                    int id = Convert.ToInt32(cboKhoa.SelectedValue);

                    if (id != 0)
                        khoaId = id;
                }

                // Lấy khoảng điểm
                double diemTu = Convert.ToDouble(nudDiemTu.Value);
                double diemDen = Convert.ToDouble(nudDiemDen.Value);

                if (diemTu > diemDen)
                {
                    MessageBox.Show("Điểm bắt đầu không được lớn hơn điểm kết thúc!");
                    return;
                }

                // Lấy trạng thái Checkbox
                bool baoGomChuaCoDiem =
                    chkBaoGomChuaCoDiem.Checked;

                // Gọi BLL tìm kiếm
                var ketQua = sinhVienBLL.TimKiem(
                    tuKhoa,
                    khoaId,
                    diemTu,
                    diemDen,
                    baoGomChuaCoDiem
                );

                // Hiển thị kết quả
                dgvKetQua.DataSource = null;
                dgvKetQua.DataSource = ketQua;

                MessageBox.Show(
                    "Tìm thấy " + ketQua.Count() + " sinh viên."
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();

            nudDiemTu.Value = 0;
            nudDiemDen.Value = 10;

            chkBaoGomChuaCoDiem.Checked = false;

            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;

            dgvKetQua.DataSource = null;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
