import { apiService } from './apiService';
import {
  AvailableSlot,
  CreateAvailabilitySlotRequest,
  NearestAvailableSlot,
  SpecialistAvailabilitySlot,
  UpdateAvailabilitySlotRequest,
} from '../types/availabilitySlot';

export const availabilitySlotsService = {
  getAvailableSlotsBySpecialistService: (specialistServiceId: number) =>
    apiService.get<AvailableSlot[]>(
      `/availabilitySlots/by-specialist-service/${specialistServiceId}`,
    ),
  getNearestAvailableSlots: () =>
    apiService.get<NearestAvailableSlot[]>('/availabilitySlots/nearest'),
  create: (request: CreateAvailabilitySlotRequest) =>
    apiService.post<number, CreateAvailabilitySlotRequest>(
      '/availabilitySlots',
      request,
    ),
  getForSpecialist: (specialistId: number) =>
    apiService.get<SpecialistAvailabilitySlot[]>(
      `/availabilitySlots/specialist/${specialistId}`,
    ),
  update: (slotId: number, request: UpdateAvailabilitySlotRequest) =>
    apiService.put<void, UpdateAvailabilitySlotRequest>(
      `/availabilitySlots/${slotId}`,
      request,
    ),
  delete: (slotId: number) =>
    apiService.delete<void>(`/availabilitySlots/${slotId}`),
};
