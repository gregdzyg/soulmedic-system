import React, {
  createContext,
  useCallback,
  useContext,
  useMemo,
  useState,
} from 'react';

import { authService } from '../services/authService';
import { setAuthToken } from '../services/apiService';
import { CurrentUser, LoginRequest } from '../types/auth';

type AuthContextValue = {
  currentUser: CurrentUser | null;
  token: string | null;
  isAuthenticated: boolean;
  login: (request: LoginRequest) => Promise<void>;
  logout: () => void;
};

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

type Props = {
  children: React.ReactNode;
};

export function AuthProvider({ children }: Props): React.JSX.Element {
  const [currentUser, setCurrentUser] = useState<CurrentUser | null>(null);
  const [token, setToken] = useState<string | null>(null);

  const login = useCallback(async (request: LoginRequest) => {
    const response = await authService.login(request);
    const user: CurrentUser = {
      userId: response.userId,
      email: response.email,
      role: response.role,
      patientId: response.patientId,
      specialistId: response.specialistId,
    };

    setAuthToken(response.token);
    setToken(response.token);
    setCurrentUser(user);
  }, []);

  const logout = useCallback(() => {
    setAuthToken(null);
    setToken(null);
    setCurrentUser(null);
  }, []);

  const value = useMemo<AuthContextValue>(
    () => ({
      currentUser,
      token,
      isAuthenticated: currentUser !== null && token !== null,
      login,
      logout,
    }),
    [currentUser, login, logout, token],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error('useAuth must be used within AuthProvider');
  }

  return context;
}
