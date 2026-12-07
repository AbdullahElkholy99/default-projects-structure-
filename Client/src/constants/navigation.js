/**
 * Single source of truth for sidebar navigation groups and items.
 * Each item may have: title, path, icon, roles (for admin-only gating), and sub-items.
 * Only items whose route AND component exist are rendered by the Sidebar.
 */
export const NAVIGATION_GROUPS = [
  {
    label: "Dashboard",
    path: "/dashboard",
    icon: "Speedometer", // Will use lucide-react icon component
    roles: [], // No role restriction - always visible
  },
  {
    label: "NAVIGATION",
    title: "NAVIGATION", // Special: renders as a section label, not a clickable item
    isSection: true,
  },
  {
    label: "Actions",
    icon: "Menu", // placeholder; actual icons set per-item
    roles: [], // No restriction; admin-only items filtered later
    items: [
      { title: "Expenses", path: "/expenses", roles: [] },
      { title: "New expense", path: "/expenses/new", roles: [], enabled: true },
    ],
  },
  {
    label: "Reports",
    icon: "BarChart2", // placeholder
    roles: [],
    items: [],
  },
  {
    label: "Administration",
    icon: "Settings", // placeholder
    roles: ["SuperAdmin", "Manager"], // admin-only
    items: [],
  },
];