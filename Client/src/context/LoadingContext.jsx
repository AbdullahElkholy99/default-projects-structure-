import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useRef,
  useState,
} from "react";
import BioverseLoader from "../components/BioverseLoader/BioverseLoader";
import { useFakeProgress } from "../hooks/useFakeProgress";

/**
 * Global loading overlay.
 *
 * Report pages (via `useReportData`) call `begin()` when their first fetch
 * starts and `end()` when it settles, so clicking a report card immediately
 * shows a spinner until the data is ready — instead of an apparently frozen
 * screen during navigation + initial fetch.
 *
 * The overlay stays visible for at least `MIN_VISIBLE_MS` so a fast response
 * still reads as "loading" rather than a flicker, and a `MAX_VISIBLE_MS`
 * safety net guarantees it always clears even if a page forgets to call
 * `end()`.
 */
export const LoadingContext = createContext(null);

const MIN_VISIBLE_MS = 450;
const MAX_VISIBLE_MS = 20000;

export function LoadingProvider({ children }) {
  const [active, setActive] = useState(false);
  const progress = useFakeProgress(!active);
  const activeRef = useRef(false);
  const startedAtRef = useRef(0);
  const hideTimerRef = useRef(null);
  const maxTimerRef = useRef(null);

  const clearTimers = useCallback(() => {
    if (hideTimerRef.current) {
      clearTimeout(hideTimerRef.current);
      hideTimerRef.current = null;
    }
    if (maxTimerRef.current) {
      clearTimeout(maxTimerRef.current);
      maxTimerRef.current = null;
    }
  }, []);

  const hide = useCallback(() => {
    clearTimers();
    activeRef.current = false;
    setActive(false);
  }, [clearTimers]);

  const begin = useCallback(() => {
    if (hideTimerRef.current) {
      clearTimeout(hideTimerRef.current);
      hideTimerRef.current = null;
    }

    if (activeRef.current) return;

    activeRef.current = true;
    startedAtRef.current = Date.now();
    setActive(true);

    // Safety net: never leave the overlay stuck on screen.
    maxTimerRef.current = setTimeout(hide, MAX_VISIBLE_MS);
  }, [hide]);

  const end = useCallback(() => {
    if (!activeRef.current) return;

    const elapsed = Date.now() - startedAtRef.current;
    const remaining = Math.max(0, MIN_VISIBLE_MS - elapsed);

    if (hideTimerRef.current) clearTimeout(hideTimerRef.current);
    hideTimerRef.current = setTimeout(hide, remaining);
  }, [hide]);

  useEffect(() => clearTimers, [clearTimers]);

  const value = useMemo(() => ({ begin, end }), [begin, end]);

  return (
    <LoadingContext.Provider value={value}>
      {children}

      {active && (
        <div
          dir="rtl"
          role="status"
          aria-live="polite"
          style={{ zIndex: 9998 }}
          className="fixed inset-0 flex items-center justify-center bg-surface-bg/60 backdrop-blur-sm print:hidden"
        >
          <BioverseLoader progress={progress} />
        </div>
      )}
    </LoadingContext.Provider>
  );
}

/**
 * Access the global loading overlay. Returns no-op functions when used outside
 * a provider, so data hooks stay usable in isolation (e.g. in tests).
 */
export function useLoading() {
  const context = useContext(LoadingContext);

  if (context) return context;

  return { begin: () => {}, end: () => {} };
}
