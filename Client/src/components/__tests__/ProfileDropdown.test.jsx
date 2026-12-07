import { cleanup, render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, useLocation } from "react-router-dom";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import ProfileDropdown from "../ProfileDropdown";

const mockUseAuth = vi.fn();
const mockLogout = vi.fn();

vi.mock("../../context/useAuth", () => ({ useAuth: () => mockUseAuth() }));

const defaultUser = {
  unique_name: "Omar Elkholy",
  email: "omar@example.com",
  role: "Admin",
  roles: ["Admin"],
  permission: [],
};

function LocationProbe() {
  const { pathname, hash } = useLocation();
  return <div data-testid="location">{`${pathname}${hash}`}</div>;
}

function renderDropdown(overrides = {}) {
  mockUseAuth.mockReturnValue({
    isAuthenticated: true,
    user: defaultUser,
    role: "Admin",
    roles: ["Admin"],
    permissions: [],
    logout: mockLogout,
    ...overrides,
  });

  return render(
    <MemoryRouter initialEntries={["/dashboard"]}>
      <ProfileDropdown
        renderTrigger={(triggerProps) => (
          <div className="mr-avatar" title="Omar Elkholy" {...triggerProps}>
            OE
          </div>
        )}
      />
      <LocationProbe />
    </MemoryRouter>
  );
}

async function openMenu(user) {
  await user.click(screen.getByRole("button", { name: "Open profile menu" }));
  return screen.getByRole("menu", { name: "Profile menu" });
}

describe("ProfileDropdown", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  afterEach(() => {
    cleanup();
  });

  it("opens on avatar click and closes on a second click", async () => {
    const user = userEvent.setup();
    renderDropdown();

    const avatar = screen.getByRole("button", { name: "Open profile menu" });
    expect(avatar).toHaveAttribute("aria-expanded", "false");

    await openMenu(user);
    expect(avatar).toHaveAttribute("aria-expanded", "true");
    expect(avatar).toHaveAttribute("aria-haspopup", "menu");
    expect(screen.getByRole("menuitem", { name: "My Profile" })).toBeInTheDocument();

    await user.click(avatar);
    await waitFor(() => expect(screen.queryByRole("menu")).not.toBeInTheDocument());
    expect(avatar).toHaveAttribute("aria-expanded", "false");
  });

  it("closes on outside click", async () => {
    const user = userEvent.setup();
    renderDropdown();
    await openMenu(user);

    await user.click(screen.getByTestId("location"));

    await waitFor(() => expect(screen.queryByRole("menu")).not.toBeInTheDocument());
  });

  it("closes on Escape and returns focus to the avatar", async () => {
    const user = userEvent.setup();
    renderDropdown();
    await openMenu(user);

    expect(document.activeElement).toBe(screen.getByRole("menuitem", { name: "My Profile" }));
    await user.keyboard("{Escape}");

    await waitFor(() => expect(screen.queryByRole("menu")).not.toBeInTheDocument());
    expect(document.activeElement).toBe(screen.getByRole("button", { name: "Open profile menu" }));
  });

  it("supports arrow, Home and End keyboard navigation", async () => {
    const user = userEvent.setup();
    renderDropdown();
    await openMenu(user);

    await user.keyboard("{ArrowDown}");
    expect(document.activeElement).toBe(screen.getByRole("menuitem", { name: "Account Settings" }));

    await user.keyboard("{End}");
    expect(document.activeElement).toBe(screen.getByRole("menuitem", { name: "Sign Out" }));

    await user.keyboard("{Home}");
    expect(document.activeElement).toBe(screen.getByRole("menuitem", { name: "My Profile" }));

    await user.keyboard("{ArrowUp}");
    expect(document.activeElement).toBe(screen.getByRole("menuitem", { name: "Sign Out" }));
  });

  it("opens with the keyboard as well as with a click", async () => {
    const user = userEvent.setup();
    renderDropdown();

    await user.tab();
    expect(document.activeElement).toBe(screen.getByRole("button", { name: "Open profile menu" }));

    await user.keyboard("{Enter}");
    expect(screen.getByRole("menu", { name: "Profile menu" })).toBeInTheDocument();
  });

  it("shows the authenticated user's name, email and role, with initials fallback", async () => {
    const user = userEvent.setup();
    renderDropdown();
    const menu = await openMenu(user);

    expect(menu).toHaveTextContent("Omar Elkholy");
    expect(menu).toHaveTextContent("omar@example.com");
    expect(menu).toHaveTextContent("Admin");
    expect(menu).toHaveTextContent("OE");
  });

  it.each([
    ["User", "User"],
    ["Admin", "Admin"],
    ["SuperAdmin", "SuperAdmin"],
  ])("reports the %s role correctly", async (role, expectedLabel) => {
    const user = userEvent.setup();
    renderDropdown({
      user: { ...defaultUser, role, roles: [role] },
      role,
      roles: [role],
    });
    const menu = await openMenu(user);

    expect(menu).toHaveTextContent(expectedLabel);
  });

  it("falls back to User initials when the token has no user details", async () => {
    const user = userEvent.setup();
    renderDropdown({ user: null, role: null, roles: [] });
    const menu = await openMenu(user);

    expect(menu).toHaveTextContent("User");
    expect(menu).toHaveTextContent("U");
  });

  it("navigates to the real profile page and its supported sections", async () => {
    const user = userEvent.setup();
    renderDropdown();
    await openMenu(user);

    await user.click(screen.getByRole("menuitem", { name: "My Profile" }));
    expect(screen.getByTestId("location")).toHaveTextContent("/profile");
    await waitFor(() => expect(screen.queryByRole("menu")).not.toBeInTheDocument());

    await openMenu(user);
    await user.click(screen.getByRole("menuitem", { name: "Account Settings" }));
    expect(screen.getByTestId("location")).toHaveTextContent("/profile#account-settings");

    await openMenu(user);
    await user.click(screen.getByRole("menuitem", { name: "Change Password" }));
    expect(screen.getByTestId("location")).toHaveTextContent("/profile#change-password");
  });

  it("does not expose an unsupported notification preferences item or admin links", async () => {
    const user = userEvent.setup();
    renderDropdown({
      user: { ...defaultUser, role: "User", roles: ["User"] },
      role: "User",
      roles: ["User"],
    });
    await openMenu(user);

    expect(screen.queryByText("Notification Preferences")).not.toBeInTheDocument();
    expect(screen.queryByText("User Management")).not.toBeInTheDocument();
    expect(screen.queryByText("Audit Logs")).not.toBeInTheDocument();
  });

  it("reuses the existing logout mechanism and redirects to login", async () => {
    const user = userEvent.setup();
    mockLogout.mockResolvedValue(undefined);
    renderDropdown();
    await openMenu(user);

    await user.click(screen.getByRole("menuitem", { name: "Sign Out" }));

    expect(mockLogout).toHaveBeenCalledTimes(1);
    await waitFor(() => expect(screen.getByTestId("location")).toHaveTextContent("/login"));
    await waitFor(() => expect(screen.queryByRole("menu")).not.toBeInTheDocument());
  });

  it("still redirects to login when the server revoke fails", async () => {
    const user = userEvent.setup();
    mockLogout.mockRejectedValue(new Error("revoke failed"));
    renderDropdown();
    await openMenu(user);

    await user.click(screen.getByRole("menuitem", { name: "Sign Out" }));

    expect(mockLogout).toHaveBeenCalledTimes(1);
    await waitFor(() => expect(screen.getByTestId("location")).toHaveTextContent("/login"));
  });
});
