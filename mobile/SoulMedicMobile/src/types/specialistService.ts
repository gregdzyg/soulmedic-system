export type SpecialistServiceOffer = {
  specialistServiceId: number;
  serviceId: number;
  serviceName: string;
  specialistId: number;
  specialistFullName: string;
  specializationName: string;
  profilePictureUrl?: string | null;
  specialistBio?: string;
  price: number;
  durationMinutes: number;
};
