"use client";

import { Sheet, SheetContent, SheetTrigger, SheetTitle } from "@/components/ui/sheet";
import { Button } from "@/components/ui/button";
import { Menu, Stethoscope, LogOut } from "lucide-react";
import { useState } from "react";
import Link from "next/link";
import { useAuth } from "@/lib/auth";
import { sidebarConfig } from "./sidebar-config";
import { cn } from "@/lib/utils";
import { usePathname } from "next/navigation";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Badge } from "@/components/ui/badge";
import { Separator } from "@/components/ui/separator";

export function MobileNav() {
  const [open, setOpen] = useState(false);
  const { user, logout, hasRole } = useAuth();
  const pathname = usePathname();

  if (!user) return null;

  const initials = user.email.substring(0, 2).toUpperCase();
  const roleColor = {
    Admin: "bg-red-500/10 text-red-500 border-red-200",
    User: "bg-blue-500/10 text-blue-500 border-blue-200",
    Viewer: "bg-green-500/10 text-green-500 border-green-200",
  }[user.role];

  return (
    <Sheet open={open} onOpenChange={setOpen}>
      <SheetTrigger asChild>
        <Button variant="ghost" size="icon" className="md:hidden">
          <Menu className="h-5 w-5" />
          <span className="sr-only">Toggle menu</span>
        </Button>
      </SheetTrigger>
      <SheetContent side="left" className="w-[300px] sm:w-[350px] p-0">
        <div className="flex flex-col h-full">
          {/* Header */}
          <div className="p-6 border-b bg-muted/20">
             <SheetTitle>
                <Link href="/dashboard" className="flex items-center gap-3" onClick={() => setOpen(false)}>
                  <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-blue-600 shadow-sm">
                    <Stethoscope className="h-6 w-6 text-white" />
                  </div>
                  <div className="flex flex-col">
                    <span className="font-bold text-lg tracking-tight">Clinic POS</span>
                    <span className="text-xs text-muted-foreground">Multi-tenant System</span>
                  </div>
                </Link>
             </SheetTitle>
          </div>

          {/* Navigation */}
          <nav className="flex-1 overflow-y-auto py-6 px-4">
            <div className="space-y-1">
              {sidebarConfig
                .filter((item) => item.requiredRoles.some((role) => hasRole(role)))
                .map((item) => {
                  const Icon = item.icon;
                  const isActive = pathname === item.href;
                  return (
                    <Link
                      key={item.href}
                      href={item.href}
                      onClick={() => setOpen(false)}
                      className={cn(
                        "flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition-all",
                        isActive
                          ? "bg-blue-50 text-blue-600"
                          : "text-muted-foreground hover:bg-muted hover:text-foreground"
                      )}
                    >
                      <Icon className={cn("h-5 w-5", isActive ? "text-blue-600" : "text-muted-foreground")} />
                      {item.title}
                    </Link>
                  );
                })}
            </div>
          </nav>

          {/* User Profile */}
          <div className="border-t p-4 bg-muted/20">
            <div className="flex items-center gap-3 mb-4">
              <Avatar className="h-10 w-10 border-2 border-white shadow-sm">
                <AvatarFallback className="bg-blue-600 text-white font-medium">
                  {initials}
                </AvatarFallback>
              </Avatar>
              <div className="flex-1 min-w-0">
                <p className="text-sm font-medium truncate">{user.email}</p>
                <div className="flex items-center gap-2 mt-0.5">
                   <Badge variant="outline" className={cn("text-[10px] px-1.5 py-0 h-5", roleColor)}>
                    {user.role}
                  </Badge>
                  <span className="text-xs text-muted-foreground truncate max-w-[80px]">
                    {user.branchId.substring(0, 8)}...
                  </span>
                </div>
              </div>
            </div>
            
            <Separator className="my-3"/>

            <Button 
                variant="destructive" 
                className="w-full justify-start gap-2" 
                onClick={() => {
                    setOpen(false);
                    logout();
                }}
            >
                <LogOut className="h-4 w-4" />
                Sign Out
            </Button>
          </div>
        </div>
      </SheetContent>
    </Sheet>
  );
}
