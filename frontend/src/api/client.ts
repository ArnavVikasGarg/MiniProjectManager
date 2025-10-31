export class ApiClient {
  private get baseUrl(): string {
    return import.meta.env.VITE_API_BASE_URL || "https://localhost:5001";
  }

  private get token(): string | null {
    return localStorage.getItem("token");
  }

  async request<T>(path: string, options: RequestInit = {}): Promise<T> {
    const headers: HeadersInit = {
      "Content-Type": "application/json",
      ...(options.headers || {})
    };
    if (this.token) headers["Authorization"] = `Bearer ${this.token}`;
    const res = await fetch(`${this.baseUrl}${path}`, { ...options, headers });
    if (!res.ok) {
      const text = await res.text();
      throw new Error(text || res.statusText);
    }
    if (res.status === 204) return undefined as unknown as T;
    return (await res.json()) as T;
  }
}

export const api = new ApiClient();


