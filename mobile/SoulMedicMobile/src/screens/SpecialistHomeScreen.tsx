import React, { useCallback, useState } from 'react';
import {
  ActivityIndicator,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { useFocusEffect, useNavigation } from '@react-navigation/native';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { RootStackParamList } from '../navigation/types';
import { appointmentService } from '../services/appointmentService';
import { SpecialistUpcomingAppointment } from '../types/appointment';

type SpecialistHomeNavigationProp =
  NativeStackNavigationProp<RootStackParamList>;

const DEMO_SPECIALIST_ID = 1;

export default function SpecialistHomeScreen(): React.JSX.Element {
  const navigation = useNavigation<SpecialistHomeNavigationProp>();

  const [appointments, setAppointments] = useState<
    SpecialistUpcomingAppointment[]
  >([]);
  const [loadingAppointments, setLoadingAppointments] = useState(true);

  useFocusEffect(
    useCallback(() => {
      loadUpcomingAppointments();
    }, []),
  );

  async function loadUpcomingAppointments() {
    try {
      setLoadingAppointments(true);

      const data = await appointmentService.getUpcomingForSpecialist(
        DEMO_SPECIALIST_ID,
      );

      setAppointments(data);
    } catch (error) {
      console.log('Error loading specialist appointments:', error);
    } finally {
      setLoadingAppointments(false);
    }
  }

  return (
    <ScreenLayout
      title="Panel specjalisty"
      showBackButton
      onBackPress={() => navigation.goBack()}
    >
      <ScrollView contentContainerStyle={styles.container}>
        <View style={styles.heroCard}>
          <Text style={styles.heroTitle}>Witaj w panelu specjalisty</Text>
          <Text style={styles.heroText}>
            Sprawdzaj najbliższe konsultacje i zarządzaj dostępnością.
          </Text>

          <Pressable
            style={styles.primaryButton}
            onPress={() => navigation.navigate('AddAvailabilitySlot')}
          >
            <Text style={styles.primaryButtonText}>
              Dodaj dostępny termin
            </Text>
          </Pressable>
        </View>

        <View style={styles.section}>
          <Text style={styles.sectionTitle}>Nadchodzące wizyty</Text>

          {loadingAppointments ? (
            <View style={styles.loadingBox}>
              <ActivityIndicator />
              <Text style={styles.mutedText}>Ładowanie wizyt...</Text>
            </View>
          ) : appointments.length === 0 ? (
            <View style={styles.emptyCard}>
              <Text style={styles.emptyTitle}>Brak zaplanowanych wizyt</Text>
              <Text style={styles.emptyText}>
                Nowe rezerwacje pacjentów pojawią się tutaj.
              </Text>
            </View>
          ) : (
            appointments.map(appointment => (
              <View
                key={appointment.appointmentId}
                style={styles.appointmentCard}
              >
                <View style={styles.appointmentInfo}>
                  <Text style={styles.appointmentTitle}>
                    {appointment.patientFullName}
                  </Text>

                  <Text style={styles.appointmentService}>
                    {appointment.serviceName}
                  </Text>

                  <Text style={styles.appointmentDate}>
                    {formatDate(appointment.startTime)}
                  </Text>

                  <Text style={styles.appointmentTime}>
                    {formatTime(appointment.startTime)} -{' '}
                    {formatTime(appointment.endTime)}
                  </Text>

                  <View style={styles.detailsRow}>
                    <Text style={styles.detailText}>
                      {appointment.durationMinutes} min
                    </Text>

                    <Text style={styles.detailText}>
                      {appointment.price} zł
                    </Text>
                  </View>

                  <View style={styles.badgeRow}>
                    <View style={styles.badge}>
                      <Text style={styles.badgeText}>
                        {formatAppointmentForm(Number(appointment.form))}
                      </Text>
                    </View>

                    <View style={styles.badgeMuted}>
                      <Text style={styles.badgeMutedText}>
                        {formatAppointmentStatus(Number(appointment.status))}
                      </Text>
                    </View>
                  </View>
                </View>
              </View>
            ))
          )}
        </View>
      </ScrollView>
    </ScreenLayout>
  );
}

function formatDate(value: string): string {
  return new Date(value).toLocaleDateString('pl-PL', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  });
}

