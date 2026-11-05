using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;

namespace ThienPhuc_EduCenter.BLL
{
    public class PhieuThuBLL
    {
        PhieuThuDAL dal = new PhieuThuDAL();
        LopHocDAL lopDal = new LopHocDAL();

        public decimal TinhCongNo(string maHocVien, string maLop)
        {
            // Công nợ = Học phí gốc của lớp - Tổng số tiền đã thu của học viên đó trong lớp đó
            decimal hocPhiGoc = lopDal.LayHocPhiCuaLop(maLop);
            decimal tongDaDong = dal.TinhTongTienDaDong(maHocVien, maLop);

            return hocPhiGoc - tongDaDong;
        }

        public string LapPhieuThu(PhieuThu pt)
        {
            if (pt.SoTienDaDong <= 0)
                return "Số tiền thu phải lớn hơn 0!";

            // Chặn không cho thu lố tiền
            decimal noHienTai = TinhCongNo(pt.MaHocVien, pt.MaLop);
            if (pt.SoTienDaDong > noHienTai)
            {
                return $"Thu lố tiền! Học viên này chỉ còn nợ {noHienTai:N0} VNĐ.";
            }

            return dal.LuuPhieuThu(pt) ? "Thu tiền thành công!" : "Lỗi lưu phiếu thu!";
        }
    }
}