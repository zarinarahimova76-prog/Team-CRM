import { useEffect, useRef, useState } from "react";
import { NavLink, Outlet, useNavigate } from "react-router-dom";
import { LayoutDashboard, Users, Layers3, Settings, LogOut, Menu, X, Bell, Search, UserRound, BookOpen, ClipboardList, ChartNoAxesCombined } from "lucide-react";
import { clearDemoUser, getDemoUser, getGroups, getStudents } from "../lib/storage";
import type { Student, StudentGroup } from "../types";
import { clearApiSession, getApiUser } from "../lib/api";

type SearchResult = {
  id: string;
  label: string;
  type: "Студент" | "Группа";
  path: "/students" | "/groups";
};

function normalizeSearchText(value: string) {
  return value.trim().toLocaleLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "");
}

function findStudents(students: Student[], query: string): SearchResult[] {
  const terms = normalizeSearchText(query).split(/\s+/).filter(Boolean);

  return students
    .filter((student) => {
      const firstName = normalizeSearchText(student.firstName);
      const lastName = normalizeSearchText(student.lastName);
      const fullName = `${firstName} ${lastName}`;
      return terms.every((term) => firstName.includes(term) || lastName.includes(term) || fullName.includes(term));
    })
    .map((student) => ({
      id: `student-${student.id}`,
      label: `${student.firstName} ${student.lastName}`,
      type: "Студент",
      path: "/students"
    }));
}

function findGroups(groups: StudentGroup[], query: string): SearchResult[] {
  const normalizedQuery = normalizeSearchText(query);

  return groups
    .filter((group) => normalizeSearchText(group.name).includes(normalizedQuery))
    .map((group) => ({
      id: `group-${group.id}`,
      label: group.name,
      type: "Группа",
      path: "/groups"
    }));
}

const navItems = [
  { to: "/", label: "Обзор", icon: LayoutDashboard, end: true },
  { to: "/students", label: "Студенты", icon: Users },
  { to: "/groups", label: "Группы", icon: Layers3 },
  { to: "/subjects", label: "Предметы", icon: BookOpen },
  { to: "/grades", label: "Журнал оценок", icon: ClipboardList },
  { to: "/weekly-results", label: "Итоги недели", icon: ChartNoAxesCombined },
  { to: "/settings", label: "Настройки", icon: Settings }
];

