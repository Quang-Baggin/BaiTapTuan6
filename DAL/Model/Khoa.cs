using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Model
{
    public class Khoa
    {
        public int Id { get; set; }
        public string TenKhoa { get; set; } = "";
        public List<SinhVien> DanhSachSinhVien { get; set; } = new List<SinhVien>();
    }
}
