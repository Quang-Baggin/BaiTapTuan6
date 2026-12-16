using DAL;
using DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL
{
    public class SinhVienBLL
    {
        private readonly SinhVienDAL sinhVienDAL =
            new SinhVienDAL();

        // 1. Lấy danh sách
        public List<SinhVien> LayDanhSach()
        {
            return sinhVienDAL.LayDanhSach();
        }

        // 2. Lấy theo Id
        public SinhVien? LayTheoId(int id)
        {
            return sinhVienDAL.LayTheoId(id);
        }

        // 3. Hàm kiểm tra dữ liệu dùng chung
        private void ValidateDuLieu(
            string maSV,
            string hoTen,
            int khoaId,
            string? diemTBText,
            out double? diemTB)
        {
            // Kiểm tra mã sinh viên
            if (string.IsNullOrWhiteSpace(maSV))
            {
                throw new Exception("Mã sinh viên không được để trống!");
            }

            // Kiểm tra họ tên
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                throw new Exception("Họ tên không được để trống!");
            }

            // Kiểm tra khoa
            if (khoaId <= 0)
            {
                throw new Exception("Vui lòng chọn khoa!");
            }

            // Điểm có thể để trống
            diemTB = null;

            if (!string.IsNullOrWhiteSpace(diemTBText))
            {
                // Kiểm tra có phải số hay không
                if (!double.TryParse(diemTBText, out double diem))
                {
                    throw new Exception("Điểm trung bình phải là số hợp lệ!");
                }

                // Kiểm tra khoảng điểm
                if (diem < 0 || diem > 10)
                {
                    throw new Exception("Điểm phải nằm trong khoảng 0 - 10!");
                }

                diemTB = diem;
            }
        }

        // 4. Thêm sinh viên
        public void ThemMoi(
            string maSV,
            string hoTen,
            DateTime ngaySinh,
            string gioiTinh,
            int khoaId,
            string? diemTBText)
        {
            double? diemTB;

            ValidateDuLieu(
                maSV,
                hoTen,
                khoaId,
                diemTBText,
                out diemTB);

            maSV = maSV.Trim();

            // Kiểm tra trùng mã
            if (sinhVienDAL.KiemTraTrungMa(maSV))
            {
                throw new Exception(
                    $"Mã sinh viên '{maSV}' đã tồn tại!");
            }

            // Tạo đối tượng sinh viên
            SinhVien sv = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen.Trim(),
                NgaySinh = ngaySinh,
                GioiTinh = gioiTinh,
                KhoaId = khoaId,
                DiemTB = diemTB
            };

            sinhVienDAL.ThemMoi(sv);
        }

        // 5. Cập nhật sinh viên
        public void CapNhat(
            int id,
            string maSVHienTai,
            string hoTen,
            DateTime ngaySinh,
            string gioiTinh,
            int khoaId,
            string? diemTBText)
        {
            double? diemTB;

            ValidateDuLieu(
                maSVHienTai,
                hoTen,
                khoaId,
                diemTBText,
                out diemTB);

            SinhVien sv = new SinhVien
            {
                Id = id,
                MaSV = maSVHienTai.Trim(),
                HoTen = hoTen.Trim(),
                NgaySinh = ngaySinh,
                GioiTinh = gioiTinh,
                KhoaId = khoaId,
                DiemTB = diemTB
            };

            sinhVienDAL.CapNhat(sv);
        }

        // 6. Xóa sinh viên
        public void Xoa(int id)
        {
            sinhVienDAL.Xoa(id);
        }

        // 7. Tìm kiếm sinh viên
        public List<SinhVien> TimKiem(
            string? tuKhoaVanBan,
            int? khoaId,
            double diemTu,
            double diemDen,
            bool baoGomChuaCoDiem)
        {
            if (diemTu > diemDen)
            {
                throw new Exception(
                    "Điểm bắt đầu không được lớn hơn điểm kết thúc!");
            }

            return sinhVienDAL.TimKiem(
                tuKhoaVanBan,
                khoaId,
                diemTu,
                diemDen,
                baoGomChuaCoDiem);
        }
    }
}
