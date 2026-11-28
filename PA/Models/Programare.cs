using System;

namespace PA.Models
{
    /// <summary>
    /// Clasa de obiect Programare medicala, cu atribute, constructori, proprietati si metode specifice.
    /// </summary>
    [Serializable]
    public class Programare
    {
        private int _id;
        private int _pacientId;
        private int _medicId;
        private string _numePacient;
        private string _numeMedic;
        private string _numeSpecializare;
        private DateTime _dataOra;
        private string _status;
        private decimal _costTotal;
        private string _observatii;

        public Programare()
        {
            _numePacient = string.Empty;
            _numeMedic = string.Empty;
            _numeSpecializare = string.Empty;
            _dataOra = DateTime.Now.AddDays(1);
            _status = "Programata";
            _observatii = string.Empty;
        }

        public Programare(int id, int pacientId, int medicId, string numePacient, string numeMedic,
            string numeSpecializare, DateTime dataOra, string status, decimal costTotal, string observatii)
        {
            _id = id;
            _pacientId = pacientId;
            _medicId = medicId;
            _numePacient = numePacient ?? string.Empty;
            _numeMedic = numeMedic ?? string.Empty;
            _numeSpecializare = numeSpecializare ?? string.Empty;
            _dataOra = dataOra;
            _status = status ?? "Programata";
            _costTotal = costTotal;
            _observatii = observatii ?? string.Empty;
        }

        public int Id { get { return _id; } set { _id = value; } }
        public int PacientId { get { return _pacientId; } set { _pacientId = value; } }
        public int MedicId { get { return _medicId; } set { _medicId = value; } }
        public string NumePacient { get { return _numePacient; } set { _numePacient = value; } }
        public string NumeMedic { get { return _numeMedic; } set { _numeMedic = value; } }
        public string NumeSpecializare { get { return _numeSpecializare; } set { _numeSpecializare = value; } }
        public DateTime DataOra { get { return _dataOra; } set { _dataOra = value; } }
        public string Status { get { return _status; } set { _status = value; } }
        public decimal CostTotal { get { return _costTotal; } set { _costTotal = value; } }
        public string Observatii { get { return _observatii; } set { _observatii = value; } }

        public string GetStatus() { return _status; }
        public void SetStatus(string statusNou) { _status = statusNou; }

        public decimal CalculeazaCostCuDiscount(decimal procentDiscount)
        {
            if (procentDiscount < 0 || procentDiscount > 50)
                throw new AplicatieException("Discountul permis este intre 0% si 50%.", "Programare.CalculeazaCostCuDiscount");

            return Math.Round(_costTotal * (1m - procentDiscount / 100m), 2);
        }

        public bool EsteActiva()
        {
            return string.Equals(_status, "Programata", StringComparison.OrdinalIgnoreCase);
        }
    }
}
