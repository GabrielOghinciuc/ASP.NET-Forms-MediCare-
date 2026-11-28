using System;

namespace PA.Models
{
    /// <summary>
    /// Exceptie personalizata pentru gestionarea erorilor din logica afacerii si accesul la date.
    /// </summary>
    [Serializable]
    public class AplicatieException : Exception
    {
        public string SursaOperatie { get; private set; }

        public AplicatieException(string message) : base(message)
        {
            SursaOperatie = "Necunoscuta";
        }

        public AplicatieException(string message, string sursaOperatie) : base(message)
        {
            SursaOperatie = sursaOperatie;
        }

        public AplicatieException(string message, string sursaOperatie, Exception innerException)
            : base(message, innerException)
        {
            SursaOperatie = sursaOperatie;
        }
    }
}
