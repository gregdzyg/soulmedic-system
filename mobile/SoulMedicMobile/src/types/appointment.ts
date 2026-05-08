export type UpcomingAppointment = {
  id: number;
  specialistFullName: string;
  specialization: string;
  specialistProfilePictureUrl?: string | null;
  startTime: string;
  form: string;
  status: string;
};

export type SpecialistUpcomingAppointment = {
  appointmentId: number;
  patientFullName: string;
  serviceName: string;
  appointmentDate: string;
  startTime: string;
  endTime: string;
  form: string;
  status: string;
  price: number;
  durationMinutes: number;
};

export type PatientAppointment = {
  id: number;
  patientFullName: string;
  specialistFullName: string;
  serviceName: string;
  startTime: string;
  endTime: string;
  form: string;
  status?: string | null;
  roomName?: string | null;
};

export type CreateAppointmentRequest = {
  patientId: number;
  specialistServiceId: number;
  availabilitySlotId: number;
  form: number;
};
