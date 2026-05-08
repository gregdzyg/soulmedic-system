import React from 'react';
import {
  View,
  Text,
  StyleSheet,
  StatusBar,
  Image,
  Pressable,
} from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { useNavigation } from '@react-navigation/native';
import logo from '../assets/images/logo.png';

type Props = {
  title: string;
  children: React.ReactNode;
  showBackButton?: boolean;
  onBackPress?: () => void;
};

export default function ScreenLayout({ title, children, showBackButton, onBackPress }: Props): React.JSX.Element {
  const navigation = useNavigation();
  return (
    <SafeAreaView style={styles.container}>
      <StatusBar barStyle="dark-content" />

      <View style={styles.header}>
        <View style={styles.leftSection}>
          <Pressable
            style={styles.leftSection}
            onPress={() =>
              navigation.reset({
                index: 0,
                routes: [{ name: 'Home' as never }],
              })
            }
          >
            <Image source={logo} style={styles.logoImage} />
            <Text style={styles.brandText}>SOULMEDIC</Text>
          </Pressable>
        </View>

        <View style={styles.centerSection}>
          <Text style={styles.screenTitle} numberOfLines={1}>
            {title}
          </Text>
        </View>

        <View style={styles.rightSection}>
          {showBackButton ? (
            <Pressable
              onPress={onBackPress}
              style={styles.backButton}
            >
              <Text style={styles.menuIcon}>←</Text>
            </Pressable>
          ) : null}

          <Pressable>
            <Text style={styles.menuIcon}>☰</Text>
          </Pressable>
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
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'flex-end',
    gap: 14,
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
  menuIcon: {
    fontSize: 22,
    color: '#0B3D91',
    fontWeight: '600',
  },
  content: {
    flex: 1,
  },

  backButton: {
    padding: 4,
    marginRight: 14,
  },

  backText: {
    fontSize: 22,
    color: '#0B3D91',
    fontWeight: '700',
  },
});