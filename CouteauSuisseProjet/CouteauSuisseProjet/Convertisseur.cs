///ETML
///Author : Nicolas Marques
///Date   : 11.11.2026
///Description : Un programe couteau Suisse avec plusieur outil à disposition (convertir en code morse. Convertisseur de base. Steganographie)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CouteauSuisseProjet
{
    /// <summary>
    /// Va permettre de gérer l'interface et fonction pour diverse conversion de base.
    /// 
    /// Décimal (Base 10) - 0 à 9
    /// Binaire (Base 2)  - 0 à 1
    /// Octal (Base 8)    - 0 à 7
    /// </summary>
    static internal class Convertisseur
    {
        public static int UserOptionChoice { get; private set; }
        public static bool InvalidInput { get; private set; } = false;
        private static string numberToEnter_;
        private static int cursorTop_;
        private static int cursorLeft_;

        /// <summary>
        /// Afficher les différentes options disponibles
        /// </summary>
        public static void DisplayOptions()
        {
            Console.Write("\n\n\n=== Convertisseur de bases ===\n" +
            "1. Décimal > Binaire\n" +
            "2. Binaire > Décimal\n" +
            "3. Binaire > Octal\n" +
            "4. Octal > Binaire\n" +
            "5. Octal > Decimal\n" +
            "6. Decimal > Octal\n" +
            "Veuillez entrer votre choix : ");
            cursorLeft_ = Console.CursorLeft;
            cursorTop_ = Console.CursorTop;
        }

        /// <summary>
        /// Gère si l'utilisateur choisi une méthode de conversion ou s'il doit entrer un nombre
        /// </summary>
        /// <param name="isChoosingBase">Si l'utilisateur choisit une méthode de conversion</param>
        public static void GetUserChoice(bool isChoosingBase)
        {
            if (isChoosingBase)
            {
                UserOptionChoice = Helper.GetUserChoice(1, 6, cursorLeft_, cursorTop_);
            }
            else
            {
                Console.Write($"Entrer un nombre en {numberToEnter_} : ");
                cursorLeft_ = Console.CursorLeft;
                cursorTop_ = Console.CursorTop;
                UserOptionChoice = Helper.GetUserChoice(int.MinValue, int.MaxValue, cursorLeft_, cursorTop_);
            }
        }

        /// <summary>
        /// Va gérer le choix de l'utilisateur
        /// </summary>
        public static void UserChoiceHandler()
        {
            string receivedValueString = "";
            int receivedValueInt = 0;
            switch (UserOptionChoice)
            {
                case 1:
                    numberToEnter_ = "décimal";
                    GetUserChoice(false);
                    receivedValueString = ConvertDecimalToBinary(UserOptionChoice);
                    Console.WriteLine(receivedValueString);
                    break;
                case 2:
                    
                    numberToEnter_ = "binaire (ignore tout chiffre pas égal à 1 ou 0)";
                    GetUserChoice(false);
                    receivedValueInt = ConvertBinaryToDecimal(UserOptionChoice);
                    Console.WriteLine(receivedValueInt);
                    break;
                case 3:
                    numberToEnter_ = "binaire";
                    GetUserChoice(false);
                    receivedValueString = ConvertBinaryToOctal(UserOptionChoice);
                    Console.WriteLine(receivedValueString);
                    break;
                case 4:
                    numberToEnter_ = "octale";
                    GetUserChoice(false);
                    receivedValueString = ConvertOctalToBinary(UserOptionChoice);
                    //receivedValueInt = Int32.Parse(receivedValueString);
                    Console.WriteLine(receivedValueString);
                    break;
                case 5:
                    numberToEnter_ = "octale";
                    GetUserChoice(false);
                    receivedValueString = ConvertOctalToDecimal(UserOptionChoice);
                    //receivedValueInt = Int32.Parse(receivedValueString);
                    Console.WriteLine(receivedValueString);
                    break;
                case 6:
                    numberToEnter_ = "décimal";
                    GetUserChoice(false);
                    receivedValueString = ConvertDecimalToOctal(UserOptionChoice);
                    //receivedValueInt = Int32.Parse(receivedValueString);
                    Console.WriteLine(receivedValueString);
                    break;
                default:
                    Console.Clear();
                    InvalidInput = true;
                    break;
            }
        }

        /// <summary>
        /// Convertir une valeur décimal en binaire
        /// </summary>
        /// <param name="userDecimalValue">La valeur entrez par l'utilisateur</param>
        public static string ConvertDecimalToBinary(double userDecimalValue)
        {
            string binaryValue = "";
            double lastValue = 0;
            double currentNumber = userDecimalValue * 2;
            int reste = 0;
            while(currentNumber > 1)
            {
                lastValue = currentNumber;
                currentNumber = Math.Floor(lastValue / 2);
                reste = (int)currentNumber % 2;
                binaryValue += reste;
            }
            string reversedBinaryValue = new string(binaryValue.Reverse().ToArray()); 
            return reversedBinaryValue;
        }

        /// <summary>
        /// Convertir une valeur binaire en décimal
        /// </summary>
        /// <param name="userBinaryValue">La valeur binaire entrer par l'utilisateur</param>
        public static int ConvertBinaryToDecimal(int userBinaryValue)
        {
            int exposantValue = 0;
            string binaryValue = new string(userBinaryValue.ToString().Reverse().ToArray());
            int decimalValue = 0;
            foreach(char bit in binaryValue)
            {
                double twoToPower = Math.Pow(2, exposantValue);
                int singleDecimalValue = 0;
                switch (bit)
                {
                    case '0':
                        decimalValue = CalculateBinaryToDecimal(singleDecimalValue, twoToPower, decimalValue, true);
                        exposantValue++;
                        break;
                    case '1':
                        decimalValue = CalculateBinaryToDecimal(singleDecimalValue, twoToPower, decimalValue, false);
                        exposantValue++;
                        break;
                    default:
                        break;
                }
            }
            return decimalValue;
        }
        /// <summary>
        /// Va calculez et additioner
        /// </summary>
        /// <param name="singleDecimalValue">La valeur du bit binaire en décimal (parti de la valeur totale)</param>
        /// <param name="twoToPower">2 à la puissance d'exposant</param>
        /// <param name="decimalValue">La valeur décimal a rajouté au total de la conversion</param>
        /// <param name="isZero">Si le bit est égal à 0 ou non</param>
        /// <returns>Une partie de la valeur décimal final</returns>
        private static int CalculateBinaryToDecimal(int singleDecimalValue, double twoToPower, int decimalValue, bool isZero)
        {
            int bitValue = isZero ? 0 : 1;
            singleDecimalValue = bitValue * (int)twoToPower;
            decimalValue += singleDecimalValue;
            return decimalValue;
        }

        /// <summary>
        /// Convertir une valeur binaire en octal
        /// </summary>
        public static string ConvertBinaryToOctal(int userBinaryValue)
        {
            int userDecimalValue = ConvertBinaryToDecimal(userBinaryValue);
            string octalValue = "";
            while (userDecimalValue > 0)
            {
                octalValue += userDecimalValue % 8;
                userDecimalValue = (userDecimalValue - (userDecimalValue % 8)) / 8;
            }

            string reversedOctalValue = new string(octalValue.Reverse().ToArray());
            return reversedOctalValue;
        }

        /// <summary>
        /// Convertir une valeur octal en binaire
        /// </summary>
        /// <param name="userOctalValue">La valeur entrer par l'utilisateur.</param>
        /// <returns></returns>
        public static string ConvertOctalToBinary(int userOctalValue)
        {
            string binaryValue = "";

            while (userOctalValue > 0)
            {
                int reste = userOctalValue % 10;
                string binaryDigit = "";

                while (reste > 0)
                {
                    binaryDigit += reste % 2;
                    reste /= 2;
                }

                while (binaryDigit.Length < 3)
                {
                    binaryDigit += "0";
                }

                string reversedBinaryDigit = new string(binaryDigit.Reverse().ToArray());
                binaryValue = reversedBinaryDigit + binaryValue;

                userOctalValue /= 10;
            }

            return binaryValue.TrimStart('0');
        }

        /// <summary>
        /// Convertir une valeur octal en decimal
        /// </summary>
        /// <param name="userOctalValue">La valeur entrer par l'utilisateur.</param>
        /// <returns></returns>
        public static string ConvertOctalToDecimal(int userOctalValue)
        {
            string octal = userOctalValue.ToString();
            int decimalValue = Convert.ToInt32(octal, 8);
            return decimalValue.ToString();
        }

        /// <summary>
        /// Convertir une valeur decimal en octal
        /// </summary>
        /// <param name="userDecimalValue">La valeur entrer par l'utilisateur.</param>
        /// <returns></returns>
        public static string ConvertDecimalToOctal(int userDecimalValue)
        {
            string octal = Convert.ToString(userDecimalValue, 8);
            return octal;
        }
    }
}
