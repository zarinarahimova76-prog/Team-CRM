import { initialGroups, initialStudents } from "../data/demoData";
import type { Student, StudentGroup } from "../types";

const keys = { students: "teamcrm_students_v1", groups: "teamcrm_groups_v1", auth: "teamcrm_demo_user_v1" };

function read<T>(key: string, fallback: T): T {
  try {
    const raw = localStorage.getItem(key);
    return raw ? (JSON.parse(raw) as T) : fallback;
  } catch {
    return fallback;
  }
}

export const getStudents = (): Student[] => read(keys.students, initialStudents);
export const saveStudents = (items: Student[]) => localStorage.setItem(keys.students, JSON.stringify(items));
export const getGroups = (): StudentGroup[] => read(keys.groups, initialGroups);
export const saveGroups = (items: StudentGroup[]) => localStorage.setItem(keys.groups, JSON.stringify(items));
export const getDemoUser = (): string | null => read<string | null>(keys.auth, null);
export const saveDemoUser = (email: string) => localStorage.setItem(keys.auth, JSON.stringify(email));
export const clearDemoUser = () => localStorage.removeItem(keys.auth);