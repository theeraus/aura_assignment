import { LayoutDashboard, Users, CalendarDays, LucideIcon } from "lucide-react";
import { UserRole } from "@/lib/types";

export interface SidebarNavItem {
  title: string;
  href: string;
  icon: LucideIcon;
  requiredRoles: UserRole[];
}

export const sidebarConfig: SidebarNavItem[] = [
  {
    title: "Dashboard",
    href: "/dashboard",
    icon: LayoutDashboard,
    requiredRoles: ["Viewer", "User", "Admin"],
  },
  {
    title: "Patients",
    href: "/dashboard/patients",
    icon: Users,
    requiredRoles: ["Viewer", "User", "Admin"],
  },
  {
    title: "Appointments",
    href: "/dashboard/appointments",
    icon: CalendarDays,
    requiredRoles: ["Viewer", "User", "Admin"],
  },
];
