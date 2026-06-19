import React, { useCallback, useState } from 'react';
import {
  ActivityIndicator,
  Alert,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { useFocusEffect, useNavigation } from '@react-navigation/native';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { useAuth } from '../context/AuthContext';
import { RootStackParamList } from '../navigation/types';
import { appointmentService } from '../services/appointmentService';
import { availabilitySlotsService } from '../services/availabilitySlotService';
import { specialistsService } from '../services/specialistsService';
import { SpecialistUpcomingAppointment } from '../types/appointment';

type SpecialistHomeNavigationProp =
  NativeStackNavigationProp<RootStackParamList>;

export default function SpecialistHomeScreen(): React.JSX.Element {
  const navigation = useNavigation<SpecialistHomeNavigationProp>();
  const { currentUser } = useAuth();
  const specialistId = currentUser?.specialistId;

  const [appointments, setAppointments] = useState<
    SpecialistUpcomingAppointment[]
  >([]);
  const [specialistName, setSpecialistName] = useState('');
  const [availableSlotsCount, setAvailableSlotsCount] = useState(0);
  const [reservedSlotsCount, setReservedSlotsCount] = useState(0);
  const [loadingDashboard, setLoadingDashboard] = useState(true);
  const [refreshing, setRefreshing] = useState(false);

  const loadDashboard = useCallback(
    async (showRefreshIndicator = false) => {
      if (specialistId == null) {
        setLoadingDashboard(false);
        return;
      }

      try {
        if (showRefreshIndicator) {
          setRefreshing(true);
        } else {
          setLoadingDashboard(true);
        }

        const [appointmentsData, slotsData, specialistData] =
          await Promise.all([
            appointmentService.getUpcomingForSpecialist(specialistId),
            availabilitySlotsService.getForSpecialist(specialistId),
            specialistsService.getById(specialistId),
          ]);

        setAppointments(appointmentsData);
        setAvailableSlotsCount(
          slotsData.filter(slot => slot.isAvailable).length,
        );
        setReservedSlotsCount(
          slotsData.filter(slot => !slot.isAvailable).length,
        );
        setSpecialistName(
          `${specialistData.firstName} ${specialistData.lastName}`.trim(),
        );
      } catch (error) {
        console.log('Error loading specialist dashboard:', error);
        Alert.alert(
          'Nie udało się odświeżyć panelu',
          'Spróbuj ponownie za chwilę.',
        );
      } finally {
        setLoadingDashboard(false);
        setRefreshing(false);
      }
    },
    [specialistId],
  );

  useFocusEffect(
    useCallback(() => {
      loadDashboard();
    }, [loadDashboard]),
  );

  const displayName = specialistName || currentUser?.email || 'Specjalisto';

  return (
    <ScreenLayout title="Panel specjalisty">
      <ScrollView contentContainerStyle={styles.container}>
        <View style={styles.heroCard}>
          <Text style={styles.heroLabel}>Witaj,</Text>
          <Text style={styles.heroTitle}>{displayName}</Text>
          <Text style={styles.heroText}>
            Tutaj znajdziesz najważniejsze informacje o wizytach i swojej
            dostępności.
          </Text>
        </View>

        <View style={styles.section}>
          <Text style={styles.sectionTitle}>Podsumowanie</Text>

          <View style={styles.metricsRow}>
            <DashboardMetric
              value={appointments.length}
              label="Nadchodzące wizyty"
              accentColor="#2563EB"
              loading={loadingDashboard}
            />
            <DashboardMetric
              value={availableSlotsCount}
              label="Dostępne terminy"
              accentColor="#16A34A"
              loading={loadingDashboard}
            />
            <DashboardMetric
              value={reservedSlotsCount}
              label="Zarezerwowane"
              accentColor="#DC3545"
              loading={loadingDashboard}
            />
          </View>
        </View>

        <View style={styles.section}>
          <Text style={styles.sectionTitle}>Szybkie akcje</Text>

          <View style={styles.quickActionsRow}>
            <Pressable
              style={styles.quickAction}
              onPress={() => navigation.navigate('AddAvailabilitySlot')}
            >
              <Text style={styles.quickActionIcon}>+</Text>
              <Text style={styles.quickActionText}>Dodaj termin</Text>
            </Pressable>

            <Pressable
              style={styles.quickAction}
              onPress={() => navigation.navigate('SpecialistAvailability')}
            >
              <Text style={styles.quickActionIcon}>≡</Text>
              <Text style={styles.quickActionText}>Moje terminy</Text>
            </Pressable>

            <Pressable
              style={[
                styles.quickAction,
                refreshing && styles.quickActionDisabled,
              ]}
              onPress={() => loadDashboard(true)}
              disabled={refreshing}
            >
              {refreshing ? (
                <ActivityIndicator color="#0B3D91" />
              ) : (
                <Text style={styles.quickActionIcon}>↻</Text>
              )}
              <Text style={styles.quickActionText}>Odśwież</Text>
            </Pressable>
          </View>
        </View>

        <View style={styles.section}>
          <View style={styles.sectionHeader}>
            <Text style={styles.sectionTitle}>Nadchodzące wizyty</Text>
            <Text style={styles.sectionCount}>{appointments.length}</Text>
          </View>

          {loadingDashboard ? (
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

                  <Text style={styles.detailText}>{appointment.price} zł</Text>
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
            ))
          )}
        </View>
      </ScrollView>
    </ScreenLayout>
  );
}

