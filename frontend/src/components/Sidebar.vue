<template>
    <div class="sidebar">
        <div class="logo">
            <span>🎯</span>
            <h2>Support</h2>
        </div>

        <nav class="nav">
            <div v-if="auth.userType.value === 'user'">
                <div class="nav-section-title">Meus Tickets</div>
                <div class="nav-item" @click="navigateTo('tickets')">📋 Meus Tickets</div>
                <div class="nav-item" @click="navigateTo('create-ticket')">➕ Novo Ticket</div>
            </div>

            <div v-if="auth.userType.value === 'admin'">
                <div class="nav-section-title">Administração</div>
                <div class="nav-item" @click="navigateTo('admin-dashboard')">📊 Dashboard</div>
                <div class="nav-item" @click="navigateTo('tickets')">📋 Todos Tickets</div>
            </div>
        </nav>

        <div class="sidebar-footer">
            <div class="user-info">
                <div class="user-avatar">{{ initials }}</div>
                <div class="user-details">
                    <div class="user-name">{{ auth.currentUser.value.name }}</div>
                    <div class="user-type">{{ auth.userType.value === 'admin' ? '👨‍💼 Admin' : '👤 Usuário' }}</div>
                </div>
            </div>
            <button class="btn-logout" @click="logout">Sair</button>
        </div>
    </div>
</template>

<script setup>
import { computed } from 'vue';
import { useAuth } from '../composables/useAuth';

const auth = useAuth();

const initials = computed(() => {
    return auth.currentUser.value?.name
        ?.split(' ')
        .map(n => n[0])
        .join('')
        .toUpperCase()
        .slice(0, 2) || 'U';
});

const navigateTo = (page) => {
    window.currentPage.value = page;
};

const logout = () => {
    auth.logout();
};
</script>

<style scoped>
.sidebar {
    width: 280px;
    background: #ffffff;
    color: #2d5016;
    display: flex;
    flex-direction: column;
    box-shadow: 2px 0 8px rgba(0,0,0,0.06);
    border-right: 1px solid #e0e0e0;
}

.logo {
    padding: 20px;
    display: flex;
    align-items: center;
    gap: 10px;
    border-bottom: 1px solid #e0e0e0;
}

.logo span {
    font-size: 24px;
}

.logo h2 {
    font-size: 20px;
    font-weight: 600;
    color: #27ae60;
}

.nav {
    flex: 1;
    padding: 20px 0;
    overflow-y: auto;
}

.nav-section-title {
    padding: 10px 20px;
    font-size: 12px;
    font-weight: 600;
    text-transform: uppercase;
    color: #7caf5e;
    margin-top: 10px;
}

.nav-item {
    padding: 12px 20px;
    cursor: pointer;
    transition: all 0.3s;
    border-left: 3px solid transparent;
    color: #2d5016;
}

.nav-item:hover {
    background: #f0f7ec;
    border-left-color: #27ae60;
}

.sidebar-footer {
    padding: 20px;
    border-top: 1px solid #e0e0e0;
}

.user-info {
    display: flex;
    gap: 12px;
    margin-bottom: 15px;
    align-items: center;
}

.user-avatar {
    width: 40px;
    height: 40px;
    border-radius: 8px;
    background: #f0f7ec;
    display: flex;
    align-items: center;
    justify-content: center;
    font-weight: 600;
    font-size: 14px;
    color: #27ae60;
}

.user-details {
    flex: 1;
}

.user-name {
    font-weight: 600;
    font-size: 14px;
    color: #2d5016;
}

.user-type {
    font-size: 12px;
    color: #7caf5e;
}

.btn-logout {
    width: 100%;
    padding: 10px;
    background: #f0f7ec;
    color: #27ae60;
    border: 1px solid #d5f4e6;
    border-radius: 8px;
    cursor: pointer;
    font-weight: 600;
    transition: all 0.3s;
}

.btn-logout:hover {
    background: #d5f4e6;
    border-color: #27ae60;
}
</style>
