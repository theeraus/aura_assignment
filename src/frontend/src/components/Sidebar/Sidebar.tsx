"use client";

import { useState } from "react";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { useAuth } from "@/lib/auth";
import { sidebarConfig } from "./sidebar-config";
import { cn } from "@/lib/utils";
import { Button } from "@/components/ui/button";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Badge } from "@/components/ui/badge";
import { Stethoscope, LogOut, ChevronLeft, ChevronRight, Settings } from "lucide-react";
import {
  Tooltip,
  TooltipContent,
  TooltipTrigger,
} from "@/components/ui/tooltip";
import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuLabel,
    DropdownMenuSeparator,
    DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";

export function Sidebar() {
  const [isCollapsed, setIsCollapsed] = useState(false);
  const { user, logout, hasRole } = useAuth();
  const pathname = usePathname();

  if (!user) return null;

  const initials = user.email.substring(0, 2).toUpperCase();
  const roleColor = {
    Admin: "bg-red-500/10 text-red-600 border-red-200",
    User: "bg-blue-500/10 text-blue-600 border-blue-200",
    Viewer: "bg-green-500/10 text-green-600 border-green-200",
  }[user.role];

  return (
    <aside
      className={cn(
        "hidden md:flex flex-col h-screen sticky top-0 border-r bg-white transition-all duration-300 ease-in-out z-30",
        isCollapsed ? "w-[80px]" : "w-[280px]"
      )}
    >
      {/* ── Logo Section ─────────────────────────────────────────────── */}
      <div className={cn("h-16 flex items-center border-b px-4", isCollapsed ? "justify-center" : "justify-between")}>
        <Link href="/dashboard" className="flex items-center gap-3 overflow-hidden">
             <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-blue-600 shadow-sm text-white">
                <Stethoscope className="h-5 w-5" />
             </div>
             {!isCollapsed && (
                <div className="flex flex-col animate-in fade-in slide-in-from-left-5 duration-300">
                    <span className="font-bold text-lg leading-tight text-gray-900 tracking-tight">Clinic POS</span>
                </div>
             )}
        </Link>
        {!isCollapsed && (
            <Button
                variant="ghost"
                size="icon"
                className="h-6 w-6 rounded-full bg-gray-100 hover:bg-gray-200 text-muted-foreground"
                onClick={() => setIsCollapsed(true)}
            >
                <ChevronLeft className="h-3 w-3" />
            </Button>
        )}
      </div>

       {/* ── Collapse Button (When Collapsed) ────────────────────────── */}
       {isCollapsed && (
        <div className="flex justify-center py-4 border-b">
             <Button
                variant="ghost"
                size="icon"
                className="h-8 w-8 rounded-full bg-gray-50 hover:bg-gray-100 text-muted-foreground"
                onClick={() => setIsCollapsed(false)}
            >
                <ChevronRight className="h-4 w-4" />
            </Button>
        </div>
       )}

      {/* ── Navigation ───────────────────────────────────────────────── */}
      <nav className="flex-1 overflow-y-auto py-6 px-3 space-y-1">
        {sidebarConfig
          .filter((item) => item.requiredRoles.some((role) => hasRole(role)))
          .map((item) => {
            const Icon = item.icon;
            const isActive = pathname === item.href;

            const content = (
                <Link
                href={item.href}
                className={cn(
                    "flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition-all group relative",
                    isActive
                    ? "bg-blue-50 text-blue-600"
                    : "text-gray-500 hover:bg-gray-50 hover:text-gray-900",
                    isCollapsed && "justify-center px-2 py-3"
                )}
                >
                <Icon className={cn("h-5 w-5 shrink-0 transition-colors", isActive ? "text-blue-600" : "text-gray-400 group-hover:text-gray-600")} />
                {!isCollapsed && <span>{item.title}</span>}
                {isCollapsed && isActive && (
                    <div className="absolute right-0 top-1/2 -translate-y-1/2 w-1 h-8 bg-blue-600 rounded-l-full" />
                )}
                </Link>
            );

            if (isCollapsed) {
                return (
                    <Tooltip key={item.href} delayDuration={0}>
                        <TooltipTrigger asChild>{content}</TooltipTrigger>
                        <TooltipContent side="right" className="flex items-center gap-4 bg-gray-900 text-white border-0">
                             {item.title}
                        </TooltipContent>
                    </Tooltip>
                )
            }

            return <div key={item.href}>{content}</div>;
          })}
      </nav>

      {/* ── User Profile & Footer ────────────────────────────────────── */}
      <div className="p-4 border-t bg-gray-50/50">
        {!isCollapsed ? (
             <DropdownMenu>
             <DropdownMenuTrigger asChild>
               <Button variant="ghost" className="w-full h-auto p-2 justify-start hover:bg-white hover:shadow-sm border border-transparent hover:border-gray-200 transition-all">
                 <div className="flex items-center gap-3 w-full">
                   <Avatar className="h-9 w-9 border-2 border-white shadow-sm shrink-0">
                     <AvatarFallback className="bg-blue-600 text-white font-medium text-xs">
                       {initials}
                     </AvatarFallback>
                   </Avatar>
                   <div className="flex flex-col items-start min-w-0 flex-1">
                     <span className="text-sm font-semibold text-gray-900 truncate w-full text-left">{user.email}</span>
                     <div className="flex items-center gap-2 mt-0.5">
                       <Badge variant="outline" className={cn("text-[10px] px-1.5 py-0 h-4 border", roleColor)}>
                           {user.role}
                       </Badge>
                     </div>
                   </div>
                   <Settings className="h-4 w-4 text-gray-400" />
                 </div>
               </Button>
             </DropdownMenuTrigger>
             <DropdownMenuContent align="end" className="w-56" side="top">
               <DropdownMenuLabel>
                 <div className="text-xs text-muted-foreground font-normal">
                   Tenant: {user.tenantId.substring(0, 8)}...
                 </div>
                 <div className="text-xs text-muted-foreground font-normal mt-1">
                   Branch: {user.branchId.substring(0, 8)}...
                 </div>
               </DropdownMenuLabel>
               <DropdownMenuSeparator />
               <DropdownMenuItem onClick={logout} className="text-red-600 focus:text-red-700 focus:bg-red-50 cursor-pointer">
                 <LogOut className="mr-2 h-4 w-4" />
                 <span>Log out</span>
               </DropdownMenuItem>
             </DropdownMenuContent>
           </DropdownMenu>
        ) : (
             <div className="flex flex-col items-center gap-4">
                 <DropdownMenu>
                     <DropdownMenuTrigger asChild>
                        <Button variant="ghost" size="icon" className="h-10 w-10 rounded-full hover:bg-white hover:shadow-sm border border-transparent hover:border-gray-200">
                             <Avatar className="h-8 w-8">
                                <AvatarFallback className="bg-blue-600 text-white text-xs">
                                {initials}
                                </AvatarFallback>
                            </Avatar>
                        </Button>
                     </DropdownMenuTrigger>
                     <DropdownMenuContent side="right" className="w-56" align="end">
                        <DropdownMenuLabel>
                            <span className="block truncate font-medium">{user.email}</span>
                            <span className="block text-xs text-muted-foreground font-normal mt-1">{user.role}</span>
                        </DropdownMenuLabel>
                        <DropdownMenuSeparator />
                        <DropdownMenuItem onClick={logout} className="text-red-600 focus:text-red-700 focus:bg-red-50 cursor-pointer">
                            <LogOut className="mr-2 h-4 w-4" />
                            <span>Log out</span>
                        </DropdownMenuItem>
                     </DropdownMenuContent>
                 </DropdownMenu>
             </div>
        )}
      </div>
    </aside>
  );
}
