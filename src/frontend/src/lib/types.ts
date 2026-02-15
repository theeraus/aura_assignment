// ── Domain Types (mirror backend DTOs) ──────────────────────────────────────

export interface Patient {
  id: string;
  name: string;
  lastName: string;
  phoneNumber: string;
  tenantId: string;
  branchId: string;
  createdAt: string;
  updatedAt: string;
}

export interface Appointment {
  id: string;
  patientId: string;
  patientName: string;
  branchId: string;
  branchName: string;
  appointmentDate: string;
  startTime: string;
  endTime: string;
  status: AppointmentStatus;
  notes: string;
  rowVersion: string;
  createdAt: string;
  updatedAt: string;
}

export type AppointmentStatus =
  | "Scheduled"
  | "Completed"
  | "Cancelled"
  | "NoShow";

export interface Branch {
  id: string;
  name: string;
  address: string;
  phone: string;
  tenantId: string;
}

// ── Auth Types ──────────────────────────────────────────────────────────────

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
}

export type UserRole = "Admin" | "User" | "Viewer";

export interface DecodedToken {
  sub: string;
  email: string;
  role: UserRole;
  tenantId: string;
  branchId: string;
  exp: number;
}

// ── API Types ───────────────────────────────────────────────────────────────

export interface ApiError {
  type: string;
  title: string;
  status: number;
  detail: string;
  errors?: Record<string, string[]>;
  referenceId?: string;
}

export interface CreatePatientRequest {
  name: string;
  lastName: string;
  phoneNumber: string;
  branchId: string;
}

export interface UpdatePatientRequest {
  id: string;
  name: string;
  lastName: string;
  phoneNumber: string;
  branchId: string;
}

export interface CreateAppointmentRequest {
  patientId: string;
  branchId: string;
  appointmentDate: string;
  startTime: string;
  endTime: string;
  notes?: string;
}

export interface UpdateAppointmentRequest {
  id: string;
  patientId: string;
  branchId: string;
  appointmentDate: string;
  startTime: string;
  endTime: string;
  notes?: string;
  rowVersion: string;
}
