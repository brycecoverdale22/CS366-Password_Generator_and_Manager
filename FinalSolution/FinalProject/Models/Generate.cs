using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace FinalProject.Models
{
    public class Generate
    {
        public string Words { get; set; } = ""; // Properties
        public int PasswordLength { get; set; } = 12; // Properties

        public string IncludeOthers { get; set; } = ""; // Properties
        public List<string> SymbolList { get; set; } = new List<string>(); // Properties

        public bool IncludeExclamation { get; set; } = true; // Properties

        public bool IncludeQuestion { get; set; } = true; // Properties

        public bool IncludeAtSymbol { get; set; } = true; // Properties

        public bool IncludePound { get; set; } = true; // Properties

        public bool IncludeDollarSign { get; set; } = true; // Properties

        public bool IncludePercent { get; set; } = true; // Properties

        public bool IncludeCaret { get; set; } = true; // Properties

        public bool IncludeAndSymbol { get; set; } = true; // Properties

        public bool IncludeAsterisk { get; set; } = true; // Properties

        public bool IncludeParenthesis { get; set; } = true; // Properties

        public bool IncludeBrackets { get; set; } = true; // Properties

        public bool IncludeDash { get; set; } = true; // Properties

        public bool IncludeUnderscore { get; set; } = true; // Properties

        public bool IncludeEquals { get; set; } = true; // Properties

        public bool IncludePlus { get; set; } = true; // Properties

        public bool IncludeComma { get; set; } = true; // Properties

        public bool IncludePeriod { get; set; } = true; // Properties

        public bool IncludeAngleBrackets { get; set; } = true; // Properties

        public bool IncludeColon { get; set; } = true; // Properties

        public bool IncludeSemiColon { get; set; } = true; // Properties

        public string? Password { get; set; } = ""; // Properties

        public Random random = new Random(); // Properties

        public Generate(int passwordLength)
        {
            PasswordLength = passwordLength;
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            string lowercase = alphabet[random.Next(0, 26)].ToString();
            string uppercase = alphabet[random.Next(0, 26)].ToString().ToUpper();
            if (random.Next(2) == 1)
            {
                Words = lowercase + " " + uppercase;
            }
            else
            {
                Words = uppercase + " " + lowercase;
            }
            IncludeOthers = AllowedCharacters() + alphabet;
            Password = "";
            Password = GeneratePassword();
            // Password.Insert(random.Next(Password.Length), lowercase);
            // Password.Insert(random.Next(Password.Length), uppercase);
        }
        public Generate(string words, int passwordLength)
        {

            Words = words;
            PasswordLength = passwordLength;
            IncludeOthers = AllowedCharacters();
            Password = "";
            Password = GeneratePassword();
        }
        public Generate(string words, int passwordLength, bool includeExclamation,
                            bool includeQuestion, bool includeAtSymbol, bool includePound,
                            bool includeDollarSign, bool includePercent, bool includeCaret, bool includeAndSymbol,
                            bool includeAsterisk, bool includeParenthsis, bool includeBrackets,
                            bool includeDash, bool includeUnderscore, bool includeEquals, bool includePlus, bool includeComma, bool includePeriod, bool includeAngleBrackets, bool includeColon, bool includeSemiColon)
        {

            Words = words;
            PasswordLength = passwordLength;
            IncludeExclamation = includeExclamation;
            IncludeQuestion = includeQuestion;
            IncludeAtSymbol = includeAtSymbol;
            IncludePound = includePound;
            IncludeDollarSign = includeDollarSign;
            IncludePercent = includePercent;
            IncludeCaret = includeCaret;
            IncludeAndSymbol = includeAndSymbol;
            IncludeAsterisk = includeAsterisk;
            IncludeParenthesis = includeParenthsis;
            IncludeBrackets = includeBrackets;
            IncludeDash = includeDash;
            IncludeUnderscore = includeUnderscore;
            IncludeEquals = includeEquals;
            IncludePlus = includePlus;
            IncludeComma = includeComma;
            IncludePeriod = includePeriod;
            IncludeAngleBrackets = includeAngleBrackets;
            IncludeColon = includeColon;
            IncludeSemiColon = includeSemiColon;
            IncludeOthers = AllowedCharacters();
            Password = "";
            Password = GeneratePassword();
            // CheckPassword();


        }
        public string AllowedCharacters()
        {
            if (IncludeExclamation) SymbolList.Add("!");
            if (IncludeQuestion) SymbolList.Add("?");
            if (IncludeAtSymbol) SymbolList.Add("@");
            if (IncludePound) SymbolList.Add("#");
            if (IncludeDollarSign) SymbolList.Add("$");
            if (IncludePercent) SymbolList.Add("%");
            if (IncludeCaret) SymbolList.Add("^");
            if (IncludeAndSymbol) SymbolList.Add("&");
            if (IncludeAsterisk) SymbolList.Add("*");
            if (IncludeParenthesis) SymbolList.Add("(");
            if (IncludeBrackets) SymbolList.Add(")");
            if (IncludeDash) SymbolList.Add("-");
            if (IncludeUnderscore) SymbolList.Add("_");
            if (IncludeEquals) SymbolList.Add("=");
            if (IncludePlus) SymbolList.Add("+");
            if (IncludeComma) SymbolList.Add(",");
            if (IncludePeriod) SymbolList.Add(".");
            if (IncludeAngleBrackets) SymbolList.Add("<>");
            if (IncludeColon) SymbolList.Add(":");
            if (IncludeSemiColon) SymbolList.Add(";");
            return string.Join("", SymbolList);

        }
        public string GeneratePassword()
        {


            string numbers = "0123456789";
            string characters = numbers + IncludeOthers;
            string[] SplitWords = Words.Split(' ');
            if (SplitWords.Length >= PasswordLength - 2)
            {
                SplitWords = SplitWords.Take(PasswordLength - 2).ToArray();
            }
            foreach (var word in SplitWords)
            {
                char letter;
                word.ToLower();
                if (random.Next(2) == 0)
                {
                    letter = word.ToUpper()[0];
                }
                else
                {
                    letter = word[0];
                }
                
                Password = Password + letter;
            }
            
            
            if (!Password.Any(char.IsUpper))
            {
                Debug.WriteLine("no uppers");
                int index = random.Next(Password.Length);
                string passwordUpper = Password[index].ToString().ToUpper();
                Debug.WriteLine($"Upper before remove: {Password}");
                Password = Password.Remove(index, 1);
                Debug.WriteLine($"Upper After remove: {Password}");
                Password = Password.Insert(index, passwordUpper);
                Debug.WriteLine($"Upper After insert: {Password}");
            }
            if (!Password.Any(char.IsLower))
            {
                Debug.WriteLine("no lowers");
                int index = random.Next(Password.Length);
                string passwordLower = Password[index].ToString().ToLower();
                Debug.WriteLine($"Lower before remove: {Password}");
                Password = Password.Remove(index, 1);
                Debug.WriteLine($"Lower After remove: {Password}");
                Password = Password.Insert(index, passwordLower);
                Debug.WriteLine($"Lower After insert: {Password}");
            }
            Password = Password.Insert(random.Next(Password.Length), random.Next(0, 10).ToString());
            if (IncludeOthers.Length > 0)
            {
                Password = Password.Insert(random.Next(Password.Length), IncludeOthers[random.Next(IncludeOthers.Length)].ToString());
            }

            while (Password.Length < PasswordLength)
            {
                char randomCharacter = characters[random.Next(characters.Length)];
                int randomPosition = random.Next(Password.Length + 1);
                Password = Password.Insert(randomPosition, randomCharacter.ToString());
            }
            // if (!Password.Any(char.IsDigit) && Password.Length < PasswordLength)
            // {
            //     Password = Password.Insert(random.Next(Password.Length), random.Next(0, 10).ToString());
            // }
            // else if (!Password.Any(char.IsDigit) && Password.Length == PasswordLength)
            // {
            //     var changeDigit = random.Next(0, 10).ToString();
            //     int randomPosition = random.Next(Password.Length + 1);
            //     Password = Password.Remove(randomPosition);
            //     Password = Password.Insert(randomPosition, changeDigit);
            // }
            if (!Password.Any(char.IsLower) || !Password.Any(char.IsUpper) || !Password.Any(char.IsDigit))
            {
                Debug.WriteLine("Glitch in the matrix ? {Password} ?");
            }
            return Password;
        }
        // public void CheckPassword()
        // {
        //     string symbolMatch = Regex.Escape(IncludeOthers);
        //     while (!Regex.IsMatch(Password, "[A-Z]") || !Regex.IsMatch(Password, "[a-z]") || !Regex.IsMatch(Password, "\\d") || !Regex.IsMatch(Password, $"{symbolMatch}"))
        //     {
        //         Debug.WriteLine("Replacement Password Generation");
        //         Password = GeneratePassword();
        //     }

        // }
    }
}
