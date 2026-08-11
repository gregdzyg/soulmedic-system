import React, { useEffect, useState } from 'react';
import {
    ActivityIndicator,
    FlatList,
    Pressable,
    StyleSheet,
    Text,
    View,
} from 'react-native';
import { NativeStackScreenProps } from '@react-navigation/native-stack';

import { RootStackParamList } from '../navigation/types';
import ScreenLayout from '../components/ScreenLayout';

import { AvailableSlot } from '../types/availabilitySlot';
import { availabilitySlotsService } from '../services/availabilitySlotService';

type Props = NativeStackScreenProps<
    RootStackParamList,
    'BookingAvailableSlots'
>;

export default function BookingAvailableSlotsScreen({
    route,
    navigation,
}: Props) {
    const {
        specialistServiceId,
        specialistFullName,
        serviceName,
        price,
        durationMinutes,
    } = route.params;

    const [slots, setSlots] = useState<AvailableSlot[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        async function loadSlots() {
            try {
                const data =
                    await availabilitySlotsService.getAvailableSlotsBySpecialistService(
                        specialistServiceId,
                    );

                setSlots(data);
            } catch (error) {
                console.log('Error loading available slots:', error);
            } finally {
                setLoading(false);
            }
        }

        loadSlots();
    }, [specialistServiceId]);

    const formatDate = (dateString: string) => {
        return new Date(dateString).toLocaleDateString('pl-PL', {
            weekday: 'long',
            day: 'numeric',
            month: 'long',
        });
    };

    const formatTime = (dateString: string) => {
        return new Date(dateString).toLocaleTimeString('pl-PL', {
            hour: '2-digit',
            minute: '2-digit',
        });
    };

    return (
        <ScreenLayout
            title="Wybierz termin"
            showBackButton
            onBackPress={() => navigation.goBack()}
        >
            <View style={styles.offerCard}>
                <Text style={styles.specialistName}>
                    {specialistFullName}
                </Text>

                <Text style={styles.serviceName}>
                    {serviceName}
                </Text>

                <View style={styles.offerDetails}>
                    <Text style={styles.offerDetail}>
                        💰 {price} zł
                    </Text>

                    <Text style={styles.offerDetail}>
                        ⏱ {durationMinutes} min
                    </Text>
                </View>
            </View>

            {loading ? (
                <View style={styles.center}>
                    <ActivityIndicator size="large" />
                    <Text style={styles.loadingText}>
                        Ładowanie terminów...
                    </Text>
                </View>
            ) : (
                <FlatList
                    data={slots}
                    keyExtractor={item =>
                        item.availabilitySlotId.toString()
                    }
                    contentContainerStyle={styles.list}
                    renderItem={({ item }) => (
                        <Pressable style={styles.slotCard} onPress={() =>
                            navigation.navigate('BookingSummary', {
                                specialistServiceId,
                                specialistFullName,
                                serviceName,
                                price,
                                durationMinutes,

                                availabilitySlotId: item.availabilitySlotId,
                                startTime: item.startTime,
                                endTime: item.endTime,
                            })
                        }>
                            <Text style={styles.date}>
                                {formatDate(item.startTime)}
                            </Text>

                            <Text style={styles.time}>
                                {formatTime(item.startTime)} -{' '}
                                {formatTime(item.endTime)}
                            </Text>

                            <Text style={styles.chooseText}>
                                Wybierz termin
                            </Text>
                        </Pressable>
                    )}
                    ListEmptyComponent={
                        <Text style={styles.emptyText}>
                            Brak dostępnych terminów.
                        </Text>
                    }
                />
            )}
        </ScreenLayout>
    );
}

const styles = StyleSheet.create({
    offerCard: {
        backgroundColor: '#FFFFFF',
        borderRadius: 18,
        padding: 16,
        marginBottom: 18,
        borderWidth: 1,
        borderColor: '#E5E7EB',
    },
    specialistName: {
        fontSize: 18,
        fontWeight: '800',
        color: '#111827',
    },
    serviceName: {
        fontSize: 15,
        color: '#6B7280',
        marginTop: 4,
    },
    offerDetails: {
        flexDirection: 'row',
        gap: 16,
        marginTop: 12,
    },
    offerDetail: {
        fontSize: 14,
        color: '#374151',
        fontWeight: '600',
    },
    center: {
        flex: 1,
        alignItems: 'center',
        justifyContent: 'center',
        paddingTop: 40,
    },
    loadingText: {
        marginTop: 12,
        color: '#6B7280',
    },
    list: {
        gap: 14,
        paddingBottom: 24,
    },
    slotCard: {
        backgroundColor: '#FFFFFF',
        borderRadius: 18,
        padding: 18,
        borderWidth: 1,
        borderColor: '#E5E7EB',
    },
    date: {
        fontSize: 16,
        fontWeight: '700',
        color: '#111827',
        textTransform: 'capitalize',
    },
    time: {
        fontSize: 18,
        fontWeight: '800',
        color: '#2563EB',
        marginTop: 6,
    },
    chooseText: {
        marginTop: 12,
        fontSize: 14,
        fontWeight: '700',
        color: '#059669',
    },
    emptyText: {
        textAlign: 'center',
        marginTop: 24,
        color: '#6B7280',
        fontSize: 15,
    },
});
