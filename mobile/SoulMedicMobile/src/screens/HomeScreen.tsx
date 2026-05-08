import React from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import ScreenLayout from '../components/ScreenLayout';
import { useNavigation } from '@react-navigation/native';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';

import { RootStackParamList } from '../navigation/types';
type HomeScreenNavigationProp =
  NativeStackNavigationProp<RootStackParamList>;

export default function HomeScreen(): React.JSX.Element {
  const navigation = useNavigation<HomeScreenNavigationProp>();

  return (
    <ScreenLayout title="SoulMedic">
      <View style={styles.container}>
        <Text style={styles.title}>Witaj w SoulMedic</Text>
        <Text style={styles.subtitle}>
          Wybierz, w jaki sposób chcesz korzystać z aplikacji.
        </Text>

        <Pressable style={styles.button} onPress={() => navigation.navigate('PatientHome')}>
          <Text style={styles.buttonText}>Jestem pacjentem</Text>
        </Pressable>

        <Pressable style={styles.secondaryButton} onPress={() => navigation.navigate('SpecialistHome')}>
          <Text style={styles.secondaryButtonText}>Jestem specjalistą</Text>
        </Pressable>
      </View>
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
    marginBottom: 32,
    lineHeight: 22,
  },
  button: {
    backgroundColor: '#0B3D91',
    borderRadius: 12,
    paddingVertical: 14,
    alignItems: 'center',
    marginBottom: 12,
  },
  buttonText: {
    color: '#FFFFFF',
    fontWeight: '700',
    fontSize: 16,
  },
  secondaryButton: {
    borderColor: '#0B3D91',
    borderWidth: 1,
    borderRadius: 12,
    paddingVertical: 14,
    alignItems: 'center',
  },
  secondaryButtonText: {
    color: '#0B3D91',
    fontWeight: '700',
    fontSize: 16,
  },
});