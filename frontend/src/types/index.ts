export type StudentStatus = "Active" | "On leave" | "Graduated";

export interface Student {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  groupId: number | null;
  status: StudentStatus;
  joinedAt: string;
}

export interface StudentGroup {
  id: number;
  name: string;
  description: string;
  startDate: string;
  endDate: string;
  isActive: boolean;
}