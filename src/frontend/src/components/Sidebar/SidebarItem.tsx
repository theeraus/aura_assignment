"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { LucideIcon } from "lucide-react";
import { cn } from "@/lib/utils";
import {
  Tooltip,
  TooltipContent,
  TooltipTrigger,
} from "@/components/ui/tooltip";
import { Button } from "@/components/ui/button";

interface SidebarItemProps {
  icon: LucideIcon;
  label: string;
  href: string;
  isCollapsed?: boolean;
  onClick?: () => void;
}

export function SidebarItem({
  icon: Icon,
  label,
  href,
  isCollapsed = false,
  onClick,
}: SidebarItemProps) {
  const pathname = usePathname();
  const isActive = pathname === href;

  const content = (
    <Button
      variant="ghost"
      className={cn(
        "w-full justify-start gap-3 px-3 py-6 transition-all duration-200",
        isActive
          ? "bg-blue-50 text-blue-600 hover:bg-blue-100 hover:text-blue-700 font-medium"
          : "text-gray-500 hover:bg-gray-100 hover:text-gray-900 font-normal",
        isCollapsed && "justify-center px-2"
      )}
      onClick={onClick}
      asChild
    >
      <Link href={href}>
        <Icon
          className={cn(
            "h-5 w-5 shrink-0 transition-colors",
            isActive ? "text-blue-600" : "text-gray-500 group-hover:text-gray-900"
          )}
        />
        {!isCollapsed && <span className="truncate">{label}</span>}
      </Link>
    </Button>
  );

  if (isCollapsed) {
    return (
      <Tooltip delayDuration={0}>
        <TooltipTrigger asChild>{content}</TooltipTrigger>
        <TooltipContent side="right" className="flex items-center gap-4">
          {label}
        </TooltipContent>
      </Tooltip>
    );
  }

  return content;
}
