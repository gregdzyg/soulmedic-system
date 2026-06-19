import {
  LoginRequest,
  LoginResponse,
  RegisterPatientRequest,
  RegisterPatientResponse,
} from '../types/auth';
import { apiService } from './apiService';

export const authService = {
  login: (request: LoginRequest) =>
    apiService.post<LoginResponse, LoginRequest>('/auth/login', request),
  registerPatient: (request: RegisterPatientRequest) =>
    apiService.post<RegisterPatientResponse, RegisterPatientRequest>(
      '/auth/register',
      request,
    ),
};
