import React, { useCallback, useState } from 'react';
import {
  ActivityIndicator,
  Alert,
  Pressable,
  RefreshControl,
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
import { availabilitySlotsService } from '../services/availabilitySlotService';
import { ApiError } from '../services/apiService';
import { SpecialistAvailabilitySlot } from '../types/availabilitySlot';

type SpecialistAvailabilityNavigationProp =
  NativeStackNavigationProp<RootStackParamList>;

export default function SpecialistAvailabilityScreen(): React.JSX.Element {
  const navigation = useNavigation<SpecialistAvailabilityNavigationProp>();
  const { currentUser } = useAuth();
  const specialistId = currentUser?.specialistId;
  const [slots, setSlots] = useState<SpecialistAvailabilitySlot[]>([]);
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);
  const [deletingId, setDeletingId] = useState<number | null>(null);

  const loadSlots = useCallback(
    async (showRefreshIndicator = false) => {
      if (specialistId == null) {
        setLoading(false);
        Alert.alert(
          'Błąd',
          'Brak identyfikatora zalogowanego specjalisty.',
        );
        return;
      }

      try {
        if (showRefreshIndicator) {
          setRefreshing(true);
        } else {
          setLoading(true);
        }

        const data =
          await availabilitySlotsService.getForSpecialist(specialistId);
        setSlots(data);
      } catch (error) {
        console.log('Error loading specialist availability slots:', error);
        Alert.alert(
          'Nie udało się pobrać terminów',
          'Spróbuj ponownie za chwilę.',
        );
      } finally {
        setLoading(false);
        setRefreshing(false);
      }
    },
    [specialistId],
  );

  useFocusEffect(
    useCallback(() => {
      loadSlots();
    }, [loadSlots]),
  );

  function confirmDelete(slot: SpecialistAvailabilitySlot): void {
    if (!slot.isAvailable) {
      return;
    }

    Alert.alert(
      'Usuń termin',
      'Czy na pewno chcesz usunąć ten dostępny termin?',
      [
        {
          text: 'Anuluj',
          style: 'cancel',
        },
        {
          text: 'Usuń',
          style: 'destructive',
          onPress: () => deleteSlot(slot.id),
        },
      ],
    );
  }

  async function deleteSlot(slotId: number): Promise<void> {
    try {
      setDeletingId(slotId);
      await availabilitySlotsService.delete(slotId);
      setSlots(currentSlots =>
        currentSlots.filter(slot => slot.id !== slotId),
      );
    } catch (error) {
      const message =
        error instanceof ApiError && error.status === 409
          ? 'Zarezerwowanego terminu nie można usunąć.'
          : 'Spróbuj ponownie za chwilę.';

      Alert.alert('Nie udało się usunąć terminu', message);
    } finally {
      setDeletingId(null);
    }
  }

  return (
    <ScreenLayout
      title="Moje terminy"
      showBackButton
      onBackPress={() => navigation.goBack()}
    >
      <ScrollView
        contentContainerStyle={styles.container}
        refreshControl={
          <RefreshControl
            refreshing={refreshing}
            onRefresh={() => loadSlots(true)}
          />
        }
      >
        {loading ? (
          <View style={styles.loadingBox}>
            <ActivityIndicator />
            <Text style={styles.mutedText}>Ładowanie terminów...</Text>
          </View>
        ) : slots.length === 0 ? (
          <View style={styles.emptyCard}>
            <Text style={styles.emptyTitle}>Brak terminów</Text>
            <Text style={styles.emptyText}>
              Dodane terminy pojawią się w tym miejscu.
            </Text>
          </View>
        ) : (
          slots.map(slot => (
            <View key={slot.id} style={styles.slotCard}>
              <View style={styles.cardHeader}>
                <Text style={styles.slotDate}>
                  {formatDate(slot.startTime)}
                </Text>

                <View
                  style={[
                    styles.statusBadge,
                    slot.isAvailable
                      ? styles.availableBadge
                      : styles.reservedBadge,
                  ]}
                >
                  <Text
                    style={[
                      styles.statusText,
                      slot.isAvailable
                        ? styles.availableText
                        : styles.reservedText,
                    ]}
                  >
                    {slot.isAvailable ? 'Available' : 'Reserved'}
                  </Text>
                </View>
              </View>

              <Text style={styles.slotTime}>
                {formatTime(slot.startTime)} - {formatTime(slot.endTime)}
              </Text>

              {slot.isAvailable ? (
                <View style={styles.actions}>
                  <Pressable
                    style={styles.editButton}
                    onPress={() =>
                      navigation.navigate('AddAvailabilitySlot', { slot })
                    }
                    disabled={deletingId === slot.id}
                  >
                    <Text style={styles.editButtonText}>Edytuj</Text>
                  </Pressable>

                  <Pressable
                    style={[
                      styles.deleteButton,
                      deletingId === slot.id && styles.buttonDisabled,
                    ]}
                    onPress={() => confirmDelete(slot)}
                    disabled={deletingId === slot.id}
                  >
                    <Text style={styles.deleteButtonText}>
                      {deletingId === slot.id ? 'Usuwanie...' : 'Usuń'}
                    </Text>
                  </Pressable>
                </View>
              ) : (
                <Text style={styles.protectedText}>
                  Zarezerwowanego terminu nie można edytować ani usunąć.
                </Text>
              )}
            </View>
          ))
        )}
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

const styles = StyleSheet.create({
  container: {
    padding: 16,
    backgroundColor: '#F4F6F9',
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

  slotCard: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 16,
    borderWidth: 1,
    borderColor: '#E3E6EA',
    marginBottom: 12,
  },

  cardHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'flex-start',
    gap: 12,
  },

  slotDate: {
    flex: 1,
    fontSize: 15,
    color: '#212529',
    fontWeight: '700',
    textTransform: 'capitalize',
  },

  slotTime: {
    fontSize: 20,
    color: '#2563EB',
    fontWeight: '800',
    marginTop: 8,
  },

  statusBadge: {
    borderRadius: 999,
    paddingVertical: 5,
    paddingHorizontal: 10,
  },

  availableBadge: {
    backgroundColor: '#DCFCE7',
  },

  reservedBadge: {
    backgroundColor: '#FEE2E2',
  },

  statusText: {
    fontSize: 12,
    fontWeight: '800',
  },

  availableText: {
    color: '#15803D',
  },

  reservedText: {
    color: '#B91C1C',
  },

  actions: {
    flexDirection: 'row',
    gap: 10,
    marginTop: 16,
  },

  editButton: {
    borderWidth: 1,
    borderColor: '#2563EB',
    borderRadius: 10,
    paddingVertical: 9,
    paddingHorizontal: 16,
  },

  editButtonText: {
    color: '#2563EB',
    fontSize: 13,
    fontWeight: '800',
  },

  deleteButton: {
    borderWidth: 1,
    borderColor: '#DC3545',
    borderRadius: 10,
    paddingVertical: 9,
    paddingHorizontal: 16,
  },

  deleteButtonText: {
    color: '#DC3545',
    fontSize: 13,
    fontWeight: '800',
  },

  buttonDisabled: {
    opacity: 0.6,
  },

  protectedText: {
    color: '#6C757D',
    fontSize: 13,
    lineHeight: 18,
    marginTop: 14,
  },
});
