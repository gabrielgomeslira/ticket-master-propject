import { ref } from 'vue';
import axios from 'axios';

const currentUser = ref(null);
const userType = ref(null);

export function useAuth() {
    const register = async (email, name, password, type = 'user') => {
        try {
            const response = await axios.post(`/api/auth/register/${type}`, { email, name, password });
            currentUser.value = response.data;
            userType.value = type;
            localStorage.setItem('user', JSON.stringify(response.data));
            localStorage.setItem('userType', type);
            return response.data;
        } catch (error) {
            throw new Error(error.response?.data || 'Erro no registro');
        }
    };

    const login = async (email, password, type = 'user') => {
        try {
            const response = await axios.post(`/api/auth/login/${type}`, { email, password });
            currentUser.value = response.data;
            userType.value = type;
            localStorage.setItem('user', JSON.stringify(response.data));
            localStorage.setItem('userType', type);
            return response.data;
        } catch (error) {
            throw new Error(error.response?.data || 'Erro no login');
        }
    };

    const logout = () => {
        currentUser.value = null;
        userType.value = null;
        localStorage.removeItem('user');
        localStorage.removeItem('userType');
    };

    const loadFromStorage = () => {
        const stored = localStorage.getItem('user');
        const type = localStorage.getItem('userType');
        if (stored && type) {
            currentUser.value = JSON.parse(stored);
            userType.value = type;
        }
    };

    return { currentUser, userType, register, login, logout, loadFromStorage };
}
