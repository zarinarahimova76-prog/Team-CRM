import { useEffect, useState, type FormEvent } from "react";
import { BookOpen, Pencil, Plus, Search, Users } from "lucide-react";
import PageHeader from "../../components/PageHeader";
import Modal from "../../components/Modal";
import { apiGetSubjects, apiGetTeacherGroups, apiRequest, getApiUser, hasApiSession, type ApiGroup, type ApiSubject } from "../../lib/api";

type SubjectForm = { name: string; description: string; groupId: string; teacherUserId: string };
const blankForm: SubjectForm = { name: "", description: "", groupId: "", teacherUserId: "" };

export default function SubjectsPage() {
  const [subjects, setSubjects] = useState<ApiSubject[]>([]);
  const [groups, setGroups] = useState<ApiGroup[]>([]);
  const [query, setQuery] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [editing, setEditing] = useState<ApiSubject | null>(null);
  const [modalOpen, setModalOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [form, setForm] = useState<SubjectForm>(blankForm);
  const apiReady = hasApiSession();
  const user = getApiUser();
  const isTeacher = user?.roles.includes("Teacher") ?? false;
  const canManage = user?.roles.some(role => role === "Admin" || role === "Teacher") ?? false;

  async function load() {
    if (!apiReady) return;
    setLoading(true); setError("");
    try {
      const [items, ownGroups] = await Promise.all([
        apiGetSubjects(),
        isTeacher ? apiGetTeacherGroups().catch(() => []) : Promise.resolve([])
      ]);
      setSubjects(items); setGroups(ownGroups);
    } catch (cause) { setError(cause instanceof Error ? cause.message : "Не удалось загрузить предметы."); }
    finally { setLoading(false); }
  }

  useEffect(() => { void load(); }, [apiReady]);

  function openCreate() { setEditing(null); setForm(blankForm); setModalOpen(true); }
  function openEdit(subject: ApiSubject) {
    setEditing(subject);
    setForm({ name: subject.name, description: subject.description ?? "", groupId: String(subject.groupId), teacherUserId: subject.teacherUserId });
    setModalOpen(true);
  }
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault(); setSaving(true); setError("");
    const payload = { name: form.name.trim(), description: form.description.trim() || null, groupId: Number(form.groupId), ...(isTeacher ? {} : { teacherUserId: form.teacherUserId || null }) };
    try {
      await apiRequest(editing ? `/subjects/${editing.id}` : "/subjects", { method: editing ? "PUT" : "POST", body: JSON.stringify(payload) });
      setModalOpen(false); await load();
    } catch (cause) { setError(cause instanceof Error ? cause.message : "Не удалось сохранить предмет."); }
    finally { setSaving(false); }
  }
  async function remove(subject: ApiSubject) {
    if (!window.confirm(`Удалить предмет «${subject.name}»?`)) return;
    try { await apiRequest(`/subjects/${subject.id}`, { method: "DELETE" }); await load(); }
    catch (cause) { setError(cause instanceof Error ? cause.message : "Не удалось удалить предмет."); }
  }

  const visible = subjects.filter(subject => `${subject.name} ${subject.description ?? ""}`.toLocaleLowerCase().includes(query.toLocaleLowerCase()));

  return <div className="page">
    <PageHeader eyebrow="УЧЕБНЫЙ ПЛАН" title="Предметы" description="Предметы привязаны к учебной группе и преподавателю." action={canManage && apiReady ? <button className="btn btn-primary" onClick={openCreate}><Plus size={17}/> Новый предмет</button> : undefined}/>
    {!apiReady && <div className="feature-notice"><span className="feature-notice-icon"><BookOpen size={18}/></span><div><strong>Каталог предметов подключается через Backend</strong><p>Настройте адрес API и войдите с учётной записью Admin или Teacher, чтобы загружать и редактировать настоящие предметы.</p></div><span className="feature-badge">ОЖИДАЕТ BACKEND</span></div>}
    {apiReady && <>
      <div className="list-toolbar"><label className="search-field"><Search size={17}/><input value={query} onChange={event => setQuery(event.target.value)} placeholder="Найти предмет..."/></label><div className="toolbar-count"><BookOpen size={16}/>{subjects.length} предметов</div></div>
      {error && <div className="inline-error" role="alert">{error}</div>}
      {loading ? <div className="panel state-panel"><span className="spinner"/>Загружаем предметы…</div> : visible.length ? <div className="subject-grid">{visible.map((subject, index) => <article className="subject-card" key={subject.id}><div className={`subject-card-mark subject-mark-${index % 4}`}><BookOpen size={19}/></div><div className="subject-card-content"><div className="subject-card-title"><h2>{subject.name}</h2>{canManage && <div className="row-actions"><button className="icon-button" title="Редактировать" onClick={() => openEdit(subject)}><Pencil size={15}/></button><button className="icon-button danger-hover" title="Удалить" onClick={() => void remove(subject)}>×</button></div>}</div><p>{subject.description || "Описание предмета пока не добавлено."}</p><div className="subject-card-meta"><span><Users size={14}/> Группа #{subject.groupId}</span><span>Преподаватель назначен</span></div></div></article>)}</div> : <div className="panel empty-state"><strong>{query ? "Предметы не найдены" : "Пока нет предметов"}</strong><span>{query ? "Попробуйте изменить поиск." : "Создайте первый предмет для учебной группы."}</span></div>}
    </>}
    {modalOpen && <Modal title={editing ? "Редактировать предмет" : "Новый предмет"} subtitle="Укажите название и назначение предмета." onClose={() => setModalOpen(false)} onSubmit={submit} submitLabel={saving ? "Сохраняем…" : "Сохранить"}>
      <div className="form-grid"><div className="form-field full"><label>Название *</label><input required maxLength={200} value={form.name} onChange={event => setForm(current => ({ ...current, name: event.target.value }))} placeholder="Например, Английский язык"/></div><div className="form-field full"><label>Описание</label><textarea rows={3} maxLength={2000} value={form.description} onChange={event => setForm(current => ({ ...current, description: event.target.value }))} placeholder="Краткое описание предмета"/></div><div className="form-field"><label>Группа ID *</label>{isTeacher && groups.length ? <select required value={form.groupId} onChange={event => setForm(current => ({ ...current, groupId: event.target.value }))}><option value="">Выберите группу</option>{groups.map(group => <option value={group.id} key={group.id}>{group.name}</option>)}</select> : <input required type="number" min="1" value={form.groupId} onChange={event => setForm(current => ({ ...current, groupId: event.target.value }))} placeholder="ID группы"/>}</div>{!isTeacher && <div className="form-field"><label>Teacher User ID *</label><input required value={form.teacherUserId} onChange={event => setForm(current => ({ ...current, teacherUserId: event.target.value }))} placeholder="Guid преподавателя"/></div>}</div>
      {error && <p className="form-error">{error}</p>}
    </Modal>}
  </div>;
}
