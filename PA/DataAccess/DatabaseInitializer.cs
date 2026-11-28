using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace PA.DataAccess
{
    /// <summary>
    /// Verifica la pornirea aplicatiei ca baza de date SQL Server LocalDB si tabelele sunt disponibile.
    /// </summary>
    public static class DatabaseInitializer
    {
        public static void EnsureDatabaseReady(string appDataPath)
        {
            var cs = ConfigurationManager.ConnectionStrings["ClinicaDB"];
            if (cs == null) return;

            using (var conn = new SqlConnection(cs.ConnectionString))
            {
                conn.Open();
                using (var checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Programari'", conn))
                {
                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (exists > 0) return;
                }

                string scriptPath = Path.Combine(appDataPath, "CreateDatabase.sql");
                if (!File.Exists(scriptPath)) return;

                string sql = File.ReadAllText(scriptPath);
                string[] batches = Regex.Split(sql, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
                foreach (string batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch)) continue;
                    using (var cmd = new SqlCommand(batch, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
