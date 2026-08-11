import { useNavigation } from '@react-navigation/native';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';
import { FlatList, Text, Pressable, View, StyleSheet } from 'react-native';
import ScreenLayout from '../components/ScreenLayout.tsx';
import { SpecialistListItem } from '../types/specialist';
import React, { useEffect, useState } from 'react';
import type { RootStackParamList } from '../navigation/types';
import { specialistsService } from '../services/specialistsService.ts';
import { Image } from 'react-native';
import { RouteProp, useRoute } from '@react-navigation/native';
import { API_HOST_URL } from '../services/apiService.ts';

type SpecialistsListRouteProp = RouteProp<RootStackParamList, 'SpecialistsList'>;

export default function SpecialistsListScreen(): React.JSX.Element {
  const navigation = useNavigation<NativeStackNavigationProp<RootStackParamList>>();
  const route = useRoute<SpecialistsListRouteProp>();
  const specialization = route.params?.specialization;
  const bookingMode = route.params?.bookingMode;
  const [specialists, setSpecialists] = useState<SpecialistListItem[]>([]);

  const filteredSpecialists = specialization
    ? specialists.filter(
      specialist =>
        specialist.specialization === specialization
    )
    : specialists;

  useEffect(() => {
    loadSpecialists();
  }, []);

  async function loadSpecialists() {
    const data = await specialistsService.getAll();
    setSpecialists(data);
  }

  function handleSpecialistPress(id: number) {
    if (bookingMode) {
      navigation.navigate('SpecialistDetails', {
        specialistId: id,
        bookingMode: true,
      });
    } else {
      navigation.navigate('SpecialistDetails', {
        specialistId: id,
      });
    }
  }

  return (
    <ScreenLayout title="Specjaliści" showBackButton
      onBackPress={() => navigation.goBack()}>

      <FlatList
        contentContainerStyle={styles.list}
        data={filteredSpecialists}
        keyExtractor={(item) => item.id.toString()}
        renderItem={({ item }) => (
          <Pressable style={styles.card} onPress={() => handleSpecialistPress(item.id)}>
            <View style={styles.cardContent}>
              <Image
                source={{
                  uri: `${API_HOST_URL}${item.profilePictureUrl}`,
                }}
                style={styles.avatar}
              />

              <View style={styles.infoContainer}>
                <Text style={styles.name}>{item.fullName}</Text>
                <Text style={styles.specialization}>{item.specialization}</Text>
                {item.shortBio ? (
                  <Text style={styles.shortBio}>{item.shortBio}</Text>
                ) : null
                }

                <Pressable style={styles.button} onPress={() =>
                  handleSpecialistPress(item.id)
                }>
                  <Text style={styles.buttonText}>Zobacz profil</Text>
                </Pressable>
              </View>
            </View>
          </Pressable>
        )}
      />
    </ScreenLayout>
  );
}

const styles = StyleSheet.create({
  list: {
    padding: 16,
    backgroundColor: '#F4F6F9',
  },
  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 16,
    marginBottom: 14,
    borderWidth: 1,
    borderColor: '#E3E6EA',
  },
  cardContent: {
    flexDirection: 'row',
    alignItems: 'center',
  },
  avatar: {
    width: 64,
    height: 64,
    borderRadius: 32,
    backgroundColor: '#D9DCDF',
    marginRight: 14,
  },
  infoContainer: {
    flex: 1,
    justifyContent: 'center',
  },
  name: {
    fontSize: 17,
    fontWeight: '700',
    color: '#212529',
    marginBottom: 4,
  },
  specialization: {
    fontSize: 14,
    color: '#6C757D',
    marginBottom: 10,
  },
  button: {
    alignSelf: 'flex-start',
    borderColor: '#0B3D91',
    borderWidth: 1,
    borderRadius: 8,
    paddingHorizontal: 12,
    paddingVertical: 6,
  },
  buttonText: {
    color: '#0B3D91',
    fontWeight: '600',
    fontSize: 14,
  },
  shortBio: {
    fontSize: 13,
    color: '#6C757D',
    marginBottom: 10,
    lineHeight: 18,
  },
});
