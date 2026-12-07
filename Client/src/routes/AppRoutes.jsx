import { Suspense } from "react";
import { Route, Routes } from "react-router-dom";
import BioverseLoader from "../components/BioverseLoader/BioverseLoader";
import { useFakeProgress } from "../hooks/useFakeProgress";
import RouteBoundary from "./RouteBoundary";
import RouteGuard from "./RouteGuard";
import { layouts, routes } from "./routeConfig";

function LoaderFallback() {
  const progress = useFakeProgress(false);
  return <BioverseLoader progress={progress} />;
}

function renderElement(route) {
  if (!route?.element) return null;
  const Element = route.element;
  return <Element />;
}

function withWrappers(route, node) {
  let content = node;

  if (route.lazy !== false) {
    content = <Suspense fallback={<LoaderFallback />}>{content}</Suspense>;
  }

  content = <RouteBoundary>{content}</RouteBoundary>;

  const access = route.access || (route.public ? { public: true } : { authenticated: true });
  return <RouteGuard access={access}>{content}</RouteGuard>;
}

function renderRoute(route) {
  const Layout = route.layout ? layouts[route.layout] : null;
  const hasChildren = Array.isArray(route.children) && route.children.length > 0;

  if (Layout) {
    const layoutNode = withWrappers(route, <Layout />);
    return (
      <Route
        key={route.id || route.path || "layout"}
        path={route.path}
        element={layoutNode}
      >
        {route.index ? <Route index element={withWrappers(route, renderElement(route))} /> : null}
        {hasChildren ? route.children.map(renderRoute) : null}
      </Route>
    );
  }

  if (route.index) {
    return (
      <Route
        key={route.id || "index"}
        index
        element={withWrappers(route, renderElement(route))}
      />
    );
  }

  if (hasChildren) {
    const parentElement = route.element ? withWrappers(route, renderElement(route)) : undefined;
    return (
      <Route
        key={route.id || route.path || "group"}
        path={route.path}
        element={parentElement}
      >
        {route.children.map(renderRoute)}
      </Route>
    );
  }

  return (
    <Route
      key={route.id || route.path || "route"}
      path={route.path}
      element={withWrappers(route, renderElement(route))}
    />
  );
}

export default function AppRoutes() {
  return <Routes>{routes.map(renderRoute)}</Routes>;
}
