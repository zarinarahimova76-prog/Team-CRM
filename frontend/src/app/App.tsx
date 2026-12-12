import { Navigate, Route, Routes } from "react-router-dom";
import AppLayout from "../components/AppLayout";
import ProtectedRoute from "./ProtectedRoute";
import LoginPage from "../features/auth/LoginPage";
import DashboardPage from "../features/dashboard/DashboardPage";
import StudentsPage from "../features/students/StudentsPage";
import GroupsPage from "../features/groups/GroupsPage";
import SubjectsPage from "../features/subjects/SubjectsPage";
import DailyGradesPage from "../features/grades/DailyGradesPage";
import WeeklyResultsPage from "../features/grades/WeeklyResultsPage";

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route element={<ProtectedRoute />}>
        <Route element={<AppLayout />}>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/students" element={<StudentsPage />} />
          <Route path="/groups" element={<GroupsPage />} />
          <Route path="/subjects" element={<SubjectsPage />} />
          <Route path="/grades" element={<DailyGradesPage />} />
          <Route path="/weekly-results" element={<WeeklyResultsPage />} />
          <Route path="/settings" element={<div className="page"><div className="page-heading"><div><p className="eyebrow">WORKSPACE</p><h1>Настройки</h1><p className="muted">Настройки демо-интерфейса Team CRM.</p></div></div><div className="panel settings-panel"><div className="settings-avatar">TC</div><div><h3>Team CRM</h3><p className="muted">Система управления студентами и группами</p><span className="pill pill-blue">Демо-режим</span></div><div className="settings-note">Настоящие роли, права доступа и профиль подключим после готовности Backend.</div></div></div>} />
        </Route>
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}
