import { useEffect, useMemo, useState } from "react";
import { Calculator, CalendarDays, Gift, ShieldCheck } from "lucide-react";
import PageHeader from "../../components/PageHeader";
import { apiGetGrades, apiGetStudents, apiGetSubjects, apiGetTeacherGroups, getApiUser, hasApiSession, type ApiGrade, type ApiGroup, type ApiStudent, type ApiSubject } from "../../lib/api";
import { getGroups, getStudents } from "../../lib/storage";

const dateText = (value: Date) => `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, "0")}-${String(value.getDate()).padStart(2, "0")}`;
function mondayOf(date: Date) { const copy = new Date(date); copy.setDate(date.getDate() - (date.getDay() || 7) + 1); return copy; }

export default function WeeklyResultsPage() {
  const connected = hasApiSession();
  const isTeacher = getApiUser()?.roles.includes("Teacher") ?? false;
  const [groups, setGroups] = useState<ApiGroup[]>([]);
  const [groupId, setGroupId] = useState("");
  const [subjectId, setSubjectId] = useState("");
  const [week, setWeek] = useState(dateText(mondayOf(new Date())));
  const [subjects, setSubjects] = useState<ApiSubject[]>([]);
  const [students, setStudents] = useState<ApiStudent[]>([]);
  const [grades, setGrades] = useState<ApiGrade[]>([]);
  const [extras, setExtras] = useState<Record<number, { attendance: string; exam: string; bonus: string; reason: string }>>({});
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const start = useMemo(() => dateText(mondayOf(new Date(`${week}T12:00:00`))), [week]);
  const dates = useMemo(() => Array.from({ length: 6 }, (_, index) => { const day = new Date(`${start}T12:00:00`); day.setDate(day.getDate() + index); return dateText(day); }), [start]);

  useEffect(() => {
    if (connected && isTeacher) apiGetTeacherGroups().then(items => { setGroups(items); if (items.length) setGroupId(String(items[0].id)); })
      .catch(cause => setError(cause instanceof Error ? cause.message : "Не удалось загрузить группы."));
  }, [connected, isTeacher]);

  useEffect(() => {
    if (!connected || !groupId) return;
    setLoading(true); setError(""); setSubjectId("");
    Promise.all([apiGetSubjects(Number(groupId)), apiGetStudents()]).then(([subjectItems, page]) => {
      setSubjects(subjectItems); setStudents(page.students.filter(student => student.groupId === Number(groupId)));
    }).catch(cause => setError(cause instanceof Error ? cause.message : "Не удалось загрузить данные."))
      .finally(() => setLoading(false));
  }, [connected, groupId]);

  useEffect(() => {
    if (!connected || !groupId || !subjectId) return;
    setLoading(true); setError("");
    apiGetGrades({ groupId: Number(groupId), subjectId: Number(subjectId), fromDate: dates[0], toDate: dates[5] })
      .then(setGrades).catch(cause => setError(cause instanceof Error ? cause.message : "Не удалось загрузить оценки."))
      .finally(() => setLoading(false));
  }, [connected, groupId, subjectId, dates]);

  const localStudents = getStudents();
  const visibleStudents = connected ? students : localStudents.filter(student => !groupId || String(student.groupId) === groupId).map(student => ({ ...student, dateOfBirth: null, groupId: student.groupId ?? 0 }));
  function extraFor(id: number) { return extras[id] ?? { attendance: "", exam: "", bonus: "", reason: "" }; }
  function setExtra(id: number, key: "attendance" | "exam" | "bonus" | "reason", value: string) {
    setExtras(current => ({ ...current, [id]: { ...extraFor(id), [key]: value } }));
  }
  function scoresFor(studentId: number) { return dates.map(date => grades.find(grade => grade.studentId === studentId && grade.date === date)?.score); }

  return <div className="page">
    <PageHeader eyebrow="ОЦЕНИВАНИЕ / АНАЛИТИКА" title="Итоги недели" description="Основной результат складывается из домашней работы, посещаемости и экзамена. Бонусы учитываются отдельно."/>
    <div className="feature-notice"><span className="feature-notice-icon"><ShieldCheck size={18}/></span><div><strong>{connected ? "Неделя рассчитывается по ежедневным оценкам Backend" : "Демонстрационный расчёт"}</strong><p>Backend пока не хранит посещаемость, экзамены и бонусы. Эти поля можно заполнить для показа, но они останутся только в браузере и не являются сохранёнными результатами.</p></div><span className="feature-badge">{connected ? "ЧАСТИЧНО API" : "DEMO"}</span></div>
    <div className="score-breakdown"><div><span>Домашняя работа</span><strong>25 <small>баллов</small></strong><p>(сумма за 6 дней / 30) × 25</p></div><div><span>Посещаемость</span><strong>5 <small>баллов</small></strong><p>Оценка за неделю</p></div><div><span>Экзамен</span><strong>70 <small>баллов</small></strong><p>Результат экзамена</p></div><div className="score-total"><span>Основной итог</span><strong>100 <small>баллов</small></strong><p>Сумма трёх частей</p></div></div>
    <div className="grade-toolbar panel"><label className="form-field"><span>{connected && !isTeacher ? "Группа ID" : "Группа"}</span>{connected && !isTeacher ? <input type="number" min="1" value={groupId} onChange={event => setGroupId(event.target.value)} placeholder="Введите ID группы"/> : <select value={groupId} onChange={event => setGroupId(event.target.value)}><option value="">Выберите группу</option>{(connected ? groups : getGroups()).map(group => <option key={group.id} value={group.id}>{group.name}</option>)}</select>}</label><label className="form-field"><span>Предмет</span><select value={subjectId} onChange={event => setSubjectId(event.target.value)} disabled={!connected || !subjects.length}><option value="">{connected ? "Выберите предмет" : "Доступно после подключения"}</option>{subjects.map(subject => <option key={subject.id} value={subject.id}>{subject.name}</option>)}</select></label><label className="form-field"><span>Неделя</span><div className="week-input"><CalendarDays size={15}/><input type="date" value={start} onChange={event => setWeek(event.target.value)}/></div></label></div>
    {error && <div className="inline-error" role="alert">{error}</div>}
    <section className="panel weekly-panel"><div className="gradebook-heading"><div><h2><Calculator size={18}/> Результаты студентов</h2><p>Домашняя работа считается только при наличии шести ежедневных оценок.</p></div></div>
      {loading ? <div className="state-panel"><span className="spinner"/>Считаем результаты…</div> : !visibleStudents.length ? <div className="state-panel">Выберите группу. Пока нет данных для расчёта.</div> : <div className="table-wrap"><table className="weekly-table"><thead><tr><th>СТУДЕНТ</th><th>ДОМАШНЯЯ<br/>/25</th><th>ПОСЕЩАЕМОСТЬ<br/>/5</th><th>ЭКЗАМЕН<br/>/70</th><th>ИТОГО<br/>/100</th><th>БОНУСЫ</th></tr></thead><tbody>{visibleStudents.map(student => { const scores = scoresFor(student.id); const complete = scores.every(score => score !== undefined); const homework = complete ? (scores.reduce<number>((sum, score) => sum + (score ?? 0), 0) / 30) * 25 : null; const extra = extraFor(student.id); const attendance = extra.attendance === "" ? null : Number(extra.attendance); const exam = extra.exam === "" ? null : Number(extra.exam); const total = homework !== null && attendance !== null && exam !== null ? homework + attendance + exam : null; return <tr key={student.id}><td><strong>{student.firstName} {student.lastName}</strong><small>{scores.filter(score => score !== undefined).length}/6 оценок за неделю</small></td><td><b>{homework === null ? "—" : homework.toFixed(1)}</b></td><td><input aria-label="Посещаемость из 5" type="number" min="0" max="5" step="1" value={extra.attendance} onChange={event => setExtra(student.id, "attendance", event.target.value)} placeholder="—"/></td><td><input aria-label="Экзамен из 70" type="number" min="0" max="70" step="1" value={extra.exam} onChange={event => setExtra(student.id, "exam", event.target.value)} placeholder="—"/></td><td><strong className="weekly-total">{total === null ? "—" : total.toFixed(1)}</strong></td><td><div className="bonus-inputs"><input aria-label="Бонусные баллы" type="number" min="0" step="1" value={extra.bonus} onChange={event => setExtra(student.id, "bonus", event.target.value)} placeholder="+0"/><input aria-label="Причина бонуса" value={extra.reason} onChange={event => setExtra(student.id, "reason", event.target.value)} placeholder="Причина"/></div></td></tr>; })}</tbody></table></div>}
      <p className="gradebook-footnote"><Gift size={14}/> Бонусы не включаются в основной результат из 100 баллов. Укажите баллы и причину для демонстрации; сохранение бонусов появится с Backend API.</p>
    </section>
  </div>;
}

