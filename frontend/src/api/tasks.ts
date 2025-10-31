import { api } from "./client";

export interface TaskItem { id: string; title: string; dueDate?: string | null; isCompleted: boolean; projectId: string }

export async function createTask(projectId: string, title: string, dueDate?: string | null) {
  return await api.request<TaskItem>(`/api/projects/${projectId}/tasks`, {
    method: "POST",
    body: JSON.stringify({ title, dueDate })
  });
}

export async function updateTask(taskId: string, task: { title: string; dueDate?: string | null; isCompleted: boolean }) {
  return await api.request<TaskItem>(`/api/tasks/${taskId}`, {
    method: "PUT",
    body: JSON.stringify(task)
  });
}

export async function deleteTask(taskId: string) {
  await api.request<void>(`/api/tasks/${taskId}`, { method: "DELETE" });
}


