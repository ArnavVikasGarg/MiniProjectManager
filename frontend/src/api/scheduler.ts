import { api } from "./client";

export interface ScheduleTaskInput {
  title: string;
  estimatedHours: number;
  dueDate?: string | null;
  dependencies: string[];
}

export async function schedule(projectId: string, tasks: ScheduleTaskInput[]) {
  return await api.request<{ recommendedOrder: string[] }>(`/api/v1/projects/${projectId}/schedule`, {
    method: "POST",
    body: JSON.stringify({ tasks })
  });
}


