import { ref } from 'vue';
import * as signalR from '@microsoft/signalr';
import { useAuth } from './useAuth';

const connection = ref(null);
const isConnected = ref(false);

export function useSignalR() {
    const auth = useAuth();

    const connect = async () => {
        if (connection.value) return;

        const signalRUrl = import.meta.env.VITE_SIGNALR_URL ?? '/chat';

        connection.value = new signalR.HubConnectionBuilder()
            .withUrl(signalRUrl, {
                accessTokenFactory: () => auth.token.value
            })
            .withAutomaticReconnect()
            .build();

        try {
            await connection.value.start();
            isConnected.value = true;
        } catch (error) {
            console.error('Erro ao conectar SignalR:', error);
            setTimeout(() => connect(), 5000);
        }
    };

    const disconnect = async () => {
        if (connection.value) {
            await connection.value.stop();
            connection.value = null;
            isConnected.value = false;
        }
    };

    const joinTicketRoom = async (ticketId) => {
        if (connection.value && isConnected.value) {
            await connection.value.invoke('JoinTicketRoom', ticketId);
        }
    };

    const sendMessage = async (ticketId, senderId, content, isAdmin) => {
        if (connection.value && isConnected.value) {
            await connection.value.invoke('SendMessage', ticketId, senderId, content, isAdmin);
        }
    };

    const updateTicketStatus = async (ticketId, status) => {
        if (connection.value && isConnected.value) {
            await connection.value.invoke('UpdateTicketStatus', ticketId, status);
        }
    };

    const assignTicket = async (ticketId, adminId) => {
        if (connection.value && isConnected.value) {
            await connection.value.invoke('AssignTicket', ticketId, adminId);
        }
    };

    const onReceiveMessage = (callback) => {
        if (connection.value) {
            connection.value.on('ReceiveMessage', callback);
        }
    };

    const onTicketStatusChanged = (callback) => {
        if (connection.value) {
            connection.value.on('TicketStatusChanged', callback);
        }
    };

    const onTicketAssigned = (callback) => {
        if (connection.value) {
            connection.value.on('TicketAssigned', callback);
        }
    };

    const offReceiveMessage = () => {
        if (connection.value) {
            connection.value.off('ReceiveMessage');
        }
    };

    const offTicketStatusChanged = () => {
        if (connection.value) {
            connection.value.off('TicketStatusChanged');
        }
    };

    const offTicketAssigned = () => {
        if (connection.value) {
            connection.value.off('TicketAssigned');
        }
    };

    return {
        connection,
        isConnected,
        connect,
        disconnect,
        joinTicketRoom,
        sendMessage,
        updateTicketStatus,
        assignTicket,
        onReceiveMessage,
        onTicketStatusChanged,
        onTicketAssigned,
        offReceiveMessage,
        offTicketStatusChanged,
        offTicketAssigned
    };
}
