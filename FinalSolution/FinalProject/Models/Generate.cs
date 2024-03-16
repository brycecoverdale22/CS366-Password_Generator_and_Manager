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
        public string Words { get; set; } = "";
        public int PasswordLength { get; set; } = 8;

        public string? IncludeOthers { get; set; } = "";
        public List<string> SymbolList { get; set; } = new List<string>();

        public bool IncludeExclamation { get; set; } = false;

        public bool IncludeQuestion { get; set; } = false;

        public bool IncludeAtSymbol { get; set; } = false;

        public bool IncludePound { get; set; } = false;

        public bool IncludeDollarSign { get; set; } = false;

        public bool IncludePercent { get; set; } = false;

        public bool IncludeAndSymbol { get; set; } = false;

        public bool IncludeAsterisk { get; set; } = false;

        public bool IncludeParenthesis { get; set; } = false;

        public bool IncludeBrackets { get; set; } = false;

        public bool IncludeDash { get; set; } = false;

        public bool IncludePeriod { get; set; } = false;

        public bool IncludeColon { get; set; } = false;

        public bool IncludeSemiColon { get; set; } = false;

        public string? Password { get; set; } = "";

        public Random random = new Random();



        public Generate(string words, int passwordLength, bool includeExclamation,
                            bool includeQuestion, bool includeAtSymbol, bool includePound,
                            bool includeDollarSign, bool includePercent, bool includeAndSymbol,
                            bool includeAsterisk, bool includeParenthsis, bool includeBrackets,
                            bool includeDash, bool includePeriod, bool includeColon, bool includeSemiColon)
        {

            Words = words;
            PasswordLength = passwordLength;
            IncludeExclamation = includeExclamation;
            IncludeQuestion = includeQuestion;
            IncludeAtSymbol = includeAtSymbol;
            IncludePound = includePound;
            IncludeDollarSign = includeDollarSign;
            IncludePercent = includePercent;
            IncludeAndSymbol = includeAndSymbol;
            IncludeAsterisk = includeAsterisk;
            IncludeParenthesis = includeParenthsis;
            IncludeBrackets = includeBrackets;
            IncludeDash = includeDash;
            IncludePeriod = includePeriod;
            IncludeColon = includeColon;
            IncludeSemiColon = includeSemiColon;
            IncludeOthers = AllowedCharacters();
            Password = GeneratePassword();
            CheckPassword();


        }
        public string AllowedCharacters()
        {
            if (IncludeExclamation) SymbolList.Add("!");
            if (IncludeQuestion) SymbolList.Add("?");
            if (IncludeAtSymbol) SymbolList.Add("@");
            if (IncludePound) SymbolList.Add("#");
            if (IncludeDollarSign) SymbolList.Add("$");
            if (IncludePercent) SymbolList.Add("%");
            if (IncludeAndSymbol) SymbolList.Add("&");
            if (IncludeAsterisk) SymbolList.Add("*");
            if (IncludeParenthesis) SymbolList.Add("(");
            if (IncludeBrackets) SymbolList.Add(")");
            if (IncludeDash) SymbolList.Add("-");
            if (IncludePeriod) SymbolList.Add(".");
            if (IncludeColon) SymbolList.Add(":");
            if (IncludeSemiColon) SymbolList.Add(";");
            return string.Join("", SymbolList);

        }
        public string GeneratePassword()
        {

            Password = "";
            string characters = "123456789" + IncludeOthers;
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
            while (Password.Length < PasswordLength)
            {
                char randomCharacter = characters[random.Next(characters.Length)];
                int randomPosition = random.Next(Password.Length + 1);
                Password = Password.Insert(randomPosition, randomCharacter.ToString());
            }
            return Password;
        }
        public void CheckPassword()
        {
            string symbolMatch = Regex.Escape(IncludeOthers);
            while (!Regex.IsMatch(Password, "[A-Z]") || !Regex.IsMatch(Password, "[a-z]") || !Regex.IsMatch(Password, "\\d") || !Regex.IsMatch(Password, $"{symbolMatch}"))
            {
                Debug.WriteLine("Replacement Password Generation");
                Password = GeneratePassword();
            }

        }
    }
}
