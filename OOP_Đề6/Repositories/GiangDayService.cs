using System.Data;
using System.Data.SQLite;
using OOP_Đề6.Data;
using OOP_Đề6.Models;

namespace OOP_Đề6.Repositories
{
    public class GiangDayRepository
    {
        public DataTable LayDanhSach()
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
SELECT gd.MaGD, gd.MaGV, gv.HoTen, gd.MaMon, mh.TenMon, gd.GioDay, gd.NamHoc
FROM GiangDay gd
JOIN GiangVien gv ON gd.MaGV = gv.MaGV
JOIN MonHoc mh ON gd.MaMon = mh.MaMon";

                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool Them(GiangDay gd)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"INSERT INTO GiangDay(MaGD, MaGV, MaMon, GioDay, NamHoc)
                               VALUES(@MaGD, @MaGV, @MaMon, @GioDay, @NamHoc)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGD", gd.MaGD);
                    cmd.Parameters.AddWithValue("@MaGV", gd.MaGV);
                    cmd.Parameters.AddWithValue("@MaMon", gd.MaMon);
                    cmd.Parameters.AddWithValue("@GioDay", gd.GioDay);
                    cmd.Parameters.AddWithValue("@NamHoc", gd.NamHoc);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sua(GiangDay gd)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"UPDATE GiangDay
                               SET MaGV=@MaGV, MaMon=@MaMon, GioDay=@GioDay, NamHoc=@NamHoc
                               WHERE MaGD=@MaGD";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGD", gd.MaGD);
                    cmd.Parameters.AddWithValue("@MaGV", gd.MaGV);
                    cmd.Parameters.AddWithValue("@MaMon", gd.MaMon);
                    cmd.Parameters.AddWithValue("@GioDay", gd.GioDay);
                    cmd.Parameters.AddWithValue("@NamHoc", gd.NamHoc);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Xoa(string maGD)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM GiangDay WHERE MaGD=@MaGD";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGD", maGD);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable ThongKeGioGiang(int namHoc)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
SELECT gv.MaGV, gv.HoTen, gv.Khoa, @NamHoc AS NamHoc,
       IFNULL(SUM(gd.GioDay), 0) AS TongSoGioDay
FROM GiangVien gv
LEFT JOIN GiangDay gd 
       ON gv.MaGV = gd.MaGV 
      AND gd.NamHoc = @NamHoc
GROUP BY gv.MaGV, gv.HoTen, gv.Khoa
ORDER BY gv.MaGV";

                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@NamHoc", namHoc);

                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable KiemTraGiangVienKhongDay(int namHoc)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
SELECT gv.MaGV, gv.HoTen, gv.Khoa, @NamHoc AS NamHoc,
       IFNULL(SUM(gd.GioDay), 0) AS TongSoGioDay
FROM GiangVien gv
LEFT JOIN GiangDay gd 
       ON gv.MaGV = gd.MaGV 
      AND gd.NamHoc = @NamHoc
GROUP BY gv.MaGV, gv.HoTen, gv.Khoa
HAVING IFNULL(SUM(gd.GioDay), 0) = 0
ORDER BY gv.MaGV";

                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@NamHoc", namHoc);

                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public int LayTongGioCuaGiangVienTrongNam(string maGV, int namHoc)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
SELECT IFNULL(SUM(GioDay), 0)
FROM GiangDay
WHERE MaGV=@MaGV AND NamHoc=@NamHoc";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", maGV);
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);

                    object kq = cmd.ExecuteScalar();

                    if (kq == null)
                        return 0;

                    return int.Parse(kq.ToString());
                }
            }
        }
    }
}