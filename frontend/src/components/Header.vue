<template>
    <div class="header">
        <div class="header-left">
            <h1>{{ title }}</h1>
        </div>
        <div class="header-right">
            <div class="status-indicator" :class="{ connected: signalR.isConnected.value }">
                <span class="dot"></span>
                {{ signalR.isConnected.value ? 'Conectado' : 'Desconectado' }}
            </div>
        </div>
    </div>
</template>

<script setup>
import { computed } from 'vue';
import { useSignalR } from '../composables/useSignalR';

const signalR = useSignalR();

const title = computed(() => {
    const pages = {
        'tickets': 'Meus Tickets',
        'ticket-detail': 'Detalhes do Ticket',
        'create-ticket': 'Novo Ticket',
        'admin-dashboard': 'Dashboard de Administração'
    };
    return pages[window.currentPage?.value] || 'Hub de Suporte';
});
</script>

<style scoped>
.header {
    background: white;
    padding: 20px;
    border-bottom: 1px solid #ecf0f1;
    display: flex;
    justify-content: space-between;
    align-items: center;
}

.header-left h1 {
    font-size: 24px;
    color: #2c3e50;
    margin: 0;
}

.header-right {
    display: flex;
    align-items: center;
    gap: 20px;
}

.status-indicator {
    display: flex;
    align-items: center;
    gap: 8px;
    font-size: 14px;
    color: #e74c3c;
}

.status-indicator.connected {
    color: #27ae60;
}

.dot {
    width: 10px;
    height: 10px;
    border-radius: 50%;
    background: currentColor;
    animation: pulse 2s infinite;
}

@keyframes pulse {
    0%, 100% { opacity: 1; }
    50% { opacity: 0.5; }
}
</style>
