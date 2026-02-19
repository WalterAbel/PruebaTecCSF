import { create } from 'zustand';
import { authService } from '../services';

export const useAuthStore = create((set) => ({
  user: authService.getCurrentUser(),
  isAuthenticated: authService.isAuthenticated(),
  
  login: async (username, password) => {
    try {
      const data = await authService.login(username, password);
      set({ user: data, isAuthenticated: true });
      return data;
    } catch (error) {
      throw error;
    }
  },
  
  register: async (username, email, password) => {
    try {
      const data = await authService.register(username, email, password);
      set({ user: data, isAuthenticated: true });
      return data;
    } catch (error) {
      throw error;
    }
  },
  
  logout: () => {
    authService.logout();
    set({ user: null, isAuthenticated: false });
  }
}));
