<template>
    <div class="tickets-container">
        <div class="filters">
            <button v-for="status in statuses" :key="status" 
                    :class="{ active: filterStatus === status }"
                    @click="filterStatus = status"
                    class="filter-btn">
                {{ status }}
            </button>
        </div>

        <div v-if="filteredTickets.length === 0" class="empty-state">
            <div class="empty-state-icon">📭</div>
            <p>Nenhum ticket encontrado</p>
        </div>

        <div v-else class="tickets-list">
            <div v-for="ticket in filteredTickets" :key="ticket.id" 
                 :class="['ticket', ticket.status.toLowerCase().replace(' ', '-')]"
                 @click="selectTicket(ticket.id)">
                <div class="ticket-header">
                    <div>
                        <div class="ticket-title">#{{ ticket.id }} - {{ ticket.title }}</div>
                        <div class="ticket-description">{{ ticket.description.substring(0, 50) }}...</div>
                    </div>
                    <span :class="['ticket-status', ticket.status.toLowerCase().replace(' ', '-')]">
                        {{ ticket.status }}
                    </span>
                </div>
                <div class="ticket-footer">
                    <span class="ticket-date">{{ formatDate(ticket.createdAt) }}</span>
                    <span v-if="ticket.assignedAdminId" class="badge badge-primary">👨‍💼 Atribuído</span>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import axios from 'axios';
import { useAuth } from '../composables/useAuth';

const auth = useAuth();
const tickets = ref([]);
const filterStatus = ref('Todos');
const statuses = ['Todos', 'Aberto', 'Em Andamento', 'Resolvido'];

const filteredTickets = computed(() => {
    if (filterStatus.value === 'Todos') return tickets.value;
    return tickets.value.filter(t => t.status === filterStatus.value);
});

const formatDate = (date) => {
    return new Date(date).toLocaleDateString('pt-BR');
};

const selectTicket = (ticketId) => {
    window.selectedTicketId = ticketId;
    window.currentPage.value = 'ticket-detail';
};

onMounted(async () => {
    try {
        const endpoint = auth.userType.value === 'admin' 
            ? '/api/tickets/admin/all'
            : `/api/tickets/user/${auth.currentUser.value.id}`;
        const response = await axios.get(endpoint);
        tickets.value = response.data;
    } catch (error) {
        console.error('Erro ao carregar tickets:', error);
    }
});
</script>

<style scoped>
.tickets-container {
    max-width: 1000px;
}

.filters {
    display: flex;
    gap: 10px;
    margin-bottom: 20px;
    flex-wrap: wrap;
}

.filter-btn {
    padding: 8px 16px;
    border: 2px solid #ecf0f1;
    background: white;
    border-radius: 20px;
    cursor: pointer;
    font-weight: 600;
    transition: all 0.3s;
    color: #7f8c8d;
}

.filter-btn.active {
    background: #3498db;
    color: white;
    border-color: #3498db;
}

.filter-btn:hover {
    border-color: #3498db;
}

.tickets-list {
    display: flex;
    flex-direction: column;
    gap: 12px;
}

.ticket {
    background: white;
    padding: 16px;
    border-left: 4px solid #3498db;
    border-radius: 6px;
    cursor: pointer;
    transition: all 0.3s;
    box-shadow: 0 2px 4px rgba(0,0,0,0.05);
}

.ticket:hover {
    box-shadow: 0 4px 12px rgba(0,0,0,0.15);
    transform: translateY(-2px);
}

.ticket.aberto {
    border-left-color: #e74c3c;
}

.ticket.em-andamento {
    border-left-color: #f39c12;
}

.ticket.resolvido {
    border-left-color: #27ae60;
}

.ticket-header {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    margin-bottom: 10px;
}

.ticket-title {
    font-weight: 600;
    color: #2c3e50;
    font-size: 15px;
    margin-bottom: 4px;
}

.ticket-description {
    color: #7f8c8d;
    font-size: 13px;
}

.ticket-status {
    display: inline-block;
    padding: 4px 12px;
    border-radius: 12px;
    font-size: 12px;
    font-weight: 600;
    white-space: nowrap;
}

.ticket-status.aberto {
    background: #fadbd8;
    color: #c0392b;
}

.ticket-status.em-andamento {
    background: #fdebd0;
    color: #d68910;
}

.ticket-status.resolvido {
    background: #d5f4e6;
    color: #186a3b;
}

.ticket-footer {
    display: flex;
    justify-content: space-between;
    align-items: center;
    font-size: 12px;
}

.ticket-date {
    color: #95a5a6;
}

.empty-state {
    text-align: center;
    padding: 60px 20px;
}

.empty-state-icon {
    font-size: 64px;
    margin-bottom: 15px;
}

.empty-state p {
    color: #95a5a6;
    font-size: 16px;
}
</style>
