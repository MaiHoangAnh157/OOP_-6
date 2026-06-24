using System.Collections.Generic;
using System.Data.SQLite;
using OOP_Đề6.Data;
using OOP_Đề6.Models;

namespace OOP_Đề6.Repositories
{
    public class MonHocRepository
    {
        public List<MonHoc> LayDanhSach()
        {
            List<MonHoc> ds = new List<MonHoc>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM MonHoc";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MonHoc mh = new MonHoc();
                            mh.MaMon = reader["MaMon"].ToString();
                            mh.TenMon = reader["TenMon"].ToString();
                            mh.SoTinChi = int.Parse(reader["SoTinChi"].ToString());
                            mh.SoGio = int.Parse(reader["SoGio"].ToString());

                            ds.Add(mh);
                        }
                    }
                }
            }

            return ds;
        }

        public bool Them(MonHoc mh)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"INSERT INTO MonHoc(MaMon, TenMon, SoTinChi, SoGio)
                               VALUES(@MaMon, @TenMon, @SoTinChi, @SoGio)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaMon", mh.MaMon);
                    cmd.Parameters.AddWithValue("@TenMon", mh.TenMon);
                    cmd.Parameters.AddWithValue("@SoTinChi", mh.SoTinChi);
                    cmd.Parameters.AddWithValue("@SoGio", mh.SoGio);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sua(MonHoc mh)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"UPDATE MonHoc
                               SET TenMon=@TenMon, SoTinChi=@SoTinChi, SoGio=@SoGio
                               WHERE MaMon=@MaMon";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaMon", mh.MaMon);
                    cmd.Parameters.AddWithValue("@TenMon", mh.TenMon);
                    cmd.Parameters.AddWithValue("@SoTinChi", mh.SoTinChi);
                    cmd.Parameters.AddWithValue("@SoGio", mh.SoGio);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Xoa(string maMon)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM MonHoc WHERE MaMon=@MaMon";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaMon", maMon);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}