using System.Collections.Generic;
using System.Data.SQLite;
using OOP_Đề6.Data;
using OOP_Đề6.Models;

namespace OOP_Đề6.Repositories
{
    public class GiangVienRepository
    {
        public List<GiangVien> LayDanhSach()
        {
            List<GiangVien> ds = new List<GiangVien>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM GiangVien";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GiangVien gv = new GiangVien();
                            gv.MaGV = reader["MaGV"].ToString();
                            gv.HoTen = reader["HoTen"].ToString();
                            gv.SDT = reader["SDT"].ToString();
                            gv.Email = reader["Email"].ToString();
                            gv.Khoa = reader["Khoa"].ToString();

                            ds.Add(gv);
                        }
                    }
                }
            }

            return ds;
        }

        public bool Them(GiangVien gv)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"INSERT INTO GiangVien(MaGV, HoTen, SDT, Email, Khoa)
                               VALUES(@MaGV, @HoTen, @SDT, @Email, @Khoa)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", gv.MaGV);
                    cmd.Parameters.AddWithValue("@HoTen", gv.HoTen);
                    cmd.Parameters.AddWithValue("@SDT", gv.SDT);
                    cmd.Parameters.AddWithValue("@Email", gv.Email);
                    cmd.Parameters.AddWithValue("@Khoa", gv.Khoa);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sua(GiangVien gv)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"UPDATE GiangVien 
                               SET HoTen=@HoTen, SDT=@SDT, Email=@Email, Khoa=@Khoa
                               WHERE MaGV=@MaGV";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", gv.MaGV);
                    cmd.Parameters.AddWithValue("@HoTen", gv.HoTen);
                    cmd.Parameters.AddWithValue("@SDT", gv.SDT);
                    cmd.Parameters.AddWithValue("@Email", gv.Email);
                    cmd.Parameters.AddWithValue("@Khoa", gv.Khoa);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Xoa(string maGV)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM GiangVien WHERE MaGV=@MaGV";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", maGV);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<GiangVien> TimKiem(string tuKhoa)
        {
            List<GiangVien> ds = new List<GiangVien>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"SELECT * FROM GiangVien
                               WHERE MaGV LIKE @TuKhoa
                                  OR HoTen LIKE @TuKhoa
                                  OR Khoa LIKE @TuKhoa";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GiangVien gv = new GiangVien();
                            gv.MaGV = reader["MaGV"].ToString();
                            gv.HoTen = reader["HoTen"].ToString();
                            gv.SDT = reader["SDT"].ToString();
                            gv.Email = reader["Email"].ToString();
                            gv.Khoa = reader["Khoa"].ToString();

                            ds.Add(gv);
                        }
                    }
                }
            }

            return ds;
        }

        public List<GiangVien> LocTheoKhoa(string khoa)
        {
            List<GiangVien> ds = new List<GiangVien>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM GiangVien WHERE Khoa=@Khoa";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Khoa", khoa);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GiangVien gv = new GiangVien();
                            gv.MaGV = reader["MaGV"].ToString();
                            gv.HoTen = reader["HoTen"].ToString();
                            gv.SDT = reader["SDT"].ToString();
                            gv.Email = reader["Email"].ToString();
                            gv.Khoa = reader["Khoa"].ToString();

                            ds.Add(gv);
                        }
                    }
                }
            }

            return ds;
        }

        public List<string> LayDanhSachKhoa()
        {
            List<string> ds = new List<string>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT DISTINCT Khoa FROM GiangVien ORDER BY Khoa";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ds.Add(reader["Khoa"].ToString());
                        }
                    }
                }
            }

            return ds;
        }
    }
}