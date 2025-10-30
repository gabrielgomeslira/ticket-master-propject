<template>
    <div class="ticket-detail">
        <div class="detail-header">
            <button @click="goBack" class="btn-back">← Voltar</button>
            <h2>#{{ ticket?.id }} - {{ ticket?.title }}</h2>
        </div>

        <div class="detail-content">
            <div class="left-panel">
                <div class="ticket-info card">
                    <h3>Informações</h3>
                    <div class="info-row">
                        <span class="label">Status:</span>
                        <select v-if="auth.userType.value === 'admin'" 
                                v-model="ticket.status" 
                                @change="updateStatus"
                                class="status-select">
                            <option value="Aberto">Aberto</option>
                            <option value="Em Andamento">Em Andamento</option>
                            <option value="Resolvido">Resolvido</option>
                        </select>
                        <span v-else :class="['badge', ticket?.status.toLowerCase().replace(' ', '-')]">
                            {{ ticket?.status }}
                        </span>
                    </div>
                    <div class="info-row">
                        <span class="label">Criado em:</span>
                        <span>{{ formatDate(ticket?.createdAt) }}</span>
                    </div>
                    <div class="info-row">
                        <span class="label">Descrição:</span>
                        <p>{{ ticket?.description }}</p>
                    </div>
                </div>
            </div>

            <div class="right-panel">
                <div class="chat-container card">
                    <h3>Chat em Tempo Real</h3>
                    <div class="messages">
                        <div v-for="msg in ticket?.messages" :key="msg.id" 
                             :class="['message', msg.isAdmin ? 'admin' : 'user']">
                            <div class="message-sender">
                                {{ msg.isAdmin ? '👨‍💼 Admin' : '👤 Você' }}
                            </div>
                            <div class="message-content">{{ msg.content }}</div>
                            <div class="message-time">{{ formatTime(msg.createdAt) }}</div>
                        </div>
                    </div>

                    <div class="message-input">
                        <input v-model="newMessage" 
                               @keyup.enter="sendMessage"
                               placeholder="Digite sua mensagem...">
                        <button @click="sendMessage" class="btn-send">Enviar</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue';
import axios from 'axios';
import { useAuth } from '../composables/useAuth';
import { useSignalR } from '../composables/useSignalR';

const auth = useAuth();
const signalR = useSignalR();

const ticket = ref(null);
const newMessage = ref('');

const formatDate = (date) => {
    return new Date(date).toLocaleDateString('pt-BR');
};

const formatTime = (date) => {
    return new Date(date).toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' });
};

const goBack = () => {
    window.currentPage.value = 'tickets';
};

const loadTicket = async () => {
    try {
        const response = await axios.get(`/api/tickets/${window.selectedTicketId}`);
        ticket.value = response.data;
        await signalR.joinTicketRoom(ticket.value.id);
    } catch (error) {
        console.error('Erro ao carregar ticket:', error);
    }
};

const sendMessage = async () => {
    if (!newMessage.value.trim()) return;

    try {
        await signalR.sendMessage(
            ticket.value.id,
            auth.currentUser.value.id,
            newMessage.value,
            auth.userType.value === 'admin'
        );
        newMessage.value = '';
    } catch (error) {
        console.error('Erro ao enviar mensagem:', error);
    }
};

const updateStatus = async () => {
    try {
        await axios.put(`/api/tickets/${ticket.value.id}`, {
            status: ticket.value.status
        });
        await signalR.updateTicketStatus(ticket.value.id, ticket.value.status);
    } catch (error) {
        console.error('Erro ao atualizar status:', error);
    }
};

onMounted(async () => {
    await loadTicket();
    signalR.onReceiveMessage((message) => {
        if (ticket.value && message.ticketId === ticket.value.id) {
            if (!ticket.value.messages.find(m => m.id === message.id)) {
                ticket.value.messages.push(message);
            }
        }
    });
});

onUnmounted(() => {
    signalR.offReceiveMessage();
});
</script>

<style scoped>
.ticket-detail {
    display: flex;
    flex-direction: column;
    gap: 20px;
}

.detail-header {
    display: flex;
    align-items: center;
    gap: 20px;
}

.btn-back {
    background: #ecf0f1;
    border: none;
    padding: 8px 16px;
    border-radius: 6px;
    cursor: pointer;
    transition: all 0.3s;
}

.btn-back:hover {
    background: #bdc3c7;
}

.detail-content {
    display: grid;
    grid-template-columns: 1fr 2fr;
    gap: 20px;
}

.card {
    background: white;
    border-radius: 8px;
    padding: 20px;
    box-shadow: 0 2px 4px rgba(0,0,0,0.05);
}

.card h3 {
    margin: 0 0 15px 0;
    font-size: 16px;
    color: #2c3e50;
}

.info-row {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    margin-bottom: 15px;
    gap: 10px;
}

.label {
    font-weight: 600;
    color: #2c3e50;
    min-width: 100px;
}

.status-select {
    padding: 6px 12px;
    border: 1px solid #bdc3c7;
    border-radius: 4px;
    font-size: 14px;
}

.messages {
    display: flex;
    flex-direction: column;
    gap: 10px;
    margin-bottom: 15px;
    max-height: 400px;
    overflow-y: auto;
}

.message {
    padding: 12px;
    border-radius: 8px;
    max-width: 85%;
}

.message.user {
    background: #e3f2fd;
    color: #0c5460;
    align-self: flex-start;
}

.message.admin {
    background: #f3e5f5;
    color: #4a148c;
    align-self: flex-end;
}

.message-sender {
    font-size: 12px;
    font-weight: 600;
    margin-bottom: 4px;
    opacity: 0.7;
}

.message-content {
    font-size: 14px;
    line-height: 1.4;
}

.message-time {
    font-size: 11px;
    opacity: 0.6;
    margin-top: 4px;
}

.message-input {
    display: flex;
    gap: 10px;
}

.message-input input {
    flex: 1;
    padding: 10px;
    border: 1px solid #bdc3c7;
    border-radius: 4px;
    font-size: 14px;
}

.btn-send {
    padding: 10px 20px;
    background: #3498db;
    color: white;
    border: none;
    border-radius: 4px;
    cursor: pointer;
    font-weight: 600;
    transition: all 0.3s;
}

.btn-send:hover {
    background: #2980b9;
}

@media (max-width: 1024px) {
    .detail-content {
        grid-template-columns: 1fr;
    }
}
</style>
