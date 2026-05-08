import { apiService } from './apiService';
import { SpecialistServiceOffer } from '../types/specialistService';

export const specialistServicesService = {
  getOffersByService: (serviceId: number) =>
    apiService.get<SpecialistServiceOffer[]>(
      `/specialistServices/by-service/${serviceId}`,
    ),
  getOffersBySpecialist: (specialistId: number) =>
    apiService.get<SpecialistServiceOffer[]>(
      `/specialistServices/by-specialist/${specialistId}`,
    ),
};
