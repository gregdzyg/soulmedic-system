export type UpcomingAppointment = {
  id: number;
  specialistFullName: string;
  specialization: string;
  specialistProfilePictureUrl?: string | null;
  startTime: string;
  form: string;
  status: string;
};

export type CreateAppointmentRequest = {
  patientId: number;
  specialistServiceId: number;
  availabilitySlotId: number;
  form: number;
};