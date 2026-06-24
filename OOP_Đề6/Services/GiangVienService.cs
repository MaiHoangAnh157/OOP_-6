using System.Collections.Generic;
using OOP_Đề6.Models;
using OOP_Đề6.Repositories;

namespace OOP_Đề6.Services
{
    public class GiangVienService
    {
        private GiangVienRepository repo = new GiangVienRepository();

        public List<GiangVien> LayDanhSach()
        {
            return repo.LayDanhSach();
        }

        public bool Them(GiangVien gv)
        {
            if (gv == null) return false;
            if (!gv.KiemTraHopLe()) return false;

            return repo.Them(gv);
        }

        public bool Sua(GiangVien gv)
        {
            if (gv == null) return false;
            if (!gv.KiemTraHopLe()) return false;

            return repo.Sua(gv);
        }

        public bool Xoa(string maGV)
        {
            if (string.IsNullOrWhiteSpace(maGV)) return false;

            return repo.Xoa(maGV);
        }

        public List<GiangVien> TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return repo.LayDanhSach();

            return repo.TimKiem(tuKhoa);
        }

        public List<GiangVien> LocTheoKhoa(string khoa)
        {
            if (string.IsNullOrWhiteSpace(khoa))
                return repo.LayDanhSach();

            if (khoa == "Tất cả")
                return repo.LayDanhSach();

            return repo.LocTheoKhoa(khoa);
        }

        public List<string> LayDanhSachKhoa()
        {
            return repo.LayDanhSachKhoa();
        }

        public List<GiangVien> SapXepTangDanTheoTen()
        {
            List<GiangVien> ds = repo.LayDanhSach();

            ds.Sort(delegate (GiangVien gv1, GiangVien gv2)
            {
                string ten1 = LayTenCuoi(gv1.HoTen);
                string ten2 = LayTenCuoi(gv2.HoTen);

                int ketQua = string.Compare(ten1, ten2, true);

                if (ketQua == 0)
                {
                    return string.Compare(gv1.HoTen, gv2.HoTen, true);
                }

                return ketQua;
            });

            return ds;
        }

        private string LayTenCuoi(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                return "";

            hoTen = hoTen.Trim();

            int viTri = hoTen.LastIndexOf(' ');

            if (viTri == -1)
                return hoTen;

            return hoTen.Substring(viTri + 1);
        }
    }
}