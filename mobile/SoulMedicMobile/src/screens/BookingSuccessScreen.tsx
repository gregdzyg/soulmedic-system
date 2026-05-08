import React from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { NativeStackScreenProps } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { RootStackParamList } from '../navigation/types';

type Props = NativeStackScreenProps<RootStackParamList, 'BookingSuccess'>;

export default function BookingSuccessScreen({ route, navigation }: Props) {
    const { specialistFullName, serviceName, startTime, endTime } = route.params;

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
        <ScreenLayout title="Gotowe">
            <View style={styles.card}>
                <Text style={styles.icon}>✅</Text>

                <Text style={styles.title}>Wizyta została zarezerwowana</Text>

                <Text style={styles.subtitle}>
                    Szczegóły wizyty znajdziesz w swoim panelu pacjenta.
                </Text>

                <View style={styles.detailsBox}>
                    <Text style={styles.label}>Specjalista</Text>
                    <Text style={styles.value}>{specialistFullName}</Text>

                    <Text style={styles.label}>Usługa</Text>
                    <Text style={styles.value}>{serviceName}</Text>

                    <Text style={styles.label}>Termin</Text>
                    <Text style={styles.value}>
                        {formatDate(startTime)}, {formatTime(startTime)} - {formatTime(endTime)}
                    </Text>
                </View>

                <Pressable
                    style={styles.button}
                    onPress={() => navigation.navigate('PatientHome')}
                >
                    <Text style={styles.buttonText}>Wróć do panelu</Text>
                </Pressable>
            </View>
        </ScreenLayout>
    );
}

const styles = StyleSheet.create({
    card: {
        backgroundColor: '#FFFFFF',
        borderRadius: 22,
        padding: 22,
        borderWidth: 1,
        borderColor: '#E5E7EB',
        alignItems: 'center',
    },
    icon: {
        fontSize: 46,
        marginBottom: 12,
    },
    title: {
        fontSize: 22,
        fontWeight: '900',
        color: '#111827',
        textAlign: 'center',
        marginBottom: 8,
    },
    subtitle: {
        fontSize: 15,
        color: '#6B7280',
        textAlign: 'center',
        lineHeight: 21,
        marginBottom: 22,
    },
    detailsBox: {
        width: '100%',
        backgroundColor: '#F9FAFB',
        borderRadius: 16,
        padding: 16,
        marginBottom: 22,
    },
    label: {
        fontSize: 13,
        color: '#6B7280',
        marginBottom: 4,
        marginTop: 10,
    },
    value: {
        fontSize: 15,
        fontWeight: '700',
        color: '#111827',
    },
    button: {
        width: '100%',
        backgroundColor: '#2563EB',
        borderRadius: 16,
        paddingVertical: 15,
        alignItems: 'center',
    },
    buttonText: {
        color: '#FFFFFF',
        fontSize: 16,
        fontWeight: '800',
    },
});