namespace OOP_Đề6.Models
{
    public class GiangVien : DoiTuong
    {
        public string MaGV
        {
            get { return Ma; }
            set { Ma = value; }
        }

        public string HoTen
        {
            get { return Ten; }
            set { Ten = value; }
        }

        public string SDT { get; set; }
        public string Email { get; set; }
        public string Khoa { get; set; }

        public GiangVien()
        {
        }

        public GiangVien(string maGV, string hoTen, string sdt, string email, string khoa)
            : base(maGV, hoTen)
        {
            SDT = sdt;
            Email = email;
            Khoa = khoa;
        }

        public bool KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(MaGV)) return false;
            if (string.IsNullOrWhiteSpace(HoTen)) return false;
            if (string.IsNullOrWhiteSpace(Khoa)) return false;

            return true;
        }

        public override string LayLoaiDoiTuong()
        {
            return "Giảng viên";
        }

        public override string HienThiChiTiet()
        {
            return MaGV + " - " + HoTen + " - " + Khoa;
        }
    }
}