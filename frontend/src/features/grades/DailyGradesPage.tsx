import { useEffect, useMemo, useState } from "react";
import { CalendarDays, ClipboardList, Save, ShieldCheck } from "lucide-react";
import PageHeader from "../../components/PageHeader";
import { getGroups, getStudents } from "../../lib/storage";
import { apiGetGrades, apiGetStudents, apiGetSubjects, apiGetTeacherGroups, apiRequest, getApiUser, hasApiSession, type ApiGrade, type ApiGroup, type ApiStudent, type ApiSubject } from "../../lib/api";
import type { StudentGroup } from "../../types";

const demoSubjects = ["Демо-предмет: математика", "Демо-предмет: английский", "Демо-предмет: программирование"];
const localDate = (date: Date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}-${String(date.getDate()).padStart(2, "0")}`;
function mondayOf(date: Date) { const day = date.getDay(); const result = new Date(date); result.setDate(date.getDate() - (day === 0 ? 6 : day - 1)); return result; }
const demoGroups = getGroups();
const demoStudents = getStudents();

export default function DailyGradesPage() {
  const apiReady = hasApiSession();
  const user = getApiUser();
  const isStudent = user?.roles.includes("Student") ?? false;
  const isAdmin = user?.roles.includes("Admin") ?? false;
  const isTeacher = user?.roles.includes("Teacher") ?? false;
  const [groups, setGroups] = useState<ApiGroup[]>([]);
  const [students, setStudents] = useState<ApiStudent[]>([]);
  const [subjects, setSubjects] = useState<ApiSubject[]>([]);
  const [grades, setGrades] = useState<ApiGrade[]>([]);
  const [groupId, setGroupId] = useState("");
  const [subjectId, setSubjectId] = useState("");
  const [week, setWeek] = useState(localDate(mondayOf(new Date())));
  const [drafts, setDrafts] = useState<Record<string, string>>({});
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!apiReady || !isTeacher) return;
    apiGetTeacherGroups().then(items => { setGroups(items); if (items.length) setGroupId(String(items[0].id)); }).catch(cause => setError(cause instanceof Error ? cause.message : "Не удалось загрузить группы."));
  }, [apiReady, isTeacher]);

  useEffect(() => {
    if (!apiReady || !isStudent) return;
    apiGetSubjects().then(setSubjects).catch(cause => setError(cause instanceof Error ? cause.message : "Не удалось загрузить предметы."));
  }, [apiReady, isStudent]);

  useEffect(() => {
    if (!apiReady || !groupId || isStudent) return;
    let cancelled = false;
    setLoading(true); setError(""); setSubjectId(""); setSubjects([]); setStudents([]); setGrades([]);
    Promise.all([apiGetSubjects(Number(groupId)), apiGetStudents()]).then(([subjectItems, studentPage]) => {
      if (cancelled) return;
      setSubjects(subjectItems);
      setStudents(studentPage.students.filter(student => student.groupId === Number(groupId)));
    }).catch(cause => { if (!cancelled) setError(cause instanceof Error ? cause.message : "Не удалось загрузить журнал."); })
      .finally(() => { if (!cancelled) setLoading(false); });
    return () => { cancelled = true; };
  }, [apiReady, groupId, isStudent]);

  const weekStart = useMemo(() => localDate(mondayOf(new Date(`${week}T12:00:00`))), [week]);
  const dates = useMemo(() => Array.from({ length: 6 }, (_, index) => { const date = new Date(`${weekStart}T12:00:00`); date.setDate(date.getDate() + index); return localDate(date); }), [weekStart]);

  useEffect(() => {
    if (!apiReady || !subjectId || (!groupId && !isStudent)) return;
    let cancelled = false;
    setLoading(true); setError("");
    const request = isStudent
      ? apiRequest<ApiGrade[]>(`/grades/me?subjectId=${subjectId}&fromDate=${dates[0]}&toDate=${dates[5]}`)
      : apiGetGrades({ groupId: Number(groupId), subjectId: Number(subjectId), fromDate: dates[0], toDate: dates[5] });
    request.then(items => { if (!cancelled) { setGrades(items); setDrafts({}); } })
      .catch(cause => { if (!cancelled) setError(cause instanceof Error ? cause.message : "Не удалось загрузить оценки."); })
      .finally(() => { if (!cancelled) setLoading(false); });
    return () => { cancelled = true; };
  }, [apiReady, groupId, subjectId, dates, isStudent]);

  const ownStudentId = isStudent ? grades[0]?.studentId : undefined;
  const visibleStudents = apiReady
    ? isStudent ? ownStudentId ? [{ id: ownStudentId, firstName: "Мои оценки", lastName: "" }] : [] : students
    : demoStudents.filter(student => !groupId || String(student.groupId) === groupId);
  const visibleGroups: (ApiGroup | StudentGroup)[] = apiReady && isTeacher ? groups : demoGroups;
  const subjectOptions = apiReady ? subjects : demoSubjects.map((name, index) => ({ id: index + 1, name, groupId: Number(groupId) || 0, description: "Демонстрационный предмет", teacherUserId: "", createdAtUtc: "", updatedAtUtc: "" }));
  const getGrade = (studentId: number, date: string) => grades.find(item => item.studentId === studentId && item.date === date);
  const cellKey = (studentId: number, date: string) => `${studentId}:${date}`;
  const changedCount = Object.keys(drafts).length;

  async function saveGrades() {
    if (!apiReady || !subjectId || !groupId) return;
    setSaving(true); setError("");
    try {
      for (const [key, value] of Object.entries(drafts)) {
        const [studentIdText, date] = key.split(":");
        const studentId = Number(studentIdText);
        const existing = getGrade(studentId, date);
        if (value === "") {
          if (existing && isAdmin) await apiRequest(`/grades/${existing.id}`, { method: "DELETE" });
          else if (existing) throw new Error("Teacher не может удалять уже сохранённые оценки. Очистить запись может Admin.");
          continue;
        }
        if (existing) await apiRequest(`/grades/${existing.id}`, { method: "PUT", body: JSON.stringify({ score: Number(value), comment: existing.comment }) });
        else await apiRequest("/grades", { method: "POST", body: JSON.stringify({ studentId, subjectId: Number(subjectId), date, score: Number(value), comment: null }) });
      }
      const fresh = await apiGetGrades({ groupId: Number(groupId), subjectId: Number(subjectId), fromDate: dates[0], toDate: dates[5] });
      setGrades(fresh); setDrafts({});
    } catch (cause) { setError(cause instanceof Error ? cause.message : "Не удалось сохранить оценки."); }
    finally { setSaving(false); }
  }

  return <div className="page">
    <PageHeader eyebrow="ОЦЕНИВАНИЕ / ЖУРНАЛ" title="Ежедневные оценки" description="Оценки от 0 до 5 за учебные дни с понедельника по субботу." action={apiReady && !isStudent ? <button className="btn btn-primary" disabled={!changedCount || saving} onClick={() => void saveGrades()}><Save size={16}/>{saving ? "Сохраняем…" : `Сохранить${changedCount ? ` · ${changedCount}` : ""}`}</button> : undefined}/>
    {!apiReady && <div className="feature-notice"><span className="feature-notice-icon"><ShieldCheck size={18}/></span><div><strong>Демонстрационный журнал</strong><p>Можно посмотреть таблицу и изменить черновые ячейки. Эти значения не сохраняются и не являются оценками студентов. Для записи войдите через Backend.</p></div><span className="feature-badge">НЕ СОХРАНЯЕТСЯ</span></div>}
    {apiReady && isAdmin && <div className="feature-notice compact-notice"><div><strong>Каталог групп для Admin пока отсутствует в API</strong><p>Введите ID существующей группы. Учитель выбирает только назначенные ему группы.</p></div><span className="feature-badge">API</span></div>}
    {apiReady && isStudent && <div className="feature-notice compact-notice"><div><strong>Режим просмотра</strong><p>Оценки загружаются только для вашей учётной записи. Редактирование недоступно.</p></div></div>}
    <div className="grade-toolbar panel">{!isStudent ? <label className="form-field"><span>Группа</span>{apiReady && isAdmin ? <input type="number" min="1" value={groupId} onChange={event => setGroupId(event.target.value)} placeholder="ID группы"/> : <select value={groupId} onChange={event => setGroupId(event.target.value)}><option value="">Выберите группу</option>{visibleGroups.map(group => <option value={group.id} key={group.id}>{group.name}</option>)}</select>}</label> : <div className="form-field"><span>Доступ</span><div className="grade-access-label">Только ваш профиль</div></div>}<label className="form-field"><span>Предмет</span><select value={subjectId} onChange={event => setSubjectId(event.target.value)} disabled={apiReady && !subjects.length}><option value="">Выберите предмет</option>{subjectOptions.map(subject => <option value={subject.id} key={subject.id}>{subject.name}</option>)}</select></label><label className="form-field"><span>Неделя (понедельник)</span><div className="week-input"><CalendarDays size={15}/><input type="date" value={weekStart} onChange={event => setWeek(event.target.value)}/></div></label></div>
    {error && <div className="inline-error" role="alert">{error}</div>}
    <section className="panel gradebook-panel"><div className="gradebook-heading"><div><h2><ClipboardList size={18}/> Журнал группы</h2><p>{apiReady ? "Данные загружены из Backend." : "Демо-данные студентов; оценки не сохраняются."}</p></div><span className="feature-badge">{apiReady ? "BACKEND" : "DEMO"}</span></div>
      {!subjectId || (!groupId && !isStudent) ? <div className="state-panel">{isStudent ? "Выберите предмет, чтобы открыть историю." : "Выберите группу и предмет, чтобы открыть журнал."}</div> : loading ? <div className="state-panel"><span className="spinner"/>Загружаем журнал…</div> : !visibleStudents.length ? <div className="state-panel">{isStudent ? "Для выбранного предмета пока нет оценок." : "В выбранной группе пока нет студентов."}</div> : <div className="table-wrap grade-table-wrap"><table className="grade-table"><thead><tr><th className="grade-student-col">СТУДЕНТ</th>{dates.map((date, index) => <th key={date}><span>{["ПН", "ВТ", "СР", "ЧТ", "ПТ", "СБ"][index]}</span><small>{date.slice(8, 10)}.{date.slice(5, 7)}</small></th>)}</tr></thead><tbody>{visibleStudents.map(student => { const studentId = student.id; const firstName = student.firstName; const lastName = student.lastName; return <tr key={studentId}><td><strong>{firstName} {lastName}</strong><small>#{studentId}</small></td>{dates.map(date => { const key = cellKey(studentId, date); const grade = apiReady ? getGrade(studentId, date) : undefined; const value = drafts[key] ?? (grade ? String(grade.score) : ""); return <td key={date}><select className={`grade-cell ${value !== "" ? "has-score" : ""}`} aria-label={`${firstName} ${lastName}, ${date}`} value={value} disabled={isStudent} onChange={event => setDrafts(current => ({ ...current, [key]: event.target.value }))}><option value="" disabled={Boolean(apiReady && grade && !isAdmin)}>—</option>{[0, 1, 2, 3, 4, 5].map(score => <option value={score} key={score}>{score}</option>)}</select></td>; })}</tr>; })}</tbody></table></div>}
      {apiReady && !isStudent && <p className="gradebook-footnote">Пустая ячейка означает отсутствие оценки. Сохранённую оценку Teacher может изменить; удалять запись может Admin.</p>}
    </section>
  </div>;
}
