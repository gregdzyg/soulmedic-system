import React, { useEffect, useState } from 'react';
import {
  ActivityIndicator,
  Alert,
  Image,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { useNavigation } from '@react-navigation/native';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { RootStackParamList } from '../navigation/types';
import { appointmentService } from '../services/appointmentService';
import { API_HOST_URL } from '../services/apiService';
import { UpcomingAppointment } from '../types/appointment';
import { useAuth } from '../context/AuthContext';

type PatientHomeNavigationProp =
  NativeStackNavigationProp<RootStackParamList>;

export default function PatientHomeScreen(): React.JSX.Element {
  const navigation = useNavigation<PatientHomeNavigationProp>();
  const { currentUser } = useAuth();
  const patientId = currentUser?.patientId;

  const [appointments, setAppointments] = useState<UpcomingAppointment[]>([]);
  const [loadingAppointments, setLoadingAppointments] = useState(true);

  useEffect(() => {
    if (patientId == null) {
      setLoadingAppointments(false);
      return;
    }

    loadUpcomingAppointments(patientId);
  }, [patientId]);

  async function loadUpcomingAppointments(id: number) {
    try {
      setLoadingAppointments(true);
      const data = await appointmentService.getUpcomingForPatient(id);

      setAppointments(data);
    } finally {
      setLoadingAppointments(false);
    }
  }

  function confirmCancelAppointment(appointmentId: number) {
    Alert.alert(
      'Anuluj wizyte',
      'Czy na pewno chcesz anulowac te wizyte?',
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
      await appointmentService.cancel(appointmentId);
      if (patientId != null) {
        await loadUpcomingAppointments(patientId);
      }

      Alert.alert('Wizyta anulowana', 'Wizyta zostala anulowana.');
    } catch {
      Alert.alert(
        'Nie udalo sie anulowac wizyty',
        'Sprobuj ponownie za chwile.',
      );
    }
  }

  return (
    <ScreenLayout title="Panel pacjenta">
      <ScrollView contentContainerStyle={styles.container}>
        <View style={styles.heroCard}>
          <Text style={styles.heroTitle}>Witaj w SoulMedic</Text>
          <Text style={styles.heroText}>
            Zadbaj o swoje zdrowie psychiczne i umów konsultację ze specjalistą.
          </Text>

          <Pressable
            style={styles.primaryButton}
            onPress={() => navigation.navigate('BookingStart')}
          >
            <Text style={styles.primaryButtonText}>Umów wizytę</Text>
          </Pressable>
        </View>

        <View style={styles.section}>
          <Text style={styles.sectionTitle}>Najbliższe wizyty</Text>

          {loadingAppointments ? (
            <View style={styles.loadingBox}>
              <ActivityIndicator />
              <Text style={styles.mutedText}>Ładowanie wizyt...</Text>
            </View>
          ) : appointments.length === 0 ? (
            <View style={styles.emptyCard}>
              <Text style={styles.emptyTitle}>Brak zaplanowanych wizyt</Text>
              <Text style={styles.emptyText}>
                Umów pierwszą konsultację i rozpocznij kontakt ze specjalistą.
              </Text>
            </View>
          ) : (
            appointments.map((appointment) => (
              <View key={appointment.id} style={styles.appointmentCard}>
                {appointment.specialistProfilePictureUrl ? (
                  <Image
                    source={{
                      uri: `${API_HOST_URL}${appointment.specialistProfilePictureUrl}`,
                    }}
                    style={styles.appointmentAvatar}
                  />
                ) : (
                  <View style={styles.appointmentAvatar} />
                )}

                <View style={styles.appointmentInfo}>
                  <Text style={styles.appointmentTitle}>
                    {appointment.specialistFullName}
                  </Text>

                  <Text style={styles.appointmentSpecialization}>
                    {appointment.specialization}
                  </Text>

                  <Text style={styles.appointmentDate}>
                    {formatDate(appointment.startTime)}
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

                  <Pressable
                    style={styles.cancelButton}
                    onPress={() => confirmCancelAppointment(appointment.id)}
                  >
                    <Text style={styles.cancelButtonText}>Anuluj</Text>
                  </Pressable>
                </View>
              </View>
            ))
          )}
        </View>

        <View style={styles.section}>
          <Text style={styles.sectionTitle}>Szybkie akcje</Text>

          <View style={styles.actionsGrid}>
            <ActionCard
              title="Specjaliści"
              description="Przeglądaj profile"
              onPress={() => navigation.navigate('SpecialistsList')}
            />

            <ActionCard
              title="Moje wizyty"
              description="Historia i terminy"
              onPress={() => navigation.navigate('MyAppointments')}
            />

            <ActionCard
              title="Umów wizytę"
              description="Wybierz termin"
              onPress={() => navigation.navigate('BookingStart')}
            />

            <ActionCard
              title="Kontakt"
              description="Pomoc i informacje"
              onPress={() => navigation.navigate('Contact')}
            />
          </View>
        </View>
      </ScrollView>
    </ScreenLayout>
  );
}

type ActionCardProps = {
  title: string;
  description: string;
  onPress: () => void;
};

function ActionCard({
  title,
  description,
  onPress,
}: ActionCardProps): React.JSX.Element {
  return (
    <Pressable style={styles.actionCard} onPress={onPress}>
      <Text style={styles.actionTitle}>{title}</Text>
      <Text style={styles.actionDescription}>{description}</Text>
    </Pressable>
  );
}

function formatDate(value: string): string {
  return new Date(value).toLocaleString('pl-PL', {
    day: '2-digit',
    month: 'long',
    hour: '2-digit',
    minute: '2-digit',
  });
}

function formatAppointmentForm(form: number): string {
  switch (form) {
    case 1:
      return 'Stacjonarnie';
    case 2 :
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
    padding: 14,
    borderWidth: 1,
    borderColor: '#E3E6EA',
    marginBottom: 12,
    flexDirection: 'row',
    alignItems: 'center',
  },

  appointmentAvatar: {
    width: 64,
    height: 64,
    borderRadius: 32,
    backgroundColor: '#D9DCDF',
    marginRight: 14,
  },

  appointmentInfo: {
    flex: 1,
  },

  appointmentTitle: {
    fontSize: 16,
    fontWeight: '800',
    color: '#212529',
  },

  appointmentSpecialization: {
    fontSize: 14,
    color: '#6C757D',
    marginTop: 2,
  },

  appointmentDate: {
    fontSize: 14,
    color: '#212529',
    fontWeight: '600',
    marginTop: 8,
  },

  badgeRow: {
    flexDirection: 'row',
    gap: 8,
    marginTop: 10,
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

  actionsGrid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 12,
  },

  actionCard: {
    width: '48%',
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 16,
    borderWidth: 1,
    borderColor: '#E3E6EA',
    minHeight: 104,
    justifyContent: 'center',
  },

  actionTitle: {
    fontSize: 15,
    fontWeight: '800',
    color: '#212529',
    marginBottom: 6,
  },

  actionDescription: {
    fontSize: 13,
    color: '#6C757D',
    lineHeight: 18,
  },
});
