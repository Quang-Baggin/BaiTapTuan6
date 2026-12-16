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
    public partial class FormQuanLyKhoa : Form
    {
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        public FormQuanLyKhoa()
        {
            InitializeComponent();

            // Gắn sự kiện cho các nút
            Load += FormQuanLyKhoa_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnDong.Click += btnDong_Click;
        }

        private void FormQuanLyKhoa_Load(object sender, EventArgs e)
        {
            TaiDanhSachKhoa();
        }

        // Tải danh sách khoa
        private void TaiDanhSachKhoa()
        {
            dgvKhoa.DataSource = null;
            dgvKhoa.DataSource = khoaBLL.LayDanhSach();
        }
        // Lấy Id của khoa đang chọn
        private int? LayIdKhoaDangChon()
        {
            if (dgvKhoa.CurrentRow == null)
                return null;

            return Convert.ToInt32(
                dgvKhoa.CurrentRow.Cells["Id"].Value
            );
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FormThemKhoa form = new FormThemKhoa())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        khoaBLL.ThemMoi(form.TenKhoa);

                        MessageBox.Show("Thêm khoa thành công!");

                        TaiDanhSachKhoa();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Thông báo");
                    }
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int? id = LayIdKhoaDangChon();

            if (id == null)
            {
                MessageBox.Show("Vui lòng chọn khoa cần sửa!");
                return;
            }

            Khoa? khoa = khoaBLL.LayTheoId(id.Value);

            if (khoa == null)
            {
                MessageBox.Show("Không tìm thấy khoa!");
                return;
            }

            using (FormThemKhoa form = new FormThemKhoa(khoa.TenKhoa))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        khoaBLL.CapNhat(id.Value, form.TenKhoa);

                        MessageBox.Show("Cập nhật khoa thành công!");

                        TaiDanhSachKhoa();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Thông báo");
                    }
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int? id = LayIdKhoaDangChon();

            if (id == null)
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khoa này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    khoaBLL.Xoa(id.Value);

                    MessageBox.Show("Xóa khoa thành công!");

                    TaiDanhSachKhoa();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Thông báo");
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDanhSachKhoa();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
