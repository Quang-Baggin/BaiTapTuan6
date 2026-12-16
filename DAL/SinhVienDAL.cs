using DAL.Model;
using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace DAL
{
    public class SinhVienDAL
    {
        // 1. Lấy danh sách sinh viên
        public List<SinhVien> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();

            return db.SinhViens
                .Include(sv => sv.Khoa)
                .OrderBy(sv => sv.MaSV)
                .ToList();
        }

        // 2. Lấy sinh viên theo Id
        public SinhVien? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();

            return db.SinhViens
                .Include(sv => sv.Khoa)
                .FirstOrDefault(sv => sv.Id == id);
        }

        // 3. Kiểm tra trùng mã sinh viên
        public bool KiemTraTrungMa(string maSV)
        {
            using var db = new QuanLySinhVienDbContext();

            return db.SinhViens
                .Any(sv => sv.MaSV == maSV);
        }

        // 4. Thêm sinh viên
        public void ThemMoi(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();

            db.SinhViens.Add(sv);

            db.SaveChanges();
        }

        // 5. Cập nhật sinh viên
        public void CapNhat(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();

            // Tìm bản ghi gốc trong Database
            SinhVien? svTrongDb = db.SinhViens
                .FirstOrDefault(x => x.Id == sv.Id);

            if (svTrongDb == null)
            {
                throw new Exception("Không tìm thấy sinh viên cần sửa!");
            }

            // Cập nhật các thuộc tính
            svTrongDb.HoTen = sv.HoTen;
            svTrongDb.NgaySinh = sv.NgaySinh;
            svTrongDb.GioiTinh = sv.GioiTinh;
            svTrongDb.DiemTB = sv.DiemTB;
            svTrongDb.KhoaId = sv.KhoaId;

            // Không cập nhật Id và MaSV

            db.SaveChanges();
        }

        // 6. Xóa sinh viên
        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();

            SinhVien? sv = db.SinhViens
                .FirstOrDefault(x => x.Id == id);

            if (sv == null)
            {
                throw new Exception("Không tìm thấy sinh viên cần xóa!");
            }

            db.SinhViens.Remove(sv);

            db.SaveChanges();
        }

        // 7. Tìm kiếm sinh viên
        public List<SinhVien> TimKiem(
            string? tuKhoaVanBan,
            int? khoaId,
            double diemTu,
            double diemDen,
            bool baoGomChuaCoDiem)
        {
            using var db = new QuanLySinhVienDbContext();

            // Bước 1: Khởi tạo truy vấn
            IQueryable<SinhVien> truyVan = db.SinhViens
                .Include(sv => sv.Khoa)
                .AsQueryable();

            // Bước 2: Tìm theo mã SV hoặc họ tên
            if (!string.IsNullOrWhiteSpace(tuKhoaVanBan))
            {
                string tuKhoa = tuKhoaVanBan.Trim().ToLower();

                truyVan = truyVan.Where(sv =>
                    sv.MaSV.ToLower().Contains(tuKhoa) ||
                    sv.HoTen.ToLower().Contains(tuKhoa));
            }

            // Bước 3: Lọc theo khoa
            if (khoaId.HasValue)
            {
                truyVan = truyVan.Where(sv =>
                    sv.KhoaId == khoaId.Value);
            }

            // Bước 4: Lọc theo điểm
            if (baoGomChuaCoDiem)
            {
                truyVan = truyVan.Where(sv =>
                    !sv.DiemTB.HasValue ||
                    (sv.DiemTB.Value >= diemTu &&
                     sv.DiemTB.Value <= diemDen));
            }
            else
            {
                truyVan = truyVan.Where(sv =>
                    sv.DiemTB.HasValue &&
                    sv.DiemTB.Value >= diemTu &&
                    sv.DiemTB.Value <= diemDen);
            }

            return truyVan
                .OrderBy(sv => sv.MaSV)
                .ToList();
        }
    }
}
