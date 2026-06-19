import React from 'react';
import { createNativeStackNavigator } from '@react-navigation/native-stack';
import BookingStartScreen from '../screens/BookingStartScreen';
import type { RootStackParamList } from './types';
import HomeScreen from '../screens/HomeScreen';
import RegisterScreen from '../screens/RegisterScreen';
import PatientHomeScreen from '../screens/PatientHomeScreen';
import SpecialistHomeScreen from '../screens/SpecialistHomeScreen';
import MyAppointmentsScreen from '../screens/MyAppointmentsScreen';
import ContactScreen from '../screens/ContactScreen';
import AddAvailabilitySlotScreen from '../screens/AddAvailabilitySlotScreen';
import SpecialistAvailabilityScreen from '../screens/SpecialistAvailabilityScreen';
import SpecialistsListScreen from '../screens/SpecialistsListScreen';
import SpecialistDetailsScreen from '../screens/SpecialistDetailsScreen';
import BookingSpecializationScreen from '../screens/BookingSpecializationScreen';
import BookingServicesScreen from '../screens/BookingServicesScreen';
import BookingServiceOffersScreen from '../screens/BookingServiceOffersScreen';
import BookingSpecialistOffersScreen from '../screens/BookingSpecialistOffersScreen';
import BookingAvailableSlotsScreen from '../screens/BookingAvailableSlotsScreen';
import BookingNearestSlotsScreen from '../screens/BookingNearestSlotsScreen';
import BookingSummaryScreen from '../screens/BookingSummaryScreen';
import BookingSuccessScreen from '../screens/BookingSuccessScreen';
import { useAuth } from '../context/AuthContext';


const Stack = createNativeStackNavigator<RootStackParamList>();

export default function RootNavigator(): React.JSX.Element {
  const { currentUser, isAuthenticated } = useAuth();

  if (!isAuthenticated || !currentUser) {
    return (
      <Stack.Navigator screenOptions={{ headerShown: false }}>
        <Stack.Screen name="Home" component={HomeScreen} />
        <Stack.Screen name="Register" component={RegisterScreen} />
      </Stack.Navigator>
    );
  }

  if (currentUser.role === 'Specialist') {
    return (
      <Stack.Navigator
        key="specialist"
        initialRouteName="SpecialistHome"
        screenOptions={{ headerShown: false }}
      >
        <Stack.Screen name="SpecialistHome" component={SpecialistHomeScreen} />
        <Stack.Screen
          name="AddAvailabilitySlot"
          component={AddAvailabilitySlotScreen}
        />
        <Stack.Screen
          name="SpecialistAvailability"
          component={SpecialistAvailabilityScreen}
        />
        <Stack.Screen name="Contact" component={ContactScreen} />
      </Stack.Navigator>
    );
  }

  return (
    <Stack.Navigator
      key="patient"
      initialRouteName="PatientHome"
      screenOptions={{ headerShown: false }}
    >
      <Stack.Screen
        name="PatientHome"
        component={PatientHomeScreen}
      />

      <Stack.Screen
        name="MyAppointments"
        component={MyAppointmentsScreen}
      />

      <Stack.Screen
        name="Contact"
        component={ContactScreen}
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
        name="BookingSpecialistOffers"
        component={BookingSpecialistOffersScreen}
      />

      <Stack.Screen
        name="BookingNearestSlots"
        component={BookingNearestSlotsScreen}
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
