using System;
using System.Text.RegularExpressions;
using PA.Models;

namespace PA.BusinessLogic
{
    /// <summary>
    /// Validari cu expresii regulate (Regex) pentru datele introduse de utilizator.
    /// </summary>
    public static class ValidareRegex
    {
        public const string PatternEmail = @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$";
        public const string PatternTelefonRo = @"^(\+40|0)[237][0-9]{8}$";
        public const string PatternCnp = @"^[1-8][0-9]{12}$";
        public const string PatternNume = @"^[A-Za-zĂÂÎȘȚăâîșț\s\-\.]{3,120}$";

        public static bool EsteEmailValid(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email.Trim(), PatternEmail);
        }

        public static bool EsteTelefonValid(string telefon)
        {
            return !string.IsNullOrWhiteSpace(telefon) && Regex.IsMatch(telefon.Trim(), PatternTelefonRo);
        }

        public static bool EsteCnpValid(string cnp)
        {
            return !string.IsNullOrWhiteSpace(cnp) && Regex.IsMatch(cnp.Trim(), PatternCnp);
        }

        public static bool EsteNumeValid(string nume)
        {
            return !string.IsNullOrWhiteSpace(nume) && Regex.IsMatch(nume.Trim(), PatternNume);
        }

        public static void ValideazaPacient(Pacient pacient)
        {
            if (pacient == null)
                throw new AplicatieException("Obiectul pacient nu poate fi nul.", "ValidareRegex.ValideazaPacient");

            if (!EsteNumeValid(pacient.NumeComplet))
                throw new AplicatieException("Numele complet trebuie sa contina cel putin 3 litere si fara cifre.", "ValidareRegex");

            if (!EsteCnpValid(pacient.CNP))
                throw new AplicatieException("CNP-ul trebuie sa contina exact 13 cifre valide.", "ValidareRegex");

            if (!EsteEmailValid(pacient.Email))
                throw new AplicatieException("Adresa de email nu respecta formatul valid (ex: nume@domeniu.ro).", "ValidareRegex");

            if (!EsteTelefonValid(pacient.Telefon))
                throw new AplicatieException("Numarul de telefon trebuie sa fie in format romanesc valid (ex: 0721234567 sau +40721234567).", "ValidareRegex");

            if (pacient.DataNasterii > DateTime.Today || pacient.DataNasterii < new DateTime(1900, 1, 1))
                throw new AplicatieException("Data nasterii nu este intr-un interval valid.", "ValidareRegex");
        }

        public static void ValideazaMedic(Medic medic)
        {
            if (medic == null)
                throw new AplicatieException("Obiectul medic nu poate fi nul.", "ValidareRegex.ValideazaMedic");

            if (!EsteNumeValid(medic.NumeComplet))
                throw new AplicatieException("Numele medicului este invalid.", "ValidareRegex");

            if (!EsteEmailValid(medic.Email))
                throw new AplicatieException("Email-ul medicului nu este valid.", "ValidareRegex");

            if (!EsteTelefonValid(medic.Telefon))
                throw new AplicatieException("Telefonul medicului trebuie sa fie format RO valid (ex: 0722100201).", "ValidareRegex");
        }
    }
}
