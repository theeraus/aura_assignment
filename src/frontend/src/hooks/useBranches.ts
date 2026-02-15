import { useQuery } from "@tanstack/react-query";
import api from "@/lib/api";
import type { Branch } from "@/lib/types";

export function useBranches() {
  return useQuery<Branch[]>({
    queryKey: ["branches"],
    queryFn: async () => {
      const { data } = await api.get("/api/branches");
      return data;
    },
    staleTime: 5 * 60 * 1000, // branches rarely change, cache 5 min
  });
}
