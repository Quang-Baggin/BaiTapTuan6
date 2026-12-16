using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class FormThemKhoa : Form
    {
        public string TenKhoa
        {
            get { return txtTenKhoa.Text.Trim(); }
        }
        // Constructor khi sửa khoa
        public FormThemKhoa(string tenKhoa) : this()
        {
            txtTenKhoa.Text = tenKhoa;
        }
        public FormThemKhoa()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhoa.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khoa!");
                txtTenKhoa.Focus();
                return;
            }

            // Báo cho Form gọi biết người dùng đã nhấn Lưu
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
