<template>
    <div class="admin-dashboard">
        <div class="stats-grid">
            <div class="stat-card">
                <div class="stat-value">{{ stats.total }}</div>
                <div class="stat-label">Total de Tickets</div>
            </div>
            <div class="stat-card open">
                <div class="stat-value">{{ stats.open }}</div>
                <div class="stat-label">Abertos</div>
            </div>
            <div class="stat-card progress">
                <div class="stat-value">{{ stats.inProgress }}</div>
                <div class="stat-label">Em Andamento</div>
            </div>
            <div class="stat-card resolved">
                <div class="stat-value">{{ stats.resolved }}</div>
                <div class="stat-label">Resolvidos</div>
            </div>
        </div>

        <div class="dashboard-content">
            <div class="card">
                <h3>Tickets Prioritários</h3>
                <div v-if="priorityTickets.length === 0" class="empty">
                    Nenhum ticket aberto
                </div>
                <div v-else class="tickets-list">
                    <div v-for="ticket in priorityTickets" :key="ticket.id" class="ticket-row">
                        <div class="ticket-info">
                            <div class="ticket-id">#{{ ticket.id }}</div>
                            <div>
                                <div class="ticket-title">{{ ticket.title }}</div>
                                <div class="ticket-meta">Criado em {{ formatDate(ticket.createdAt) }}</div>
                            </div>
                        </div>
                        <button @click="assignToMe(ticket)" class="btn-assign">Atribuir a Mim</button>
                    </div>
                </div>
            </div>

            <div class="card">
                <h3>Meus Tickets Atribuídos</h3>
                <div v-if="myTickets.length === 0" class="empty">
                    Nenhum ticket atribuído
                </div>
                <div v-else class="tickets-list">
                    <div v-for="ticket in myTickets" :key="ticket.id" class="ticket-row">
                        <div class="ticket-info">
                            <div class="ticket-id">#{{ ticket.id }}</div>
                            <div>
                                <div class="ticket-title">{{ ticket.title }}</div>
                                <span :class="['status-badge', ticket.status.toLowerCase().replace(' ', '-')]">
                                    {{ ticket.status }}
                                </span>
                            </div>
                        </div>
                        <button @click="selectTicket(ticket.id)" class="btn-view">Ver Detalhes</button>
                    </div>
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

const stats = computed(() => {
    return {
        total: tickets.value.length,
        open: tickets.value.filter(t => t.status === 'Aberto').length,
        inProgress: tickets.value.filter(t => t.status === 'Em Andamento').length,
        resolved: tickets.value.filter(t => t.status === 'Resolvido').length
    };
});

const priorityTickets = computed(() => {
    return tickets.value
        .filter(t => t.status === 'Aberto' && !t.assignedAdminId)
        .sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt))
        .slice(0, 5);
});

const myTickets = computed(() => {
    return tickets.value
        .filter(t => t.assignedAdminId === auth.currentUser.value.id)
        .sort((a, b) => new Date(b.updatedAt) - new Date(a.updatedAt));
});

const formatDate = (date) => {
    return new Date(date).toLocaleDateString('pt-BR');
};

const assignToMe = async (ticket) => {
    try {
        await axios.post(`/api/tickets/${ticket.id}/assign`, {
            adminId: auth.currentUser.value.id
        });
        ticket.assignedAdminId = auth.currentUser.value.id;
    } catch (error) {
        console.error('Erro ao atribuir ticket:', error);
    }
};

const selectTicket = (ticketId) => {
    window.selectedTicketId = ticketId;
    window.currentPage.value = 'ticket-detail';
};

onMounted(async () => {
    try {
        const response = await axios.get('/api/tickets/admin/all');
        tickets.value = response.data;
    } catch (error) {
        console.error('Erro ao carregar tickets:', error);
    }
});
</script>

<style scoped>
.admin-dashboard {
    display: flex;
    flex-direction: column;
    gap: 20px;
}

.stats-grid {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
    gap: 15px;
}

.stat-card {
    background: white;
    padding: 20px;
    border-radius: 8px;
    border-left: 4px solid #3498db;
    box-shadow: 0 2px 4px rgba(0,0,0,0.05);
}

.stat-card.open {
    border-left-color: #e74c3c;
}

.stat-card.progress {
    border-left-color: #f39c12;
}

.stat-card.resolved {
    border-left-color: #27ae60;
}

.stat-value {
    font-size: 32px;
    font-weight: 700;
    color: #2c3e50;
    margin-bottom: 5px;
}

.stat-label {
    font-size: 14px;
    color: #95a5a6;
}

.dashboard-content {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
    gap: 20px;
}

.card {
    background: white;
    padding: 20px;
    border-radius: 8px;
    box-shadow: 0 2px 4px rgba(0,0,0,0.05);
}

.card h3 {
    margin: 0 0 15px 0;
    font-size: 16px;
    color: #2c3e50;
}

.tickets-list {
    display: flex;
    flex-direction: column;
    gap: 12px;
}

.ticket-row {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 12px;
    background: #f8f9fa;
    border-radius: 6px;
    transition: all 0.3s;
}

.ticket-row:hover {
    background: #ecf0f1;
}

.ticket-info {
    display: flex;
    gap: 12px;
    flex: 1;
}

.ticket-id {
    font-weight: 700;
    color: #3498db;
    min-width: 40px;
}

.ticket-title {
    font-weight: 600;
    color: #2c3e50;
    margin-bottom: 4px;
}

.ticket-meta {
    font-size: 12px;
    color: #95a5a6;
}

.status-badge {
    display: inline-block;
    padding: 3px 8px;
    border-radius: 12px;
    font-size: 11px;
    font-weight: 600;
    background: #ecf0f1;
}

.status-badge.aberto {
    background: #fadbd8;
    color: #c0392b;
}

.status-badge.em-andamento {
    background: #fdebd0;
    color: #d68910;
}

.status-badge.resolvido {
    background: #d5f4e6;
    color: #186a3b;
}

.btn-assign,
.btn-view {
    padding: 6px 12px;
    border: none;
    border-radius: 4px;
    cursor: pointer;
    font-size: 12px;
    font-weight: 600;
    transition: all 0.3s;
}

.btn-assign {
    background: #27ae60;
    color: white;
}

.btn-assign:hover {
    background: #229954;
}

.btn-view {
    background: #3498db;
    color: white;
}

.btn-view:hover {
    background: #2980b9;
}

.empty {
    text-align: center;
    color: #95a5a6;
    padding: 20px;
}

@media (max-width: 768px) {
    .dashboard-content {
        grid-template-columns: 1fr;
    }

    .stats-grid {
        grid-template-columns: repeat(2, 1fr);
    }
}
</style>
