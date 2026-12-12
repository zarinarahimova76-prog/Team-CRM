import { useMemo, useState, type FormEvent } from "react";
import { Plus, Search, SlidersHorizontal, Pencil, Trash2, X } from "lucide-react";
import PageHeader from "../../components/PageHeader";
import Modal from "../../components/Modal";
import { getGroups, getStudents, saveStudents } from "../../lib/storage";
import { formatDate, initials, nextId } from "../../lib/utils";
import type { Student, StudentStatus } from "../../types";

const blank = { firstName: "", lastName: "", email: "", phone: "", groupId: "", status: "Active" as StudentStatus, joinedAt: new Date().toISOString().slice(0,10) };

export default function StudentsPage() {
  const [students,setStudents] = useState<Student[]>(getStudents);
  const [groups] = useState(getGroups);
  const [query,setQuery] = useState("");
  const [groupFilter,setGroupFilter] = useState("all");
  const [statusFilter,setStatusFilter] = useState("all");
  const [editing,setEditing] = useState<Student | null>(null);
  const [modalOpen,setModalOpen] = useState(false);
  const [form,setForm] = useState(blank);
  const [deleteTarget,setDeleteTarget] = useState<Student | null>(null);

  const filtered = useMemo(() => students.filter(s => {
    const text = `${s.firstName} ${s.lastName} ${s.email} ${s.phone}`.toLowerCase();
    return text.includes(query.toLowerCase()) && (groupFilter === "all" || String(s.groupId ?? "") === groupFilter) && (statusFilter === "all" || s.status === statusFilter);
  }),[students,query,groupFilter,statusFilter]);

  function openCreate(){setEditing(null);setForm(blank);setModalOpen(true);}
  function openEdit(student:Student){setEditing(student);setForm({...student,groupId:student.groupId === null ? "" : String(student.groupId)});setModalOpen(true);}
  function submit(event:FormEvent<HTMLFormElement>){event.preventDefault();const item:Student={id:editing?.id ?? nextId(students),firstName:form.firstName.trim(),lastName:form.lastName.trim(),email:form.email.trim(),phone:form.phone.trim(),groupId:form.groupId ? Number(form.groupId) : null,status:form.status,joinedAt:form.joinedAt};const updated=editing?students.map(s=>s.id===editing.id?item:s):[item,...students];setStudents(updated);saveStudents(updated);setModalOpen(false);}
  function remove(){if(!deleteTarget)return;const updated=students.filter(s=>s.id!==deleteTarget.id);setStudents(updated);saveStudents(updated);setDeleteTarget(null);}
  const setField = (key:keyof typeof blank,value:string) => setForm(current=>({...current,[key]:value}));

  return <div className="page"><PageHeader eyebrow="PEOPLE / DIRECTORY" title="Студенты" description="Управляйте списком студентов, их контактами и обучением." action={<button className="btn btn-primary" onClick={openCreate}><Plus size={17}/> Добавить студента</button>}/>
    <div className="list-toolbar"><div className="search-field"><Search size={17}/><input value={query} onChange={e=>setQuery(e.target.value)} placeholder="Поиск по имени, email или телефону..."/>{query && <button className="clear-search" onClick={()=>setQuery("")}><X size={15}/></button>}</div><div className="filter-control"><SlidersHorizontal size={16}/><select value={groupFilter} onChange={e=>setGroupFilter(e.target.value)}><option value="all">Все группы</option>{groups.map(g=><option key={g.id} value={g.id}>{g.name}</option>)}</select></div><select className="select-control" value={statusFilter} onChange={e=>setStatusFilter(e.target.value)}><option value="all">Все статусы</option><option value="Active">Активные</option><option value="On leave">На паузе</option><option value="Graduated">Выпускники</option></select></div>
    <div className="panel directory-panel"><div className="directory-top"><div><strong>{filtered.length} студентов</strong><span> из {students.length} записей</span></div><span className="directory-caption">ОБНОВЛЕНО ТОЛЬКО ЧТО</span></div><div className="table-wrap"><table className="directory-table"><thead><tr><th>СТУДЕНТ</th><th>КОНТАКТЫ</th><th>ГРУППА</th><th>ДАТА ДОБАВЛЕНИЯ</th><th>СТАТУС</th><th></th></tr></thead><tbody>{filtered.map(s=>{const group=groups.find(g=>g.id===s.groupId);return <tr key={s.id}><td><div className="person-cell"><div className="avatar avatar-blue">{initials(s.firstName,s.lastName)}</div><div><strong>{s.firstName} {s.lastName}</strong><span>ID: #{String(s.id).padStart(4,"0")}</span></div></div></td><td><div className="contact-cell"><strong>{s.email}</strong><span>{s.phone || "Телефон не указан"}</span></div></td><td>{group?<span className="group-tag">{group.name}</span>:<span className="muted">Без группы</span>}</td><td>{formatDate(s.joinedAt)}</td><td><span className={`status status-${s.status==="Active"?"active":s.status==="On leave"?"leave":"graduated"}`}><i/>{s.status==="Active"?"Активен":s.status==="On leave"?"На паузе":"Выпускник"}</span></td><td><div className="row-actions"><button className="icon-button" title="Редактировать" onClick={()=>openEdit(s)}><Pencil size={16}/></button><button className="icon-button danger-hover" title="Удалить" onClick={()=>setDeleteTarget(s)}><Trash2 size={16}/></button></div></td></tr>})}</tbody></table>{filtered.length===0&&<div className="empty-state"><div className="empty-icon"><Search size={22}/></div><strong>Ничего не найдено</strong><span>Измените запрос или фильтры.</span></div>}</div></div>
    {modalOpen&&<Modal title={editing?"Редактировать студента":"Новый студент"} subtitle="Заполните основные данные студента." onClose={()=>setModalOpen(false)} onSubmit={submit}><div className="form-grid"><div className="form-field"><label>Имя *</label><input required value={form.firstName} onChange={e=>setField("firstName",e.target.value)} placeholder="Например, Амина"/></div><div className="form-field"><label>Фамилия *</label><input required value={form.lastName} onChange={e=>setField("lastName",e.target.value)} placeholder="Например, Каримова"/></div><div className="form-field full"><label>Email *</label><input required type="email" value={form.email} onChange={e=>setField("email",e.target.value)} placeholder="student@example.com"/></div><div className="form-field"><label>Телефон</label><input value={form.phone} onChange={e=>setField("phone",e.target.value)} placeholder="+992 ..."/></div><div className="form-field"><label>Группа</label><select value={form.groupId} onChange={e=>setField("groupId",e.target.value)}><option value="">Без группы</option>{groups.map(g=><option key={g.id} value={g.id}>{g.name}</option>)}</select></div><div className="form-field"><label>Статус</label><select value={form.status} onChange={e=>setField("status",e.target.value)}><option value="Active">Активен</option><option value="On leave">На паузе</option><option value="Graduated">Выпускник</option></select></div><div className="form-field"><label>Дата добавления</label><input type="date" value={form.joinedAt} onChange={e=>setField("joinedAt",e.target.value)}/></div></div></Modal>}
    {deleteTarget&&<Modal title="Удалить студента?" subtitle={`${deleteTarget.firstName} ${deleteTarget.lastName} будет удалён из демо-списка.`} onClose={()=>setDeleteTarget(null)} onSubmit={e=>{e.preventDefault();remove();}} submitLabel="Удалить"><p className="delete-warning">Это действие нельзя отменить.</p></Modal>}
  </div>;
}