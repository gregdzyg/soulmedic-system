using MediatR;
using SoulMedic.Api.Domain.Enums;

public class GetUpcomingAppointmentsForPatientQuery
    : IRequest<List<UpcomingAppointmentDto>>
{
    public int PatientId { get; set; }
}

public class UpcomingAppointmentDto
{
    public int Id { get; set; }
    public string SpecialistFullName { get; set; } = null!;
    public string Specialization { get; set; } = null!;
    public string? SpecialistProfilePictureUrl { get; set; }
    public DateTime StartTime { get; set; }
    public AppointmentForm Form { get; set; }
    public AppointmentStatus Status { get; set; }
}