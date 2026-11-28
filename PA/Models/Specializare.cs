using System;

namespace PA.Models
{
    /// <summary>
    /// Clasa de obiect Specializare medicala.
    /// </summary>
    [Serializable]
    public class Specializare
    {
        private int _id;
        private string _nume;
        private string _descriere;
        private decimal _tarifStandard;
        private string _locatieCabinet;

        public Specializare()
        {
            _nume = string.Empty;
            _descriere = string.Empty;
            _locatieCabinet = string.Empty;
        }

        public Specializare(int id, string nume, string descriere, decimal tarifStandard, string locatieCabinet)
        {
            _id = id;
            _nume = nume ?? string.Empty;
            _descriere = descriere ?? string.Empty;
            _tarifStandard = tarifStandard;
            _locatieCabinet = locatieCabinet ?? string.Empty;
        }

        public int Id { get { return _id; } set { _id = value; } }
        public string Nume { get { return _nume; } set { _nume = value; } }
        public string Descriere { get { return _descriere; } set { _descriere = value; } }
        public decimal TarifStandard { get { return _tarifStandard; } set { _tarifStandard = value; } }
        public string LocatieCabinet { get { return _locatieCabinet; } set { _locatieCabinet = value; } }

        public string GetNume() { return _nume; }
        public void SetNume(string valoare) { _nume = valoare; }

        public string ObtineEtichetaTarif()
        {
            return string.Format("{0} ({1:N2} RON)", _nume, _tarifStandard);
        }
    }
}
