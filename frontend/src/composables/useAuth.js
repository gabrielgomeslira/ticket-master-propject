import { ref } from 'vue';
import axios from 'axios';

const currentUser = ref(null);
const userType = ref(null);
const token = ref(null);

const setAuthHeader = (tkn) => {
    if (tkn) {
        axios.defaults.headers.common['Authorization'] = `Bearer ${tkn}`;
    } else {
        delete axios.defaults.headers.common['Authorization'];
    }
};

export function useAuth() {
    const register = async (email, name, password, type = 'user') => {
        try {
            const response = await axios.post(`/api/auth/register/${type}`, { email, name, password });
            currentUser.value = response.data;
            userType.value = type;
            token.value = response.data.token;
            localStorage.setItem('user', JSON.stringify(response.data));
            localStorage.setItem('userType', type);
            localStorage.setItem('token', response.data.token);
            setAuthHeader(response.data.token);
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
            token.value = response.data.token;
            localStorage.setItem('user', JSON.stringify(response.data));
            localStorage.setItem('userType', type);
            localStorage.setItem('token', response.data.token);
            setAuthHeader(response.data.token);
            return response.data;
        } catch (error) {
            throw new Error(error.response?.data || 'Erro no login');
        }
    };

    const logout = () => {
        currentUser.value = null;
        userType.value = null;
        token.value = null;
        localStorage.removeItem('user');
        localStorage.removeItem('userType');
        localStorage.removeItem('token');
        setAuthHeader(null);
    };

    const loadFromStorage = () => {
        const stored = localStorage.getItem('user');
        const type = localStorage.getItem('userType');
        const tkn = localStorage.getItem('token');
        if (stored && type && tkn) {
            currentUser.value = JSON.parse(stored);
            userType.value = type;
            token.value = tkn;
            setAuthHeader(tkn);
        }
    };

    return { currentUser, userType, token, register, login, logout, loadFromStorage };
}
