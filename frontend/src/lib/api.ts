const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL ?? "").replace(/\/$/, "");
const tokenKey = "teamcrm_api_token_v1";
const userKey = "teamcrm_api_user_v1";

export type ApiRole = "Admin" | "Teacher" | "Student";
export interface ApiUser { id: string; email: string; roles: ApiRole[] }
export interface LoginResponse { accessToken: string; expiresAtUtc: string; user: ApiUser }
export interface ApiStudent { id: number; firstName: string; lastName: string; dateOfBirth: string | null; email: string; phone: string; groupId: number }
export interface ApiGroup { id: number; name: string; description: string | null; isActive: boolean }
export interface ApiSubject { id: number; name: string; description: string | null; groupId: number; teacherUserId: string; createdAtUtc: string; updatedAtUtc: string }
export interface ApiGrade { id: number; studentId: number; subjectId: number; groupId: number; teacherUserId: string; date: string; score: number; comment: string | null; createdAtUtc: string; updatedAtUtc: string }
export interface ApiPage<T> { students: T[]; pageNumber: number; pageSize: number; totalCount: number; totalPages: number }
export interface DashboardSummary { totalStudents: number; totalGroups: number; activeGroups: number; studentsWithoutGroup: number }

export class ApiError extends Error {
  constructor(message: string, readonly status: number) { super(message); }
}

export const isApiConfigured = () => Boolean(apiBaseUrl);
export const hasApiSession = () => isApiConfigured() && Boolean(sessionStorage.getItem(tokenKey));
export const getApiUser = (): ApiUser | null => {
  try { return JSON.parse(sessionStorage.getItem(userKey) ?? "null") as ApiUser | null; }
  catch { return null; }
};
export function saveApiSession(response: LoginResponse) {
  sessionStorage.setItem(tokenKey, response.accessToken);
  sessionStorage.setItem(userKey, JSON.stringify(response.user));
}
export function clearApiSession() {
  sessionStorage.removeItem(tokenKey);
  sessionStorage.removeItem(userKey);
}

export async function apiRequest<T>(path: string, init: RequestInit = {}): Promise<T> {
  if (!apiBaseUrl) throw new ApiError("Адрес Backend не настроен.", 0);
  const headers = new Headers(init.headers);
  if (init.body && !headers.has("Content-Type")) headers.set("Content-Type", "application/json");
  const token = sessionStorage.getItem(tokenKey);
  if (token) headers.set("Authorization", `Bearer ${token}`);
  const response = await fetch(`${apiBaseUrl}${path}`, { ...init, headers });
  if (!response.ok) {
    let message = `Ошибка Backend (${response.status}).`;
    try {
      const body = await response.json() as { message?: string; title?: string; errors?: string[] };
      message = body.message ?? body.title ?? body.errors?.[0] ?? message;
    } catch { /* The API may return an empty response. */ }
    throw new ApiError(message, response.status);
  }
  if (response.status === 204) return undefined as T;
  return await response.json() as T;
}

export const apiLogin = (email: string, password: string) => apiRequest<LoginResponse>("/auth/login", {
  method: "POST", body: JSON.stringify({ email, password })
});

export const apiGetStudents = (searchTerm = "", pageNumber = 1, pageSize = 100) => {
  const query = new URLSearchParams({ pageNumber: String(pageNumber), pageSize: String(pageSize) });
  if (searchTerm.trim()) query.set("filter.searchTerm", searchTerm.trim());
  return apiRequest<ApiPage<ApiStudent>>(`/students?${query}`);
};
export const apiGetTeacherGroups = () => apiRequest<ApiGroup[]>("/groups/mine");
export const apiGetSubjects = (groupId?: number) => {
  const query = groupId ? `?groupId=${groupId}` : "";
  return apiRequest<ApiSubject[]>(`/subjects${query}`);
};
export const apiGetGrades = (params: { groupId?: number; studentId?: number; subjectId?: number; fromDate?: string; toDate?: string } = {}) => {
  const query = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => { if (value !== undefined) query.set(key, String(value)); });
  return apiRequest<ApiGrade[]>(`/grades${query.size ? `?${query}` : ""}`);
};
