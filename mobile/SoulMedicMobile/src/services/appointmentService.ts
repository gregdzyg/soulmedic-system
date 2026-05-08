import { apiService } from './apiService';
import { CreateAppointmentRequest, UpcomingAppointment } from '../types/appointment';

export const appointmentService = {
  getUpcomingForPatient: (patientId: number) =>
    apiService.get<UpcomingAppointment[]>(
      `/patients/${patientId}/appointments/upcoming`
    ),
  create: (request: CreateAppointmentRequest) =>
    apiService.post<number, CreateAppointmentRequest>(
      '/appointments',
      request,
    ),
};