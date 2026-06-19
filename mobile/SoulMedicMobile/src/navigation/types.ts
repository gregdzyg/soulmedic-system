import type { SpecialistAvailabilitySlot } from '../types/availabilitySlot';

export type RootStackParamList = {
    Home: {
        registrationCompleted?: boolean;
    } | undefined;

    Register: undefined;

    PatientHome: undefined;

    SpecialistHome: undefined;

    MyAppointments: undefined;

    Contact: undefined;

    AddAvailabilitySlot: {
        slot?: SpecialistAvailabilitySlot;
    } | undefined;

    SpecialistAvailability: undefined;

    BookingStart: undefined;

    BookingSpecialization: undefined;

    BookingServices: undefined;

    SpecialistDetails: {
        specialistId: number;
        bookingMode?: boolean;
    };

    Booking: {
        specialistId: number;
    };

    SpecialistsList: {
        specialization?: string;
        serviceId?: number;
        serviceName?: string;
        bookingMode?: boolean;
    } | undefined;

    BookingServiceOffers: {
        serviceId: number;
        serviceName: string;
    };

    BookingSpecialistOffers: {
        specialistId: number;
        specialistFullName?: string;
    };

    BookingNearestSlots: undefined;

    BookingAvailableSlots: {
        specialistServiceId: number;
        specialistId: number;
        specialistFullName: string;
        serviceName: string;
        price: number;
        durationMinutes: number;
    };

    BookingSummary: {
        specialistServiceId: number;

        specialistFullName: string;
        serviceName: string;

        price: number;
        durationMinutes: number;

        availabilitySlotId: number;
        startTime: string;
        endTime: string;
    };

    BookingSuccess: {
        specialistFullName: string;
        serviceName: string;
        startTime: string;
        endTime: string;
    };

};
