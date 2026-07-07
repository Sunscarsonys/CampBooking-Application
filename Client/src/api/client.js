const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || "http://localhost:5227/api";

async function request(path, options = {}) {
  const token = localStorage.getItem("camp_token");
  const headers = {
    "Content-Type": "application/json",
    ...options.headers
  };

  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers
  });

  if (response.status === 204) {
    return null;
  }

  const payload = await response.json().catch(() => ({}));

  if (!response.ok) {
    throw new Error(payload.message || payload.Message || payload.title || "Something went wrong.");
  }

  return payload;
}

export const api = {
  searchCamps: (params) => request(`/Camps?${new URLSearchParams(params)}`),
  getAdminCamps: () => request("/Camps/admin"),
  getCamp: (id) => request(`/Camps/${id}`),
  createCamp: (body) => request("/Camps", { method: "POST", body: JSON.stringify(body) }),
  updateCamp: (id, body) => request(`/Camps/${id}`, { method: "PUT", body: JSON.stringify(body) }),
  deleteCamp: (id) => request(`/Camps/${id}`, { method: "DELETE" }),
  login: (body) => request("/Auth/login", { method: "POST", body: JSON.stringify(body) }),
  register: (body) => request("/Auth/register", { method: "POST", body: JSON.stringify(body) }),
  createBooking: (body) => request("/Bookings", { method: "POST", body: JSON.stringify(body) }),
  getBooking: (reference) => request(`/Bookings/${reference}`),
  cancelBooking: (reference) => request(`/Bookings/${reference}/cancel`, { method: "PUT" }),
  getUserBookings: () => request("/Bookings/user"),
  getAllBookings: () => request("/Bookings"),
  getUserRatings: () => request("/Ratings/user"),
  rateCamp: (body) => request("/Ratings", { method: "POST", body: JSON.stringify(body) }),
  getCampRatings: (campId) => request(`/Ratings/camp/${campId}`),
  getCoupons: () => request("/Coupons"),
  createCoupon: (body) => request("/Coupons", { method: "POST", body: JSON.stringify(body) }),
  validateCoupon: (code) => request(`/Coupons/validate/${encodeURIComponent(code)}`)
};
