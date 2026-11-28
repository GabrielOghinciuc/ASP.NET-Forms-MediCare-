using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using PA.BusinessLogic;
using PA.Models;

namespace PA.DataAccess
{
    public class MedicDetaliuViewModel
    {
        public int Id { get; set; }
        public string NumeComplet { get; set; }
        public string Specializare { get; set; }
        public string LocatieCabinet { get; set; }
        public string GradProfesional { get; set; }
        public string Email { get; set; }
        public string Telefon { get; set; }
        public decimal TarifConsultatie { get; set; }
        public decimal OnorariuNetEstimat { get; set; }
        public int NumarProgramari { get; set; }
        public decimal VenitGenerat { get; set; }
        public bool Activ { get; set; }
    }

    public class DashboardClinicaViewModel
    {
        public int TotalMedici { get; set; }
        public int TotalPacienti { get; set; }
        public int TotalProgramari { get; set; }
        public decimal VenitTotalFinalizat { get; set; }
        public List<MedicDetaliuViewModel> TopMedici { get; set; }
        public List<StatisticaSpecializareDto> StatisticiLinq { get; set; }
    }

    /// <summary>
    /// Serviciu de date bazat pe Entity Framework 6 si LINQ to Databases.
    /// </summary>
    public class EfClinicaService
    {
        public DashboardClinicaViewModel ObtineDashboardEf()
        {
            try
            {
                using (var db = new ClinicaDbContext())
                {
                    var mediciQuery =
                        from m in db.Medici.Include(x => x.Specializare).Include(x => x.Programari)
                        orderby m.Programari.Count descending, m.NumeComplet
                        select new MedicDetaliuViewModel
                        {
                            Id = m.Id,
                            NumeComplet = m.NumeComplet,
                            Specializare = m.Specializare.Nume,
                            LocatieCabinet = m.Specializare.LocatieCabinet,
                            GradProfesional = m.GradProfesional,
                            Email = m.Email,
                            Telefon = m.Telefon,
                            TarifConsultatie = m.Specializare.TarifStandard,
                            Activ = m.Activ,
                            NumarProgramari = m.Programari.Count,
                            VenitGenerat = m.Programari
                                .Where(p => p.Status != "Anulata")
                                .Select(p => (decimal?)p.CostTotal)
                                .Sum() ?? 0m
                        };

                    var listaMedici = mediciQuery.ToList();
                    foreach (var md in listaMedici)
                    {
                        var domainObj = new Medic(md.Id, md.NumeComplet, 0, md.Specializare,
                            md.Email, md.Telefon, md.GradProfesional, md.TarifConsultatie, md.Activ);
                        md.OnorariuNetEstimat = domainObj.CalculeazaOnorariuNet(30m);
                    }

                    // LINQ to Databases: agregare pe specializari direct in SQL Server prin EF6
                    var statisticiDb =
                        (from p in db.Programari
                         where p.Status != "Anulata"
                         group p by p.Medic.Specializare.Nume into g
                         orderby g.Sum(x => x.CostTotal) descending
                         select new StatisticaSpecializareDto
                         {
                             Specializare = g.Key,
                             NumarProgramari = g.Count(),
                             VenitTotal = g.Sum(x => x.CostTotal),
                             TarifMediu = g.Average(x => x.CostTotal)
                         }).ToList();

                    return new DashboardClinicaViewModel
                    {
                        TotalMedici = db.Medici.Count(),
                        TotalPacienti = db.Pacienti.Count(),
                        TotalProgramari = db.Programari.Count(),
                        VenitTotalFinalizat = db.Programari
                            .Where(p => p.Status == "Finalizata")
                            .Select(p => (decimal?)p.CostTotal)
                            .Sum() ?? 0m,
                        TopMedici = listaMedici,
                        StatisticiLinq = statisticiDb
                    };
                }
            }
            catch (Exception ex)
            {
                throw new AplicatieException("Eroare Entity Framework la interogarea dashboard-ului: " + ex.Message, "EfClinicaService.ObtineDashboardEf", ex);
            }
        }

