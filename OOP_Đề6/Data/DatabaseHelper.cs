using System.Data.SQLite;

namespace OOP_Đề6.Data
{
    public static class DatabaseHelper
    {
        private static readonly string TepDb = @"C:\OOP_ST4\OOP_Đề6\OOP_Đề6.db";

        public static string ConnectionString
        {
            get
            {
                return "Data Source=" + TepDb + ";Version=3;Foreign Keys=True;";
            }
        }

        public static SQLiteConnection GetConnection()
        {
            SQLiteConnection conn = new SQLiteConnection(ConnectionString);
            conn.Open();

            using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn))
            {
                cmd.ExecuteNonQuery();
            }

            return conn;
        }
    }
}