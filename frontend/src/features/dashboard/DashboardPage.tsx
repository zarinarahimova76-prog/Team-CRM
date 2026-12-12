import { useEffect, useMemo, useState } from "react";
import { Activity, ArrowRight, BookOpen, Layers3, Plus, Users } from "lucide-react";
import { Link } from "react-router-dom";
import PageHeader from "../../components/PageHeader";
import StatCard from "../../components/StatCard";
import { apiGetGrades, apiGetStudents, apiGetSubjects, apiGetTeacherGroups, apiRequest, getApiUser, hasApiSession, type ApiGrade, type ApiStudent, type ApiSubject, type DashboardSummary } from "../../lib/api";
import { getGroups, getStudents } from "../../lib/storage";
import { formatDate, initials } from "../../lib/utils";

export default function DashboardPage() {
  const apiReady = hasApiSession();
  const apiUser = getApiUser();
  const isStudent = apiUser?.roles.includes("Student") ?? false;
  const [summary, setSummary] = useState<DashboardSummary | null>(null);
  const [subjects, setSubjects] = useState<ApiSubject[]>([]);
  const [grades, setGrades] = useState<ApiGrade[]>([]);
  const [students, setStudents] = useState<ApiStudent[]>([]);
  const [teacherGroupCount, setTeacherGroupCount] = useState<number | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!apiReady) return;
    let cancelled = false;
    setLoading(true); setError("");
    const gradesRequest = isStudent ? apiRequest<ApiGrade[]>("/grades/me") : apiGetGrades();
    const requests: Promise<unknown>[] = [apiGetSubjects(), gradesRequest];
    if (!isStudent) requests.push(apiGetStudents());
    if (apiUser?.roles.includes("Admin")) requests.push(apiRequest<DashboardSummary>("/dashboard"));
    if (apiUser?.roles.includes("Teacher")) requests.push(apiGetTeacherGroups());
    Promise.all(requests).then(results => {
      if (cancelled) return;
      setSubjects(results[0] as ApiSubject[]);
      setGrades(results[1] as ApiGrade[]);
      if (!isStudent) setStudents((results[2] as { students: ApiStudent[] }).students);
      if (apiUser?.roles.includes("Admin")) setSummary(results[3] as DashboardSummary);
      if (apiUser?.roles.includes("Teacher")) setTeacherGroupCount((results[3] as { length: number }).length);
    }).catch(cause => { if (!cancelled) setError(cause instanceof Error ? cause.message : "Не удалось загрузить обзор."); })
      .finally(() => { if (!cancelled) setLoading(false); });
    return () => { cancelled = true; };
  }, [apiReady, isStudent]);

  const localStudents = getStudents();
  const localGroups = getGroups();
  const studentCount = apiReady ? summary?.totalStudents ?? (isStudent ? "—" : students.length) : localStudents.length;
  const groupCount = apiReady ? summary?.totalGroups ?? teacherGroupCount ?? "—" : localGroups.length;
  const subjectCount = apiReady ? subjects.length : "—";
  const average = grades.length ? (grades.reduce((sum, grade) => sum + grade.score, 0) / grades.length).toFixed(1) : "—";
  const recentGrades = useMemo(() => [...grades].sort((a, b) => b.date.localeCompare(a.date) || b.createdAtUtc.localeCompare(a.createdAtUtc)).slice(0, 6), [grades]);
  const studentName = (studentId: number) => students.find(student => student.id === studentId)
    ? `${students.find(student => student.id === studentId)?.firstName} ${students.find(student => student.id === studentId)?.lastName}`
    : `Студент #${studentId}`;
  const subjectName = (subjectId: number) => subjects.find(subject => subject.id === subjectId)?.name ?? `Предмет #${subjectId}`;

  return <div className="page">
    <PageHeader eyebrow="OVERVIEW" title="Добро пожаловать!" description="Основные показатели учебного пространства — в одном обзоре." action={<Link className="btn btn-primary" to="/students"><Plus size={17}/> Студенты</Link>}/>
    {error && <div className="inline-error" role="alert">{error}</div>}
    <div className="welcome-banner"><div><span className="banner-kicker">TEAM CRM / CONTROL CENTER</span><h2>Ваш учебный процесс.<br/><em>В одном пространстве.</em></h2><p>{apiReady ? "Данные загружаются из Backend." : "Демо-пространство для управления учебным процессом."}</p><Link to="/grades" className="banner-link">Открыть журнал оценок <ArrowRight size={16}/></Link></div><div className="banner-art"><div className="art-ring ring-one"/><div className="art-ring ring-two"/><div className="art-card"><div className="art-card-top"><span/> LIVE OVERVIEW</div><div className="art-bars"><i/><i/><i/><i/><i/><i/><i/></div><div className="art-card-bottom"><b>{loading ? "…" : studentCount}</b><span>студентов</span></div></div><div className="art-orbit orbit-a"/><div className="art-orbit orbit-b"/></div></div>
    <div className="section-title-row"><div><h2>Обзор показателей</h2><p>{apiReady ? "Данные с учётом вашей роли" : "Локальные демонстрационные данные"}</p></div><span className="live-label"><i/> {apiReady ? "BACKEND" : "ДЕМО-РЕЖИМ"}</span></div>
    <div className="stats-grid">
      <StatCard label="Студенты" value={loading ? "…" : studentCount} hint={apiReady ? "Доступные записи" : "Демонстрационный список"} icon={Users} tone="blue"/>
      <StatCard label="Группы" value={loading ? "…" : groupCount} hint={apiReady ? "В области доступа" : "Демо-группы"} icon={Layers3} tone="violet"/>
      <StatCard label="Предметы" value={loading ? "…" : subjectCount} hint={apiReady ? "Назначенные предметы" : "Подключите Backend"} icon={BookOpen} tone="green"/>
      <StatCard label="Средняя оценка" value={loading ? "…" : average} hint={grades.length ? `${grades.length} ежедневных оценок` : "Оценок пока нет"} icon={Activity} tone="orange"/>
    </div>
    {!apiReady && <div className="demo-data-note">Числа студентов и групп взяты из демонстрационного набора. Оценки не придуманы: средний балл и последние оценки появятся после подключения Backend.</div>}
    {apiReady && summary && <div className="dashboard-meta-strip"><span>{summary.activeGroups} активных групп</span><span>{summary.studentsWithoutGroup} студентов без группы</span></div>}
    <section className="panel recent-grades-panel"><div className="panel-heading"><div><h3>Последние оценки</h3><p>Последние записи ежедневного журнала</p></div><Link to="/grades" className="text-link">Открыть журнал <ArrowRight size={15}/></Link></div>
      {loading ? <div className="state-panel"><span className="spinner"/>Загружаем оценки…</div> : recentGrades.length ? <div className="table-wrap"><table><thead><tr><th>СТУДЕНТ</th><th>ПРЕДМЕТ</th><th>ДАТА</th><th>ОЦЕНКА</th></tr></thead><tbody>{recentGrades.map(grade => <tr key={grade.id}><td><div className="person-cell"><div className="avatar avatar-blue">{initials(studentName(grade.studentId), "")}</div><div><strong>{studentName(grade.studentId)}</strong><span>Группа #{grade.groupId}</span></div></div></td><td>{subjectName(grade.subjectId)}</td><td>{formatDate(grade.date)}</td><td><span className="grade-pill">{grade.score}<small>/5</small></span></td></tr>)}</tbody></table></div> : <div className="empty-state"><strong>{error ? "Не удалось загрузить оценки" : "Пока нет оценок"}</strong><span>{error ? "Проверьте Backend и попробуйте обновить страницу." : apiReady ? "Сохранённые оценки появятся здесь." : "Для демо нет выдуманных оценок."}</span></div>}
    </section>
  </div>;
}
