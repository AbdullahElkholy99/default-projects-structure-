import {
  afterAll,
  afterEach,
  beforeAll,
  beforeEach,
  describe,
  expect,
  it,
  vi,
} from "vitest";
import {
  cleanup,
  fireEvent,
  render,
  screen,
  waitFor,
  within,
} from "@testing-library/react";
import Profile from "./Profile";

const mocks = vi.hoisted(() => ({
  useAuth: vi.fn(),
  refreshSession: vi.fn(),
  getMyProfile: vi.fn(),
  updateProfile: vi.fn(),
  changePassword: vi.fn(),
  uploadProfileImage: vi.fn(),
  removeProfileImage: vi.fn(),
  resolveProfileImageUrl: vi.fn(),
  scrollIntoView: vi.fn(),
  createObjectURL: vi.fn(),
  revokeObjectURL: vi.fn(),
  scrollTargets: [],
  location: { hash: "" },
}));

vi.mock("../context/useAuth", () => ({
  useAuth: () => mocks.useAuth(),
}));

vi.mock("../services/profileService", () => ({
  profileService: {
    getMyProfile: mocks.getMyProfile,
    updateProfile: mocks.updateProfile,
    changePassword: mocks.changePassword,
    uploadProfileImage: mocks.uploadProfileImage,
    removeProfileImage: mocks.removeProfileImage,
  },
  resolveProfileImageUrl: mocks.resolveProfileImageUrl,
}));

vi.mock("react-router-dom", async () => {
  const actual = await vi.importActual("react-router-dom");
  return {
    ...actual,
    useLocation: () => ({
      pathname: "/profile",
      search: "",
      hash: mocks.location.hash,
      state: null,
      key: "profile",
    }),
  };
});

const baseProfile = {
  id: "user-1",
  userName: "omar",
  email: "omar@example.com",
  firstName: "Omar",
  lastName: "Elkholy",
  phoneNumber: "+20 100 000 0000",
  emailConfirmed: true,
  twoFactorEnabled: false,
  roles: ["Manager"],
  permissions: [],
  profileImageUrl: null,
};

const originalCreateObjectURL = URL.createObjectURL;
const originalRevokeObjectURL = URL.revokeObjectURL;
const originalScrollIntoView = HTMLElement.prototype.scrollIntoView;

beforeAll(() => {
  Object.defineProperty(URL, "createObjectURL", {
    configurable: true,
    writable: true,
    value: mocks.createObjectURL,
  });
  Object.defineProperty(URL, "revokeObjectURL", {
    configurable: true,
    writable: true,
    value: mocks.revokeObjectURL,
  });
  Object.defineProperty(HTMLElement.prototype, "scrollIntoView", {
    configurable: true,
    writable: true,
    value: function scrollIntoViewSpy(...args) {
      mocks.scrollTargets.push({ element: this, args });
      return mocks.scrollIntoView(...args);
    },
  });
});

afterAll(() => {
  Object.defineProperty(URL, "createObjectURL", {
    configurable: true,
    writable: true,
    value: originalCreateObjectURL,
  });
  Object.defineProperty(URL, "revokeObjectURL", {
    configurable: true,
    writable: true,
    value: originalRevokeObjectURL,
  });
  Object.defineProperty(HTMLElement.prototype, "scrollIntoView", {
    configurable: true,
    writable: true,
    value: originalScrollIntoView,
  });
});

beforeEach(() => {
  vi.clearAllMocks();
  mocks.location.hash = "";
  mocks.scrollTargets.length = 0;

  mocks.useAuth.mockReturnValue({
    accessToken: "access-token",
    user: null,
    loading: false,
    refreshSession: mocks.refreshSession,
  });
  mocks.getMyProfile.mockResolvedValue(baseProfile);
  mocks.updateProfile.mockResolvedValue({});
  mocks.changePassword.mockResolvedValue({});
  mocks.uploadProfileImage.mockResolvedValue({
    profileImageUrl: "/Uploads/profile-images/new.png",
  });
  mocks.removeProfileImage.mockResolvedValue({});
  mocks.refreshSession.mockResolvedValue({});
  mocks.createObjectURL.mockReturnValue("blob:preview");
  mocks.resolveProfileImageUrl.mockImplementation((path) => {
    if (!path) return "";
    return `https://api.example.test${path.startsWith("/") ? path : `/${path}`}`;
  });
});

