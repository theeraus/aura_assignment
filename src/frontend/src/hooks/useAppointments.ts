import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import api from "@/lib/api";
import type {
  Appointment,
  CreateAppointmentRequest,
  UpdateAppointmentRequest,
} from "@/lib/types";
import { AxiosError } from "axios";

interface AppointmentFilters {
  branchId?: string;
  date?: string;
  status?: string;
}

export function useAppointments(filters?: AppointmentFilters) {
  return useQuery<Appointment[]>({
    queryKey: ["appointments", filters],
    queryFn: async () => {
      const params = new URLSearchParams();
      if (filters?.branchId) params.set("branchId", filters.branchId);
      if (filters?.date) params.set("date", filters.date);
      if (filters?.status) params.set("status", filters.status);
      const { data } = await api.get(`/api/appointments?${params}`);
      return data;
    },
  });
}

export function useAppointment(id: string) {
  return useQuery<Appointment>({
    queryKey: ["appointments", id],
    queryFn: async () => {
      const { data } = await api.get(`/api/appointments/${id}`);
      return data;
    },
    enabled: !!id,
  });
}

export function useCreateAppointment() {
  const queryClient = useQueryClient();
  return useMutation<Appointment, AxiosError, CreateAppointmentRequest>({
    mutationFn: async (req) => {
      const { data } = await api.post("/api/appointments", req);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["appointments"] });
    },
  });
}

export function useUpdateAppointment() {
  const queryClient = useQueryClient();
  return useMutation<Appointment, AxiosError, UpdateAppointmentRequest>({
    mutationFn: async (req) => {
      const { data } = await api.put(`/api/appointments/${req.id}`, req);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["appointments"] });
    },
  });
}

export function useCancelAppointment() {
  const queryClient = useQueryClient();
  return useMutation<void, AxiosError, string>({
    mutationFn: async (id) => {
      await api.delete(`/api/appointments/${id}`);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["appointments"] });
    },
  });
}
