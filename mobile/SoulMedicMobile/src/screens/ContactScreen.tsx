import React from 'react';
import { ScrollView, StyleSheet, Text, View } from 'react-native';
import { useNavigation } from '@react-navigation/native';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { RootStackParamList } from '../navigation/types';

type ContactNavigationProp = NativeStackNavigationProp<RootStackParamList>;

export default function ContactScreen(): React.JSX.Element {
  const navigation = useNavigation<ContactNavigationProp>();

  return (
    <ScreenLayout
      title="Kontakt"
      showBackButton
      onBackPress={() => navigation.goBack()}
    >
      <ScrollView contentContainerStyle={styles.container}>
        <View style={styles.card}>
          <Text style={styles.title}>SoulMedic</Text>
          <Text style={styles.description}>
            Skontaktuj się z recepcją kliniki, aby uzyskać pomoc w sprawie
            wizyty, płatności lub wyboru specjalisty.
          </Text>
        </View>

        <View style={styles.card}>
          <InfoRow label="Telefon" value="+48 22 123 45 67" />
          <InfoRow label="Email" value="kontakt@soulmedic.pl" />
          <InfoRow
            label="Adres"
            value="ul. Spokojna 12, 00-001 Warszawa"
          />
        </View>

        <View style={styles.warningCard}>
          <Text style={styles.warningTitle}>Nagłe sytuacje</Text>
          <Text style={styles.warningText}>
            W przypadku bezpośredniego zagrożenia życia lub zdrowia zadzwoń pod
            numer alarmowy 112 albo zgłoś się do najbliższego SOR.
          </Text>
        </View>
      </ScrollView>
    </ScreenLayout>
  );
}

type InfoRowProps = {
  label: string;
  value: string;
};

function InfoRow({ label, value }: InfoRowProps): React.JSX.Element {
  return (
    <View style={styles.infoRow}>
      <Text style={styles.label}>{label}</Text>
      <Text style={styles.value}>{value}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    padding: 16,
    backgroundColor: '#F4F6F9',
  },

  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 18,
    borderWidth: 1,
    borderColor: '#E3E6EA',
    marginBottom: 14,
  },

  title: {
    fontSize: 22,
    fontWeight: '800',
    color: '#212529',
    marginBottom: 8,
  },

  description: {
    fontSize: 15,
    color: '#6C757D',
    lineHeight: 22,
  },

  infoRow: {
    marginBottom: 16,
  },

  label: {
    fontSize: 13,
    color: '#6C757D',
    marginBottom: 4,
  },

  value: {
    fontSize: 16,
    fontWeight: '700',
    color: '#212529',
    lineHeight: 22,
  },

  warningCard: {
    backgroundColor: '#FFF4E6',
    borderRadius: 16,
    padding: 18,
    borderWidth: 1,
    borderColor: '#FFD8A8',
  },

  warningTitle: {
    fontSize: 16,
    fontWeight: '800',
    color: '#B35C00',
    marginBottom: 8,
  },

  warningText: {
    fontSize: 14,
    color: '#7A3E00',
    lineHeight: 21,
  },
});
