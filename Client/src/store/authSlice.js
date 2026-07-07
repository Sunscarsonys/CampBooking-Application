import { createSlice } from "@reduxjs/toolkit";

function decodeToken(token) {
  if (!token) return null;
  try {
    const base64 = token.split(".")[1].replace(/-/g, "+").replace(/_/g, "/");
    return JSON.parse(window.atob(base64));
  } catch {
    return null;
  }
}

function userFromToken(token) {
  const claims = decodeToken(token);
  if (!claims) return null;

  const role = claims.role || claims["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
  return {
    email: claims.email || claims["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"],
    fullName: claims.fullName || "Guest",
    isAdmin: claims.isAdmin === "true" || role === "Admin",
    expiresAt: claims.exp ? claims.exp * 1000 : null
  };
}

const savedToken = localStorage.getItem("camp_token");
const savedUser = userFromToken(savedToken);

const authSlice = createSlice({
  name: "auth",
  initialState: {
    token: savedToken,
    user: savedUser,
    isAuthenticated: Boolean(savedToken && savedUser)
  },
  reducers: {
    setCredentials(state, action) {
      const token = action.payload.token;
      state.token = token;
      state.user = userFromToken(token);
      state.isAuthenticated = Boolean(state.user);
      localStorage.setItem("camp_token", token);
    },
    logout(state) {
      state.token = null;
      state.user = null;
      state.isAuthenticated = false;
      localStorage.removeItem("camp_token");
    }
  }
});

export const { setCredentials, logout } = authSlice.actions;
export default authSlice.reducer;
