namespace OOP_Đề6.Models
{
    public class MonHoc : DoiTuong
    {
        private int soTinChi;
        private int soGio;

        public string MaMon
        {
            get { return Ma; }
            set { Ma = value; }
        }

        public string TenMon
        {
            get { return Ten; }
            set { Ten = value; }
        }

        public int SoTinChi
        {
            get { return soTinChi; }
            set
            {
                if (value >= 0)
                    soTinChi = value;
            }
        }

        public int SoGio
        {
            get { return soGio; }
            set
            {
                if (value >= 0)
                    soGio = value;
            }
        }

        public MonHoc()
        {
        }

        public MonHoc(string maMon, string tenMon, int soTinChi, int soGio)
            : base(maMon, tenMon)
        {
            SoTinChi = soTinChi;
            SoGio = soGio;
        }

        public bool KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(MaMon)) return false;
            if (string.IsNullOrWhiteSpace(TenMon)) return false;
            if (SoTinChi <= 0) return false;
            if (SoGio <= 0) return false;

            return true;
        }

        public override string LayLoaiDoiTuong()
        {
            return "Môn học";
        }

        public override string HienThiChiTiet()
        {
            return MaMon + " - " + TenMon + " - " + SoGio + " giờ";
        }
    }
}