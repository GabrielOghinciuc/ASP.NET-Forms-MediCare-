using System.Data.Entity;

namespace PA.DataAccess
{
    /// <summary>
    /// Entity Framework 6 DbContext (Entity Data Model) mapat pe tabelele din ClinicaDB.
    /// Permite interogari LINQ to Databases (LINQ to Entities).
    /// </summary>
    public class ClinicaDbContext : DbContext
    {
        static ClinicaDbContext()
        {
            Database.SetInitializer<ClinicaDbContext>(null);
        }

        public ClinicaDbContext() : base("name=ClinicaDB")
        {
        }

        public DbSet<SpecializareEntity> Specializari { get; set; }
        public DbSet<MedicEntity> Medici { get; set; }
        public DbSet<PacientEntity> Pacienti { get; set; }
        public DbSet<ProgramareEntity> Programari { get; set; }
        public DbSet<UtilizatorEntity> Utilizatori { get; set; }
    }
}
