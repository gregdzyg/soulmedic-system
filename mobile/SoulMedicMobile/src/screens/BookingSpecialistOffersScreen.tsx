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
import { specialistServicesService } from '../services/specialistServicesService';
import { SpecialistServiceOffer } from '../types/specialistService';

type Props = NativeStackScreenProps<
    RootStackParamList,
    'BookingSpecialistOffers'
>;

export default function BookingSpecialistOffersScreen({
    route,
    navigation,
}: Props) {
    const { specialistId, specialistFullName } = route.params;

    const [offers, setOffers] = useState<SpecialistServiceOffer[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        async function loadOffers() {
            try {
                const data = await specialistServicesService.getOffersBySpecialist(specialistId);
                setOffers(data);
            } catch (error) {
                console.log('Error loading specialist offers:', error);
            } finally {
                setLoading(false);
            }
        }

        loadOffers();
    }, [specialistId]);

    const title = specialistFullName ?? offers[0]?.specialistFullName ?? 'Specjalista';

    return (
        <ScreenLayout title="Wybierz usługę" showBackButton onBackPress={() => navigation.goBack()}>
            <Text style={styles.subtitle}>{title}</Text>

            {loading ? (
                <View style={styles.center}>
                    <ActivityIndicator size="large" />
                    <Text style={styles.loadingText}>Ładowanie usług...</Text>
                </View>
            ) : (
                <FlatList
                    data={offers}
                    keyExtractor={item => item.specialistServiceId.toString()}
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
                                    <Text style={styles.name}>{item.serviceName}</Text>
                                    <Text style={styles.specialization}>
                                        {item.specializationName}
                                    </Text>
                                    {item.specialistBio ? (
                                        <Text style={styles.bio}>
                                            {item.specialistBio}
                                        </Text>
                                    ) : null}
                                </View>
                            </View>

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
                                    navigation.navigate('BookingAvailableSlots', {
                                        specialistServiceId: item.specialistServiceId,
                                        specialistId: item.specialistId,
                                        specialistFullName: item.specialistFullName,
                                        serviceName: item.serviceName,
                                        price: item.price,
                                        durationMinutes: item.durationMinutes,
                                    })
                                }
                            >
                                <Text style={styles.buttonText}>Umów wizytę</Text>
                            </Pressable>
                        </View>
                    )}
                    ListEmptyComponent={
                        <Text style={styles.emptyText}>
                            Ten specjalista nie ma jeszcze dostępnych usług.
                        </Text>
                    }
                />
            )}
        </ScreenLayout>
    );
}

const styles = StyleSheet.create({
    subtitle: {
        fontSize: 16,
        color: '#6B7280',
        marginBottom: 16,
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
    name: {
        fontSize: 17,
        fontWeight: '800',
        color: '#111827',
    },
    specialization: {
        fontSize: 14,
        color: '#6B7280',
        marginTop: 3,
    },
    bio: {
        fontSize: 13,
        color: '#6B7280',
        marginTop: 6,
        lineHeight: 19,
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
        color: '#6B7280',
        textAlign: 'center',
        marginTop: 24,
        fontSize: 15,
    },
});
