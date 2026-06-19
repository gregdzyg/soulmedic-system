import React, { useState } from 'react';
import { Alert, Pressable, StyleSheet, Text, View } from 'react-native';
import { NativeStackScreenProps } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { RootStackParamList } from '../navigation/types';
import { appointmentService } from '../services/appointmentService';
import { useAuth } from '../context/AuthContext';

type Props = NativeStackScreenProps<RootStackParamList, 'BookingSummary'>;

type AppointmentFormOption = {
    label: string;
    value: number;
};

const appointmentFormOptions: AppointmentFormOption[] = [
   // { label: 'Stacjonarnie', value: 1 },
    { label: 'Online', value: 2 },
    { label: 'Telefonicznie', value: 3 },
];

export default function BookingSummaryScreen({ route, navigation }: Props) {
    const { currentUser } = useAuth();
    const patientId = currentUser?.patientId;
    const {
        specialistFullName,
        serviceName,
        price,
        durationMinutes,
        startTime,
        endTime,
        specialistServiceId,
        availabilitySlotId,
    } = route.params;

    const [appointmentForm, setAppointmentForm] = useState<number>(2);
    const [isSubmitting, setIsSubmitting] = useState(false);

    const handleConfirmBooking = async () => {
        if (patientId == null) {
            Alert.alert('Błąd', 'Brak identyfikatora zalogowanego pacjenta.');
            return;
        }
        
        try {
            setIsSubmitting(true);

            const appointmentId = await appointmentService.create({
                patientId,
                specialistServiceId,
                availabilitySlotId,
                form: appointmentForm,
            });

            console.log('Created appointment:', appointmentId);

            navigation.navigate('BookingSuccess', {
                specialistFullName,
                serviceName,
                startTime,
                endTime,
            });
        } catch (error) {
            console.log('Error creating appointment:', error);
        } finally {
            setIsSubmitting(false);
        }
    };

    const formatDate = (dateString: string) =>
        new Date(dateString).toLocaleDateString('pl-PL', {
            weekday: 'long',
            day: 'numeric',
            month: 'long',
            year: 'numeric',
        });

    const formatTime = (dateString: string) =>
        new Date(dateString).toLocaleTimeString('pl-PL', {
            hour: '2-digit',
            minute: '2-digit',
        });

    return (
        <ScreenLayout
            title="Podsumowanie"
            showBackButton
            onBackPress={() => navigation.goBack()}
        >
            <View style={styles.card}>
                <Text style={styles.sectionTitle}>Szczegóły wizyty</Text>

                <View style={styles.row}>
                    <Text style={styles.label}>Specjalista</Text>
                    <Text style={styles.value}>{specialistFullName}</Text>
                </View>

                <View style={styles.row}>
                    <Text style={styles.label}>Usługa</Text>
                    <Text style={styles.value}>{serviceName}</Text>
                </View>

                <View style={styles.row}>
                    <Text style={styles.label}>Data</Text>
                    <Text style={styles.value}>{formatDate(startTime)}</Text>
                </View>

                <View style={styles.row}>
                    <Text style={styles.label}>Godzina</Text>
                    <Text style={styles.value}>
                        {formatTime(startTime)} - {formatTime(endTime)}
                    </Text>
                </View>

                <View style={styles.row}>
                    <Text style={styles.label}>Czas trwania</Text>
                    <Text style={styles.value}>{durationMinutes} min</Text>
                </View>

                <View style={styles.row}>
                    <Text style={styles.label}>Cena</Text>
                    <Text style={styles.price}>{price} zł</Text>
                </View>
            </View>

            <View style={styles.card}>
                <Text style={styles.sectionTitle}>Forma wizyty</Text>

                <View style={styles.formOptions}>
                    {appointmentFormOptions.map(option => {
                        const isSelected = appointmentForm === option.value;

                        return (
                            <Pressable
                                key={option.value}
                                style={[
                                    styles.formOption,
                                    isSelected && styles.formOptionSelected,
                                ]}
                                onPress={() => setAppointmentForm(option.value)}
                            >
                                <Text
                                    style={[
                                        styles.formOptionText,
                                        isSelected && styles.formOptionTextSelected,
                                    ]}
                                >
                                    {option.label}
                                </Text>
                            </Pressable>
                        );
                    })}
                </View>
            </View>

            <Pressable
                style={[
                    styles.button,
                    isSubmitting && styles.buttonDisabled,
                ]}
                onPress={handleConfirmBooking}
                disabled={isSubmitting}
            >
                <Text style={styles.buttonText}>
                    {isSubmitting ? 'Rezerwowanie...' : 'Potwierdź rezerwację'}
                </Text>
            </Pressable>
        </ScreenLayout>
    );
}

const styles = StyleSheet.create({
    card: {
        backgroundColor: '#FFFFFF',
        borderRadius: 18,
        padding: 18,
        borderWidth: 1,
        borderColor: '#E5E7EB',
        marginBottom: 20,
    },
    sectionTitle: {
        fontSize: 18,
        fontWeight: '800',
        color: '#111827',
        marginBottom: 16,
    },
    row: {
        marginBottom: 14,
    },
    label: {
        fontSize: 13,
        color: '#6B7280',
        marginBottom: 4,
    },
    value: {
        fontSize: 16,
        fontWeight: '700',
        color: '#111827',
    },
    price: {
        fontSize: 18,
        fontWeight: '900',
        color: '#2563EB',
    },
    formOptions: {
        gap: 10,
    },
    formOption: {
        borderWidth: 1,
        borderColor: '#E5E7EB',
        borderRadius: 14,
        paddingVertical: 13,
        paddingHorizontal: 14,
        backgroundColor: '#F9FAFB',
    },
    formOptionSelected: {
        borderColor: '#2563EB',
        backgroundColor: '#EFF6FF',
    },
    formOptionText: {
        fontSize: 15,
        fontWeight: '700',
        color: '#374151',
    },
    formOptionTextSelected: {
        color: '#2563EB',
    },
    button: {
        margin: 20,
        backgroundColor: '#2563EB',
        borderRadius: 16,
        paddingVertical: 15,
        alignItems: 'center',
    },
    buttonDisabled: {
        opacity: 0.7,
    },
    buttonText: {
        color: '#FFFFFF',
        fontSize: 16,
        fontWeight: '800',
    },
});
