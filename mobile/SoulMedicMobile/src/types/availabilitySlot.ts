export type AvailableSlot = {
  availabilitySlotId: number;
  startTime: string;
  endTime: string;
};

export type NearestAvailableSlot = {
  availabilitySlotId: number;
  startTime: string;
  endTime: string;
  specialistServiceId: number;
  specialistId: number;
  specialistFullName: string;
  specializationName: string;
  profilePictureUrl?: string | null;
  serviceName: string;
  price: number;
  durationMinutes: number;
};

export type CreateAvailabilitySlotRequest = {
  specialistId: number;
  startTime: string;
  endTime: string;
};
