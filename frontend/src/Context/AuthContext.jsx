import {createContext, useContext, useEffect, useState,} from 'react';

import {
  getCurrentUser,
  login as loginRequest,
  logout as logoutRequest,
  register as registerRequest,
} from '../api/auth';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const canEdit = user?.roles?.some(
    (role) => role === 'Editor' || role === 'Admin'
  ) ?? false;

  async function refreshUser() {
    try {
      setError('');

      const currentUser = await getCurrentUser();
      setUser(currentUser);

      return currentUser;
    } catch (err) {
      if (err.status === 401) {
        setUser(null);
        return null;
      }

      setError(err.message || 'Gebruiker ophalen is mislukt.');
      throw err;
    }
  }

  useEffect(() => {
    async function checkLoginStatus() {
      try {
        await refreshUser();
      } catch {
        // De fout is al opgeslagen in de error state.
      } finally {
        setLoading(false);
      }
    }

    checkLoginStatus();
  }, []);

  async function login(email, password) {
    setError('');

    await loginRequest(email, password);
    return await refreshUser();
  }

  async function register(email, password) {
    setError('');

    return await registerRequest(email, password);
  }

  async function logout() {
    setError('');

    await logoutRequest();
    setUser(null);
  }

  const value = {
    user,
    canEdit,
    loading,
    error,
    login,
    register,
    logout,
    refreshUser,
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
