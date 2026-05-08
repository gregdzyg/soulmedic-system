import React, { useEffect, useState } from 'react';
import {
    View,
    Text,
    StyleSheet,
    Pressable,
    FlatList,
    ActivityIndicator,
} from 'react-native';
import { NativeStackScreenProps } from '@react-navigation/native-stack';
import { RootStackParamList } from '../navigation/types';
import { servicesService } from '../services/servicesService';
import { ServiceListItem } from '../types/service';
import ScreenLayout from '../components/ScreenLayout';

type Props = NativeStackScreenProps<RootStackParamList, 'BookingServices'>;

export default function BookingServicesScreen({ navigation }: Props) {
    const [services, setServices] = useState<ServiceListItem[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        loadServices();
    }, []);

    const loadServices = async () => {
        try {
            const data = await servicesService.getAll();
            setServices(data);
        } catch (error) {
            console.log('Error loading services:', error);
        } finally {
            setLoading(false);
        }
    };

    if (loading) {
        return (
            <View style={styles.center}>
                <ActivityIndicator size="large" />
                <Text style={styles.loadingText}>Ładowanie usług...</Text>
            </View>
        );
    }

    return (
        <ScreenLayout title="Wybierz usługę" showBackButton onBackPress={() => navigation.goBack()}>
            <View style={styles.container}>
                <Text style={styles.title}>Wybierz usługę</Text>
                <Text style={styles.subtitle}>
                    Znajdź specjalistę według rodzaju konsultacji.
                </Text>

                <FlatList
                    data={services}
                    keyExtractor={item => item.id.toString()}
                    contentContainerStyle={styles.list}
                    renderItem={({ item }) => (
                        <Pressable
                            style={styles.card}
                            onPress={() =>
                                navigation.navigate('BookingServiceOffers', {
                                    serviceId: item.id,
                                    serviceName: item.name,
                                })
                            }
                        >
                            <Text style={styles.cardTitle}>{item.name}</Text>

                            <Text style={styles.cardText}>
                                {item.description ??
                                    'Wybierz tę usługę, aby zobaczyć dostępnych specjalistów.'}
                            </Text>
                        </Pressable>
                    )}
                />
            </View>
        </ScreenLayout>
    );
}

const styles = StyleSheet.create({
    container: {
        flex: 1,
        padding: 20,
        backgroundColor: "#F5F7FB",
    },
    center: {
        flex: 1,
        alignItems: "center",
        justifyContent: "center",
        backgroundColor: "#F5F7FB",
    },
    loadingText: {
        marginTop: 12,
        color: "#7A828E",
    },
    title: {
        fontSize: 26,
        fontWeight: "800",
        color: "#20242C",
        marginBottom: 8,
    },
    subtitle: {
        fontSize: 16,
        color: "#7A828E",
        marginBottom: 20,
        lineHeight: 22,
    },
    list: {
        gap: 14,
        paddingBottom: 24,
    },
    card: {
        backgroundColor: "#FFFFFF",
        borderRadius: 18,
        padding: 18,
        borderWidth: 1,
        borderColor: "#E1E5EC",
    },
    cardTitle: {
        fontSize: 18,
        fontWeight: "800",
        color: "#20242C",
        marginBottom: 8,
    },
    cardText: {
        fontSize: 15,
        color: "#7A828E",
        lineHeight: 21,
    },
});