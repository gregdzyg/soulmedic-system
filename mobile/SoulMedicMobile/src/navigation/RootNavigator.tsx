import React from 'react';
import { createNativeStackNavigator } from '@react-navigation/native-stack';
import BookingStartScreen from '../screens/BookingStartScreen';
import type { RootStackParamList } from './types';
import HomeScreen from '../screens/HomeScreen';
import PatientHomeScreen from '../screens/PatientHomeScreen';
import SpecialistHomeScreen from '../screens/SpecialistHomeScreen';
import SpecialistsListScreen from '../screens/SpecialistsListScreen';
import SpecialistDetailsScreen from '../screens/SpecialistDetailsScreen';
import BookingSpecializationScreen from '../screens/BookingSpecializationScreen';
import BookingServicesScreen from '../screens/BookingServicesScreen';
import BookingServiceOffersScreen from '../screens/BookingServiceOffersScreen';
import BookingAvailableSlotsScreen from '../screens/BookingAvailableSlotsScreen';
import BookingSummaryScreen from '../screens/BookingSummaryScreen';
import BookingSuccessScreen from '../screens/BookingSuccessScreen';


const Stack = createNativeStackNavigator<RootStackParamList>();

export default function RootNavigator(): React.JSX.Element {
  return (
    <Stack.Navigator screenOptions={{ headerShown: false }}>
      <Stack.Screen
        name="Home"
        component={HomeScreen}
      />

      <Stack.Screen
        name="PatientHome"
        component={PatientHomeScreen}
      />

      <Stack.Screen
        name="SpecialistHome"
        component={SpecialistHomeScreen}
      />

      <Stack.Screen
        name="SpecialistsList"
        component={SpecialistsListScreen}
      />

      <Stack.Screen
        name="SpecialistDetails"
        component={SpecialistDetailsScreen}
      />

      <Stack.Screen
        name="BookingStart"
        component={BookingStartScreen}
      />

      <Stack.Screen
        name="BookingSpecialization"
        component={BookingSpecializationScreen}
      />

      <Stack.Screen
        name="BookingServices"
        component={BookingServicesScreen}
      />

      <Stack.Screen
        name="BookingServiceOffers"
        component={BookingServiceOffersScreen}
      />

      <Stack.Screen
        name="BookingAvailableSlots"
        component={BookingAvailableSlotsScreen}
      />

      <Stack.Screen
        name="BookingSummary"
        component={BookingSummaryScreen}
      />

      <Stack.Screen
        name="BookingSuccess"
        component={BookingSuccessScreen}
      />
    </Stack.Navigator>
  );
}