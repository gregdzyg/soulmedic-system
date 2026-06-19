import React, { useState } from 'react';
import {
  ActivityIndicator,
  KeyboardAvoidingView,
  Platform,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';
import { NativeStackScreenProps } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { RootStackParamList } from '../navigation/types';
import { ApiError } from '../services/apiService';
import { authService } from '../services/authService';

type Props = NativeStackScreenProps<RootStackParamList, 'Register'>;

export default function RegisterScreen({
  navigation,
}: Props): React.JSX.Element {
  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [phoneNumber, setPhoneNumber] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  async function handleRegister(): Promise<void> {
    const normalizedFirstName = firstName.trim();
    const normalizedLastName = lastName.trim();
    const normalizedEmail = email.trim().toLowerCase();
    const normalizedPhoneNumber = phoneNumber.trim();

    if (
      !normalizedFirstName ||
      !normalizedLastName ||
      !normalizedEmail ||
      !password ||
      !normalizedPhoneNumber
    ) {
      setErrorMessage('Uzupełnij wszystkie pola.');
      return;
    }

    if (!isValidEmail(normalizedEmail)) {
      setErrorMessage('Podaj prawidłowy adres email.');
      return;
    }

    if (password.length < 6) {
      setErrorMessage('Hasło musi mieć co najmniej 6 znaków.');
      return;
    }

    try {
      setIsLoading(true);
      setErrorMessage(null);

      await authService.registerPatient({
        firstName: normalizedFirstName,
        lastName: normalizedLastName,
        email: normalizedEmail,
        password,
        phoneNumber: normalizedPhoneNumber,
      });

      navigation.replace('Home', { registrationCompleted: true });
    } catch (error) {
      setErrorMessage(
        error instanceof ApiError && error.status === 409
          ? 'Konto z tym adresem email już istnieje.'
          : 'Nie udało się utworzyć konta. Spróbuj ponownie.',
      );
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <ScreenLayout
      title="Rejestracja"
      showBackButton
      onBackPress={() => navigation.goBack()}
    >
      <KeyboardAvoidingView
        style={styles.container}
        behavior={Platform.OS === 'ios' ? 'padding' : undefined}
      >
        <ScrollView
          contentContainerStyle={styles.scrollContent}
          keyboardShouldPersistTaps="handled"
        >
          <View style={styles.card}>
            <Text style={styles.title}>Utwórz konto pacjenta</Text>
            <Text style={styles.subtitle}>
              Rejestracja jest dostępna wyłącznie dla pacjentów.
            </Text>

            <FormField
              label="Imię"
              value={firstName}
              onChangeText={setFirstName}
              placeholder="Jan"
              editable={!isLoading}
            />

            <FormField
              label="Nazwisko"
              value={lastName}
              onChangeText={setLastName}
              placeholder="Kowalski"
              editable={!isLoading}
            />

            <FormField
              label="Email"
              value={email}
              onChangeText={setEmail}
              placeholder="email@example.com"
              editable={!isLoading}
              keyboardType="email-address"
              autoCapitalize="none"
            />

            <FormField
              label="Hasło"
              value={password}
              onChangeText={setPassword}
              placeholder="Minimum 6 znaków"
              editable={!isLoading}
              secureTextEntry
              autoCapitalize="none"
            />

            <FormField
              label="Numer telefonu"
              value={phoneNumber}
              onChangeText={setPhoneNumber}
              placeholder="+48 123 456 789"
              editable={!isLoading}
              keyboardType="phone-pad"
            />

            {errorMessage ? (
              <View style={styles.errorBox}>
                <Text style={styles.errorText}>{errorMessage}</Text>
              </View>
            ) : null}

            <Pressable
              style={[styles.button, isLoading && styles.buttonDisabled]}
              onPress={handleRegister}
              disabled={isLoading}
            >
              {isLoading ? (
                <ActivityIndicator color="#FFFFFF" />
              ) : (
                <Text style={styles.buttonText}>Utwórz konto</Text>
              )}
            </Pressable>
          </View>
        </ScrollView>
      </KeyboardAvoidingView>
    </ScreenLayout>
  );
}

type FormFieldProps = {
  label: string;
  value: string;
  onChangeText: (value: string) => void;
  placeholder: string;
  editable: boolean;
  keyboardType?: 'default' | 'email-address' | 'phone-pad';
  secureTextEntry?: boolean;
  autoCapitalize?: 'none' | 'sentences' | 'words' | 'characters';
};

function FormField({
  label,
  value,
  onChangeText,
  placeholder,
  editable,
  keyboardType = 'default',
  secureTextEntry = false,
  autoCapitalize = 'sentences',
}: FormFieldProps): React.JSX.Element {
  return (
    <>
      <Text style={styles.label}>{label}</Text>
      <TextInput
        style={styles.input}
        value={value}
        onChangeText={onChangeText}
        placeholder={placeholder}
        editable={editable}
        keyboardType={keyboardType}
        secureTextEntry={secureTextEntry}
        autoCapitalize={autoCapitalize}
        autoCorrect={false}
      />
    </>
  );
}

function isValidEmail(value: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F4F6F9',
  },
  scrollContent: {
    flexGrow: 1,
    justifyContent: 'center',
    padding: 20,
  },
  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 20,
    padding: 22,
    borderWidth: 1,
    borderColor: '#E3E6EA',
  },
  title: {
    fontSize: 24,
    fontWeight: '700',
    color: '#212529',
    textAlign: 'center',
    marginBottom: 8,
  },
  subtitle: {
    fontSize: 14,
    color: '#6C757D',
    textAlign: 'center',
    marginBottom: 24,
    lineHeight: 20,
  },
  label: {
    fontSize: 13,
    fontWeight: '700',
    color: '#495057',
    marginBottom: 6,
  },
  input: {
    borderWidth: 1,
    borderColor: '#D7DBE0',
    borderRadius: 12,
    backgroundColor: '#F9FAFB',
    paddingVertical: 12,
    paddingHorizontal: 14,
    fontSize: 16,
    color: '#212529',
    marginBottom: 16,
  },
  errorBox: {
    backgroundColor: '#FFF1F2',
    borderRadius: 10,
    padding: 12,
    marginBottom: 16,
  },
  errorText: {
    color: '#B42318',
    fontSize: 14,
    lineHeight: 20,
  },
  button: {
    minHeight: 50,
    backgroundColor: '#0B3D91',
    borderRadius: 12,
    alignItems: 'center',
    justifyContent: 'center',
  },
  buttonDisabled: {
    opacity: 0.7,
  },
  buttonText: {
    color: '#FFFFFF',
    fontWeight: '700',
    fontSize: 16,
  },
});
