"use client";

import Link from "next/link";
import { useAuth } from "@/lib/auth";
import { usePatients } from "@/hooks/usePatients";
import { useAppointments } from "@/hooks/useAppointments";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Users, CalendarDays, Clock, Activity, ArrowRight } from "lucide-react";

export default function DashboardPage() {
  const { user } = useAuth();
  const { data: patients } = usePatients();
  const { data: appointments } = useAppointments();

  const todayStr = new Date().toISOString().split("T")[0];
  const todayAppointments = appointments?.filter(
    (a) => a.appointmentDate.startsWith(todayStr) && a.status !== "Cancelled"
  ) || [];

  const scheduledCount = appointments?.filter((a) => a.status === "Scheduled").length || 0;

  const stats = [
    {
      title: "Total Patients",
      value: patients?.length || 0,
      icon: Users,
      color: "text-blue-400",
      bg: "bg-blue-500/10",
    },
    {
      title: "Today's Appointments",
      value: todayAppointments.length,
      icon: CalendarDays,
      color: "text-emerald-400",
      bg: "bg-emerald-500/10",
    },
    {
      title: "Scheduled",
      value: scheduledCount,
      icon: Clock,
      color: "text-amber-400",
      bg: "bg-amber-500/10",
    },
    {
      title: "Total Appointments",
      value: appointments?.length || 0,
      icon: Activity,
      color: "text-purple-400",
      bg: "bg-purple-500/10",
    },
  ];

  const statusColor: Record<string, string> = {
    Scheduled: "bg-blue-500/10 text-blue-400 border-blue-500/20",
    Completed: "bg-green-500/10 text-green-400 border-green-500/20",
    Cancelled: "bg-red-500/10 text-red-400 border-red-500/20",
    NoShow: "bg-yellow-500/10 text-yellow-400 border-yellow-500/20",
  };

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight">
          Welcome back{user?.email ? `, ${user.email.split("@")[0]}` : ""}
        </h1>
        <p className="text-muted-foreground mt-1">
          Here&apos;s what&apos;s happening at your clinic today.
        </p>
      </div>

      {/* Stats Grid */}
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {stats.map((stat) => (
          <Card key={stat.title} className="border-border/50">
            <CardContent className="p-5">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-xs font-medium text-muted-foreground uppercase tracking-wider">
                    {stat.title}
                  </p>
                  <p className="text-3xl font-bold mt-1">{stat.value}</p>
                </div>
                <div className={`flex h-10 w-10 items-center justify-center rounded-xl ${stat.bg}`}>
                  <stat.icon className={`h-5 w-5 ${stat.color}`} />
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {/* Quick Navigation */}
      <div className="grid gap-4 sm:grid-cols-2">
        <Link href="/dashboard/patients">
          <Card className="border-border/50 hover:border-blue-500/30 hover:bg-blue-500/5 transition-all cursor-pointer group">
            <CardContent className="p-5 flex items-center justify-between">
              <div className="flex items-center gap-4">
                <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-500/10">
                  <Users className="h-5 w-5 text-blue-400" />
                </div>
                <div>
                  <p className="font-semibold">จัดการผู้ป่วย</p>
                  <p className="text-xs text-muted-foreground">ค้นหา เพิ่ม แก้ไข ลบ ข้อมูลผู้ป่วย</p>
                </div>
              </div>
              <ArrowRight className="h-5 w-5 text-muted-foreground group-hover:text-blue-400 transition-colors" />
            </CardContent>
          </Card>
        </Link>
        <Link href="/dashboard/appointments">
          <Card className="border-border/50 hover:border-emerald-500/30 hover:bg-emerald-500/5 transition-all cursor-pointer group">
            <CardContent className="p-5 flex items-center justify-between">
              <div className="flex items-center gap-4">
                <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-emerald-500/10">
                  <CalendarDays className="h-5 w-5 text-emerald-400" />
                </div>
                <div>
                  <p className="font-semibold">จัดการนัดหมาย</p>
                  <p className="text-xs text-muted-foreground">จอง แก้ไข ยกเลิก นัดหมาย</p>
                </div>
              </div>
              <ArrowRight className="h-5 w-5 text-muted-foreground group-hover:text-emerald-400 transition-colors" />
            </CardContent>
          </Card>
        </Link>
      </div>

      {/* Recent Appointments */}
      <Card className="border-border/50">
        <CardHeader>
          <CardTitle className="text-lg">Recent Appointments</CardTitle>
        </CardHeader>
        <CardContent>
          {!appointments?.length ? (
            <p className="text-muted-foreground text-sm py-8 text-center">
              No appointments yet. Book your first appointment!
            </p>
          ) : (
            <div className="space-y-3">
              {appointments.slice(0, 5).map((apt) => (
                <div
                  key={apt.id}
                  className="flex items-center justify-between rounded-lg border border-border/50 p-3"
                >
                  <div className="space-y-0.5">
                    <p className="font-medium text-sm">{apt.patientName}</p>
                    <p className="text-xs text-muted-foreground">
                      {apt.branchName} • {apt.appointmentDate.split("T")[0]} • {apt.startTime}–{apt.endTime}
                    </p>
                  </div>
                  <Badge variant="outline" className={statusColor[apt.status]}>
                    {apt.status}
                  </Badge>
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
