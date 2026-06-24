namespace OOP_Đề6.Models
{
    public class GiangDay : DoiTuong
    {
        private int gioDay;
        private int namHoc;

        public string MaGD
        {
            get { return Ma; }
            set { Ma = value; }
        }

        public string MaGV { get; set; }
        public string MaMon { get; set; }

        public int GioDay
        {
            get { return gioDay; }
            set
            {
                if (value >= 0)
                    gioDay = value;
            }
        }

        public int NamHoc
        {
            get { return namHoc; }
            set
            {
                if (value >= 0)
                    namHoc = value;
            }
        }

        public GiangDay()
        {
        }

        public GiangDay(string maGD, string maGV, string maMon, int gioDay, int namHoc)
        {
            MaGD = maGD;
            MaGV = maGV;
            MaMon = maMon;
            GioDay = gioDay;
            NamHoc = namHoc;
        }

        public bool KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(MaGD)) return false;
            if (string.IsNullOrWhiteSpace(MaGV)) return false;
            if (string.IsNullOrWhiteSpace(MaMon)) return false;
            if (GioDay <= 0) return false;
            if (NamHoc <= 0) return false;

            return true;
        }

        public override string LayLoaiDoiTuong()
        {
            return "Giảng dạy";
        }

        public override string HienThiChiTiet()
        {
            return MaGD + " - " + MaGV + " - " + MaMon + " - " + GioDay + " giờ";
        }
    }
}