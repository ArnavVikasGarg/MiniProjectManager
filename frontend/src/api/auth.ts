import { api } from "./client";

export interface AuthResponse { token: string; email: string }

export async function register(email: string, password: string) {
  const res = await api.request<AuthResponse>("/api/auth/register", {
    method: "POST",
    body: JSON.stringify({ email, password })
  });
  return res;
}

export async function login(email: string, password: string) {
  const res = await api.request<AuthResponse>("/api/auth/login", {
    method: "POST",
    body: JSON.stringify({ email, password })
  });
  return res;
}