function formatTime(value: string): string {
  return new Date(value).toLocaleTimeString('pl-PL', {
    hour: '2-digit',
    minute: '2-digit',
  });
}

function formatAppointmentForm(form: number): string {
  switch (form) {
    case 1:
      return 'Stacjonarnie';
    case 2:
      return 'Wideo';
    case 3:
      return 'Telefon';
    default:
      return 'Nieznany';
  }
}

function formatAppointmentStatus(status: number): string {
  switch (status) {
    case 1:
      return 'Zaplanowana';
    case 2:
      return 'Zakończona';
    case 3:
      return 'Anulowana';
    default:
      return 'Nieznany';
  }
}

const styles = StyleSheet.create({
  container: {
    padding: 16,
    backgroundColor: '#F4F6F9',
  },

  heroCard: {
    backgroundColor: '#0B3D91',
    borderRadius: 20,
    padding: 22,
    marginBottom: 24,
  },

  heroTitle: {
    fontSize: 24,
    fontWeight: '800',
    color: '#FFFFFF',
    marginBottom: 8,
  },

  heroText: {
    fontSize: 15,
    color: '#DDE8FF',
    lineHeight: 22,
    marginBottom: 18,
  },

  primaryButton: {
    backgroundColor: '#FFFFFF',
    borderRadius: 12,
    paddingVertical: 13,
    alignItems: 'center',
  },

  primaryButtonText: {
    color: '#0B3D91',
    fontSize: 16,
    fontWeight: '800',
  },

  section: {
    marginBottom: 26,
  },

  sectionTitle: {
    fontSize: 18,
    fontWeight: '800',
    color: '#212529',
    marginBottom: 12,
  },

  loadingBox: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 20,
    alignItems: 'center',
    borderWidth: 1,
    borderColor: '#E3E6EA',
  },

  mutedText: {
    color: '#6C757D',
    fontSize: 14,
    marginTop: 8,
  },

  emptyCard: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 18,
    borderWidth: 1,
    borderColor: '#E3E6EA',
  },

  emptyTitle: {
    fontSize: 16,
    fontWeight: '700',
    color: '#212529',
    marginBottom: 6,
  },

  emptyText: {
    fontSize: 14,
    color: '#6C757D',
    lineHeight: 20,
  },

  appointmentCard: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 16,
    borderWidth: 1,
    borderColor: '#E3E6EA',
    marginBottom: 12,
  },

  appointmentInfo: {
    flex: 1,
  },

  appointmentTitle: {
    fontSize: 17,
    fontWeight: '800',
    color: '#212529',
  },

  appointmentService: {
    fontSize: 14,
    color: '#6C757D',
    marginTop: 2,
  },

  appointmentDate: {
    fontSize: 14,
    color: '#212529',
    fontWeight: '700',
    marginTop: 12,
    textTransform: 'capitalize',
  },

  appointmentTime: {
    fontSize: 18,
    color: '#2563EB',
    fontWeight: '800',
    marginTop: 4,
  },

  detailsRow: {
    flexDirection: 'row',
    gap: 12,
    marginTop: 10,
  },

  detailText: {
    fontSize: 13,
    color: '#495057',
    fontWeight: '700',
  },

  badgeRow: {
    flexDirection: 'row',
    gap: 8,
    marginTop: 12,
    flexWrap: 'wrap',
  },

  badge: {
    backgroundColor: '#E8F0FF',
    borderRadius: 999,
    paddingVertical: 5,
    paddingHorizontal: 10,
  },

  badgeText: {
    color: '#0B3D91',
    fontSize: 12,
    fontWeight: '700',
  },

  badgeMuted: {
    backgroundColor: '#F1F3F5',
    borderRadius: 999,
    paddingVertical: 5,
    paddingHorizontal: 10,
  },

  badgeMutedText: {
    color: '#495057',
    fontSize: 12,
    fontWeight: '700',
  },
});
