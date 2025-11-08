namespace FPolyLibraryWeb.Models
{
    public class LoginResponseDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; } = null!;
        public int? Role { get; set; }
    }
}
