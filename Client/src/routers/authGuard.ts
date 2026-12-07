import { createBrowserRouter } from "react-router-dom";
import { useEffect } from "react";
import { useNavigate } from "react-router-dom";

export function useAdminGuard() {
  const navigate = useNavigate();

  useEffect(() => {
    const checkAdmin = async () => {
      const token = localStorage.getItem("token");
      if (!token) {
        navigate("/login");
        return;
      }

      try {
        // Check if user has Admin role
        const response = await fetch("/api/auth/session", {
          headers: { Authorization: `Bearer ${token}` },
        });
        const data = await response.json();

        if (!data.isAdmin) {
          navigate("/forbidden");
        }
      } catch (error) {
        navigate("/login");
      }
    };

    checkAdmin();
  }, [navigate]);

  return null;
}