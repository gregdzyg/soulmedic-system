import React from 'react';
import { StyleSheet, Text, View } from 'react-native';
import { useNavigation } from '@react-navigation/native';
import ScreenLayout from '../components/ScreenLayout';

export default function SpecialistHomeScreen(): React.JSX.Element {
    const navigation = useNavigation();
    return (
        <ScreenLayout title="Panel specjalisty" showBackButton
            onBackPress={() => navigation.goBack()}>
            <View style={styles.container}>
                <Text style={styles.text}>Specialist Home Screen</Text>
            </View>
        </ScreenLayout>
    );
}

const styles = StyleSheet.create({
    container: {
        flex: 1,
        justifyContent: 'center',
        alignItems: 'center',
        backgroundColor: '#F4F6F9',
    },
    text: {
        fontSize: 16,
        fontWeight: '600',
        color: '#212529',
    },
});