import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import api from "@/lib/api";
import type { Patient, CreatePatientRequest, UpdatePatientRequest } from "@/lib/types";
import { AxiosError } from "axios";

export function usePatients(search?: string) {
  return useQuery<Patient[]>({
    queryKey: ["patients", search],
    queryFn: async () => {
      const params = new URLSearchParams();
      if (search) params.set("search", search);
      const { data } = await api.get(`/api/patients?${params}`);
      return data;
    },
  });
}

export function usePatient(id: string) {
  return useQuery<Patient>({
    queryKey: ["patients", id],
    queryFn: async () => {
      const { data } = await api.get(`/api/patients/${id}`);
      return data;
    },
    enabled: !!id,
  });
}

export function useCreatePatient() {
  const queryClient = useQueryClient();
  return useMutation<Patient, AxiosError, CreatePatientRequest>({
    mutationFn: async (req) => {
      const { data } = await api.post("/api/patients", req);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["patients"] });
    },
  });
}

export function useUpdatePatient() {
  const queryClient = useQueryClient();
  return useMutation<Patient, AxiosError, UpdatePatientRequest>({
    mutationFn: async (req) => {
      const { data } = await api.put(`/api/patients/${req.id}`, req);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["patients"] });
    },
  });
}

export function useDeletePatient() {
  const queryClient = useQueryClient();
  return useMutation<void, AxiosError, string>({
    mutationFn: async (id) => {
      await api.delete(`/api/patients/${id}`);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["patients"] });
    },
  });
}
