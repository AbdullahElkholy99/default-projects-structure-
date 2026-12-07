import { lazy } from "react";
import { Navigate } from "react-router-dom";
import { ADMIN_ROLES } from "../constants/roles";
import BottomLayout from "../layouts/BottomLayout";

const LoginPage = lazy(() => import("../components/Auth/LoginComponent/Login"));
const Dashboard = lazy(() => import("../pages/Dashboard"));
const Profile = lazy(() => import("../pages/Profile"));
const Forbidden = lazy(() => import("../pages/Forbidden"));
const NotFound = lazy(() => import("../pages/NotFound"));
const UserManagementPage = lazy(() => import("../pages/admin/UserManagement"));
const RolesManagementPage = lazy(() => import("../pages/admin/RolesManagement"));

const MAIN_LAYOUT = "main";

export const routes = [
  {
    id: "login",
    path: "/login",
    element: LoginPage,
    access: { public: true, guestOnly: true, redirectAuthenticatedTo: "/profile" },
  },
  {
    id: "forbidden",
    path: "/forbidden",
    element: Forbidden,
    access: { public: true },
  },
  {
    id: "app-root",
    path: "/",
    layout: MAIN_LAYOUT,
    access: { authenticated: true },
    children: [
      {
        id: "root-redirect",
        index: true,
        element: () => <Navigate to="/profile" replace />,
        access: { authenticated: true },
      },
      {
        id: "dashboard",
        path: "dashboard",
        element: Dashboard,
        access: { authenticated: true, roles: ["Admin", "SuperAdmin"] },
        nav: {
          label: "Dashboard",
          icon: "grid",
          section: "primary",
          order: 0,
          showInSidebar: true,
        },
      },
      {
        id: "admin-user-management",
        path: "admin/user-management",
        element: UserManagementPage,
        access: { authenticated: true, roles: ["Admin", "SuperAdmin"] },
        nav: {
          label: "User Management",
          icon: "users",
          section: "admin",
          group: "Administration",
          groupIcon: "shield",
          order: 40,
          showInSidebar: true,
        },
      },
      {
        id: "admin-roles-management",
        path: "admin/roles",
        element: RolesManagementPage,
        access: { authenticated: true, roles: ["Admin", "SuperAdmin"] },
        nav: {
          label: "Roles & Permissions",
          icon: "shield",
          section: "admin",
          group: "Administration",
          groupIcon: "shield",
          order: 41,
          showInSidebar: true,
        },
      },
      {
        id: "profile",
        path: "profile",
        element: Profile,
        access: { authenticated: true },
        nav: {
          label: "Profile",
          showInSidebar: false,
        },
      },
    ],
  },
  {
    id: "not-found",
    path: "*",
    element: NotFound,
    access: { public: true },
  },
];

export const layouts = {
  [MAIN_LAYOUT]: BottomLayout,
};
