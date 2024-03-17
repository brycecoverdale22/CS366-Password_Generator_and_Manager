namespace FinalProject.Models
{
    public class PasswordManager
    {
        public int NumOfPasswords { get; set; } = 1;
        public List<Account> PasswordList { get; set; }

        public int Preference { get; set; } = 0;
        public bool IsPasswordGenerated { get; set; } = false;
        public bool IsPasswordEntered { get; set; } = false;


        public PasswordManager()
        {
            PasswordList = new List<Account>();
        }
    }
}