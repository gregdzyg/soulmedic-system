import React from 'react';
import {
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

type BookingStartNavigationProp =
  NativeStackNavigationProp<RootStackParamList>;

export default function BookingStartScreen(): React.JSX.Element {
  const navigation = useNavigation<BookingStartNavigationProp>();

  return (
    <ScreenLayout
      title="Umów wizytę"
      showBackButton
      onBackPress={() => navigation.goBack()}
    >
      <ScrollView contentContainerStyle={styles.container}>
        <View style={styles.header}>
          <Text style={styles.title}>Jak chcesz rozpocząć?</Text>
          <Text style={styles.subtitle}>
            Wybierz sposób znalezienia odpowiedniej konsultacji.
          </Text>
        </View>

        <BookingOptionCard
          title="Według specjalizacji"
          description="Wybierz psychologa, psychiatrę lub psychoterapeutę."
          badge="Najczęściej wybierane"
          primary
          onPress={() => navigation.navigate('BookingSpecialization')}
        />

        <BookingOptionCard
          title="Według usługi"
          description="Znajdź konsultację, terapię, diagnozę lub kontrolę."
          badge="Usługi i ceny"
          onPress={() => navigation.navigate('BookingServices')}
        />

        <BookingOptionCard
          title="Najbliższe terminy"
          description="Zobacz pierwsze dostępne wizyty u specjalistów."
          badge="Szybka rezerwacja"
          onPress={() => navigation.navigate('SpecialistsList', { bookingMode: true })}
        />

        <View style={styles.infoBox}>
          <Text style={styles.infoTitle}>Nie wiesz, co wybrać?</Text>
          <Text style={styles.infoText}>
            Zacznij od specjalizacji. Na kolejnym ekranie zobaczysz profile
            specjalistów i szczegóły konsultacji.
          </Text>
        </View>
      </ScrollView>
    </ScreenLayout>
  );
}

type BookingOptionCardProps = {
  title: string;
  description: string;
  badge: string;
  primary?: boolean;
  onPress: () => void;
};

function BookingOptionCard({
  title,
  description,
  badge,
  primary = false,
  onPress,
}: BookingOptionCardProps): React.JSX.Element {
  return (
    <Pressable
      style={[styles.optionCard, primary && styles.optionCardPrimary]}
      onPress={onPress}
    >
      <View style={[styles.badge, primary && styles.badgePrimary]}>
        <Text style={[styles.badgeText, primary && styles.badgeTextPrimary]}>
          {badge}
        </Text>
      </View>

      <Text style={[styles.optionTitle, primary && styles.optionTitlePrimary]}>
        {title}
      </Text>

      <Text
        style={[
          styles.optionDescription,
          primary && styles.optionDescriptionPrimary,
        ]}
      >
        {description}
      </Text>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  container: {
    padding: 16,
    backgroundColor: '#F4F6F9',
  },

  header: {
    marginBottom: 18,
  },

  title: {
    fontSize: 26,
    fontWeight: '800',
    color: '#212529',
    marginBottom: 8,
  },

  subtitle: {
    fontSize: 16,
    color: '#6C757D',
    lineHeight: 23,
  },

  optionCard: {
    backgroundColor: '#FFFFFF',
    borderRadius: 18,
    padding: 18,
    borderWidth: 1,
    borderColor: '#E3E6EA',
    marginBottom: 14,
  },

  optionCardPrimary: {
    backgroundColor: '#0B3D91',
    borderColor: '#0B3D91',
  },

  badge: {
    alignSelf: 'flex-start',
    backgroundColor: '#EEF2F7',
    borderRadius: 999,
    paddingVertical: 5,
    paddingHorizontal: 10,
    marginBottom: 12,
  },

  badgePrimary: {
    backgroundColor: '#FFFFFF',
  },

  badgeText: {
    color: '#495057',
    fontSize: 12,
    fontWeight: '700',
  },

  badgeTextPrimary: {
    color: '#0B3D91',
  },

  optionTitle: {
    fontSize: 18,
    fontWeight: '800',
    color: '#212529',
    marginBottom: 6,
  },

  optionTitlePrimary: {
    color: '#FFFFFF',
  },

  optionDescription: {
    fontSize: 15,
    color: '#6C757D',
    lineHeight: 22,
  },

  optionDescriptionPrimary: {
    color: '#DDE8FF',
  },

  infoBox: {
    marginTop: 10,
    backgroundColor: '#E8F0FF',
    borderRadius: 16,
    padding: 16,
  },

  infoTitle: {
    fontSize: 15,
    fontWeight: '800',
    color: '#0B3D91',
    marginBottom: 6,
  },

  infoText: {
    fontSize: 14,
    color: '#495057',
    lineHeight: 20,
  },
});