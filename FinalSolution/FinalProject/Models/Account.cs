namespace FinalProject.Models
{
    public class Account
    {
        public string AccountName { get; set; } = "";

        public string? PasswordString { get; set; } = "";

        public int PasswordLength { get; set; } = 8;

        public string? PasswordGeneratorString { get; set; }

        public Account()
        {
            
        }
    }
}