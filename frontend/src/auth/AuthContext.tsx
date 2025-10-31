import React, { createContext, useContext, useEffect, useMemo, useState } from "react";
import { login as apiLogin, register as apiRegister } from "../api/auth";
import type { AuthResponse } from "../api/auth";

type AuthState = {
  token: string | null;
  email: string | null;
  login: (email: string, password: string) => Promise<void>;
  register: (email: string, password: string) => Promise<void>;
  logout: () => void;
};

const Ctx = createContext<AuthState | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [token, setToken] = useState<string | null>(() => localStorage.getItem("token"));
  const [email, setEmail] = useState<string | null>(() => localStorage.getItem("email"));

  useEffect(() => {
    if (token) localStorage.setItem("token", token); else localStorage.removeItem("token");
    if (email) localStorage.setItem("email", email); else localStorage.removeItem("email");
  }, [token, email]);

  async function login(emailInput: string, password: string) {
    const res: AuthResponse = await apiLogin(emailInput, password);
    setToken(res.token);
    setEmail(res.email);
  }

  async function register(emailInput: string, password: string) {
    const res: AuthResponse = await apiRegister(emailInput, password);
    setToken(res.token);
    setEmail(res.email);
  }

  function logout() { setToken(null); setEmail(null); }

  const value = useMemo(() => ({ token, email, login, register, logout }), [token, email]);
  return <Ctx.Provider value={value}>{children}</Ctx.Provider>;
}

export function useAuth() {
  const v = useContext(Ctx);
  if (!v) throw new Error("useAuth must be used within AuthProvider");
  return v;
}


