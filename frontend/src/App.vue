<template>
    <div v-if="!auth.currentUser.value" class="auth-container">
        <AuthPage />
    </div>
    <div v-else class="app">
        <Sidebar />
        <div class="main">
            <Header />
            <div class="content">
                <div v-if="currentPage === 'tickets'"><TicketsPage /></div>
                <div v-else-if="currentPage === 'ticket-detail'"><TicketDetail /></div>
                <div v-else-if="currentPage === 'create-ticket'"><CreateTicket /></div>
                <div v-else-if="currentPage === 'admin-dashboard'"><AdminDashboard /></div>
            </div>
        </div>
    </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useAuth } from './composables/useAuth';
import { useSignalR } from './composables/useSignalR';
import AuthPage from './pages/AuthPage.vue';
import Sidebar from './components/Sidebar.vue';
import Header from './components/Header.vue';
import TicketsPage from './pages/TicketsPage.vue';
import TicketDetail from './pages/TicketDetail.vue';
import CreateTicket from './pages/CreateTicket.vue';
import AdminDashboard from './pages/AdminDashboard.vue';

const auth = useAuth();
const signalR = useSignalR();
const currentPage = ref('tickets');

onMounted(() => {
    auth.loadFromStorage();
    if (auth.currentUser.value) {
        signalR.connect();
    }
});

window.currentPage = currentPage;
</script>

<style scoped>
.auth-container {
    width: 100%;
    height: 100vh;
    display: flex;
    justify-content: center;
    align-items: center;
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.app {
    display: flex;
    height: 100vh;
}

.main {
    flex: 1;
    display: flex;
    flex-direction: column;
}

.content {
    flex: 1;
    overflow-y: auto;
    padding: 20px;
}
</style>
