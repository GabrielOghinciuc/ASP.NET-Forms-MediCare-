using System;

namespace PA.Models
{
    /// <summary>
    /// Clasa de baza pentru persoanele din sistem (Medici si Pacienti).
    /// Demonstreaza incapsularea, constructori, proprietati si functii de acces.
    /// </summary>
    [Serializable]
    public class Persoana
    {
        private int _id;
        private string _numeComplet;
        private string _email;
        private string _telefon;

        public Persoana()
        {
            _numeComplet = string.Empty;
            _email = string.Empty;
            _telefon = string.Empty;
        }

        public Persoana(int id, string numeComplet, string email, string telefon)
        {
            _id = id;
            _numeComplet = numeComplet ?? string.Empty;
            _email = email ?? string.Empty;
            _telefon = telefon ?? string.Empty;
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string NumeComplet
        {
            get { return _numeComplet; }
            set { _numeComplet = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string Telefon
        {
            get { return _telefon; }
            set { _telefon = value; }
        }

        public string GetNumeComplet() { return _numeComplet; }
        public void SetNumeComplet(string valoare) { _numeComplet = valoare; }

        public string GetEmail() { return _email; }
        public void SetEmail(string valoare) { _email = valoare; }

        public string GetTelefon() { return _telefon; }
        public void SetTelefon(string valoare) { _telefon = valoare; }

        public virtual string ObtineDescriere()
        {
            return string.Format("{0} ({1}, Tel: {2})", _numeComplet, _email, _telefon);
        }
    }
}
