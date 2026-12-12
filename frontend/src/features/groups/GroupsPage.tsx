import { useMemo, useState, type FormEvent } from "react";
import { Plus, Search, Pencil, Trash2, Users, CalendarDays } from "lucide-react";
import PageHeader from "../../components/PageHeader";
import Modal from "../../components/Modal";
import { getGroups, getStudents, saveGroups } from "../../lib/storage";
import { formatDate, nextId } from "../../lib/utils";
import type { StudentGroup } from "../../types";

const blank = { name:"", description:"", startDate:new Date().toISOString().slice(0,10), endDate:"", isActive:true };

export default function GroupsPage() {
  const [groups,setGroups]=useState<StudentGroup[]>(getGroups);
  const [students]=useState(getStudents);
  const [query,setQuery]=useState("");
  const [editing,setEditing]=useState<StudentGroup|null>(null);
  const [modalOpen,setModalOpen]=useState(false);
  const [form,setForm]=useState(blank);
  const [deleteTarget,setDeleteTarget]=useState<StudentGroup|null>(null);
  const filtered=useMemo(()=>groups.filter(g=>`${g.name} ${g.description}`.toLowerCase().includes(query.toLowerCase())),[groups,query]);

  function openCreate(){setEditing(null);setForm(blank);setModalOpen(true);}
  function openEdit(g:StudentGroup){setEditing(g);setForm({...g});setModalOpen(true);}
  function submit(event:FormEvent<HTMLFormElement>){event.preventDefault();const item:StudentGroup={id:editing?.id??nextId(groups),...form,name:form.name.trim(),description:form.description.trim()};const updated=editing?groups.map(g=>g.id===editing.id?item:g):[item,...groups];setGroups(updated);saveGroups(updated);setModalOpen(false);}
  function remove(){if(!deleteTarget)return;const updated=groups.filter(g=>g.id!==deleteTarget.id);setGroups(updated);saveGroups(updated);setDeleteTarget(null);}
  const setField=(key:keyof typeof blank,value:string|boolean)=>setForm(current=>({...current,[key]:value}));
  return <div className="page"><PageHeader eyebrow="ORGANIZATION / CLASSES" title="Учебные группы" description="Создавайте группы и следите за составом и сроками обучения." action={<button className="btn btn-primary" onClick={openCreate}><Plus size={17}/> Создать группу</button>}/><div className="demo-data-note">Демо-каталог: сейчас Backend предоставляет преподавателю только список назначенных групп, без общего каталога и CRUD для Admin.</div>
    <div className="list-toolbar"><div className="search-field"><Search size={17}/><input value={query} onChange={e=>setQuery(e.target.value)} placeholder="Поиск по названию или описанию..."/></div><div className="toolbar-count"><Users size={16}/>{groups.length} групп</div></div>
    <div className="groups-grid">{filtered.map((group,index)=>{const members=students.filter(s=>s.groupId===group.id);return <article className="group-card" key={group.id}><div className={`group-card-accent accent-${index%4}`}/><div className="group-card-top"><div className={`group-symbol large symbol-${index%4}`}>{group.name.slice(0,1)}</div><div className="group-card-actions"><button className="icon-button" title="Редактировать" onClick={()=>openEdit(group)}><Pencil size={16}/></button><button className="icon-button danger-hover" title="Удалить" onClick={()=>setDeleteTarget(group)}><Trash2 size={16}/></button></div></div><div className="group-card-title"><h3>{group.name}</h3><span className={`status ${group.isActive?"status-active":"status-graduated"}`}><i/>{group.isActive?"Активна":"Завершена"}</span></div><p className="group-description">{group.description||"Описание не добавлено."}</p><div className="group-card-meta"><div><Users size={16}/><span><strong>{members.length}</strong> студентов</span></div><div><CalendarDays size={16}/><span>{formatDate(group.startDate)} — {formatDate(group.endDate)}</span></div></div><div className="group-card-footer"><div className="member-stack">{members.slice(0,4).map((s,i)=><span key={s.id} className={`mini-avatar mini-${i%4}`}>{s.firstName[0]}{s.lastName[0]}</span>)}{members.length>4&&<span className="mini-avatar mini-more">+{members.length-4}</span>}{members.length===0&&<span className="muted small-text">Пока нет участников</span>}</div><span className="group-id">GROUP #{String(group.id).padStart(3,"0")}</span></div></article>})}</div>
    {filtered.length===0&&<div className="panel empty-state"><strong>Группы не найдены</strong><span>Попробуйте изменить поисковый запрос.</span></div>}
    {modalOpen&&<Modal title={editing?"Редактировать группу":"Новая группа"} subtitle="Укажите название и период обучения." onClose={()=>setModalOpen(false)} onSubmit={submit}><div className="form-grid"><div className="form-field full"><label>Название группы *</label><input required value={form.name} onChange={e=>setField("name",e.target.value)} placeholder="Например, Backend — BE-25"/></div><div className="form-field full"><label>Описание</label><textarea rows={3} value={form.description} onChange={e=>setField("description",e.target.value)} placeholder="Кратко о направлении обучения"/></div><div className="form-field"><label>Дата начала *</label><input required type="date" value={form.startDate} onChange={e=>setField("startDate",e.target.value)}/></div><div className="form-field"><label>Дата окончания</label><input type="date" value={form.endDate} onChange={e=>setField("endDate",e.target.value)}/></div><div className="form-field full"><label className="checkbox-label"><input type="checkbox" checked={form.isActive} onChange={e=>setField("isActive",e.target.checked)}/> Группа активна</label></div></div></Modal>}
    {deleteTarget&&<Modal title="Удалить группу?" subtitle={`Группа «${deleteTarget.name}» будет удалена.`} onClose={()=>setDeleteTarget(null)} onSubmit={e=>{e.preventDefault();remove();}} submitLabel="Удалить"><p className="delete-warning">В демо-режиме студенты останутся в списке, но будут отображаться без группы. В настоящем Backend правило удаления нужно согласовать.</p></Modal>}
  </div>;
}
