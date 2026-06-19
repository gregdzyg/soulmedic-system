import React from 'react';
import {
  Image,
  Pressable,
  StatusBar,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { useNavigation } from '@react-navigation/native';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';
import { SafeAreaView } from 'react-native-safe-area-context';

import logo from '../assets/images/logo.png';
import { useAuth } from '../context/AuthContext';
import { RootStackParamList } from '../navigation/types';

type Props = {
  title: string;
  children: React.ReactNode;
  showBackButton?: boolean;
  onBackPress?: () => void;
};

export default function ScreenLayout({
  title,
  children,
  showBackButton,
  onBackPress,
}: Props): React.JSX.Element {
  const navigation =
    useNavigation<NativeStackNavigationProp<RootStackParamList>>();
  const { currentUser, isAuthenticated, logout } = useAuth();

  const homeRoute:
    | 'Home'
    | 'PatientHome'
    | 'SpecialistHome' =
    currentUser?.role === 'Patient'
      ? 'PatientHome'
      : currentUser?.role === 'Specialist'
        ? 'SpecialistHome'
        : 'Home';

  function handleLogoPress(): void {
    navigation.reset({
      index: 0,
      routes: [{ name: homeRoute }],
    });
  }

  return (
    <SafeAreaView style={styles.container}>
      <StatusBar barStyle="dark-content" />

      <View style={styles.header}>
        <Pressable style={styles.leftSection} onPress={handleLogoPress}>
          <Image source={logo} style={styles.logoImage} />
          <Text style={styles.brandText}>SOULMEDIC</Text>
        </Pressable>

        <View style={styles.centerSection}>
          <Text style={styles.screenTitle} numberOfLines={1}>
            {title}
          </Text>
        </View>

        <View style={styles.rightSection}>
          {showBackButton ? (
            <Pressable onPress={onBackPress} style={styles.backButton}>
              <Text style={styles.backText}>←</Text>
            </Pressable>
          ) : null}

          {isAuthenticated ? (
            <Pressable style={styles.logoutButton} onPress={logout}>
              <Text style={styles.logoutText}>Wyloguj</Text>
            </Pressable>
          ) : null}
        </View>
      </View>

      <View style={styles.content}>{children}</View>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F4F6F9',
  },
  header: {
    height: 72,
    backgroundColor: '#FFFFFF',
    borderBottomWidth: 1,
    borderBottomColor: '#E3E6EA',
    flexDirection: 'row',
    alignItems: 'center',
    paddingHorizontal: 12,
  },
  leftSection: {
    flex: 1,
    flexDirection: 'row',
    alignItems: 'center',
  },
  centerSection: {
    flex: 1,
    alignItems: 'flex-end',
    justifyContent: 'center',
  },
  rightSection: {
    flex: 1,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'flex-end',
  },
  logoImage: {
    width: 24,
    height: 24,
    marginRight: 6,
    resizeMode: 'contain',
  },
  brandText: {
    fontSize: 14,
    fontWeight: '700',
    color: '#212529',
  },
  screenTitle: {
    fontSize: 16,
    fontWeight: '700',
    color: '#0B3D91',
  },
  content: {
    flex: 1,
  },
  backButton: {
    padding: 4,
    marginRight: 8,
  },
  backText: {
    fontSize: 22,
    color: '#0B3D91',
    fontWeight: '700',
  },
  logoutButton: {
    paddingVertical: 8,
    paddingHorizontal: 6,
  },
  logoutText: {
    fontSize: 13,
    color: '#0B3D91',
    fontWeight: '700',
  },
});