        public List<MedicDetaliuViewModel> ObtineMediciFiltratiEf(int? specializareId, string cautare)
        {
            try
            {
                using (var db = new ClinicaDbContext())
                {
                    var query = db.Medici
                        .Include(m => m.Specializare)
                        .Include(m => m.Programari)
                        .AsQueryable();

                    if (specializareId.HasValue && specializareId.Value > 0)
                        query = query.Where(m => m.SpecializareId == specializareId.Value);

                    if (!string.IsNullOrWhiteSpace(cautare))
                    {
                        string term = cautare.Trim();
                        query = query.Where(m => m.NumeComplet.Contains(term) || m.Specializare.Nume.Contains(term));
                    }

                    var rezultat = query
                        .OrderBy(m => m.NumeComplet)
                        .Select(m => new MedicDetaliuViewModel
                        {
                            Id = m.Id,
                            NumeComplet = m.NumeComplet,
                            Specializare = m.Specializare.Nume,
                            LocatieCabinet = m.Specializare.LocatieCabinet,
                            GradProfesional = m.GradProfesional,
                            Email = m.Email,
                            Telefon = m.Telefon,
                            TarifConsultatie = m.Specializare.TarifStandard,
                            Activ = m.Activ,
                            NumarProgramari = m.Programari.Count,
                            VenitGenerat = m.Programari
                                .Where(p => p.Status != "Anulata")
                                .Select(p => (decimal?)p.CostTotal)
                                .Sum() ?? 0m
                        }).ToList();

                    foreach (var md in rezultat)
                    {
                        var domainObj = new Medic(md.Id, md.NumeComplet, 0, md.Specializare,
                            md.Email, md.Telefon, md.GradProfesional, md.TarifConsultatie, md.Activ);
                        md.OnorariuNetEstimat = domainObj.CalculeazaOnorariuNet(30m);
                    }

                    return rezultat;
                }
            }
            catch (Exception ex)
            {
                throw new AplicatieException("Eroare Entity Framework la filtrarea medicilor: " + ex.Message, "EfClinicaService.ObtineMediciFiltratiEf", ex);
            }
        }

        public MedicDetaliuViewModel ObtineDetaliiMedicEf(int id)
        {
            using (var db = new ClinicaDbContext())
            {
                var m = db.Medici
                    .Include(x => x.Specializare)
                    .Include(x => x.Programari)
                    .FirstOrDefault(x => x.Id == id);

                if (m == null) return null;

                var domainObj = new Medic(m.Id, m.NumeComplet, m.SpecializareId, m.Specializare.Nume,
                    m.Email, m.Telefon, m.GradProfesional, m.Specializare.TarifStandard, m.Activ);

                return new MedicDetaliuViewModel
                {
                    Id = m.Id,
                    NumeComplet = m.NumeComplet,
                    Specializare = m.Specializare.Nume,
                    LocatieCabinet = m.Specializare.LocatieCabinet,
                    GradProfesional = m.GradProfesional,
                    Email = m.Email,
                    Telefon = m.Telefon,
                    TarifConsultatie = m.Specializare.TarifStandard,
                    OnorariuNetEstimat = domainObj.CalculeazaOnorariuNet(30m),
                    Activ = m.Activ,
                    NumarProgramari = m.Programari.Count,
                    VenitGenerat = m.Programari.Where(p => p.Status != "Anulata").Sum(p => (decimal?)p.CostTotal) ?? 0m
                };
            }
        }

        public void AdaugaMedicEf(MedicEntity entity)
        {
            var domainMedic = new Medic(0, entity.NumeComplet, entity.SpecializareId, "",
                entity.Email, entity.Telefon, entity.GradProfesional, 0m, true);
            ValidareRegex.ValideazaMedic(domainMedic);

            try
            {
                using (var db = new ClinicaDbContext())
                {
                    db.Medici.Add(entity);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new AplicatieException("Nu s-a putut salva medicul prin Entity Framework: " + ex.Message, "EfClinicaService.AdaugaMedicEf", ex);
            }
        }
    }
}
