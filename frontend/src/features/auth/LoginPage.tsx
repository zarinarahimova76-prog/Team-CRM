import { useState, type FormEvent } from "react";
import { useNavigate } from "react-router-dom";
import { ArrowRight, LockKeyhole, Mail, Users } from "lucide-react";
import { saveDemoUser } from "../../lib/storage";
import { apiLogin, isApiConfigured, saveApiSession } from "../../lib/api";

export default function LoginPage() {
  const [email, setEmail] = useState("admin@teamcrm.local");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const navigate = useNavigate();

  async function submit(event: FormEvent) {
    event.preventDefault();
    setError("");
    if (!email.includes("@") || password.length < 4) { setError("Введите корректный email и пароль."); return; }
    if (isApiConfigured()) {
      try {
        const session = await apiLogin(email, password);
        saveApiSession(session);
        saveDemoUser(session.user.email);
        navigate("/");
      } catch (cause) {
        setError(cause instanceof Error ? cause.message : "Не удалось войти.");
      }
      return;
    }
    saveDemoUser(email);
    navigate("/");
  }

  return <div className="login-screen"><div className="login-decoration decoration-one"/><div className="login-decoration decoration-two"/><div className="login-card"><div className="login-brand"><div className="brand-mark">T</div><strong>team<span>crm</span></strong></div><div className="login-intro"><div className="login-icon"><Users size={22}/></div><p className="eyebrow">WELCOME BACK</p><h1>С возвращением</h1><p className="muted">Войдите в рабочее пространство Team CRM.</p></div><form onSubmit={submit} className="login-form"><label>Email</label><div className="field-icon"><Mail size={17}/><input type="email" value={email} onChange={e => setEmail(e.target.value)} placeholder="name@company.com" required/></div><label>Пароль</label><div className="field-icon"><LockKeyhole size={17}/><input type="password" value={password} onChange={e => setPassword(e.target.value)} placeholder="Введите пароль" required minLength={4}/></div>{error && <p className="form-error">{error}</p>}<button className="btn btn-primary login-submit">Войти в систему <ArrowRight size={17}/></button></form>{isApiConfigured() ? <div className="demo-hint"><span className="status-dot"/> Вход проверяется Backend API. Пароль используется только для запроса входа.</div> : <div className="demo-hint"><span className="status-dot"/> Демо-доступ: любой корректный email и пароль от 4 символов</div>}<p className="login-foot">© 2026 Team CRM · Student management platform</p></div></div>;
}
