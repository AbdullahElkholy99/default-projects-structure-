import { beforeEach, describe, expect, it, vi } from "vitest";
import { profileService, resolveProfileImageUrl } from "./profileService";

const mockApiClient = vi.hoisted(() => {
  const client = vi.fn();
  client.get = vi.fn();
  client.put = vi.fn();
  client.post = vi.fn();
  client.delete = vi.fn();
  return client;
});

vi.mock("../api/axios", () => ({ default: mockApiClient }));
vi.mock("../api/config", () => ({
  API_BASE_URL: "https://api.example.test",
}));

beforeEach(() => {
  vi.clearAllMocks();
  mockApiClient.get.mockResolvedValue({ data: {} });
  mockApiClient.put.mockResolvedValue({ data: {} });
  mockApiClient.post.mockResolvedValue({ data: {} });
  mockApiClient.delete.mockResolvedValue({ data: {} });
});

describe("profileService photo endpoints", () => {
  it("uploads the file as multipart form data under the field name 'file'", async () => {
    const file = new File(["content"], "avatar.png", { type: "image/png" });
    mockApiClient.post.mockResolvedValueOnce({
      data: { profileImageUrl: "/Uploads/profile-images/avatar.png" },
    });

    const result = await profileService.uploadProfileImage(file);

    expect(result).toEqual({
      profileImageUrl: "/Uploads/profile-images/avatar.png",
    });
    expect(mockApiClient.post).toHaveBeenCalledTimes(1);

    const [url, formData, config] = mockApiClient.post.mock.calls[0];
    expect(url).toBe("/api/profile/image");
    expect(formData).toBeInstanceOf(FormData);
    expect(formData.get("file")).toBe(file);
    expect(config.headers["Content-Type"]).toBe("multipart/form-data");
    expect(mockApiClient.defaults).toBeUndefined();
  });

  it("deletes the current profile photo", async () => {
    mockApiClient.delete.mockResolvedValueOnce({ data: { profileImageUrl: null } });

    const result = await profileService.removeProfileImage();

    expect(mockApiClient.delete).toHaveBeenCalledTimes(1);
    expect(mockApiClient.delete).toHaveBeenCalledWith("/api/profile/image");
    expect(result).toEqual({ profileImageUrl: null });
  });
});

describe("resolveProfileImageUrl", () => {
  it.each([
    ["/Uploads/profile-images/avatar.png", "https://api.example.test/Uploads/profile-images/avatar.png"],
    ["Uploads/profile-images/avatar.png", "https://api.example.test/Uploads/profile-images/avatar.png"],
    ["https://cdn.example.test/avatar.png", "https://cdn.example.test/avatar.png"],
  ])("resolves %s to %s", (value, expected) => {
    expect(resolveProfileImageUrl(value)).toBe(expected);
  });

  it("returns an empty string when there is no image", () => {
    expect(resolveProfileImageUrl(null)).toBe("");
    expect(resolveProfileImageUrl("")).toBe("");
  });
});
