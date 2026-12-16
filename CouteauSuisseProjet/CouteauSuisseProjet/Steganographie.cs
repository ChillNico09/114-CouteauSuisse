///ETML
///Author : Nicolas Marques
///Date   : 11.11.2026
///Description : Un programe couteau Suisse avec plusieur outil à disposition (convertir en code morse. Convertisseur de base. Steganographie)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace CouteauSuisseProjet
{
    /// <summary>
    /// Va permettre à l'utilisateur de créer un fichier texte.
    /// 
    /// L'utilisateur doit écrire le texte lisible et un text caché (qui va être convertie en morse stéganographique) 
    /// Le fichier text contient du texte lisible et du text en code more en stéganographie
    /// </summary>
    internal class Steganographie
    {
        public static int UserOptionChoice { get; private set; }
        public static string UserTextEntered { get; private set; }
        public static bool InvalidInput { get; private set; } = false;
        private static string numberToEnter_;
        private static int cursorTop_;
        private static int cursorLeft_;
        private static string path_ = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        /// <summary>
        /// Afficher les différentes options disponibles
        /// </summary>
        public static void DisplayOptions()
        {
            Console.Write("\n\n\n=== Convertisseur de bases ===\n" +
            "1. Encoder\n" +
            "2. Décoder\n" +
            "Veuillez entrer votre choix : ");
            cursorLeft_ = Console.CursorLeft;
            cursorTop_ = Console.CursorTop;
        }

        /// <summary>
        /// Gère si l'utilisateur veut encoder ou décoder
        /// </summary>
        public static void GetUserChoice()
        {
            UserOptionChoice = Helper.GetUserChoice(1, 2, cursorLeft_, cursorTop_);
        }

        /// <summary>
        /// Va gérer le choix de l'utilisateur
        /// </summary>
        public static void UserChoiceHandler()
        {
            switch (UserOptionChoice)
            {
                case 1:
                    Encode();
                    break;
                case 2:
                    Decode();
                    break;
                default:
                    Console.Clear();
                    InvalidInput = true;
                    break;
            }
        }

        /// <summary>
        /// Pour encoder le message de l'utilisateur
        /// </summary>
        public static void Encode()
        {
            string visisbleText = "";
            string invisibleText = "";

            Console.Write("\nTexte porteur (ce que l'on verra) : ");
            visisbleText = Console.ReadLine();
            Console.Write("\nMessage secret à cacher : ");
            invisibleText = Console.ReadLine();
            invisibleText = Morse.ConvertLetterToMorse(true, invisibleText);

            string text = $"{visisbleText} {invisibleText}";

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(path_, "stegano.txt")))
            {
                outputFile.Write(text);
            }
        }

        /// <summary>
        /// Pour décoder le message secret dans un fichier
        /// </summary>
        public static void Decode()
        {
            
            Console.Write("\nNom du fichier : ");
            string file = Console.ReadLine();
            string text = "";

            using (StreamReader reader = new StreamReader(Path.Combine(path_, file),Encoding.UTF8))
            {
                text = reader.ReadToEnd();
            }
            char[] charToSplit = { '\u200D', ' ' };
            string[] words = text.Split(charToSplit);
            text = "";
            
            foreach (string steganoLetter in words)
            {
                string cool = Transform(steganoLetter);
                text += cool;
            }
            Console.WriteLine($"Text : {text}");
        }

        /// <summary>
        /// Transformer le text cacher en text lisible
        /// </summary>
        /// <param name="word">La lettre du mot caché en morse stéganographique</param>
        /// <returns>La lettre de la lettre caché</returns>
        private static string Transform(string word)
        {
            string letter = "";
            switch (word)
            {
                case "\u200B\u200C":
                    letter += "A";
                    break;
                case "\u200C\u200B\u200B\u200B":
                    letter += "B";
                    break;
                case "\u200C\u200B\u200C\u200B":
                    letter += "C";
                    break;
                case "\u200C\u200B\u200B":
                    letter += "D";
                    break;
                case "\u200B":
                    letter += "E";
                    break;
                case "\u200B\u200B\u200C\u200B":
                    letter += "F";
                    break;
                case "\u200C\u200C\u200B":
                    letter += "G";
                    break;
                case "\u200B\u200B\u200B\u200B":
                    letter += "H";
                    break;
                case "\u200B\u200B":
                    letter += "I";
                    break;
                case "\u200B\u200C\u200C\u200C":
                    letter += "J";
                    break;
                case "\u200C\u200B\u200C":
                    letter += "K";
                    break;
                case "\u200B\u200C\u200B\u200B":
                    letter += "L";
                    break;
                case "\u200C\u200C":
                    letter += "M";
                    break;
                case "\u200C\u200B":
                    letter += "N";
                    break;
                case "\u200C\u200C\u200C":
                    letter += "O";
                    break;
                case "\u200B\u200C\u200C\u200B":
                    letter += "P";
                    break;
                case "\u200C\u200C\u200B\u200C":
                    letter += "Q";
                    break;
                case "\u200B\u200C\u200B":
                    letter += "R";
                    break;
                case "\u200B\u200B\u200B":
                    letter += "S";
                    break;
                case "\u200C":
                    letter += "T";
                    break;
                case "\u200B\u200B\u200C":
                    letter += "U";
                    break;
                case "\u200B\u200B\u200B\u200C":
                    letter += "V";
                    break;
                case "\u200B\u200C\u200C":
                    letter += "W";
                    break;
                case "\u200C\u200B\u200B\u200C":
                    letter += "X";
                    break;
                case "\u200C\u200B\u200C\u200C":
                    letter += "Y";
                    break;
                case "\u200C\u200C\u200B\u200B":
                    letter += "Z";
                    break;
                case "\u200C\u200C\u200C\u200C\u200C":
                    letter += "0";
                    break;
                case "\u200B\u200C\u200C\u200C\u200C":
                    letter += "1";
                    break;
                case "\u200B\u200B\u200C\u200C\u200C":
                    letter += "2";
                    break;
                case "\u200B\u200B\u200B\u200C\u200C":
                    letter += "3";
                    break;
                case "\u200B\u200B\u200B\u200B\u200C":
                    letter += "4";
                    break;
                case "\u200B\u200B\u200B\u200B\u200B":
                    letter += "5";
                    break;
                case "\u200C\u200B\u200B\u200B\u200B":
                    letter += "6";
                    break;
                case "\u200C\u200C\u200B\u200B\u200B":
                    letter += "7";
                    break;
                case "\u200C\u200C\u200C\u200B\u200B":
                    letter += "8";
                    break;
                case "\u200C\u200C\u200C\u200C\u200B":
                    letter += "9";
                    break;
                case "\u2060":
                    letter += " ";
                    break;
                default:
                    break;
            }
            return letter;
        }
    }
}
