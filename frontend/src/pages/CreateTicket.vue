<template>
    <div class="create-ticket">
        <div class="form-card">
            <h2>Criar Novo Ticket</h2>
            <form @submit.prevent="submitForm">
                <div class="form-group">
                    <label>Título</label>
                    <input v-model="form.title" type="text" placeholder="Título do ticket" required>
                </div>

                <div class="form-group">
                    <label>Descrição</label>
                    <textarea v-model="form.description" placeholder="Descreva seu problema em detalhes" required></textarea>
                </div>

                <div class="form-actions">
                    <button type="button" @click="cancel" class="btn btn-secondary">Cancelar</button>
                    <button type="submit" :disabled="loading" class="btn btn-primary">
                        {{ loading ? 'Criando...' : 'Criar Ticket' }}
                    </button>
                </div>

                <div v-if="error" class="error">{{ error }}</div>
                <div v-if="success" class="success">✓ Ticket criado com sucesso!</div>
            </form>
        </div>
    </div>
</template>

<script setup>
import { ref } from 'vue';
import axios from 'axios';
import { useAuth } from '../composables/useAuth';

const auth = useAuth();
const form = ref({ title: '', description: '' });
const loading = ref(false);
const error = ref('');
const success = ref(false);

const submitForm = async () => {
    loading.value = true;
    error.value = '';
    success.value = false;

    try {
        await axios.post('/api/tickets', {
            title: form.value.title,
            description: form.value.description,
            userId: auth.currentUser.value.id
        });
        
        success.value = true;
        form.value = { title: '', description: '' };
        
        setTimeout(() => {
            window.currentPage.value = 'tickets';
        }, 1500);
    } catch (err) {
        error.value = err.response?.data || 'Erro ao criar ticket';
    } finally {
        loading.value = false;
    }
};

const cancel = () => {
    window.currentPage.value = 'tickets';
};
</script>

<style scoped>
.create-ticket {
    display: flex;
    justify-content: center;
    align-items: flex-start;
    padding: 20px;
}

.form-card {
    background: white;
    border-radius: 8px;
    padding: 40px;
    box-shadow: 0 2px 8px rgba(0,0,0,0.1);
    max-width: 600px;
    width: 100%;
}

.form-card h2 {
    margin-bottom: 30px;
    color: #2c3e50;
}

.form-group {
    margin-bottom: 20px;
}

.form-group label {
    display: block;
    margin-bottom: 8px;
    font-weight: 600;
    color: #2c3e50;
}

.form-group input,
.form-group textarea {
    width: 100%;
    padding: 12px;
    border: 1px solid #bdc3c7;
    border-radius: 4px;
    font-size: 14px;
    font-family: inherit;
    transition: border-color 0.3s;
}

.form-group input:focus,
.form-group textarea:focus {
    outline: none;
    border-color: #3498db;
    box-shadow: 0 0 0 3px rgba(52, 152, 219, 0.1);
}

.form-group textarea {
    resize: vertical;
    min-height: 200px;
}

.form-actions {
    display: flex;
    gap: 10px;
    justify-content: flex-end;
    margin-top: 30px;
}

.btn {
    padding: 12px 24px;
    border: none;
    border-radius: 6px;
    cursor: pointer;
    font-weight: 600;
    transition: all 0.3s;
}

.btn-primary {
    background: #3498db;
    color: white;
}

.btn-primary:hover:not(:disabled) {
    background: #2980b9;
}

.btn-primary:disabled {
    opacity: 0.6;
    cursor: not-allowed;
}

.btn-secondary {
    background: #ecf0f1;
    color: #2c3e50;
}

.btn-secondary:hover {
    background: #bdc3c7;
}

.error {
    background: #fadbd8;
    color: #c0392b;
    padding: 12px;
    border-radius: 4px;
    margin-top: 15px;
}

.success {
    background: #d5f4e6;
    color: #186a3b;
    padding: 12px;
    border-radius: 4px;
    margin-top: 15px;
}
</style>
