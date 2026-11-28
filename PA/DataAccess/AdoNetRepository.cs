using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using PA.BusinessLogic;
using PA.Models;

namespace PA.DataAccess
{
    public class UtilizatorAutentificat
    {
        public int Id { get; set; }
        public string NumeUtilizator { get; set; }
        public string Rol { get; set; }
        public string NumeComplet { get; set; }
        public string Email { get; set; }
    }

    /// <summary>
    /// Strat de acces la date prin ADO.NET:
    /// - Mediu conectat (SqlConnection, SqlCommand, SqlDataReader, Stored Procedures)
    /// - Mediu deconectat (SqlDataAdapter, DataSet, DataTable)
    /// - Tratarea exceptiilor (try-catch-throw-finally)
    /// </summary>
    public class AdoNetRepository
    {
        private readonly string _connectionString;

        public AdoNetRepository()
        {
            var cs = ConfigurationManager.ConnectionStrings["ClinicaDB"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                throw new AplicatieException("Sirul de conexiune 'ClinicaDB' lipseste din Web.config.", "AdoNetRepository");

            _connectionString = cs.ConnectionString;
        }

        public string ConnectionString { get { return _connectionString; } }

        // ====================================================================
        // 1. Mediu CONECTAT - Stored Procedure pentru autentificare (asp:Login)
        // ====================================================================
        public UtilizatorAutentificat AutentificaUtilizator(string numeUtilizator, string parola)
        {
            SqlConnection conn = null;
            SqlDataReader reader = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                using (var cmd = new SqlCommand("dbo.sp_AutentificareUtilizator", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NumeUtilizator", (numeUtilizator ?? "").Trim());
                    cmd.Parameters.AddWithValue("@Parola", parola ?? "");

                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        return new UtilizatorAutentificat
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            NumeUtilizator = reader.GetString(reader.GetOrdinal("NumeUtilizator")),
                            Rol = reader.GetString(reader.GetOrdinal("Rol")),
                            NumeComplet = reader.GetString(reader.GetOrdinal("NumeComplet")),
                            Email = reader.GetString(reader.GetOrdinal("Email"))
                        };
                    }
                    return null;
                }
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare SQL la autentificare: " + ex.Message, "AdoNetRepository.AutentificaUtilizator", ex);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        // ====================================================================
        // 2. Mediu CONECTAT - SqlDataReader pentru citire obiecte
        // ====================================================================
        public List<Specializare> ObtineSpecializari()
        {
            var lista = new List<Specializare>();
            SqlConnection conn = null;
            SqlDataReader reader = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                using (var cmd = new SqlCommand(
                    "SELECT Id, Nume, Descriere, TarifStandard, LocatieCabinet FROM dbo.Specializari ORDER BY Nume", conn))
                {
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Specializare(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.IsDBNull(2) ? "" : reader.GetString(2),
                            reader.GetDecimal(3),
                            reader.GetString(4)
                        ));
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare la incarcarea specializarilor: " + ex.Message, "AdoNetRepository.ObtineSpecializari", ex);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        public List<Medic> ObtineMedici()
        {
            var lista = new List<Medic>();
            SqlConnection conn = null;
            SqlDataReader reader = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                string sql = @"SELECT m.Id, m.NumeComplet, m.SpecializareId, s.Nume AS NumeSpecializare,
                                      m.Email, m.Telefon, m.GradProfesional, s.TarifStandard, m.Activ
                               FROM dbo.Medici m
                               INNER JOIN dbo.Specializari s ON m.SpecializareId = s.Id
                               ORDER BY m.NumeComplet";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Medic(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetInt32(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetString(5),
                            reader.GetString(6),
                            reader.GetDecimal(7),
                            reader.GetBoolean(8)
                        ));
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare la incarcarea medicilor: " + ex.Message, "AdoNetRepository.ObtineMedici", ex);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        public List<Pacient> ObtinePacienti()
        {
            var lista = new List<Pacient>();
            SqlConnection conn = null;
            SqlDataReader reader = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                string sql = @"SELECT Id, NumeComplet, CNP, Email, Telefon, DataNasterii, Oras, Adresa, Latitudine, Longitudine
                               FROM dbo.Pacienti ORDER BY NumeComplet";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Pacient(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2).Trim(),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetDateTime(5),
                            reader.GetString(6),
                            reader.GetString(7),
                            reader.GetDouble(8),
                            reader.GetDouble(9)
                        ));
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare la incarcarea pacientilor: " + ex.Message, "AdoNetRepository.ObtinePacienti", ex);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        public List<Programare> ObtineProgramari()
        {
            var lista = new List<Programare>();
            SqlConnection conn = null;
            SqlDataReader reader = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                string sql = @"SELECT pr.Id, pr.PacientId, pr.MedicId, pa.NumeComplet AS NumePacient,
                                      m.NumeComplet AS NumeMedic, s.Nume AS NumeSpecializare,
                                      pr.DataOra, pr.Status, pr.CostTotal, pr.Observatii
                               FROM dbo.Programari pr
                               INNER JOIN dbo.Pacienti pa ON pr.PacientId = pa.Id
                               INNER JOIN dbo.Medici m ON pr.MedicId = m.Id
                               INNER JOIN dbo.Specializari s ON m.SpecializareId = s.Id
                               ORDER BY pr.DataOra DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Programare(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            reader.GetInt32(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetString(5),
                            reader.GetDateTime(6),
                            reader.GetString(7),
                            reader.GetDecimal(8),
                            reader.IsDBNull(9) ? "" : reader.GetString(9)
                        ));
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare la incarcarea programarilor: " + ex.Message, "AdoNetRepository.ObtineProgramari", ex);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        // ====================================================================
        // 3. Mediu CONECTAT - CRUD Pacienti & Stored Procedure Programari
        // ====================================================================
        public int AdaugaPacient(Pacient pacient)
        {
            ValidareRegex.ValideazaPacient(pacient);

            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                string sql = @"INSERT INTO dbo.Pacienti
                               (NumeComplet, CNP, Email, Telefon, DataNasterii, Oras, Adresa, Latitudine, Longitudine)
                               OUTPUT INSERTED.Id
                               VALUES (@NumeComplet, @CNP, @Email, @Telefon, @DataNasterii, @Oras, @Adresa, @Latitudine, @Longitudine)";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@NumeComplet", pacient.NumeComplet.Trim());
                    cmd.Parameters.AddWithValue("@CNP", pacient.CNP.Trim());
                    cmd.Parameters.AddWithValue("@Email", pacient.Email.Trim());
                    cmd.Parameters.AddWithValue("@Telefon", pacient.Telefon.Trim());
                    cmd.Parameters.AddWithValue("@DataNasterii", pacient.DataNasterii.Date);
                    cmd.Parameters.AddWithValue("@Oras", pacient.Oras.Trim());
                    cmd.Parameters.AddWithValue("@Adresa", pacient.Adresa.Trim());
                    cmd.Parameters.AddWithValue("@Latitudine", pacient.Latitudine);
                    cmd.Parameters.AddWithValue("@Longitudine", pacient.Longitudine);

                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new AplicatieException("Exista deja un pacient inregistrat cu acest CNP.", "AdoNetRepository.AdaugaPacient", ex);

                throw new AplicatieException("Eroare SQL la adaugarea pacientului: " + ex.Message, "AdoNetRepository.AdaugaPacient", ex);
            }
            finally
            {
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        public void ActualizeazaPacient(Pacient pacient)
        {
            ValidareRegex.ValideazaPacient(pacient);

            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                string sql = @"UPDATE dbo.Pacienti
                               SET NumeComplet = @NumeComplet,
                                   Email = @Email,
                                   Telefon = @Telefon,
                                   Oras = @Oras,
                                   Adresa = @Adresa
                               WHERE Id = @Id";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", pacient.Id);
                    cmd.Parameters.AddWithValue("@NumeComplet", pacient.NumeComplet.Trim());
                    cmd.Parameters.AddWithValue("@Email", pacient.Email.Trim());
                    cmd.Parameters.AddWithValue("@Telefon", pacient.Telefon.Trim());
                    cmd.Parameters.AddWithValue("@Oras", pacient.Oras.Trim());
                    cmd.Parameters.AddWithValue("@Adresa", pacient.Adresa.Trim());

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        throw new AplicatieException("Pacientul selectat nu a fost gasit in baza de date.", "AdoNetRepository.ActualizeazaPacient");
                }
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare SQL la actualizarea pacientului: " + ex.Message, "AdoNetRepository.ActualizeazaPacient", ex);
            }
            finally
            {
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        public void StergePacient(int pacientId)
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                using (var cmd = new SqlCommand("DELETE FROM dbo.Pacienti WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", pacientId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare SQL la stergerea pacientului: " + ex.Message, "AdoNetRepository.StergePacient", ex);
            }
            finally
            {
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        public int AdaugaProgramareCuProcedura(int pacientId, int medicId, DateTime dataOra, string observatii, decimal discountProcent)
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                using (var cmd = new SqlCommand("dbo.sp_AdaugaProgramare", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PacientId", pacientId);
                    cmd.Parameters.AddWithValue("@MedicId", medicId);
                    cmd.Parameters.AddWithValue("@DataOra", dataOra);
                    cmd.Parameters.AddWithValue("@Observatii", observatii ?? string.Empty);
                    cmd.Parameters.AddWithValue("@DiscountProcent", discountProcent);

                    var outParam = new SqlParameter("@ProgramareIdNou", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return outParam.Value != DBNull.Value ? Convert.ToInt32(outParam.Value) : 0;
                }
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare la executarea procedurii stocate sp_AdaugaProgramare: " + ex.Message, "AdoNetRepository.AdaugaProgramareCuProcedura", ex);
            }
            finally
            {
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        public void ActualizeazaStatusProgramare(int programareId, string statusNou)
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                using (var cmd = new SqlCommand("UPDATE dbo.Programari SET Status = @Status WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", programareId);
                    cmd.Parameters.AddWithValue("@Status", statusNou);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare la actualizarea statusului: " + ex.Message, "AdoNetRepository.ActualizeazaStatusProgramare", ex);
            }
            finally
            {
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        // ====================================================================
        // 4. Mediu DECONECTAT - SqlDataAdapter + DataSet / DataTable
        // ====================================================================
        public DataSet ObtinePacientiDataSet(string filtruNume)
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                string sql = @"SELECT Id, NumeComplet, CNP, Email, Telefon, DataNasterii, Oras, Adresa
                               FROM dbo.Pacienti
                               WHERE (@Filtru = N'' OR NumeComplet LIKE @FiltruLike OR Oras LIKE @FiltruLike OR CNP LIKE @FiltruLike)
                               ORDER BY NumeComplet";

                var adapter = new SqlDataAdapter(sql, conn);
                string f = (filtruNume ?? string.Empty).Trim();
                adapter.SelectCommand.Parameters.AddWithValue("@Filtru", f);
                adapter.SelectCommand.Parameters.AddWithValue("@FiltruLike", "%" + f + "%");

                var ds = new DataSet("ClinicaDataSet");
                adapter.Fill(ds, "Pacienti");
                return ds;
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare DataSet la citirea pacientilor: " + ex.Message, "AdoNetRepository.ObtinePacientiDataSet", ex);
            }
            finally
            {
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        public DataTable ObtineStatisticiSpecializareTable()
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                var adapter = new SqlDataAdapter("dbo.sp_StatisticiPeSpecializare", conn);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                var dt = new DataTable("StatisticiSpecializari");
                adapter.Fill(dt);
                return dt;
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare la rularea sp_StatisticiPeSpecializare: " + ex.Message, "AdoNetRepository.ObtineStatisticiSpecializareTable", ex);
            }
            finally
            {
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }

        public DataTable ObtineRaportProgramariTable(int? specializareId, string status, DateTime? dataStart, DateTime? dataEnd)
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(_connectionString);
                var adapter = new SqlDataAdapter("dbo.sp_RaportProgramari", conn);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.AddWithValue("@SpecializareId", specializareId.HasValue ? (object)specializareId.Value : DBNull.Value);
                adapter.SelectCommand.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(status) ? (object)DBNull.Value : status);
                adapter.SelectCommand.Parameters.AddWithValue("@DataStart", dataStart.HasValue ? (object)dataStart.Value : DBNull.Value);
                adapter.SelectCommand.Parameters.AddWithValue("@DataEnd", dataEnd.HasValue ? (object)dataEnd.Value : DBNull.Value);

                var dt = new DataTable("RaportProgramari");
                adapter.Fill(dt);
                return dt;
            }
            catch (SqlException ex)
            {
                throw new AplicatieException("Eroare la generarea raportului: " + ex.Message, "AdoNetRepository.ObtineRaportProgramariTable", ex);
            }
            finally
            {
                if (conn != null && conn.State != ConnectionState.Closed) conn.Close();
            }
        }
    }
}
