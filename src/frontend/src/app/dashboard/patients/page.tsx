"use client";

import { useState } from "react";
import { useAuth } from "@/lib/auth";
import { usePatients, useCreatePatient, useUpdatePatient, useDeletePatient } from "@/hooks/usePatients";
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
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { toast } from "sonner";
import { Plus, Pencil, Trash2, Search, Loader2, Users, CalendarPlus } from "lucide-react";
import type { Patient, CreatePatientRequest, UpdatePatientRequest, ApiError } from "@/lib/types";
import { AxiosError } from "axios";
import { BookingDialog } from "@/components/booking-dialog";

function getApiErrors(error: AxiosError): string {
  const data = error.response?.data as ApiError | undefined;
  if (data?.errors) {
    return Object.values(data.errors).flat().join(", ");
  }
  return data?.detail || data?.title || "Something went wrong";
}

export default function PatientsPage() {
  const { hasRole } = useAuth();
  const canEdit = hasRole("User");
  const [search, setSearch] = useState("");
  const [debouncedSearch, setDebouncedSearch] = useState("");
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [bookingDialogOpen, setBookingDialogOpen] = useState(false);
  const [editingPatient, setEditingPatient] = useState<Patient | null>(null);
  const [deletingPatient, setDeletingPatient] = useState<Patient | null>(null);
  const [bookingPatientId, setBookingPatientId] = useState<string | null>(null);

  const { data: patients, isLoading } = usePatients(debouncedSearch);
  const { data: branches } = useBranches();
  const createMutation = useCreatePatient();
  const updateMutation = useUpdatePatient();
  const deleteMutation = useDeletePatient();

  // Form state
  const [formData, setFormData] = useState<CreatePatientRequest>({
    name: "",
    lastName: "",
    phoneNumber: "",
    branchId: "",
  });

  // Debounced search
  const handleSearchChange = (value: string) => {
    setSearch(value);
    const timeout = setTimeout(() => setDebouncedSearch(value), 300);
    return () => clearTimeout(timeout);
  };

  const openCreateDialog = () => {
    setEditingPatient(null);
    setFormData({ name: "", lastName: "", phoneNumber: "", branchId: branches?.[0]?.id || "" });
    setDialogOpen(true);
  };

  const openEditDialog = (patient: Patient) => {
    setEditingPatient(patient);
    setFormData({
      name: patient.name,
      lastName: patient.lastName,
      phoneNumber: patient.phoneNumber,
      branchId: patient.branchId,
    });
    setDialogOpen(true);
  };

  const openBookingDialog = (patientId: string) => {
    setBookingPatientId(patientId);
    setBookingDialogOpen(true);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (editingPatient) {
        const req: UpdatePatientRequest = { id: editingPatient.id, ...formData };
        await updateMutation.mutateAsync(req);
        toast.success("Patient updated successfully");
      } else {
        await createMutation.mutateAsync(formData);
        toast.success("Patient created successfully");
      }
      setDialogOpen(false);
    } catch (err) {
      toast.error(getApiErrors(err as AxiosError));
    }
  };

  const handleDelete = async () => {
    if (!deletingPatient) return;
    try {
      await deleteMutation.mutateAsync(deletingPatient.id);
      toast.success("Patient deleted");
      setDeleteDialogOpen(false);
      setDeletingPatient(null);
    } catch (err) {
      toast.error(getApiErrors(err as AxiosError));
    }
  };

  const isMutating = createMutation.isPending || updateMutation.isPending;

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold tracking-tight">Patients</h1>
          <p className="text-muted-foreground text-sm mt-1">
            Manage patient records for your clinic.
          </p>
        </div>

        {canEdit && (
          <Button onClick={openCreateDialog} className="gap-2">
            <Plus className="h-4 w-4" />
            Add Patient
          </Button>
        )}
      </div>

      {/* Search */}
      <Card className="border-border/50">
        <CardContent className="p-4">
          <div className="relative">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            <Input
              placeholder="Search by name or phone..."
              value={search}
              onChange={(e) => handleSearchChange(e.target.value)}
              className="pl-9"
            />
          </div>
        </CardContent>
      </Card>

      {/* Table */}
      <Card className="border-border/50">
        <CardHeader className="pb-3">
          <CardTitle className="text-base flex items-center gap-2">
            <Users className="h-4 w-4 text-muted-foreground" />
            {patients?.length ?? 0} patients
          </CardTitle>
        </CardHeader>
        <CardContent className="p-0">
          {isLoading ? (
            <div className="flex items-center justify-center p-12">
              <Loader2 className="h-6 w-6 animate-spin text-muted-foreground" />
            </div>
          ) : !patients?.length ? (
            <div className="text-center py-12 text-muted-foreground">
              <Users className="h-10 w-10 mx-auto mb-3 opacity-30" />
              <p>No patients found</p>
            </div>
          ) : (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Name</TableHead>
                  <TableHead>Last Name</TableHead>
                  <TableHead>Phone</TableHead>
                  <TableHead className="hidden md:table-cell">Created</TableHead>
                  {canEdit && <TableHead className="text-right">Actions</TableHead>}
                </TableRow>
              </TableHeader>
              <TableBody>
                {patients.map((patient) => (
                  <TableRow key={patient.id}>
                    <TableCell className="font-medium">{patient.name}</TableCell>
                    <TableCell>{patient.lastName}</TableCell>
                    <TableCell className="font-mono text-sm">{patient.phoneNumber}</TableCell>
                    <TableCell className="hidden md:table-cell text-muted-foreground text-sm">
                      {new Date(patient.createdAt).toLocaleDateString()}
                    </TableCell>
                    {canEdit && (
                      <TableCell className="text-right">
                        <div className="flex justify-end gap-1">
                          <Button
                            variant="ghost"
                            size="icon"
                            onClick={() => openBookingDialog(patient.id)}
                            className="h-8 w-8 text-primary hover:text-primary"
                            title="Book Appointment"
                          >
                            <CalendarPlus className="h-4 w-4" />
                          </Button>
                          <Button
                            variant="ghost"
                            size="icon"
                            onClick={() => openEditDialog(patient)}
                            className="h-8 w-8"
                            title="Edit Patient"
                          >
                            <Pencil className="h-3.5 w-3.5" />
                          </Button>
                          {hasRole("Admin") && (
                            <Button
                              variant="ghost"
                              size="icon"
                              onClick={() => {
                                setDeletingPatient(patient);
                                setDeleteDialogOpen(true);
                              }}
                              className="h-8 w-8 text-destructive hover:text-destructive"
                              title="Delete Patient"
                            >
                              <Trash2 className="h-3.5 w-3.5" />
                            </Button>
                          )}
                        </div>
                      </TableCell>
                    )}
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          )}
        </CardContent>
      </Card>

      {/* Create/Edit Dialog */}
      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>{editingPatient ? "Edit Patient" : "Add Patient"}</DialogTitle>
            <DialogDescription>
              {editingPatient
                ? "Update the patient's information."
                : "Add a new patient to your clinic."}
            </DialogDescription>
          </DialogHeader>
          <form onSubmit={handleSubmit} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="name">First Name</Label>
                <Input
                  id="name"
                  value={formData.name}
                  onChange={(e) => setFormData((f) => ({ ...f, name: e.target.value }))}
                  required
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="lastName">Last Name</Label>
                <Input
                  id="lastName"
                  value={formData.lastName}
                  onChange={(e) => setFormData((f) => ({ ...f, lastName: e.target.value }))}
                  required
                />
              </div>
            </div>

            <div className="space-y-2">
              <Label htmlFor="phone">Phone Number</Label>
              <Input
                id="phone"
                value={formData.phoneNumber}
                onChange={(e) => setFormData((f) => ({ ...f, phoneNumber: e.target.value }))}
                placeholder="08X-XXX-XXXX"
                required
              />
            </div>

            <div className="space-y-2">
              <Label htmlFor="branch">Branch</Label>
              <Select
                value={formData.branchId}
                onValueChange={(v) => setFormData((f) => ({ ...f, branchId: v }))}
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

            <DialogFooter>
              <Button type="button" variant="outline" onClick={() => setDialogOpen(false)}>
                Cancel
              </Button>
              <Button type="submit" disabled={isMutating}>
                {isMutating && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                {editingPatient ? "Update" : "Create"}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <Dialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Delete Patient</DialogTitle>
            <DialogDescription>
              Are you sure you want to delete{" "}
              <span className="font-semibold text-foreground">
                {deletingPatient?.name} {deletingPatient?.lastName}
              </span>
              ? This action cannot be undone.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button variant="outline" onClick={() => setDeleteDialogOpen(false)}>
              Cancel
            </Button>
            <Button
              variant="destructive"
              onClick={handleDelete}
              disabled={deleteMutation.isPending}
            >
              {deleteMutation.isPending && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
              Delete
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Booking Dialog for Patients Page */}
      <BookingDialog
        open={bookingDialogOpen}
        onOpenChange={setBookingDialogOpen}
        defaultPatientId={bookingPatientId || undefined}
        onSuccess={() => setBookingPatientId(null)}
      />
    </div>
  );
}
