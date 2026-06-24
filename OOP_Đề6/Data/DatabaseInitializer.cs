using System.Data.SQLite;

namespace OOP_Đề6.Data
{
    public static class DatabaseInitializer
    {
        public static void KhoiTao()
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
CREATE TABLE IF NOT EXISTS GiangVien (
    MaGV TEXT PRIMARY KEY,
    HoTen TEXT NOT NULL,
    SDT TEXT,
    Email TEXT,
    Khoa TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS MonHoc (
    MaMon TEXT PRIMARY KEY,
    TenMon TEXT NOT NULL,
    SoTinChi INTEGER NOT NULL,
    SoGio INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS GiangDay (
    MaGD TEXT PRIMARY KEY,
    MaGV TEXT NOT NULL,
    MaMon TEXT NOT NULL,
    GioDay INTEGER NOT NULL,
    NamHoc INTEGER NOT NULL,

    FOREIGN KEY (MaGV) REFERENCES GiangVien(MaGV) ON DELETE CASCADE,
    FOREIGN KEY (MaMon) REFERENCES MonHoc(MaMon) ON DELETE CASCADE
);
";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}