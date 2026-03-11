import { createContext, useContext, useMemo, useState, ReactNode } from 'react';
import * as authApi from '../api/authApi';

interface User {
  username: string;
}


interface AuthState {
  token: string;
  username: string;
  expiresAt: string;
}

const AUTH_STORAGE_KEY = 'auth';
const USER_STORAGE_KEY = 'user';


interface AuthContextType {
  user: User | null;
  login: (username: string, password: string) => Promise<boolean>;
  signup: (username: string, password: string) => Promise<boolean>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

function readSavedUser(): User | null {
  const saved = localStorage.getItem(USER_STORAGE_KEY);
  return saved ? (JSON.parse(saved) as User) : null;
}

function saveAuth(auth: AuthState) {
  localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(auth));
  localStorage.setItem(USER_STORAGE_KEY, JSON.stringify({ username: auth.username }));
}


export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(readSavedUser);

  const login = async (username: string, password: string): Promise<boolean> => {
    if (!username || !password) {
      return false;
    }

    const response = await authApi.login({ username, password });

    saveAuth(response);
    setUser({ username: response.username });

    return true;
  };

  const signup = async (username: string, password: string): Promise<boolean> => {
    if (!username || !password) {
      return false;
    }

    const response = await authApi.register({ username, password });

    saveAuth(response);
    setUser({ username: response.username });

    return true;
  };

  const logout = () => {
    setUser(null);
    localStorage.removeItem(USER_STORAGE_KEY);
    localStorage.removeItem(AUTH_STORAGE_KEY);
  };

  const value = useMemo(() => ({ user, login, signup, logout }), [user]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within AuthProvider');
  }
  return context;
}
