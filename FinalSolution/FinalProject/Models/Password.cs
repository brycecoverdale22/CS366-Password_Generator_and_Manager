namespace FinalProject.Models
{
    public class Password
    {
        public string Account { get; set; } = "";

        public string? PasswordString { get; set; } = "";

        public int? PasswordLength { get; set; } = 8;

        public string? PasswordGeneratorString { get; set; }

        public Password()
        {
            
        }
    }
}