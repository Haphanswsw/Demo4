namespace FPolyLibrary.Models
{
    public class LoginRequestDTO
    {
        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;
    }
}
