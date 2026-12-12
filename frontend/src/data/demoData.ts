import type { Student, StudentGroup } from "../types";

export const initialGroups: StudentGroup[] = [
  { id: 1, name: "Frontend — FE-24", description: "Основы веб-разработки", startDate: "2026-09-01", endDate: "2027-03-01", isActive: true },
  { id: 2, name: "Backend — BE-24", description: "C# и ASP.NET Core", startDate: "2026-09-10", endDate: "2027-04-10", isActive: true },
  { id: 3, name: "UI/UX — UX-12", description: "Дизайн цифровых продуктов", startDate: "2026-08-15", endDate: "2027-02-15", isActive: true },
  { id: 4, name: "Data — DA-08", description: "Работа с данными", startDate: "2026-02-01", endDate: "2026-08-01", isActive: false }
];

export const initialStudents: Student[] = [
  { id: 1, firstName: "Амина", lastName: "Каримова", email: "amina.k@example.com", phone: "+992 900 11 22 33", groupId: 1, status: "Active", joinedAt: "2026-09-02" },
  { id: 2, firstName: "Фирдавс", lastName: "Саидов", email: "firdavs.s@example.com", phone: "+992 901 22 33 44", groupId: 2, status: "Active", joinedAt: "2026-09-12" },
  { id: 3, firstName: "Мадина", lastName: "Рахимова", email: "madina.r@example.com", phone: "+992 902 33 44 55", groupId: 1, status: "On leave", joinedAt: "2026-09-04" },
  { id: 4, firstName: "Сомон", lastName: "Назаров", email: "somon.n@example.com", phone: "+992 903 44 55 66", groupId: 3, status: "Active", joinedAt: "2026-08-17" },
  { id: 5, firstName: "Шабнам", lastName: "Юсуфова", email: "shabnam.y@example.com", phone: "+992 904 55 66 77", groupId: 2, status: "Graduated", joinedAt: "2025-09-10" },
  { id: 6, firstName: "Далер", lastName: "Абдуллоев", email: "daler.a@example.com", phone: "+992 905 66 77 88", groupId: 4, status: "Active", joinedAt: "2026-02-03" }
];