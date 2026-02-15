"use client";

import React, { createContext, useContext, useState, useEffect, useCallback } from "react";
import type { DecodedToken, UserRole } from "./types";

interface AuthState {
  token: string | null;
  user: DecodedToken | null;
  isAuthenticated: boolean;
}

interface AuthContextType extends AuthState {
  login: (token: string) => void;
  logout: () => void;
  hasRole: (minRole: UserRole) => boolean;
}

const AuthContext = createContext<AuthContextType | null>(null);

function decodeToken(token: string): DecodedToken | null {
  try {
    const payload = token.split(".")[1];
    const decoded = JSON.parse(atob(payload));
    return {
      sub: decoded.sub || decoded.nameid,
      email: decoded.email,
      role: decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || decoded.role,
      tenantId: decoded.tenantId,
      branchId: decoded.branchId,
      exp: decoded.exp,
    };
  } catch {
    return null;
  }
}

function isTokenExpired(user: DecodedToken): boolean {
  return Date.now() >= user.exp * 1000;
}

const ROLE_HIERARCHY: Record<UserRole, number> = {
  Viewer: 0,
  User: 1,
  Admin: 2,
};

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [state, setState] = useState<AuthState>({
    token: null,
    user: null,
    isAuthenticated: false,
  });

  useEffect(() => {
    const storedToken = localStorage.getItem("token");
    if (storedToken) {
      const user = decodeToken(storedToken);
      if (user && !isTokenExpired(user)) {
        setState({ token: storedToken, user, isAuthenticated: true });
      } else {
        localStorage.removeItem("token");
      }
    }
  }, []);

  const login = useCallback((token: string) => {
    localStorage.setItem("token", token);
    const user = decodeToken(token);
    setState({ token, user, isAuthenticated: true });
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem("token");
    setState({ token: null, user: null, isAuthenticated: false });
  }, []);

  const hasRole = useCallback(
    (minRole: UserRole) => {
      if (!state.user) return false;
      return ROLE_HIERARCHY[state.user.role] >= ROLE_HIERARCHY[minRole];
    },
    [state.user]
  );

  return (
    <AuthContext.Provider value={{ ...state, login, logout, hasRole }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error("useAuth must be used within AuthProvider");
  return context;
}
