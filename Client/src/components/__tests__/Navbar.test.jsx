import { cleanup, render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router-dom";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import Navbar from "../Navbar";

const mockUseAuth = vi.fn();

vi.mock("../../context/useAuth", () => ({ useAuth: () => mockUseAuth() }));
vi.mock("../../features/notifications/components/NotificationBell", () => ({
  default: () => <button type="button" className="mr-icon-btn" aria-label="Notifications" />,
}));

function renderNavbar() {
  mockUseAuth.mockReturnValue({
    isAuthenticated: true,
    user: {
      unique_name: "Omar Elkholy",
      email: "omar@example.com",
      role: "Admin",
      roles: ["Admin"],
    },
    role: "Admin",
    roles: ["Admin"],
    permissions: [],
    logout: vi.fn(),
  });

  return render(
    <MemoryRouter initialEntries={["/dashboard"]}>
      <Navbar />
    </MemoryRouter>
  );
}

describe("Navbar regression", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  afterEach(() => {
    cleanup();
  });

  it("keeps the title, welcome message, sign-in time and control order unchanged", () => {
    const { container } = renderNavbar();

    expect(screen.getByRole("heading", { name: "Dashboard" })).toBeInTheDocument();
    expect(screen.getByText("Welcome, Omar Elkholy")).toBeInTheDocument();
    expect(screen.getByText(/^Signed in at \d{2}:\d{2}$/)).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Toggle fullscreen" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Notifications" })).toBeInTheDocument();

    const right = container.querySelector(".mr-nav-right");
    expect([...right.children].map((element) => element.className)).toEqual([
      "mr-welcome",
      "mr-icon-btn",
      "mr-icon-btn",
      "mr-avatar",
    ]);
    expect(right.lastElementChild).toHaveClass("mr-avatar");
    expect(right.lastElementChild).toHaveTextContent("OE");
    expect(right.lastElementChild).toHaveAttribute("title", "Omar Elkholy");
  });

  it("keeps the fullscreen button working", async () => {
    const user = userEvent.setup();
    const requestFullscreen = vi.fn();
    const original = document.documentElement.requestFullscreen;
    document.documentElement.requestFullscreen = requestFullscreen;
    renderNavbar();

    await user.click(screen.getByRole("button", { name: "Toggle fullscreen" }));
    expect(requestFullscreen).toHaveBeenCalledTimes(1);

    document.documentElement.requestFullscreen = original;
  });

  it("opens the profile menu from the unchanged avatar element", async () => {
    const user = userEvent.setup();
    const { container } = renderNavbar();

    const avatar = container.querySelector(".mr-avatar");
    await user.click(avatar);

    expect(screen.getByRole("menu", { name: "Profile menu" })).toBeInTheDocument();
    expect(avatar).toHaveAttribute("aria-expanded", "true");
    await user.click(avatar);
    await waitFor(() => expect(screen.queryByRole("menu")).not.toBeInTheDocument());
  });
});
