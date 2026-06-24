using System.Collections.Generic;
using OOP_Đề6.Models;
using OOP_Đề6.Repositories;

namespace OOP_Đề6.Services
{
    public class MonHocService
    {
        private MonHocRepository repo = new MonHocRepository();

        public List<MonHoc> LayDanhSach()
        {
            return repo.LayDanhSach();
        }

        public bool Them(MonHoc mh)
        {
            if (mh == null) return false;
            if (!mh.KiemTraHopLe()) return false;

            return repo.Them(mh);
        }

        public bool Sua(MonHoc mh)
        {
            if (mh == null) return false;
            if (!mh.KiemTraHopLe()) return false;

            return repo.Sua(mh);
        }

        public bool Xoa(string maMon)
        {
            if (string.IsNullOrWhiteSpace(maMon)) return false;

            return repo.Xoa(maMon);
        }
    }
}