import apiClient from "../api/axios";
import { API_BASE_URL } from "../api/config";

/**
 * The signed-in user's own profile.
 *
 * The API exposes two separate concerns:
 *  - `GET/PUT /api/profile`            — own profile read/update
 *  - `POST /api/profile/image`         — profile photo upload
 *  - `DELETE /api/profile/image`       — profile photo removal
 *  - `POST /api/auth/change-password`  — password change
 */

/**
 * Resolves a profile image path against the API host.
 * Relative upload paths are served by the API, not by the SPA origin.
 */
export function resolveProfileImageUrl(path) {
  if (typeof path !== "string" || !path.trim()) return "";

  const value = path.trim();
  if (/^https?:\/\//i.test(value)) return value;

  return `${API_BASE_URL}${value.startsWith("/") ? value : `/${value}`}`;
}

export const profileService = {
  getMyProfile: async () => {
    const response = await apiClient.get("/api/profile");
    return response.data;
  },

  updateProfile: async ({ firstName, lastName, phoneNumber }) => {
    const response = await apiClient.put("/api/profile", {
      firstName,
      lastName,
      phoneNumber,
    });
    return response.data;
  },

  uploadProfileImage: async (file) => {
    const formData = new FormData();
    formData.append("file", file);

    // This config is scoped to one request. It prevents the shared client's
    // JSON content type from being applied to multipart form data.
    const response = await apiClient.post("/api/profile/image", formData, {
      headers: { "Content-Type": "multipart/form-data" },
    });
    return response.data;
  },

  removeProfileImage: async () => {
    const response = await apiClient.delete("/api/profile/image");
    return response.data;
  },

  changePassword: async ({ currentPassword, newPassword, confirmPassword }) => {
    const response = await apiClient.post("/api/auth/change-password", {
      currentPassword,
      newPassword,
      confirmPassword,
    });
    return response.data;
  },
};
