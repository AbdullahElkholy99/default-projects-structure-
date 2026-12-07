import { QueryClient } from "@tanstack/react-query";

// One cache for the whole SPA. Retries stay off so a 403/409 surfaces immediately
// instead of being retried three times by the default policy. Keeping the instance
// in a module also lets imperative mutation flows invalidate shared query keys.
export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: false,
      refetchOnWindowFocus: false,
    },
    mutations: {
      retry: false,
    },
  },
});

export default queryClient;