type DashboardMetricProps = {
  value: number;
  label: string;
  accentColor: string;
  loading: boolean;
};

function DashboardMetric({
  value,
  label,
  accentColor,
  loading,
}: DashboardMetricProps): React.JSX.Element {
  return (
    <View style={[styles.metricCard, { borderTopColor: accentColor }]}>
      {loading ? (
        <ActivityIndicator color={accentColor} />
      ) : (
        <Text style={[styles.metricValue, { color: accentColor }]}>
          {value}
        </Text>
      )}
      <Text style={styles.metricLabel}>{label}</Text>
    </View>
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

  heroLabel: {
    fontSize: 15,
    color: '#DDE8FF',
    fontWeight: '700',
    marginBottom: 4,
  },

  heroTitle: {
    fontSize: 26,
    fontWeight: '800',
    color: '#FFFFFF',
    marginBottom: 10,
  },

  heroText: {
    fontSize: 15,
    color: '#DDE8FF',
    lineHeight: 22,
  },

  section: {
    marginBottom: 26,
  },

  sectionHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    marginBottom: 12,
  },

  sectionTitle: {
    fontSize: 18,
    fontWeight: '800',
    color: '#212529',
    marginBottom: 12,
  },

  sectionCount: {
    minWidth: 28,
    paddingHorizontal: 8,
    paddingVertical: 4,
    borderRadius: 999,
    overflow: 'hidden',
    backgroundColor: '#E8F0FF',
    color: '#0B3D91',
    textAlign: 'center',
    fontSize: 12,
    fontWeight: '800',
    marginBottom: 12,
  },

  metricsRow: {
    flexDirection: 'row',
    gap: 10,
  },

  metricCard: {
    flex: 1,
    minHeight: 112,
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 12,
    borderWidth: 1,
    borderColor: '#E3E6EA',
    borderTopWidth: 4,
    justifyContent: 'center',
  },

  metricValue: {
    fontSize: 28,
    fontWeight: '800',
    marginBottom: 6,
  },

  metricLabel: {
    fontSize: 12,
    color: '#495057',
    lineHeight: 17,
    fontWeight: '700',
  },

  quickActionsRow: {
    flexDirection: 'row',
    gap: 10,
  },

  quickAction: {
    flex: 1,
    minHeight: 104,
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 12,
    borderWidth: 1,
    borderColor: '#E3E6EA',
    alignItems: 'center',
    justifyContent: 'center',
  },

  quickActionDisabled: {
    opacity: 0.65,
  },

  quickActionIcon: {
    color: '#0B3D91',
    fontSize: 26,
    fontWeight: '800',
    lineHeight: 30,
    marginBottom: 6,
  },

  quickActionText: {
    color: '#0B3D91',
    fontSize: 13,
    fontWeight: '800',
    textAlign: 'center',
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
