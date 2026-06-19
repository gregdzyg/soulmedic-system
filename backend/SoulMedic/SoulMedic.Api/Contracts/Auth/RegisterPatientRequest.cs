using System.ComponentModel.DataAnnotations;

namespace SoulMedic.Api.Contracts.Auth
{
    public class RegisterPatientRequest
    {
        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        public string PhoneNumber { get; set; } = null!;
    }
}
