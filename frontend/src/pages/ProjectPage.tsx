import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { getProject } from "../api/projects";
import type { Project } from "../api/projects";
import { createTask, deleteTask, updateTask } from "../api/tasks";
import type { TaskItem } from "../api/tasks";
import { schedule } from "../api/scheduler";
import type { ScheduleTaskInput } from "../api/scheduler";

export default function ProjectPage() {
  const { id } = useParams();
  const projectId = id!;
  const [project, setProject] = useState<Project | null>(null);
  const [tasks, setTasks] = useState<TaskItem[]>([]);
  const [newTitle, setNewTitle] = useState("");
  const [newDue, setNewDue] = useState<string>("");
  const [order, setOrder] = useState<string[] | null>(null);

  async function load() {
    const p = await getProject(projectId);
    setProject(p);
  }

  useEffect(() => { load(); }, [projectId]);

  async function addTask(e: React.FormEvent) {
    e.preventDefault();
    const created = await createTask(projectId, newTitle, newDue || null);
    setTasks([...tasks, created]);
    setNewTitle(""); setNewDue("");
  }

  async function toggle(t: TaskItem) {
    const updated = await updateTask(t.id, { title: t.title, dueDate: t.dueDate ?? null, isCompleted: !t.isCompleted });
    setTasks(tasks.map(x => x.id === t.id ? updated : x));
  }

  async function remove(t: TaskItem) {
    await deleteTask(t.id);
    setTasks(tasks.filter(x => x.id !== t.id));
  }

  async function runScheduler() {
    const inputs: ScheduleTaskInput[] = tasks.map(t => ({ title: t.title, estimatedHours: 1, dueDate: t.dueDate ?? null, dependencies: [] }));
    const res = await schedule(projectId, inputs);
    setOrder(res.recommendedOrder);
  }

  return (
    <div className="container">
      <p><Link to="/">← Back</Link></p>
      <h2>{project ? project.title : "Project"}</h2>
      <form onSubmit={addTask} style={{marginBottom:16}}>
        <input placeholder="Task title" value={newTitle} onChange={e=>setNewTitle(e.target.value)} required />
        <input type="date" value={newDue} onChange={e=>setNewDue(e.target.value)} />
        <button type="submit">Add Task</button>
      </form>

      <ul>
        {tasks.map(t => (
          <li key={t.id} style={{display:'flex', gap:8, alignItems:'center'}}>
            <input type="checkbox" checked={t.isCompleted} onChange={()=>toggle(t)} />
            <span>{t.title} {t.dueDate ? `(due ${new Date(t.dueDate).toLocaleDateString()})` : ""}</span>
            <button onClick={()=>remove(t)}>Delete</button>
          </li>
        ))}
      </ul>

      <div style={{marginTop:24}}>
        <button onClick={runScheduler}>Get Recommended Order</button>
        {order && (
          <ol>
            {order.map((t, i) => <li key={i}>{t}</li>)}
          </ol>
        )}
      </div>
    </div>
  );
}


