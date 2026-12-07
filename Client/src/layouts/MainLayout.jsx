import { useEffect, useState } from "react";
import { Outlet } from "react-router-dom";
import Sidebar from "../components/Sidebar";
import Navbar from "../components/Navbar";
import "./layout.css";

const KEY = "mr.sidebarCollapsed";

export default function MainLayout() {
  const [collapsed, setCollapsed] = useState(() => {
    try { return localStorage.getItem(KEY) === "true"; } catch { return false; }
  });

  useEffect(() => {
    const mq = window.matchMedia("(max-width: 1023px)");
    const apply = () => { if (mq.matches) setCollapsed(true); };
    apply();
    mq.addEventListener("change", apply);
    return () => mq.removeEventListener("change", apply);
  }, []);

  const toggle = () =>
    setCollapsed((c) => {
      try { localStorage.setItem(KEY, String(!c)); } catch { /* ignore */ }
      return !c;
    });

  return (
    <div className="mr-shell" dir="ltr">
      <Sidebar collapsed={collapsed} onToggle={toggle} />
      <div className="mr-main">
        <Navbar />
        <main className="mr-content" id="main-content">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
