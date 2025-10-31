import { api } from "./client";

export interface Project { id: string; title: string; description?: string; createdAt: string }

export async function listProjects() {
  return await api.request<Project[]>("/api/projects");
}

export async function createProject(title: string, description?: string) {
  return await api.request<Project>("/api/projects", {
    method: "POST",
    body: JSON.stringify({ title, description })
  });
}

export async function deleteProject(id: string) {
  await api.request<void>(`/api/projects/${id}`, { method: "DELETE" });
}

export async function getProject(id: string) {
  return await api.request<Project>(`/api/projects/${id}`);
}


