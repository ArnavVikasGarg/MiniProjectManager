import { FormEvent, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../auth/AuthContext";

export default function RegisterPage() {
  const { register } = useAuth();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null); setLoading(true);
    try {
      await register(email, password);
      navigate("/");
    } catch (err: any) {
      setError(err.message || "Register failed");
    } finally { setLoading(false); }
  }

  return (
    <div className="container">
      <h2>Register</h2>
      <form onSubmit={onSubmit}>
        <input placeholder="Email" value={email} onChange={e=>setEmail(e.target.value)} required />
        <input placeholder="Password (min 6)" type="password" value={password} onChange={e=>setPassword(e.target.value)} required />
        <button disabled={loading} type="submit">{loading?"Creating...":"Create account"}</button>
      </form>
      {error && <p style={{color:'red'}}>{error}</p>}
      <p>Have an account? <Link to="/login">Login</Link></p>
    </div>
  );
}


