import React, { useState } from 'react';
import {
  ActivityIndicator,
  KeyboardAvoidingView,
  Platform,
  Pressable,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';
import { NativeStackScreenProps } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { useAuth } from '../context/AuthContext';
import { RootStackParamList } from '../navigation/types';
import { ApiError } from '../services/apiService';

type Props = NativeStackScreenProps<RootStackParamList, 'Home'>;

export default function HomeScreen({
  navigation,
  route,
}: Props): React.JSX.Element {
  const { login } = useAuth();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  async function handleLogin(): Promise<void> {
    const normalizedEmail = email.trim();

    if (!normalizedEmail || !password) {
      setErrorMessage('Podaj adres email i hasło.');
      return;
    }

    try {
      setIsLoading(true);
      setErrorMessage(null);
      await login({ email: normalizedEmail, password });
    } catch (error) {
      setErrorMessage(
        error instanceof ApiError && error.status === 401
          ? 'Nieprawidłowy email lub hasło.'
          : 'Nie udało się zalogować. Sprawdź połączenie i spróbuj ponownie.',
      );
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <ScreenLayout title="Logowanie">
      <KeyboardAvoidingView
        style={styles.container}
        behavior={Platform.OS === 'ios' ? 'padding' : undefined}
      >
        <View style={styles.card}>
          <Text style={styles.title}>Witaj w SoulMedic</Text>
          <Text style={styles.subtitle}>
            Zaloguj się, aby przejść do swojego panelu.
          </Text>

          {route.params?.registrationCompleted ? (
            <View style={styles.successBox}>
              <Text style={styles.successText}>
                Konto zostało utworzone. Możesz się teraz zalogować.
              </Text>
            </View>
          ) : null}

          <Text style={styles.label}>Email</Text>
          <TextInput
            style={styles.input}
            value={email}
            onChangeText={setEmail}
            placeholder="email@soulmedic.pl"
            keyboardType="email-address"
            autoCapitalize="none"
            autoCorrect={false}
            editable={!isLoading}
            returnKeyType="next"
          />

          <Text style={styles.label}>Hasło</Text>
          <TextInput
            style={styles.input}
            value={password}
            onChangeText={setPassword}
            placeholder="Hasło"
            secureTextEntry
            autoCapitalize="none"
            autoCorrect={false}
            editable={!isLoading}
            returnKeyType="done"
            onSubmitEditing={handleLogin}
          />

          {errorMessage ? (
            <View style={styles.errorBox}>
              <Text style={styles.errorText}>{errorMessage}</Text>
            </View>
          ) : null}

          <Pressable
            style={[styles.button, isLoading && styles.buttonDisabled]}
            onPress={handleLogin}
            disabled={isLoading}
          >
            {isLoading ? (
              <ActivityIndicator color="#FFFFFF" />
            ) : (
              <Text style={styles.buttonText}>Zaloguj</Text>
            )}
          </Pressable>

          <Pressable
            style={styles.registerButton}
            onPress={() => navigation.navigate('Register')}
            disabled={isLoading}
          >
            <Text style={styles.registerButtonText}>
              Nie masz konta? Zarejestruj się
            </Text>
          </Pressable>
        </View>
      </KeyboardAvoidingView>
    </ScreenLayout>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    padding: 20,
    justifyContent: 'center',
    backgroundColor: '#F4F6F9',
  },
  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 20,
    padding: 22,
    borderWidth: 1,
    borderColor: '#E3E6EA',
  },
  title: {
    fontSize: 26,
    fontWeight: '700',
    color: '#212529',
    textAlign: 'center',
    marginBottom: 10,
  },
  subtitle: {
    fontSize: 15,
    color: '#6C757D',
    textAlign: 'center',
    marginBottom: 28,
    lineHeight: 22,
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
  successBox: {
    backgroundColor: '#ECFDF3',
    borderRadius: 10,
    padding: 12,
    marginBottom: 18,
  },
  successText: {
    color: '#15803D',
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
  registerButton: {
    paddingVertical: 14,
    alignItems: 'center',
  },
  registerButtonText: {
    color: '#0B3D91',
    fontSize: 14,
    fontWeight: '700',
  },
});
