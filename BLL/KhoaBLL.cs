using DAL;
using DAL.Model;

namespace BLL
{
    public class KhoaBLL
    {
        private KhoaDAL khoaDAL = new KhoaDAL();

        // 1. Lấy danh sách khoa
        public List<Khoa> LayDanhSach()
        {
            return khoaDAL.LayDanhSach();
        }

        // 2. Lấy khoa theo Id
        public Khoa? LayTheoId(int id)
        {
            return khoaDAL.LayTheoId(id);
        }

        // 3. Kiểm tra dữ liệu khoa
        public bool KiemTraDuLieu(string tenKhoa, out string loi)
        {
            loi = "";

            if (string.IsNullOrWhiteSpace(tenKhoa))
            {
                loi = "Vui lòng nhập tên khoa!";
                return false;
            }

            return true;
        }

        // 4. Thêm khoa
        public void ThemMoi(string tenKhoa)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieu(tenKhoa, out string loi))
            {
                throw new Exception(loi);
            }

            // Kiểm tra trùng tên
            if (khoaDAL.KiemTraTrungTen(tenKhoa))
            {
                throw new Exception("Tên khoa đã tồn tại!");
            }

            // Tạo đối tượng khoa
            Khoa khoa = new Khoa
            {
                TenKhoa = tenKhoa.Trim()
            };

            khoaDAL.ThemMoi(khoa);
        }

        // 5. Cập nhật khoa
        public void CapNhat(int id, string tenKhoa)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieu(tenKhoa, out string loi))
            {
                throw new Exception(loi);
            }

            // Kiểm tra khoa có tồn tại không
            Khoa? khoa = khoaDAL.LayTheoId(id);

            if (khoa == null)
            {
                throw new Exception("Không tìm thấy khoa cần sửa!");
            }

            // Kiểm tra trùng tên, ngoại trừ chính khoa đang sửa
            if (khoaDAL.KiemTraTrungTen(tenKhoa, id))
            {
                throw new Exception("Tên khoa đã tồn tại!");
            }

            khoa.TenKhoa = tenKhoa.Trim();

            khoaDAL.CapNhat(khoa);
        }

        // 6. Xóa khoa
        public void Xoa(int id)
        {
            // Kiểm tra khoa có tồn tại không
            Khoa? khoa = khoaDAL.LayTheoId(id);

            if (khoa == null)
            {
                throw new Exception("Không tìm thấy khoa cần xóa!");
            }

            // Kiểm tra số sinh viên thuộc khoa
            int soSinhVien = khoaDAL.DemSoSinhVienThuocKhoa(id);

            if (soSinhVien > 0)
            {
                throw new Exception(
                    "Không thể xóa khoa vì vẫn còn sinh viên thuộc khoa này!");
            }

            khoaDAL.Xoa(id);
        }
    }
}
