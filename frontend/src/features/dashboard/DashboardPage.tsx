import { ArrowUpRight, ArrowRight, Users, Layers3, UserCheck, Activity, Plus } from "lucide-react";
import { Link } from "react-router-dom";
import PageHeader from "../../components/PageHeader";
import StatCard from "../../components/StatCard";
import { getGroups, getStudents } from "../../lib/storage";
import { formatDate, initials } from "../../lib/utils";

export default function DashboardPage() {
  const students = getStudents();
  const groups = getGroups();
  const activeStudents = students.filter(s => s.status === "Active").length;
  const activeGroups = groups.filter(g => g.isActive).length;
  const recent = [...students].sort((a,b) => b.joinedAt.localeCompare(a.joinedAt)).slice(0,5);

  return <div className="page">
    <PageHeader eyebrow="OVERVIEW" title="Добро пожаловать!" description="Вот что происходит в вашем учебном пространстве сегодня." action={<Link className="btn btn-primary" to="/students"><Plus size={17}/> Добавить студента</Link>}/>
    <div className="welcome-banner"><div><span className="banner-kicker">TEAM CRM / CONTROL CENTER</span><h2>Ваш учебный процесс.<br/><em>В одном пространстве.</em></h2><p>Следите за студентами, группами и активностью команды.</p><Link to="/groups" className="banner-link">Посмотреть группы <ArrowUpRight size={16}/></Link></div><div className="banner-art"><div className="art-ring ring-one"/><div className="art-ring ring-two"/><div className="art-card"><div className="art-card-top"><span/> LIVE OVERVIEW</div><div className="art-bars"><i/><i/><i/><i/><i/><i/><i/></div><div className="art-card-bottom"><b>{students.length}</b><span>студентов в системе</span></div></div><div className="art-orbit orbit-a"/><div className="art-orbit orbit-b"/></div></div>
    <div className="section-title-row"><div><h2>Обзор показателей</h2><p>Ключевые данные вашей организации</p></div><span className="live-label"><i/> ДЕМО-ДАННЫЕ</span></div>
    <div className="stats-grid">
      <StatCard label="Всего студентов" value={students.length} hint="Все записи в системе" icon={Users} tone="blue"/>
      <StatCard label="Активные студенты" value={activeStudents} hint={`${students.length ? Math.round(activeStudents/students.length*100) : 0}% от общего числа`} icon={UserCheck} tone="green"/>
      <StatCard label="Всего групп" value={groups.length} hint={`${activeGroups} активных групп`} icon={Layers3} tone="violet"/>
      <StatCard label="Активность" value="Онлайн" hint="Интерфейс работает локально" icon={Activity} tone="orange"/>
    </div>
    <div className="dashboard-grid"><section className="panel recent-panel"><div className="panel-heading"><div><h3>Последние студенты</h3><p>Недавно добавленные в систему</p></div><Link to="/students" className="text-link">Все студенты <ArrowRight size={15}/></Link></div><div className="table-wrap"><table><thead><tr><th>СТУДЕНТ</th><th>ГРУППА</th><th>ДАТА ДОБАВЛЕНИЯ</th><th>СТАТУС</th></tr></thead><tbody>{recent.map(student => { const group = groups.find(g => g.id === student.groupId); return <tr key={student.id}><td><div className="person-cell"><div className="avatar avatar-blue">{initials(student.firstName,student.lastName)}</div><div><strong>{student.firstName} {student.lastName}</strong><span>{student.email}</span></div></div></td><td><span className="group-tag">{group?.name ?? "Без группы"}</span></td><td>{formatDate(student.joinedAt)}</td><td><span className={`status status-${student.status === "Active" ? "active" : student.status === "On leave" ? "leave" : "graduated"}`}><i/>{student.status === "Active" ? "Активен" : student.status === "On leave" ? "На паузе" : "Выпускник"}</span></td></tr>; })}</tbody></table>{recent.length === 0 && <div className="empty-state">Пока нет студентов</div>}</div></section>
    <section className="panel groups-summary"><div className="panel-heading"><div><h3>Ваши группы</h3><p>Сводка по направлениям</p></div><Link to="/groups" className="icon-link"><ArrowUpRight size={18}/></Link></div><div className="group-summary-list">{groups.slice(0,4).map((group,index) => { const count = students.filter(s => s.groupId === group.id).length; return <div className="group-summary-item" key={group.id}><div className={`group-symbol symbol-${index%4}`}>{group.name.slice(0,1)}</div><div className="group-summary-copy"><strong>{group.name}</strong><span>{count} студентов</span></div><span className={`mini-status ${group.isActive ? "mini-active" : ""}`}>{group.isActive ? "Активна" : "Завершена"}</span></div>; })}</div><Link to="/groups" className="all-groups-link">Управление группами <ArrowRight size={15}/></Link></section></div>
  </div>;
}