afterEach(() => {
  cleanup();
});

async function renderProfile(options = {}) {
  const { auth, hash, profile } = options;

  mocks.location.hash = hash ?? "";
  mocks.useAuth.mockReturnValue({
    accessToken: "access-token",
    user: null,
    loading: false,
    refreshSession: mocks.refreshSession,
    ...auth,
  });
  if (profile) mocks.getMyProfile.mockResolvedValue(profile);

  const view = render(<Profile />);
  await screen.findByRole("heading", { level: 1, name: "My Profile" });
  await screen.findByRole("heading", { level: 2, name: "Profile Overview" });
  return view;
}

function loadedProfile(overrides = {}) {
  return { ...baseProfile, ...overrides };
}

describe("Profile page", () => {
  it("renders an English-only LTR page with stable section ids", async () => {
    const { container } = await renderProfile();

    expect(container.querySelector('[dir="ltr"]')).toBeInTheDocument();
    expect(
      screen.getByRole("heading", { level: 1, name: "My Profile" }),
    ).toBeInTheDocument();
    expect(
      screen.getByText("Manage your account details and security settings."),
    ).toBeInTheDocument();

    [
      "Profile Overview",
      "Account Information",
      "Change Password",
    ].forEach((heading) => {
      expect(screen.getByRole("heading", { level: 2, name: heading })).toBeInTheDocument();
    });

    [
      "Full Name",
      "Username",
      "Email Address",
      "Phone Number",
      "Roles",
      "Two-Factor Authentication",
    ].forEach((label) => {
      expect(screen.getAllByText(label).length).toBeGreaterThan(0);
    });

    expect(screen.getByRole("button", { name: "Upload Photo" })).toBeInTheDocument();
    expect(screen.queryByRole("button", { name: "Remove Photo" })).not.toBeInTheDocument();
    expect(document.getElementById("account-settings")).toBeInTheDocument();
    expect(document.getElementById("change-password")).toBeInTheDocument();
    expect(container.textContent).not.toMatch(/[\u0600-\u06FF]/);
  });

  it("shows initials when there is no photo and the resolved image when there is one", async () => {
    await renderProfile();
    expect(screen.getByText("OE")).toBeInTheDocument();
    expect(screen.queryByAltText(/profile photo/i)).not.toBeInTheDocument();

    cleanup();
    await renderProfile({
      profile: loadedProfile({
        profileImageUrl: "/Uploads/profile-images/omar.png",
      }),
    });

    expect(
      screen.getByAltText("Omar Elkholy's profile photo"),
    ).toHaveAttribute("src", "https://api.example.test/Uploads/profile-images/omar.png");
    expect(screen.queryByText("OE")).not.toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Change Photo" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Remove Photo" })).toBeInTheDocument();
  });

  it("rejects unsupported and oversized image files before calling the API", async () => {
    const { container } = await renderProfile();
    const input = container.querySelector('input[type="file"]');

    const wrongType = new File(["content"], "notes.txt", { type: "text/plain" });
    fireEvent.change(input, { target: { files: [wrongType] } });

    expect(
      await screen.findByText("Choose a JPEG, JPG, PNG, or WEBP image."),
    ).toBeInTheDocument();
    expect(mocks.uploadProfileImage).not.toHaveBeenCalled();

    const oversized = new File(["content"], "large.png", { type: "image/png" });
    Object.defineProperty(oversized, "size", {
      value: 5 * 1024 * 1024 + 1,
    });
    fireEvent.change(input, { target: { files: [oversized] } });

    expect(
      await screen.findByText("The image is larger than 5 MB. Choose a smaller file."),
    ).toBeInTheDocument();
    expect(mocks.uploadProfileImage).not.toHaveBeenCalled();
  });

  it("previews a valid file, uploads it, refreshes session and profile data, and revokes the preview URL", async () => {
    const { container } = await renderProfile();
    const input = container.querySelector('input[type="file"]');
    const image = new File(["content"], "avatar.png", { type: "image/png" });

    fireEvent.change(input, { target: { files: [image] } });

    expect(await screen.findByAltText("Selected profile photo preview")).toHaveAttribute(
      "src",
      "blob:preview",
    );
    expect(screen.getByText("avatar.png")).toBeInTheDocument();

    fireEvent.click(screen.getByRole("button", { name: "Save profile photo" }));

    await waitFor(() => expect(mocks.uploadProfileImage).toHaveBeenCalledWith(image));
    await waitFor(() => expect(mocks.refreshSession).toHaveBeenCalledTimes(1));
    await waitFor(() => expect(mocks.getMyProfile.mock.calls.length).toBeGreaterThan(1));
    await waitFor(() => expect(mocks.revokeObjectURL).toHaveBeenCalledWith("blob:preview"));

    expect(await screen.findByText("Profile photo updated.")).toBeInTheDocument();
    expect(screen.getByAltText("Omar Elkholy's profile photo")).toHaveAttribute(
      "src",
      "https://api.example.test/Uploads/profile-images/new.png",
    );
    expect(screen.getByRole("button", { name: "Change Photo" })).toBeInTheDocument();
  });

  it("discards a pending file selection and revokes its preview URL", async () => {
    const { container } = await renderProfile();
    const input = container.querySelector('input[type="file"]');
    const image = new File(["content"], "avatar.png", { type: "image/png" });

    fireEvent.change(input, { target: { files: [image] } });
    const preview = await screen.findByAltText("Selected profile photo preview");

    fireEvent.click(
      within(preview.closest(".profile-photo-selection")).getByRole("button", {
        name: "Cancel",
      }),
    );

    expect(screen.queryByAltText("Selected profile photo preview")).not.toBeInTheDocument();
    expect(screen.queryByText("avatar.png")).not.toBeInTheDocument();
    expect(input.value).toBe("");
    expect(mocks.revokeObjectURL).toHaveBeenCalledWith("blob:preview");
    expect(mocks.uploadProfileImage).not.toHaveBeenCalled();
  });

  it("revokes a pending preview URL when the page unmounts", async () => {
    const { container } = await renderProfile();
    const input = container.querySelector('input[type="file"]');
    const image = new File(["content"], "avatar.png", { type: "image/png" });

    fireEvent.change(input, { target: { files: [image] } });
    expect(await screen.findByAltText("Selected profile photo preview")).toBeInTheDocument();

    cleanup();

    expect(mocks.revokeObjectURL).toHaveBeenCalledWith("blob:preview");
  });

  it("asks for English confirmation before removing a photo", async () => {
    await renderProfile({
      profile: loadedProfile({
        profileImageUrl: "/Uploads/profile-images/omar.png",
      }),
    });

    fireEvent.click(screen.getByRole("button", { name: "Remove Photo" }));

    const confirmation = await screen.findByText("Remove profile photo?");
    const dialog = confirmation.closest("div.relative");
    expect(dialog).toBeInTheDocument();
    expect(
      within(dialog).getByText(
        "This will remove your current profile photo. You can upload a new one at any time.",
      ),
    ).toBeInTheDocument();

    fireEvent.click(within(dialog).getByRole("button", { name: "Cancel" }));
    await waitFor(() =>
      expect(screen.queryByText("Remove profile photo?")).not.toBeInTheDocument(),
    );
    expect(mocks.removeProfileImage).not.toHaveBeenCalled();

    fireEvent.click(screen.getByRole("button", { name: "Remove Photo" }));
    const nextConfirmation = await screen.findByText("Remove profile photo?");
    const nextDialog = nextConfirmation.closest("div.relative");
    fireEvent.click(within(nextDialog).getByRole("button", { name: "Remove Photo" }));

    await waitFor(() => expect(mocks.removeProfileImage).toHaveBeenCalledTimes(1));
    await waitFor(() => expect(mocks.refreshSession).toHaveBeenCalledTimes(1));
    expect(await screen.findByText("Profile photo removed.")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Upload Photo" })).toBeInTheDocument();
    expect(
      screen.queryByAltText("Omar Elkholy's profile photo"),
    ).not.toBeInTheDocument();
  });

  it("validates the phone field, gates Save on dirty state and restores the value on Cancel", async () => {
    await renderProfile();

    const saveButton = screen.getByRole("button", { name: "Save account details" });
    const phoneInput = screen.getByLabelText("Phone Number");
    await waitFor(() => expect(phoneInput).toHaveValue(baseProfile.phoneNumber));
    expect(saveButton).toBeDisabled();

    fireEvent.change(phoneInput, { target: { value: "12" } });
    expect(
      await screen.findByText("Enter a valid phone number (at least 7 digits)."),
    ).toBeInTheDocument();
    expect(saveButton).toBeDisabled();

    fireEvent.change(phoneInput, { target: { value: "+20 100 000 0001" } });
    expect(
      screen.queryByText("Enter a valid phone number (at least 7 digits)."),
    ).not.toBeInTheDocument();
    expect(saveButton).toBeEnabled();

    fireEvent.click(screen.getByRole("button", { name: "Cancel" }));
    expect(phoneInput).toHaveValue(baseProfile.phoneNumber);
    expect(saveButton).toBeDisabled();

    fireEvent.change(phoneInput, { target: { value: "+20 100 000 0002" } });
    expect(saveButton).toBeEnabled();
    fireEvent.click(saveButton);

    await waitFor(() =>
      expect(mocks.updateProfile).toHaveBeenCalledWith({
        firstName: "Omar",
        lastName: "Elkholy",
        phoneNumber: "+20 100 000 0002",
      }),
    );
    expect(await screen.findByText("Account details saved successfully.")).toBeInTheDocument();
  });

  it("toggles password visibility, enforces the rules and clears fields after success", async () => {
    await renderProfile();

    const currentInput = screen.getByLabelText("Current Password");
    const newInput = screen.getByLabelText("New Password");
    const confirmInput = screen.getByLabelText("Confirm New Password");
    const submitButton = screen.getByRole("button", { name: "Change password" });
    const form = submitButton.closest("form");

    expect(currentInput).toHaveAttribute("type", "password");
    fireEvent.click(screen.getByRole("button", { name: "Show Current Password" }));
    expect(currentInput).toHaveAttribute("type", "text");
    fireEvent.click(screen.getByRole("button", { name: "Hide Current Password" }));
    expect(currentInput).toHaveAttribute("type", "password");

    expect(submitButton).toBeDisabled();
    fireEvent.change(currentInput, { target: { value: "OldPass1" } });
    fireEvent.change(newInput, { target: { value: "abc" } });
    fireEvent.change(confirmInput, { target: { value: "different" } });
    fireEvent.submit(form);

    expect(
      await screen.findByText("Password must be at least 8 characters."),
    ).toBeInTheDocument();
    expect(screen.getByText("Passwords do not match.")).toBeInTheDocument();
    expect(mocks.changePassword).not.toHaveBeenCalled();

    fireEvent.change(newInput, { target: { value: "OldPass1" } });
    fireEvent.change(confirmInput, { target: { value: "OldPass1" } });
    fireEvent.submit(form);
    expect(
      await screen.findByText(
        "New password must be different from the current password.",
      ),
    ).toBeInTheDocument();

    fireEvent.change(newInput, { target: { value: "NewPass123" } });
    fireEvent.change(confirmInput, { target: { value: "NewPass123" } });
    await waitFor(() => expect(submitButton).toBeEnabled());

    fireEvent.click(submitButton);
    await waitFor(() =>
      expect(mocks.changePassword).toHaveBeenCalledWith({
        currentPassword: "OldPass1",
        newPassword: "NewPass123",
        confirmPassword: "NewPass123",
      }),
    );
    expect(await screen.findByText("Password changed successfully.")).toBeInTheDocument();
    expect(currentInput).toHaveValue("");
    expect(newInput).toHaveValue("");
    expect(confirmInput).toHaveValue("");
    expect(submitButton).toBeDisabled();
    expect(screen.getByText(/At least 8 characters/)).toBeInTheDocument();
  });

  it.each([
    ["account-settings", "#account-settings"],
    ["change-password", "#change-password"],
  ])("scrolls to the %s section from its hash", async (sectionId, hash) => {
    await renderProfile({ hash });

    await waitFor(() =>
      expect(
        mocks.scrollTargets.some(({ element }) => element?.id === sectionId),
      ).toBe(true),
    );
    expect(mocks.scrollIntoView).toHaveBeenCalledWith({
      behavior: "smooth",
      block: "start",
    });
  });
});
