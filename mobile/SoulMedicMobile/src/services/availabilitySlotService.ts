import { apiService } from './apiService';
import { AvailableSlot } from '../types/availabilitySlot';

export const availabilitySlotsService = {
  getAvailableSlotsBySpecialistService: (specialistServiceId: number) =>
    apiService.get<AvailableSlot[]>(
      `/availabilitySlots/by-specialist-service/${specialistServiceId}`,
    ),
};