using System;
using System.Linq;
using System.Web.Mvc;
using PA.BusinessLogic;
using PA.DataAccess;
using PA.Models;

namespace PA.Controllers
{
    /// <summary>
    /// Controller ASP.NET MVC 5 integrat in aplicatie pentru gestionarea medicilor si analizelor LINQ/EF6.
    /// </summary>
    public class ClinicaMvcController : Controller
    {
        private readonly EfClinicaService _efService = new EfClinicaService();
        private readonly AdoNetRepository _adoRepo = new AdoNetRepository();

        public ActionResult Index()
        {
            var dashboard = _efService.ObtineDashboardEf();
            return View(dashboard);
        }

        public ActionResult Medici(int? specializareId, string cautare)
        {
            ViewBag.Specializari = new SelectList(_adoRepo.ObtineSpecializari(), "Id", "Nume", specializareId);
            ViewBag.Cautare = cautare;
            var medici = _efService.ObtineMediciFiltratiEf(specializareId, cautare);
            return View(medici);
        }

        public ActionResult DetaliiMedic(int id)
        {
            var medic = _efService.ObtineDetaliiMedicEf(id);
            if (medic == null) return HttpNotFound("Medicul nu a fost gasit.");
            return View(medic);
        }

        [HttpGet]
        public ActionResult AdaugaMedic()
        {
            ViewBag.Specializari = new SelectList(_adoRepo.ObtineSpecializari(), "Id", "Nume");
            return View(new MedicEntity { Activ = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdaugaMedic(MedicEntity model)
        {
            if (!ValidareRegex.EsteNumeValid(model.NumeComplet))
                ModelState.AddModelError("NumeComplet", "Numele trebuie sa contina minim 3 litere si fara cifre.");

            if (!ValidareRegex.EsteEmailValid(model.Email))
                ModelState.AddModelError("Email", "Adresa de email este invalida.");

            if (!ValidareRegex.EsteTelefonValid(model.Telefon))
                ModelState.AddModelError("Telefon", "Telefonul trebuie sa fie format RO valid (ex: 0722100201).");

            if (!ModelState.IsValid)
            {
                ViewBag.Specializari = new SelectList(_adoRepo.ObtineSpecializari(), "Id", "Nume", model.SpecializareId);
                return View(model);
            }

            try
            {
                model.Activ = true;
                _efService.AdaugaMedicEf(model);
                TempData["MesajSucces"] = "Medicul '" + model.NumeComplet + "' a fost salvat prin Entity Framework 6!";
                return RedirectToAction("Medici");
            }
            catch (AplicatieException ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Specializari = new SelectList(_adoRepo.ObtineSpecializari(), "Id", "Nume", model.SpecializareId);
                return View(model);
            }
        }

        public ActionResult AnalizaLinq()
        {
            var pacienti = _adoRepo.ObtinePacienti();
            var medici = _adoRepo.ObtineMedici();
            var programari = _adoRepo.ObtineProgramari();

            var linqService = new AnalizaLinqService();
            var rezultatObjects = linqService.GenereazaAnaliza(pacienti, medici, programari);
            var rezultatEf = _efService.ObtineDashboardEf();

            ViewBag.RezultatEf = rezultatEf;
            return View(rezultatObjects);
        }
    }
}
