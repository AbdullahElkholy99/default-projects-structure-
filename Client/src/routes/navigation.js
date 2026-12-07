import { canAccess } from "../auth/authz";
import { routes } from "./routeConfig";

function joinPath(base, path) {
  if (!path) return base || "/";
  if (path.startsWith("/")) return path;
  const prefix = base && base !== "/" ? base : "";
  return `${prefix}/${path}`.replace(/\/+/g, "/");
}

const SIDEBAR_LAYOUT = [
  {
    id: "people",
    label: "Administration",
    icon: "shield",
    section: "MANAGEMENT",
    children: [
      { id: "admin-user-management", label: "User Management" },
      { id: "admin-roles-management", label: "Roles & Permissions" },
    ],
  },
];

function findItem(items, reference) {
  return (
    items.find((item) => item.id === reference.id) ||
    items.find((item) => item.label.toLowerCase() === reference.label.toLowerCase())
  );
}

function flattenRoutes(items, basePath = "", inheritedAccess = { authenticated: false, public: true }, out = []) {
  for (const route of items || []) {
    const path = route.index ? basePath || "/" : joinPath(basePath, route.path);
    const access = route.access || inheritedAccess;

    if (route.nav?.showInSidebar) {
      out.push({
        id: route.id || path,
        path,
        label: route.nav.label || route.id || path,
        icon: route.nav.icon,
        section: route.nav.section || "actions",
        group: route.nav.group || null,
        groupIcon: route.nav.groupIcon || null,
        submenu: route.nav.submenu || null,
        submenuIcon: route.nav.submenuIcon || null,
        order: route.nav.order ?? 100,
        access,
      });
    }

    if (Array.isArray(route.children) && route.children.length > 0) {
      flattenRoutes(route.children, path, access, out);
    }
  }
  return out;
}

export function getSidebarModel(auth) {
  const items = flattenRoutes(routes).filter((item) => canAccess(auth, item.access));

  const primary = items
    .filter((item) => item.section === "primary" && !item.group)
    .sort((a, b) => a.order - b.order);

  const groups = SIDEBAR_LAYOUT.map((definition) => {
    if (definition.direct) {
      const source = findItem(items, definition);
      if (!source) return null;
      return {
        ...source,
        id: definition.id,
        label: definition.label,
        icon: definition.icon || source.icon,
        section: definition.section,
        direct: true,
        children: [],
      };
    }

    const children = definition.children
      .map((reference) => {
        const source = findItem(items, reference);
        return source ? { ...source, id: reference.id, label: reference.label } : null;
      })
      .filter(Boolean);

    if (children.length === 0) return null;

    return {
      id: definition.id,
      label: definition.label,
      icon: definition.icon,
      section: definition.section,
      children,
    };
  }).filter(Boolean);

  return { primary, groups };
}