export default function AppLayout() {
  const [mobileOpen, setMobileOpen] = useState(false);
  const [searchQuery, setSearchQuery] = useState("");
  const [searchOpen, setSearchOpen] = useState(false);
  const searchContainerRef = useRef<HTMLDivElement>(null);
  const searchInputRef = useRef<HTMLInputElement>(null);
  const navigate = useNavigate();
  const apiUser = getApiUser();
  const email = apiUser?.email ?? getDemoUser() ?? "admin@teamcrm.local";
  const query = searchQuery.trim();
  const results = query
    ? [...findStudents(getStudents(), query), ...findGroups(getGroups(), query)].slice(0, 8)
    : [];

  useEffect(() => {
    function handlePointerDown(event: MouseEvent) {
      if (!searchContainerRef.current?.contains(event.target as Node)) {
        setSearchOpen(false);
      }
    }

    function handleKeyDown(event: KeyboardEvent) {
      if ((event.metaKey || event.ctrlKey) && event.key.toLowerCase() === "k") {
        event.preventDefault();
        searchInputRef.current?.focus();
        setSearchOpen(true);
      } else if (event.key === "Escape") {
        setSearchOpen(false);
      }
    }

    document.addEventListener("mousedown", handlePointerDown);
    window.addEventListener("keydown", handleKeyDown);
    return () => {
      document.removeEventListener("mousedown", handlePointerDown);
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, []);

  function logout() {
    clearApiSession();
    clearDemoUser();
    navigate("/login");
  }

  function openResult(result: SearchResult) {
    navigate(result.path);
    setSearchQuery("");
    setSearchOpen(false);
  }

  return (
    <div className="app-shell">
      {mobileOpen && <button className="mobile-backdrop" aria-label="Закрыть меню" onClick={() => setMobileOpen(false)} />}
      <aside className={`sidebar ${mobileOpen ? "sidebar-open" : ""}`}>
        <div className="brand"><div className="brand-mark">T</div><div><strong>team<span>crm</span></strong><small>MANAGEMENT SPACE</small></div><button className="icon-button mobile-close" onClick={() => setMobileOpen(false)} aria-label="Закрыть"><X size={18}/></button></div>
        <div className="workspace-label">WORKSPACE</div>
        <nav className="main-nav">
          {navItems.map(({ to, label, icon: Icon, end }) => (
            <NavLink key={to} to={to} end={end} onClick={() => setMobileOpen(false)} className={({ isActive }) => `nav-link ${isActive ? "active" : ""}`}>
              <Icon size={19} strokeWidth={1.9}/><span>{label}</span>{label === "Студенты" && <span className="nav-dot"/>}
            </NavLink>
          ))}
        </nav>
        <div className="sidebar-bottom">
          <div className="help-card"><div className="help-icon">✦</div><strong>Всё под контролем</strong><p>Управляйте учебным процессом в одном месте.</p></div>
          <div className="profile-row"><div className="avatar avatar-purple">{apiUser?.roles[0]?.slice(0,2).toUpperCase() ?? "AD"}</div><div className="profile-copy"><strong>{apiUser?.roles[0] ?? "Демо-администратор"}</strong><span>{email}</span></div><button className="icon-button logout-button" onClick={logout} title="Выйти"><LogOut size={17}/></button></div>
        </div>
      </aside>
      <main className="main-area">
        <header className="topbar"><button className="icon-button menu-button" onClick={() => setMobileOpen(true)} aria-label="Открыть меню"><Menu size={20}/></button><div className="breadcrumb">Workspace <span>/</span> <strong>Team CRM</strong></div><div className="topbar-actions"><div className="top-search-wrap" ref={searchContainerRef}><div className="top-search"><Search size={16}/><input ref={searchInputRef} type="search" value={searchQuery} onChange={(event) => { setSearchQuery(event.target.value); setSearchOpen(true); }} onFocus={() => { if (searchQuery.trim()) setSearchOpen(true); }} placeholder="Поиск по системе" aria-label="Поиск студентов и групп" aria-expanded={searchOpen && Boolean(query)} aria-controls="global-search-results"/><kbd>⌘ K</kbd>{searchQuery && <button className="top-search-clear" type="button" aria-label="Очистить поиск" onClick={() => { setSearchQuery(""); setSearchOpen(true); searchInputRef.current?.focus(); }}><X size={14}/></button>}</div>{searchOpen && query && <div className="search-results" id="global-search-results" role="listbox" aria-label="Результаты поиска">{results.length > 0 ? results.map((result) => <button className="search-result" key={result.id} type="button" role="option" aria-selected="false" onClick={() => openResult(result)}><span className={`search-result-icon ${result.type === "Студент" ? "student-result-icon" : "group-result-icon"}`}>{result.type === "Студент" ? <UserRound size={16}/> : <Layers3 size={16}/>}</span><span className="search-result-copy"><strong>{result.label}</strong><small>{result.type}</small></span></button>) : <div className="search-empty" role="status"><strong>Ничего не найдено</strong><span>Попробуйте изменить запрос.</span></div>}<button className="search-results-close" type="button" onClick={() => setSearchOpen(false)}>Закрыть результаты</button></div>}</div><button className="icon-button notification-button" title="Уведомления"><Bell size={19}/><i/></button><div className="avatar avatar-purple top-avatar">AD</div></div></header>
        <div className="content-wrap"><Outlet /></div>
        <footer className="footer"><span>© 2026 Team CRM</span><span>Система управления учебным процессом <b>·</b> Демо-режим</span></footer>
      </main>
    </div>
  );
}
