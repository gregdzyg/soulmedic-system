using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public UserRole Role { get; set; }

        public int? PatientId { get; set; }
        public Patient? Patient { get; set; }

        public int? SpecialistId { get; set; }
        public Specialist? Specialist { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}