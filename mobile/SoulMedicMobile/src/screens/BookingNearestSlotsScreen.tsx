import React, { useEffect, useState } from 'react';
import {
    ActivityIndicator,
    FlatList,
    Image,
    Pressable,
    StyleSheet,
    Text,
    View,
} from 'react-native';
import { NativeStackScreenProps } from '@react-navigation/native-stack';

import ScreenLayout from '../components/ScreenLayout';
import { RootStackParamList } from '../navigation/types';
import { API_HOST_URL } from '../services/apiService';
import { availabilitySlotsService } from '../services/availabilitySlotService';
import { NearestAvailableSlot } from '../types/availabilitySlot';

type Props = NativeStackScreenProps<RootStackParamList, 'BookingNearestSlots'>;

export default function BookingNearestSlotsScreen({ navigation }: Props) {
    const [slots, setSlots] = useState<NearestAvailableSlot[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        loadSlots();
    }, []);

    const loadSlots = async () => {
        try {
            const data = await availabilitySlotsService.getNearestAvailableSlots();
            setSlots(data);
        } catch (error) {
            console.log('Error loading nearest slots:', error);
        } finally {
            setLoading(false);
        }
    };

    const formatDate = (dateString: string) =>
        new Date(dateString).toLocaleDateString('pl-PL', {
            weekday: 'long',
            day: 'numeric',
            month: 'long',
        });

    const formatTime = (dateString: string) =>
        new Date(dateString).toLocaleTimeString('pl-PL', {
            hour: '2-digit',
            minute: '2-digit',
        });

    return (
        <ScreenLayout
            title="Najbliższe terminy"
            showBackButton
            onBackPress={() => navigation.goBack()}
        >
            {loading ? (
                <View style={styles.center}>
                    <ActivityIndicator size="large" />
                    <Text style={styles.loadingText}>Ładowanie terminów...</Text>
                </View>
            ) : (
                <FlatList
                    data={slots}
                    keyExtractor={item =>
                        `${item.availabilitySlotId}-${item.specialistServiceId}`
                    }
                    contentContainerStyle={styles.list}
                    renderItem={({ item }) => (
                        <View style={styles.card}>
                            <View style={styles.row}>
                                {item.profilePictureUrl ? (
                                    <Image
                                        source={{
                                            uri: `${API_HOST_URL}${item.profilePictureUrl}`,
                                        }}
                                        style={styles.avatar}
                                    />
                                ) : (
                                    <View style={styles.avatarPlaceholder}>
                                        <Text style={styles.avatarText}>
                                            {item.specialistFullName.charAt(0)}
                                        </Text>
                                    </View>
                                )}

                                <View style={styles.info}>
                                    <Text style={styles.date}>
                                        {formatDate(item.startTime)}
                                    </Text>
                                    <Text style={styles.time}>
                                        {formatTime(item.startTime)} - {formatTime(item.endTime)}
                                    </Text>
                                    <Text style={styles.name}>
                                        {item.specialistFullName}
                                    </Text>
                                    <Text style={styles.specialization}>
                                        {item.specializationName}
                                    </Text>
                                </View>
                            </View>

                            <Text style={styles.serviceName}>{item.serviceName}</Text>

                            <View style={styles.detailsRow}>
                                <View style={styles.detailBox}>
                                    <Text style={styles.detailLabel}>Cena</Text>
                                    <Text style={styles.detailValue}>{item.price} zł</Text>
                                </View>

                                <View style={styles.detailBox}>
                                    <Text style={styles.detailLabel}>Czas</Text>
                                    <Text style={styles.detailValue}>
                                        {item.durationMinutes} min
                                    </Text>
                                </View>
                            </View>

                            <Pressable
                                style={styles.button}
                                onPress={() =>
                                    navigation.navigate('BookingSummary', {
                                        specialistServiceId: item.specialistServiceId,
                                        specialistFullName: item.specialistFullName,
                                        serviceName: item.serviceName,
                                        price: item.price,
                                        durationMinutes: item.durationMinutes,
                                        availabilitySlotId: item.availabilitySlotId,
                                        startTime: item.startTime,
                                        endTime: item.endTime,
                                    })
                                }
                            >
                                <Text style={styles.buttonText}>Wybierz termin</Text>
                            </Pressable>
                        </View>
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
    card: {
        backgroundColor: '#FFFFFF',
        borderRadius: 18,
        padding: 16,
        borderWidth: 1,
        borderColor: '#E5E7EB',
    },
    row: {
        flexDirection: 'row',
        alignItems: 'center',
        marginBottom: 14,
    },
    avatar: {
        width: 58,
        height: 58,
        borderRadius: 29,
        marginRight: 14,
    },
    avatarPlaceholder: {
        width: 58,
        height: 58,
        borderRadius: 29,
        marginRight: 14,
        backgroundColor: '#DDE7F7',
        alignItems: 'center',
        justifyContent: 'center',
    },
    avatarText: {
        fontSize: 22,
        fontWeight: '800',
        color: '#2563EB',
    },
    info: {
        flex: 1,
    },
    date: {
        fontSize: 15,
        fontWeight: '700',
        color: '#111827',
        textTransform: 'capitalize',
    },
    time: {
        fontSize: 18,
        fontWeight: '800',
        color: '#2563EB',
        marginTop: 4,
    },
    name: {
        fontSize: 15,
        fontWeight: '800',
        color: '#111827',
        marginTop: 8,
    },
    specialization: {
        fontSize: 14,
        color: '#6B7280',
        marginTop: 3,
    },
    serviceName: {
        fontSize: 16,
        fontWeight: '800',
        color: '#111827',
        marginBottom: 12,
    },
    detailsRow: {
        flexDirection: 'row',
        gap: 10,
        marginBottom: 14,
    },
    detailBox: {
        flex: 1,
        backgroundColor: '#F3F4F6',
        borderRadius: 14,
        padding: 12,
    },
    detailLabel: {
        fontSize: 13,
        color: '#6B7280',
        marginBottom: 4,
    },
    detailValue: {
        fontSize: 16,
        fontWeight: '800',
        color: '#111827',
    },
    button: {
        backgroundColor: '#2563EB',
        borderRadius: 14,
        paddingVertical: 13,
        alignItems: 'center',
    },
    buttonText: {
        color: '#FFFFFF',
        fontSize: 15,
        fontWeight: '800',
    },
    emptyText: {
        textAlign: 'center',
        marginTop: 24,
        color: '#6B7280',
        fontSize: 15,
    },
});
