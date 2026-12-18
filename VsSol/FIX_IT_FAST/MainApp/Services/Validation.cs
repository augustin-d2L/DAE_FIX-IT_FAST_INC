
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace MainApp.Services
{
    public static class Validation
    {
        public const int MaxClientNameLength = 100;
        public const int MaxCompanyNameLength = 150;
        public const int MaxTicketTitleLength = 250;
        public const int MaxTicketDescriptionLength = 500;
        public const int MaxCommentLength = 250;
        public const int MaxCompanyAddressLength = 255;
        public const int MaxUsernameLength = 256;
        public const int MaxEmailLength = 256;
        public const int MaxPasswordLength = 128;
        public const int MaxDomainLength = 253;
        // Contact Admin
        public const int MaxMessageTitleLength = 100;
        public const int MaxMessageContentLength = 500;

        public static bool EstObligatoire(string? valeur)
        {
            return !string.IsNullOrWhiteSpace(valeur);
        }
        public static bool DomainValide(string? domain)
        {
            if (!LongueurValide(domain, 1, MaxDomainLength))
                return false;

            if (ContientEspaces(domain))
                return false;

            return Regex.IsMatch(
                domain!,
                @"\A(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z]{2,63}\z");
        }

        public static string? ValiderChampObligatoire(
            string? valeur,
            string nomChamp)
        {
            if (string.IsNullOrWhiteSpace(valeur))
            {
                return $"{nomChamp} is required.";
            }

            return null;
        }

        public static bool LongueurValide(
            string? valeur,
            int min,
            int max)
        {
            if (valeur == null)
                return false;

            return valeur.Length >= min &&
                   valeur.Length <= max;
        }

        public static bool ContientEspaces(string? valeur)
        {
            return valeur != null &&
                   valeur.Any(char.IsWhiteSpace);
        }

        public static bool UsernameValide(string? username)
        {
            if (!LongueurValide(username, 1, MaxUsernameLength))
                return false;

            return Regex.IsMatch(
                username!,
                @"\A[a-zA-Z0-9._@+\-]+\z"
            );
        }

        public static bool EmailValide(string? email)
        {
            if (!LongueurValide(email, 1, MaxEmailLength))
                return false;

            if (ContientEspaces(email))
                return false;

            return Regex.IsMatch(
                email!,
                @"\A[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z]{2,63}\z"
            );
        }

        public static bool PasswordInputValide(string? password)
        {
            return LongueurValide(password, 1, MaxPasswordLength)
                && !ContientEspaces(password);
        }

        public static bool SelectionValide(object? valeur)
        {
            return valeur != null;
        }
    }
}
