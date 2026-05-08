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

type BookingSpecializationNavigationProp =
  NativeStackNavigationProp<RootStackParamList>;

export default function BookingSpecializationScreen(): React.JSX.Element {
  const navigation = useNavigation<BookingSpecializationNavigationProp>();

  return (
    <ScreenLayout
      title="Wybierz specjalizację"
      showBackButton
      onBackPress={() => navigation.goBack()}
    >
      <ScrollView contentContainerStyle={styles.container}>
        <View style={styles.header}>
          <Text style={styles.title}>Jakiej pomocy potrzebujesz?</Text>
          <Text style={styles.subtitle}>
            Wybierz obszar konsultacji, a pokażemy Ci odpowiednich specjalistów.
          </Text>
        </View>

        <SpecializationCard
          title="Psycholog"
          description="Wsparcie emocjonalne, stres, lęk, trudności życiowe i kryzysy."
          onPress={() =>
            navigation.navigate('SpecialistsList', {
              specialization: 'Psycholog',
              bookingMode: true,
            })
          }
        />

        <SpecializationCard
          title="Psychiatra"
          description="Diagnoza lekarska, leczenie farmakologiczne i kontrola terapii."
          onPress={() =>
            navigation.navigate('SpecialistsList', {
              specialization: 'Psychiatra',
              bookingMode: true,
            })
          }
        />

        <SpecializationCard
          title="Psychoterapeuta"
          description="Regularna terapia indywidualna, praca długoterminowa i wsparcie w procesie zmiany."
          onPress={() =>
            navigation.navigate('SpecialistsList', {
              specialization: 'Psychoterapeuta',
              bookingMode: true,
            })
          }
        />
      </ScrollView>
    </ScreenLayout>
  );
}

type SpecializationCardProps = {
  title: string;
  description: string;
  onPress: () => void;
};

function SpecializationCard({
  title,
  description,
  onPress,
}: SpecializationCardProps): React.JSX.Element {
  return (
    <Pressable style={styles.card} onPress={onPress}>
      <View>
        <Text style={styles.cardTitle}>{title}</Text>
        <Text style={styles.cardDescription}>{description}</Text>
      </View>

      <Text style={styles.arrow}>›</Text>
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

  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 18,
    padding: 18,
    borderWidth: 1,
    borderColor: '#E3E6EA',
    marginBottom: 14,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
  },

  cardTitle: {
    fontSize: 18,
    fontWeight: '800',
    color: '#212529',
    marginBottom: 6,
  },

  cardDescription: {
    fontSize: 15,
    color: '#6C757D',
    lineHeight: 22,
    maxWidth: 290,
  },

  arrow: {
    fontSize: 32,
    color: '#0B3D91',
    fontWeight: '400',
    marginLeft: 12,
  },
});