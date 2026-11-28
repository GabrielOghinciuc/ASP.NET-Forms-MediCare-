using System;

namespace PA.Models
{
    /// <summary>
    /// Clasa de obiect Medic cu atribute, constructori, proprietati, functii de acces si metode specifice.
    /// </summary>
    [Serializable]
    public class Medic : Persoana
    {
        private int _specializareId;
        private string _numeSpecializare;
        private string _gradProfesional;
        private decimal _tarifConsultatie;
        private bool _activ;

        public Medic() : base()
        {
            _numeSpecializare = string.Empty;
            _gradProfesional = "Medic Specialist";
            _activ = true;
        }

        public Medic(int id, string numeComplet, int specializareId, string numeSpecializare,
            string email, string telefon, string gradProfesional, decimal tarifConsultatie, bool activ)
            : base(id, numeComplet, email, telefon)
        {
            _specializareId = specializareId;
            _numeSpecializare = numeSpecializare ?? string.Empty;
            _gradProfesional = gradProfesional ?? "Medic Specialist";
            _tarifConsultatie = tarifConsultatie;
            _activ = activ;
        }

        public int SpecializareId
        {
            get { return _specializareId; }
            set { _specializareId = value; }
        }

        public string NumeSpecializare
        {
            get { return _numeSpecializare; }
            set { _numeSpecializare = value; }
        }

        public string GradProfesional
        {
            get { return _gradProfesional; }
            set { _gradProfesional = value; }
        }

        public decimal TarifConsultatie
        {
            get { return _tarifConsultatie; }
            set { _tarifConsultatie = value; }
        }

        public bool Activ
        {
            get { return _activ; }
            set { _activ = value; }
        }

        public string GetGradProfesional() { return _gradProfesional; }
        public void SetGradProfesional(string valoare) { _gradProfesional = valoare; }

        public decimal CalculeazaOnorariuNet(decimal procentComisionClinica = 30m)
        {
            if (procentComisionClinica < 0 || procentComisionClinica > 100)
                throw new AplicatieException("Procentul de comision trebuie sa fie intre 0 si 100.", "Medic.CalculeazaOnorariuNet");

            return Math.Round(_tarifConsultatie * (1m - procentComisionClinica / 100m), 2);
        }

        public override string ObtineDescriere()
        {
            return string.Format("{0} - {1} ({2}), Tarif: {3:N2} RON",
                NumeComplet, _gradProfesional, _numeSpecializare, _tarifConsultatie);
        }
    }
}
