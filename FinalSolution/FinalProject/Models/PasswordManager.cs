namespace FinalProject.Models
{
    public class PasswordManager
    {
        public int NumOfPasswords { get; set; } = 1; // Properties
        public List<Account> PasswordList { get; set; } // Properties

        public int Preference { get; set; } = 0; // Properties
        public bool IsPasswordGenerated { get; set; } = false; // Properties
        public bool IsPasswordEntered { get; set; } = false; // Properties


        public PasswordManager()
        {
            PasswordList = new List<Account>();
        }
    }
}