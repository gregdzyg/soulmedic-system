export type UserRole = 'Patient' | 'Specialist';

export type LoginRequest = {
  email: string;
  password: string;
};

export type RegisterPatientRequest = {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber: string;
};

export type RegisterPatientResponse = {
  userId: number;
  patientId: number;
};

export type LoginResponse = {
  userId: number;
  email: string;
  role: UserRole;
  patientId: number | null;
  specialistId: number | null;
  token: string;
};

export type CurrentUser = {
  userId: number;
  email: string;
  role: UserRole;
  patientId: number | null;
  specialistId: number | null;
};
