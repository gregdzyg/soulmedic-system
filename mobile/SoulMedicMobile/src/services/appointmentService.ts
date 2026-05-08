import { apiService } from './apiService';
import {
  CreateAppointmentRequest,
  PatientAppointment,
  SpecialistUpcomingAppointment,
  UpcomingAppointment,
} from '../types/appointment';

export const appointmentService = {
  getUpcomingForPatient: (patientId: number) =>
    apiService.get<UpcomingAppointment[]>(
      `/patients/${patientId}/appointments/upcoming`
    ),
  getForPatient: (patientId: number) =>
    apiService.get<PatientAppointment[]>(
      `/patients/${patientId}/appointments`,
    ),
  getUpcomingForSpecialist: (specialistId: number) =>
    apiService.get<SpecialistUpcomingAppointment[]>(
      `/appointments/specialist/${specialistId}/upcoming`,
    ),
  create: (request: CreateAppointmentRequest) =>
    apiService.post<number, CreateAppointmentRequest>(
      '/appointments',
      request,
    ),
  cancel: (appointmentId: number) =>
    apiService.patch<void>(`/appointments/${appointmentId}/cancel`),
};
