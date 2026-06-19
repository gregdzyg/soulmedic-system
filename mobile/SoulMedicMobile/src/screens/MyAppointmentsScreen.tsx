import React, { useCallback, useMemo, useState } from 'react';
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
import { RootStackParamList } from '../navigation/types';
import { appointmentService } from '../services/appointmentService';
import { PatientAppointment } from '../types/appointment';
import { useAuth } from '../context/AuthContext';

type MyAppointmentsNavigationProp =
  NativeStackNavigationProp<RootStackParamList>;

export default function MyAppointmentsScreen(): React.JSX.Element {
  const navigation = useNavigation<MyAppointmentsNavigationProp>();
  const { currentUser } = useAuth();
  const patientId = currentUser?.patientId;

  const [appointments, setAppointments] = useState<PatientAppointment[]>([]);
  const [loading, setLoading] = useState(true);
  const [cancellingId, setCancellingId] = useState<number | null>(null);

  useFocusEffect(
    useCallback(() => {
      if (patientId == null) {
        setLoading(false);
        return;
      }

      loadAppointments(patientId);
    }, [patientId]),
  );

  const upcomingAppointments = useMemo(
    () => appointments.filter(isScheduledFutureAppointment),
    [appointments],
  );

  const pastAppointments = useMemo(
    () => appointments.filter(appointment => !isScheduledFutureAppointment(appointment)),
    [appointments],
  );

  async function loadAppointments(id: number) {
    try {
      setLoading(true);
      const data = await appointmentService.getForPatient(id);
      setAppointments(data);
    } catch (error) {
      console.log('Error loading patient appointments:', error);
      Alert.alert(
        'Nie udało się pobrać wizyt',
        'Spróbuj ponownie za chwilę.',
      );
    } finally {
      setLoading(false);
    }
  }

  function confirmCancelAppointment(appointmentId: number) {
    Alert.alert(
      'Anuluj wizytę',
      'Czy na pewno chcesz anulować tę wizytę?',
      [
        {
          text: 'Nie',
          style: 'cancel',
        },
        {
          text: 'Anuluj',
          style: 'destructive',
          onPress: () => cancelAppointment(appointmentId),
        },
      ],
    );
  }

  async function cancelAppointment(appointmentId: number) {
    try {
      setCancellingId(appointmentId);
      await appointmentService.cancel(appointmentId);
      if (patientId != null) {
        await loadAppointments(patientId);
      }

      Alert.alert('Wizyta anulowana', 'Wizyta została anulowana.');
    } catch {
      Alert.alert(
        'Nie udało się anulować wizyty',
        'Spróbuj ponownie za chwilę.',
      );
    } finally {
      setCancellingId(null);
    }
  }

  return (
    <ScreenLayout
      title="Moje wizyty"
      showBackButton
      onBackPress={() => navigation.goBack()}
    >
      <ScrollView contentContainerStyle={styles.container}>
        {loading ? (
          <View style={styles.loadingBox}>
            <ActivityIndicator />
            <Text style={styles.mutedText}>Ładowanie wizyt...</Text>
          </View>
        ) : (
          <>
            <AppointmentsSection
              title="Nadchodzące wizyty"
              emptyTitle="Brak nadchodzących wizyt"
              emptyText="Nowe rezerwacje pojawią się tutaj."
              appointments={upcomingAppointments}
              cancellingId={cancellingId}
              onCancel={confirmCancelAppointment}
            />

            <AppointmentsSection
              title="Historia wizyt"
              emptyTitle="Brak historii wizyt"
              emptyText="Zakończone i anulowane wizyty pojawią się w tym miejscu."
              appointments={pastAppointments}
              cancellingId={cancellingId}
              onCancel={confirmCancelAppointment}
            />
          </>
        )}
      </ScrollView>
    </ScreenLayout>
  );
}

type AppointmentsSectionProps = {
  title: string;
  emptyTitle: string;
  emptyText: string;
  appointments: PatientAppointment[];
  cancellingId: number | null;
  onCancel: (appointmentId: number) => void;
};

function AppointmentsSection({
  title,
  emptyTitle,
  emptyText,
  appointments,
  cancellingId,
  onCancel,
}: AppointmentsSectionProps): React.JSX.Element {
  return (
    <View style={styles.section}>
      <Text style={styles.sectionTitle}>{title}</Text>

      {appointments.length === 0 ? (
        <View style={styles.emptyCard}>
          <Text style={styles.emptyTitle}>{emptyTitle}</Text>
          <Text style={styles.emptyText}>{emptyText}</Text>
        </View>
      ) : (
        appointments.map(appointment => (
          <AppointmentCard
            key={appointment.id}
            appointment={appointment}
            cancelling={cancellingId === appointment.id}
            onCancel={() => onCancel(appointment.id)}
          />
        ))
      )}
    </View>
  );
}

type AppointmentCardProps = {
  appointment: PatientAppointment;
  cancelling: boolean;
  onCancel: () => void;
};

function AppointmentCard({
  appointment,
  cancelling,
  onCancel,
}: AppointmentCardProps): React.JSX.Element {
  const canCancel = isScheduledFutureAppointment(appointment);

  return (
    <View style={styles.appointmentCard}>
      <Text style={styles.appointmentTitle}>
        {appointment.specialistFullName}
      </Text>

      <Text style={styles.appointmentService}>{appointment.serviceName}</Text>

      <Text style={styles.appointmentDate}>
        {formatDate(appointment.startTime)}
      </Text>

      <Text style={styles.appointmentTime}>
        {formatTime(appointment.startTime)} - {formatTime(appointment.endTime)}
      </Text>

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

      {canCancel ? (
        <Pressable
          style={[styles.cancelButton, cancelling && styles.buttonDisabled]}
          onPress={onCancel}
          disabled={cancelling}
        >
          <Text style={styles.cancelButtonText}>
            {cancelling ? 'Anulowanie...' : 'Anuluj'}
          </Text>
        </Pressable>
      ) : null}
    </View>
  );
}

function isScheduledFutureAppointment(appointment: PatientAppointment): boolean {
  return (
    Number(appointment.status) === 1 &&
    new Date(appointment.startTime).getTime() > Date.now()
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

  cancelButton: {
    alignSelf: 'flex-start',
    borderWidth: 1,
    borderColor: '#DC3545',
    borderRadius: 10,
    paddingVertical: 8,
    paddingHorizontal: 14,
    marginTop: 12,
  },

  cancelButtonText: {
    color: '#DC3545',
    fontSize: 13,
    fontWeight: '800',
  },

  buttonDisabled: {
    opacity: 0.6,
  },
});
