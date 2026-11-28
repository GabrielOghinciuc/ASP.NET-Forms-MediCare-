using System;
using System.Collections.Generic;
using System.Linq;
using PA.Models;

namespace PA.BusinessLogic
{
    [Serializable]
    public class StatisticaSpecializareDto
    {
        public string Specializare { get; set; }
        public int NumarProgramari { get; set; }
        public decimal VenitTotal { get; set; }
        public decimal TarifMediu { get; set; }
    }

    [Serializable]
    public class RezumatAnalizaLinq
    {
        public int TotalPacienti { get; set; }
        public int PacientiMajori { get; set; }
        public double VarstaMediePacienti { get; set; }
        public int TotalProgramariActive { get; set; }
        public decimal VenitEstimatTotal { get; set; }
        public string TopSpecializare { get; set; }
        public List<StatisticaSpecializareDto> StatisticiSpecializari { get; set; }
        public List<Programare> ProgramariValoroase { get; set; }
    }

    /// <summary>
    /// Serviciu dedicat interogarilor LINQ to Objects pe colectii de entitati din memorie.
    /// </summary>
    public class AnalizaLinqService
    {
        public RezumatAnalizaLinq GenereazaAnaliza(
            IEnumerable<Pacient> pacienti,
            IEnumerable<Medic> medici,
            IEnumerable<Programare> programari)
        {
            var listaPacienti = (pacienti ?? Enumerable.Empty<Pacient>()).ToList();
            var listaMedici = (medici ?? Enumerable.Empty<Medic>()).ToList();
            var listaProgramari = (programari ?? Enumerable.Empty<Programare>()).ToList();

            // LINQ to Objects (sintaxa query): grupare programari pe specializare
            var statisticiQuery =
                (from pr in listaProgramari
                 where !string.Equals(pr.Status, "Anulata", StringComparison.OrdinalIgnoreCase)
                 group pr by pr.NumeSpecializare into grp
                 orderby grp.Sum(x => x.CostTotal) descending
                 select new StatisticaSpecializareDto
                 {
                     Specializare = string.IsNullOrEmpty(grp.Key) ? "Nespecificata" : grp.Key,
                     NumarProgramari = grp.Count(),
                     VenitTotal = grp.Sum(x => x.CostTotal),
                     TarifMediu = grp.Average(x => x.CostTotal)
                 }).ToList();

            // LINQ to Objects (sintaxa query + method): top programari peste media tarifelor
            decimal medie = listaProgramari.Any() ? listaProgramari.Average(p => p.CostTotal) : 0m;
            var programariValoroase =
                (from p in listaProgramari
                 where p.CostTotal >= medie && p.Status != "Anulata"
                 orderby p.CostTotal descending, p.DataOra descending
                 select p).Take(5).ToList();

            int majori = listaPacienti.Count(p => p.EsteMajor());
            double varstaMedie = listaPacienti.Any() ? Math.Round(listaPacienti.Average(p => p.CalculeazaVarsta()), 1) : 0;

            return new RezumatAnalizaLinq
            {
                TotalPacienti = listaPacienti.Count,
                PacientiMajori = majori,
                VarstaMediePacienti = varstaMedie,
                TotalProgramariActive = listaProgramari.Count(p => p.EsteActiva()),
                VenitEstimatTotal = listaProgramari
                    .Where(p => p.Status != "Anulata")
                    .Sum(p => p.CostTotal),
                TopSpecializare = statisticiQuery.FirstOrDefault()?.Specializare ?? "-",
                StatisticiSpecializari = statisticiQuery,
                ProgramariValoroase = programariValoroase
            };
        }

        public List<Pacient> FiltreazaPacientiLinq(IEnumerable<Pacient> pacienti, string cautare, string oras)
        {
            var query = from p in (pacienti ?? Enumerable.Empty<Pacient>())
                        select p;

            if (!string.IsNullOrWhiteSpace(cautare))
            {
                string term = cautare.Trim().ToLowerInvariant();
                query = query.Where(p =>
                    (p.NumeComplet ?? "").ToLowerInvariant().Contains(term) ||
                    (p.CNP ?? "").Contains(term) ||
                    (p.Email ?? "").ToLowerInvariant().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(oras) && oras != "Toate")
            {
                query = query.Where(p => string.Equals(p.Oras, oras, StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(p => p.NumeComplet).ToList();
        }
    }
}
