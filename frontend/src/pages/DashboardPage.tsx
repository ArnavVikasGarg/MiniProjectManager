import { useEffect, useState } from "react";
import { createProject, deleteProject, listProjects } from "../api/projects";
import type { Project } from "../api/projects";
import { Link } from "react-router-dom";
import { useAuth } from "../auth/AuthContext";

export default function DashboardPage() {
  const [projects, setProjects] = useState<Project[]>([]);
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { email, logout } = useAuth();

  async function load() {
    setLoading(true);
    try { setProjects(await listProjects()); setError(null); }
    catch (e: any) { setError(e.message); }
    finally { setLoading(false); }
  }

  useEffect(() => { load(); }, []);

  async function onCreate(e: React.FormEvent) {
    e.preventDefault();
    await createProject(title, description || undefined);
    setTitle(""); setDescription("");
    await load();
  }

  return (
    <div className="container">
      <div style={{display:'flex',justifyContent:'space-between',alignItems:'center'}}>
        <h2>Projects</h2>
        <div>
          <span style={{marginRight:12}}>{email}</span>
          <button onClick={logout}>Logout</button>
        </div>
      </div>
      <form onSubmit={onCreate} style={{marginBottom:16}}>
        <input placeholder="Project title" value={title} onChange={e=>setTitle(e.target.value)} required />
        <input placeholder="Description (optional)" value={description} onChange={e=>setDescription(e.target.value)} />
        <button type="submit">Create</button>
      </form>
      {loading && <p>Loading...</p>}
      {error && <p style={{color:'red'}}>{error}</p>}
      <ul>
        {projects.map(p => (
          <li key={p.id} style={{display:'flex',justifyContent:'space-between',alignItems:'center'}}>
            <Link to={`/projects/${p.id}`}>{p.title}</Link>
            <button onClick={()=>{deleteProject(p.id).then(load);}}>Delete</button>
          </li>
        ))}
      </ul>
    </div>
  );
}


