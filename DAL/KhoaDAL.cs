using DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    public class KhoaDAL
    {
        // 1. Lấy danh sách khoa
        public List<Khoa> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();

            return db.Khoas
                .OrderBy(k => k.TenKhoa)
                .ToList();
        }

        // 2. Lấy khoa theo Id
        public Khoa? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();

            return db.Khoas
                .FirstOrDefault(k => k.Id == id);
        }

        // 3. Kiểm tra trùng tên khoa
        public bool KiemTraTrungTen(
            string tenKhoa,
            int? idLoaiTru = null)
        {
            using var db = new QuanLySinhVienDbContext();

            string ten = tenKhoa.Trim().ToLower();

            return db.Khoas.Any(k =>
                k.TenKhoa.ToLower() == ten &&
                (!idLoaiTru.HasValue || k.Id != idLoaiTru.Value));
        }

        // 4. Thêm khoa
        public void ThemMoi(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();

            db.Khoas.Add(khoa);
            db.SaveChanges();
        }

        // 5. Cập nhật khoa
        public void CapNhat(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();

            Khoa? khoaTrongDb = db.Khoas
                .FirstOrDefault(k => k.Id == khoa.Id);

            if (khoaTrongDb == null)
            {
                throw new Exception("Không tìm thấy khoa cần sửa!");
            }

            khoaTrongDb.TenKhoa = khoa.TenKhoa;

            db.SaveChanges();
        }

        // 6. Xóa khoa
        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();

            Khoa? khoa = db.Khoas
                .FirstOrDefault(k => k.Id == id);

            if (khoa == null)
            {
                throw new Exception("Không tìm thấy khoa cần xóa!");
            }

            db.Khoas.Remove(khoa);
            db.SaveChanges();
        }

        // 7. Đếm số sinh viên thuộc khoa
        public int DemSoSinhVienThuocKhoa(int khoaId)
        {
            using var db = new QuanLySinhVienDbContext();

            return db.SinhViens
                .Count(sv => sv.KhoaId == khoaId);
        }
    }
}
