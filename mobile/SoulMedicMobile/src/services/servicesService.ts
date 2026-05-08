import { apiService } from './apiService';
import { ServiceListItem } from '../types/service';

export const servicesService = {
  getAll: () => apiService.get<ServiceListItem[]>('/services'),
  getById: (id: number) => apiService.get<ServiceListItem>(`/services/${id}`),
};