import { useState } from "react";

export default function ErrorBoundary({ children }) {
  const [hasError, setHasError] = useState(false);

  return (
    <div
      className="min-h-screen bg-surface-bg text-text-main"
      onError={e => {
        setHasError(true);
        console.error("ErrorBoundary caught an error:", e);
      }}
    >
      {hasError ? (
        <div
          className="fixed inset-0 flex items-center justify-center p-8 text-center z-50"
          style={{
            background: "rgba(0,0,0,0.5)",
            color: "white",
          }}
        >
          <div className="bg-white text-dark rounded-2xl p-6 max-w-md mx-auto">
            <h2 className="text-2xl font-bold mb-4">Something went wrong</h2>
            <p className="text-muted mb-6">An unexpected error occurred. Please try again.</p>
            <button
              onClick={() => window.location.reload()}
              className="bg-primary text-white px-6 py-3 rounded-xl font-medium hover:bg-primary-hover transition-colors"
            >
              Reload
            </button>
          </div>
        </div>
      ) : (
        <div className="min-h-screen">{children}</div>
      )}
    </div>
  );
}