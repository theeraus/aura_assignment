"use client";

import { useEffect, useState } from "react";
import { useCreateAppointment, useUpdateAppointment } from "@/hooks/useAppointments";
import { usePatients } from "@/hooks/usePatients";
import { useBranches } from "@/hooks/useBranches";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { toast } from "sonner";
import { Loader2 } from "lucide-react";
import type { Appointment, CreateAppointmentRequest, UpdateAppointmentRequest, ApiError } from "@/lib/types";
import { AxiosError } from "axios";

interface BookingDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  appointment?: Appointment | null; // If provided, we are editing
  defaultPatientId?: string; // Pre-select a patient (e.g. from Patients page)
  onSuccess?: () => void;
}

function getApiErrors(error: AxiosError): string {
  const data = error.response?.data as ApiError | undefined;
  if (data?.errors) return Object.values(data.errors).flat().join(", ");
  if (data?.detail) return data.detail;
  if (error.response?.status === 409) return "Conflict: time slot already booked or data was modified";
  return data?.title || "Something went wrong";
}

export function BookingDialog({
  open,
  onOpenChange,
  appointment,
  defaultPatientId,
  onSuccess,
}: BookingDialogProps) {
  const { data: branches } = useBranches();
  const { data: patients } = usePatients();

  const createMutation = useCreateAppointment();
  const updateMutation = useUpdateAppointment();

  const [form, setForm] = useState({
    patientId: "",
    branchId: "",
    appointmentDate: "",
    startTime: "",
    endTime: "",
    notes: "",
  });

  // Reset/Initialize form when dialog opens or props change
  useEffect(() => {
    if (open) {
      if (appointment) {
        // Edit mode
        setForm({
          patientId: appointment.patientId,
          branchId: appointment.branchId,
          appointmentDate: appointment.appointmentDate.split("T")[0],
          startTime: appointment.startTime,
          endTime: appointment.endTime,
          notes: appointment.notes || "",
        });
      } else {
        // Create mode
        setForm({
          patientId: defaultPatientId || patients?.[0]?.id || "",
          branchId: branches?.[0]?.id || "",
          appointmentDate: new Date().toISOString().split("T")[0],
          startTime: "09:00",
          endTime: "09:30",
          notes: "",
        });
      }
    }
  }, [open, appointment, defaultPatientId, patients, branches]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.patientId || !form.branchId) {
      toast.error("Please select a patient and a branch");
      return;
    }

    try {
      if (appointment) {
        const req: UpdateAppointmentRequest = {
          id: appointment.id,
          ...form,
          rowVersion: appointment.rowVersion,
        };
        await updateMutation.mutateAsync(req);
        toast.success("Appointment updated");
      } else {
        const req: CreateAppointmentRequest = { ...form };
        await createMutation.mutateAsync(req);
        toast.success("Appointment booked!");
      }
      onOpenChange(false);
      onSuccess?.();
    } catch (err) {
      toast.error(getApiErrors(err as AxiosError));
    }
  };

  const isMutating = createMutation.isPending || updateMutation.isPending;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{appointment ? "Edit Appointment" : "Book Appointment"}</DialogTitle>
          <DialogDescription>
            {appointment
              ? "Update the appointment details."
              : "Book a new appointment at your clinic."}
          </DialogDescription>
        </DialogHeader>
        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="space-y-2">
            <Label>Patient</Label>
            <Select
              value={form.patientId}
              onValueChange={(v) => setForm((f) => ({ ...f, patientId: v }))}
              disabled={!!defaultPatientId && !appointment} // Lock patient if pre-selected in create mode
            >
              <SelectTrigger>
                <SelectValue placeholder="Select patient" />
              </SelectTrigger>
              <SelectContent>
                {patients?.map((p) => (
                  <SelectItem key={p.id} value={p.id}>
                    {p.name} {p.lastName}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          <div className="space-y-2">
            <Label>Branch</Label>
            <Select
              value={form.branchId}
              onValueChange={(v) => setForm((f) => ({ ...f, branchId: v }))}
            >
              <SelectTrigger>
                <SelectValue placeholder="Select branch" />
              </SelectTrigger>
              <SelectContent>
                {branches?.map((b) => (
                  <SelectItem key={b.id} value={b.id}>
                    {b.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          <div className="space-y-2">
            <Label>Date</Label>
            <Input
              type="date"
              value={form.appointmentDate}
              onChange={(e) => setForm((f) => ({ ...f, appointmentDate: e.target.value }))}
              required
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div className="space-y-2">
              <Label>Start Time</Label>
              <Input
                type="time"
                value={form.startTime}
                onChange={(e) => setForm((f) => ({ ...f, startTime: e.target.value }))}
                required
              />
            </div>
            <div className="space-y-2">
              <Label>End Time</Label>
              <Input
                type="time"
                value={form.endTime}
                onChange={(e) => setForm((f) => ({ ...f, endTime: e.target.value }))}
                required
              />
            </div>
          </div>

          <div className="space-y-2">
            <Label>Notes (optional)</Label>
            <Input
              value={form.notes}
              onChange={(e) => setForm((f) => ({ ...f, notes: e.target.value }))}
              placeholder="Any special notes..."
            />
          </div>

          <DialogFooter>
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
              Cancel
            </Button>
            <Button type="submit" disabled={isMutating}>
              {isMutating && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
              {appointment ? "Update" : "Book"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
