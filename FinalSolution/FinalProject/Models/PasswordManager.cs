namespace FinalProject.Models
{
    public class PasswordManager
    {
        public int NumOfPasswords { get; set; } = 1;
        public List<Password> PasswordList { get; set; }

        public int Preference { get; set; } = 0;

        public PasswordManager()
        {
            PasswordList = new List<Password>();
        }
    }
}