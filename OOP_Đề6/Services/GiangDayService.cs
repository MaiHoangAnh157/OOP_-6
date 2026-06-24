using System.Data;
using OOP_Đề6.Models;
using OOP_Đề6.Repositories;

namespace OOP_Đề6.Services
{
    public class GiangDayService
    {
        private GiangDayRepository giangDayRepo = new GiangDayRepository();
        private GiangVienRepository giangVienRepo = new GiangVienRepository();

        public DataTable LayDanhSach()
        {
            return giangDayRepo.LayDanhSach();
        }

        public bool Them(GiangDay gd)
        {
            if (gd == null) return false;
            if (!gd.KiemTraHopLe()) return false;

            return giangDayRepo.Them(gd);
        }

        public bool Sua(GiangDay gd)
        {
            if (gd == null) return false;
            if (!gd.KiemTraHopLe()) return false;

            return giangDayRepo.Sua(gd);
        }

        public bool Xoa(string maGD)
        {
            if (string.IsNullOrWhiteSpace(maGD)) return false;

            return giangDayRepo.Xoa(maGD);
        }

        public DataTable ThongKeGioGiang(int namHoc)
        {
            return giangDayRepo.ThongKeGioGiang(namHoc);
        }

        public DataTable KiemTraGiangVienKhongDay(int namHoc)
        {
            return giangDayRepo.KiemTraGiangVienKhongDay(namHoc);
        }

        public int LayTongGioCuaGiangVienTrongNam(string maGV, int namHoc)
        {
            return giangDayRepo.LayTongGioCuaGiangVienTrongNam(maGV, namHoc);
        }

        public bool XoaGiangVienKhongDay(string maGV, int namHoc)
        {
            int tongGio = giangDayRepo.LayTongGioCuaGiangVienTrongNam(maGV, namHoc);

            if (tongGio == 0)
            {
                return giangVienRepo.Xoa(maGV);
            }

            return false;
        }
    }
}