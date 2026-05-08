import { apiService } from './apiService';
import {
  AvailableSlot,
  CreateAvailabilitySlotRequest,
  NearestAvailableSlot,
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
};
