using System;

namespace PA.Models
{
    /// <summary>
    /// Clasa de obiect Pacient cu atribute, constructori, proprietati, functii de acces si calcul varsta.
    /// </summary>
    [Serializable]
    public class Pacient : Persoana
    {
        private string _cnp;
        private DateTime _dataNasterii;
        private string _oras;
        private string _adresa;
        private double _latitudine;
        private double _longitudine;

        public Pacient() : base()
        {
            _cnp = string.Empty;
            _dataNasterii = DateTime.Today.AddYears(-30);
            _oras = "Bucuresti";
            _adresa = string.Empty;
            _latitudine = 44.4268;
            _longitudine = 26.1025;
        }

        public Pacient(int id, string numeComplet, string cnp, string email, string telefon,
            DateTime dataNasterii, string oras, string adresa, double latitudine = 44.4268, double longitudine = 26.1025)
            : base(id, numeComplet, email, telefon)
        {
            _cnp = cnp ?? string.Empty;
            _dataNasterii = dataNasterii;
            _oras = oras ?? string.Empty;
            _adresa = adresa ?? string.Empty;
            _latitudine = latitudine;
            _longitudine = longitudine;
        }

        public string CNP
        {
            get { return _cnp; }
            set { _cnp = value; }
        }

        public DateTime DataNasterii
        {
            get { return _dataNasterii; }
            set { _dataNasterii = value; }
        }

        public string Oras
        {
            get { return _oras; }
            set { _oras = value; }
        }

        public string Adresa
        {
            get { return _adresa; }
            set { _adresa = value; }
        }

        public double Latitudine
        {
            get { return _latitudine; }
            set { _latitudine = value; }
        }

        public double Longitudine
        {
            get { return _longitudine; }
            set { _longitudine = value; }
        }

        public string GetCNP() { return _cnp; }
        public void SetCNP(string valoare) { _cnp = valoare; }

        public int CalculeazaVarsta()
        {
            var azi = DateTime.Today;
            int varsta = azi.Year - _dataNasterii.Year;
            if (_dataNasterii.Date > azi.AddYears(-varsta)) varsta--;
            return Math.Max(0, varsta);
        }

        public bool EsteMajor()
        {
            return CalculeazaVarsta() >= 18;
        }

        public override string ObtineDescriere()
        {
            return string.Format("{0} | CNP: {1} | {2} ani | {3}",
                NumeComplet, _cnp, CalculeazaVarsta(), _oras);
        }
    }
}
