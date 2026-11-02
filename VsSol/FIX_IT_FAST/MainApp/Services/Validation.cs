using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace MainApp.Services
{
    public static class Validation
    {
        
       
            // Vérifier si un champ obligatoire est rempli
            public static bool EstObligatoire(string? valeur)
            {
                return !string.IsNullOrWhiteSpace(valeur);
            }
        public static string? ValiderChampObligatoire(
            string? valeur,
            string nomChamp)
        {
            if (string.IsNullOrWhiteSpace(valeur))
            {
                return $"Le champ {nomChamp} est obligatoire.";
            }

            return null;
        }
        // Vérifier la longueur d'un texte
        public static bool LongueurValide(
                string? valeur,
                int min,
                int max)
            {
                if (valeur == null)
                    return false;

                return valeur.Length >= min && valeur.Length <= max;
            }

            // Vérifier le format d'une adresse courriel
            public static bool EmailValide(string? email)
            {
                if (string.IsNullOrWhiteSpace(email))
                    return false;

                return Regex.IsMatch(
                    email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"
                );
            }

            // Vérifier si un élément a été sélectionné
            public static bool SelectionValide(object? valeur)
            {
                return valeur != null;
            }
        }
    }

