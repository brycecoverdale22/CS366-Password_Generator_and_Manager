namespace FinalProject.Models
{
    public class Account
    {
        public string Domain { get; set; } = ""; // Properties
        
        public string Name { get; set; } = ""; // Properties

        public string? PasswordString { get; set; } = ""; // Properties

        public int PasswordLength { get; set; } = 8; // Properties

        public string? PasswordGeneratorString { get; set; } // Properties

        public Account()
        {

        }
    }
}