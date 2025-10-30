<template>
    <div class="auth-container">
        <div class="auth-box">
            <div class="auth-header">
                <h1>🎯 Hub de Suporte</h1>
                <p>Atendimento em Tempo Real</p>
            </div>

            <div class="tabs">
                <button :class="{ active: activeTab === 'login' }" @click="activeTab = 'login'">Login</button>
                <button :class="{ active: activeTab === 'register' }" @click="activeTab = 'register'">Registrar</button>
            </div>

            <div v-if="activeTab === 'login'" class="tab-content">
                <div class="form-group">
                    <label>Tipo</label>
                    <select v-model="loginType">
                        <option value="user">Usuário</option>
                        <option value="admin">Administrador</option>
                    </select>
                </div>
                <div class="form-group">
                    <label>Email</label>
                    <input v-model="loginData.email" type="email" placeholder="seu@email.com">
                </div>
                <div class="form-group">
                    <label>Senha</label>
                    <input v-model="loginData.password" type="password" placeholder="Sua senha">
                </div>
                <button class="btn btn-primary" @click="handleLogin" :disabled="loading">
                    {{ loading ? 'Entrando...' : 'Entrar' }}
                </button>
                <div v-if="error" class="error">{{ error }}</div>
            </div>

            <div v-if="activeTab === 'register'" class="tab-content">
                <div class="form-group">
                    <label>Tipo</label>
                    <select v-model="registerType">
                        <option value="user">Usuário</option>
                        <option value="admin">Administrador</option>
                    </select>
                </div>
                <div class="form-group">
                    <label>Nome</label>
                    <input v-model="registerData.name" type="text" placeholder="Seu nome">
                </div>
                <div class="form-group">
                    <label>Email</label>
                    <input v-model="registerData.email" type="email" placeholder="seu@email.com">
                </div>
                <div class="form-group">
                    <label>Senha</label>
                    <input v-model="registerData.password" type="password" placeholder="Sua senha">
                </div>
                <button class="btn btn-primary" @click="handleRegister" :disabled="loading">
                    {{ loading ? 'Registrando...' : 'Criar Conta' }}
                </button>
                <div v-if="error" class="error">{{ error }}</div>
            </div>
        </div>
    </div>
</template>

<script setup>
import { ref } from 'vue';
import { useAuth } from '../composables/useAuth';

const auth = useAuth();
const activeTab = ref('login');
const loading = ref(false);
const error = ref('');

const loginType = ref('user');
const loginData = ref({ email: '', password: '' });

const registerType = ref('user');
const registerData = ref({ name: '', email: '', password: '' });

const handleLogin = async () => {
    loading.value = true;
    error.value = '';
    try {
        await auth.login(loginData.value.email, loginData.value.password, loginType.value);
    } catch (err) {
        error.value = err.message;
    } finally {
        loading.value = false;
    }
};

const handleRegister = async () => {
    loading.value = true;
    error.value = '';
    try {
        await auth.register(registerData.value.email, registerData.value.name, registerData.value.password, registerType.value);
    } catch (err) {
        error.value = err.message;
    } finally {
        loading.value = false;
    }
};
</script>

<style scoped>
.auth-container {
    width: 100%;
    height: 100vh;
    display: flex;
    justify-content: center;
    align-items: center;
    background: linear-gradient(135deg, #f9f9f9 0%, #f0f7ec 100%);
}

.auth-box {
    background: white;
    border-radius: 16px;
    padding: 40px;
    width: 100%;
    max-width: 400px;
    box-shadow: 0 10px 40px rgba(0,0,0,0.1);
    border: 1px solid #e0e0e0;
}

.auth-header {
    text-align: center;
    margin-bottom: 30px;
}

.auth-header h1 {
    font-size: 32px;
    color: #27ae60;
    margin-bottom: 5px;
}

.auth-header p {
    color: #7caf5e;
    font-size: 14px;
}

.tabs {
    display: flex;
    gap: 10px;
    margin-bottom: 30px;
}

.tabs button {
    flex: 1;
    padding: 10px;
    background: #f0f7ec;
    border: 1px solid #d5f4e6;
    border-radius: 8px;
    cursor: pointer;
    font-weight: 600;
    color: #7caf5e;
    transition: all 0.3s;
}

.tabs button.active {
    background: #27ae60;
    color: white;
    border-color: #27ae60;
}

.tab-content {
    animation: fadeIn 0.3s;
}

@keyframes fadeIn {
    from { opacity: 0; }
    to { opacity: 1; }
}

.form-group {
    margin-bottom: 20px;
}

.form-group label {
    display: block;
    margin-bottom: 8px;
    font-weight: 500;
    color: #2d5016;
}

.form-group input,
.form-group select {
    width: 100%;
    padding: 10px;
    border: 1px solid #ddd;
    border-radius: 8px;
    font-size: 14px;
    transition: border-color 0.3s;
}

.form-group input:focus,
.form-group select:focus {
    outline: none;
    border-color: #27ae60;
    box-shadow: 0 0 0 3px rgba(39, 174, 96, 0.1);
}

.btn {
    width: 100%;
    padding: 12px;
    border: none;
    border-radius: 8px;
    cursor: pointer;
    font-weight: 600;
    transition: all 0.3s;
}

.btn-primary {
    background: #27ae60;
    color: white;
}

.btn-primary:hover:not(:disabled) {
    background: #229954;
}

.btn-primary:disabled {
    opacity: 0.6;
    cursor: not-allowed;
}

.error {
    background: #fadbd8;
    color: #c0392b;
    padding: 12px;
    border-radius: 8px;
    margin-top: 15px;
    font-size: 14px;
    border: 1px solid #f5b7b1;
}
</style>
