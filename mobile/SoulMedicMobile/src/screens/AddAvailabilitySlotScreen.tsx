import React, { useState } from 'react';
import {
  Alert,
  Pressable,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';
import { NativeStackScreenProps } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { RootStackParamList } from '../navigation/types';
import { availabilitySlotsService } from '../services/availabilitySlotService';

type Props = NativeStackScreenProps<RootStackParamList, 'AddAvailabilitySlot'>;

const DEMO_SPECIALIST_ID = 1;

export default function AddAvailabilitySlotScreen({
  navigation,
}: Props): React.JSX.Element {
  const [date, setDate] = useState('');
  const [startTime, setStartTime] = useState('');
  const [endTime, setEndTime] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const handleCreateSlot = async () => {
    if (!isValidDate(date) || !isValidTime(startTime) || !isValidTime(endTime)) {
      Alert.alert(
        'Nieprawidłowy termin',
        'Podaj datę w formacie RRRR-MM-DD oraz godziny w formacie GG:MM.',
      );
      return;
    }

    const startDateTime = combineDateAndTime(date, startTime);
    const endDateTime = combineDateAndTime(date, endTime);

    if (new Date(endDateTime) <= new Date(startDateTime)) {
      Alert.alert(
        'Nieprawidłowy zakres',
        'Godzina zakończenia musi być późniejsza niż godzina rozpoczęcia.',
      );
      return;
    }

    try {
      setIsSubmitting(true);
      setSuccessMessage(null);

      await availabilitySlotsService.create({
        specialistId: DEMO_SPECIALIST_ID,
        startTime: startDateTime,
        endTime: endDateTime,
      });

      Alert.alert(
        'Termin dodany',
        'Nowy dostępny termin został zapisany.',
        [
          {
            text: 'OK',
            onPress: () => navigation.navigate('SpecialistHome'),
          },
        ],
      );
    } catch (error) {
      console.log('Error creating availability slot:', error);
      Alert.alert('Błąd', 'Nie udało się dodać terminu.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <ScreenLayout
      title="Dodaj termin"
      showBackButton
      onBackPress={() => navigation.goBack()}
    >
      <View style={styles.card}>
        <Text style={styles.sectionTitle}>Nowy dostępny termin</Text>

        <Text style={styles.label}>Data</Text>
        <TextInput
          style={styles.input}
          value={date}
          onChangeText={setDate}
          placeholder="2026-05-20"
          keyboardType="numbers-and-punctuation"
        />

        <Text style={styles.label}>Godzina rozpoczęcia</Text>
        <TextInput
          style={styles.input}
          value={startTime}
          onChangeText={setStartTime}
          placeholder="09:00"
          keyboardType="numbers-and-punctuation"
        />

        <Text style={styles.label}>Godzina zakończenia</Text>
        <TextInput
          style={styles.input}
          value={endTime}
          onChangeText={setEndTime}
          placeholder="10:00"
          keyboardType="numbers-and-punctuation"
        />

        {successMessage ? (
          <Text style={styles.successText}>{successMessage}</Text>
        ) : null}
      </View>

      <Pressable
        style={[styles.button, isSubmitting && styles.buttonDisabled]}
        onPress={handleCreateSlot}
        disabled={isSubmitting}
      >
        <Text style={styles.buttonText}>
          {isSubmitting ? 'Dodawanie...' : 'Dodaj dostępny termin'}
        </Text>
      </Pressable>
    </ScreenLayout>
  );
}

function combineDateAndTime(date: string, time: string): string {
  return `${date}T${time}:00`;
}

function isValidDate(value: string): boolean {
  return /^\d{4}-\d{2}-\d{2}$/.test(value);
}

function isValidTime(value: string): boolean {
  return /^([01]\d|2[0-3]):[0-5]\d$/.test(value);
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

  label: {
    fontSize: 13,
    color: '#6B7280',
    marginBottom: 6,
    marginTop: 12,
  },

  input: {
    borderWidth: 1,
    borderColor: '#E5E7EB',
    borderRadius: 14,
    backgroundColor: '#F9FAFB',
    paddingVertical: 12,
    paddingHorizontal: 14,
    fontSize: 16,
    color: '#111827',
  },

  successText: {
    color: '#059669',
    fontSize: 14,
    fontWeight: '700',
    marginTop: 14,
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
