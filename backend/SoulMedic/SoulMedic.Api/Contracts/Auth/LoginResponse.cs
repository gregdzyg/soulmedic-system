namespace SoulMedic.Api.Contracts.Auth
{
    public class LoginResponse
    {
        public int UserId { get; set; }
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public int? PatientId { get; set; }
        public int? SpecialistId { get; set; }
        public string Token { get; set; } = null!;
    }
}