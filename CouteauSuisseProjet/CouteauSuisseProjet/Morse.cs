///ETML
///Author : Nicolas Marques
///Date   : 11.11.2026
///Description : Un programe couteau Suisse avec plusieur outil à disposition (convertir en code morse. Convertisseur de base. Steganographie)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace CouteauSuisseProjet
{
    /// <summary>
    /// Va permettre de gérer l'interface et fonction pour convertir du texte en code morse.
    /// </summary>
    static internal class Morse
    {
        /// <summary>
        /// Cette méthode demande à l'utilisateur d'entrer un mot pour le convertir en code morse.
        /// S'il y a des accents, il les remets en lettre normale.
        /// Si c'est des caractères non supporté, il ignore.
        /// </summary>
        public static string ConvertLetterToMorse(bool isStegano, string steganoText)
        {
            string upperCaseText = "";
            string morseText = "";
            if (isStegano)
            {
                string userText = steganoText;

                userText = userText.Normalize(NormalizationForm.FormD);
                var normalizedText = userText.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray();
                upperCaseText = new string(normalizedText).Normalize(NormalizationForm.FormC).ToUpper();
                morseText = "";
            }
            else
            {
                Console.Write("Seulement les lettres de a à z (sans accent) et les chiffres entre 0 et 9 son prit en compte\n\n\nEntrez votre texte : ");
                string userText = Console.ReadLine();

                userText = userText.Normalize(NormalizationForm.FormD);
                var normalizedText = userText.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray();
                upperCaseText = new string(normalizedText).Normalize(NormalizationForm.FormC).ToUpper();
                morseText = "";
            }

            foreach (var letter in upperCaseText)
            {
                switch (letter)
                {
                    case 'A':
                        morseText += isStegano ? "\u200B\u200C\u200D" : ".-";
                        break;
                    case 'B':
                        morseText += isStegano ? "\u200C\u200B\u200B\u200B\u200D" : "-...";
                        break;
                    case 'C':
                        morseText += isStegano ? "\u200C\u200B\u200C\u200B\u200D" : "-.-.";
                        break;
                    case 'D':
                        morseText += isStegano ? "\u200C\u200B\u200B\u200D" : "-..";
                        break;
                    case 'E':
                        morseText += isStegano ? "\u200B\u200D" : ".";
                        break;
                    case 'F':
                        morseText += isStegano ? "\u200B\u200B\u200C\u200B\u200D" : "..-.";
                        break;
                    case 'G':
                        morseText += isStegano ? "\u200C\u200C\u200B\u200D" : "--.";
                        break;
                    case 'H':
                        morseText += isStegano ? "\u200B\u200B\u200B\u200B\u200D" : "....";
                        break;
                    case 'I':
                        morseText += isStegano ? "\u200B\u200B\u200D" : "..";
                        break;
                    case 'J':
                        morseText += isStegano ? "\u200B\u200C\u200C\u200C\u200D" : ".---";
                        break;
                    case 'K':
                        morseText += isStegano ? "\u200C\u200B\u200C\u200D" : "-.-";
                        break;
                    case 'L':
                        morseText += isStegano ? "\u200B\u200C\u200B\u200B\u200D" : ".-..";
                        break;
                    case 'M':
                        morseText += isStegano ? "\u200C\u200C\u200D" : "--";
                        break;
                    case 'N':
                        morseText += isStegano ? "\u200C\u200B\u200D" : "-.";
                        break;
                    case 'O':
                        morseText += isStegano ? "\u200C\u200C\u200C\u200D" : "---";
                        break;
                    case 'P':
                        morseText += isStegano ? "\u200B\u200C\u200C\u200B\u200D" : ".--.";
                        break;
                    case 'Q':
                        morseText += isStegano ? "\u200C\u200C\u200B\u200C\u200D" : "--.-";
                        break;
                    case 'R':
                        morseText += isStegano ? "\u200B\u200C\u200B\u200D" : ".-.";
                        break;
                    case 'S':
                        morseText += isStegano ? "\u200B\u200B\u200B\u200D" : "...";
                        break;
                    case 'T':
                        morseText += isStegano ? "\u200C\u200D" : "-";
                        break;
                    case 'U':
                        morseText += isStegano ? "\u200B\u200B\u200C\u200D" : "..-";
                        break;
                    case 'V':
                        morseText += isStegano ? "\u200B\u200B\u200B\u200C\u200D" : "...-";
                        break;
                    case 'W':
                        morseText += isStegano ? "\u200B\u200C\u200C\u200D" : ".--";
                        break;
                    case 'X':
                        morseText += isStegano ? "\u200C\u200B\u200B\u200C\u200D" : "-..-";
                        break;
                    case 'Y':
                        morseText += isStegano ? "\u200C\u200B\u200C\u200C\u200D" : "-.--";
                        break;
                    case 'Z':
                        morseText += isStegano ? "\u200C\u200C\u200B\u200B\u200D" : "--..";
                        break;
                    case '0':
                        morseText += isStegano ? "\u200C\u200C\u200C\u200C\u200C\u200D" : "-----";
                        break;
                    case '1':
                        morseText += isStegano ? "\u200B\u200C\u200C\u200C\u200C\u200D" : ".----";
                        break;
                    case '2':
                        morseText += isStegano ? "\u200B\u200B\u200C\u200C\u200C\u200D" : "..---";
                        break;
                    case '3':
                        morseText += isStegano ? "\u200B\u200B\u200B\u200C\u200C\u200D" : "...--";
                        break;
                    case '4':
                        morseText += isStegano ? "\u200B\u200B\u200B\u200B\u200C\u200D" : "....-";
                        break;
                    case '5':
                        morseText += isStegano ? "\u200B\u200B\u200B\u200B\u200B\u200D" : ".....";
                        break;
                    case '6':
                        morseText += isStegano ? "\u200C\u200B\u200B\u200B\u200B\u200D" : "-....";
                        break;
                    case '7':
                        morseText += isStegano ? "\u200C\u200C\u200B\u200B\u200B\u200D" : "--...";
                        break;
                    case '8':
                        morseText += isStegano ? "\u200C\u200C\u200C\u200B\u200B\u200D" : "---..";
                        break;
                    case '9':
                        morseText += isStegano ? "\u200C\u200C\u200C\u200C\u200B\u200D" : "----.";
                        break;
                    case ' ':
                        morseText += isStegano ? "\u2060\u200D" : "/";
                        break;
                    default:
                        break;
                }
                morseText += isStegano ? "" : " ";
            }
            if (isStegano)
            {

            }
            else
            {
                Console.WriteLine($"Résultat de la conversion en code morse :\n{morseText}");
            }
            return morseText;
        }
    }
}
