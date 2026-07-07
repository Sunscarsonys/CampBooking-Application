import { Eye, EyeOff, LockKeyhole, ShieldCheck, Sparkles, UserCheck } from "lucide-react";
import { useState } from "react";
import toast from "react-hot-toast";
import { useDispatch } from "react-redux";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { api } from "../api/client.js";
import { setCredentials } from "../store/authSlice.js";

export default function AuthPage({ mode }) {
  const isRegister = mode === "register";
  const [showPassword, setShowPassword] = useState(false);
  const [form, setForm] = useState({
    fullName: "",
    email: "",
    phoneNumber: "",
    password: "",
    confirmPassword: ""
  });
  const [loading, setLoading] = useState(false);
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const location = useLocation();

  function update(field, value) {
    setForm((current) => ({ ...current, [field]: value }));
  }

  async function handleSubmit(event) {
    event.preventDefault();
    if (isRegister && form.password !== form.confirmPassword) {
      toast.error("Passwords do not match.");
      return;
    }

    setLoading(true);
    try {
      const response = isRegister
        ? await api.register(form)
        : await api.login({ email: form.email, password: form.password });

      toast.success(response.message || (isRegister ? "Registration complete." : "Welcome back."));

      if (isRegister) {
        navigate("/login");
        return;
      }

      dispatch(setCredentials({ token: response.token }));
      navigate(location.state?.from?.pathname || "/");
    } catch (error) {
      toast.error(error.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <section className="auth-page content-shell">
      <div className="auth-layout">
        <div className="auth-art">
          <p className="eyebrow">Secure access</p>
          <h1>{isRegister ? "Create your CampNest account" : "Welcome back to CampNest"}</h1>
          <p>Sign in to manage bookings, rate completed stays, and access your personalized reservation dashboard.</p>
          <div className="auth-feature-list">
            <span><ShieldCheck size={16} /> Protected account sessions</span>
            <span><UserCheck size={16} /> Faster booking management</span>
            <span><Sparkles size={16} /> Personalized trip history</span>
          </div>
          <p className="auth-admin-note">Admin demo: admin@campbooking.com / Admin@123</p>
        </div>
        <form className="form-card auth-card" onSubmit={handleSubmit}>
          <div className="form-title">
            <span><LockKeyhole size={20} /></span>
            <div>
              <h2>{isRegister ? "Create account" : "Sign in"}</h2>
              <p>{isRegister ? "Start booking outdoor stays." : "Continue to bookings and admin tools."}</p>
            </div>
          </div>

          {isRegister && (
            <>
              <label>Full name<input value={form.fullName} onChange={(e) => update("fullName", e.target.value)} required minLength={2} /></label>
              <label>Phone number<input value={form.phoneNumber} onChange={(e) => update("phoneNumber", e.target.value)} required pattern="[0-9+() -]{7,20}" /></label>
            </>
          )}

          <label>Email<input type="email" value={form.email} onChange={(e) => update("email", e.target.value)} required /></label>
          <label>
            Password
            <div className="password-field">
              <input type={showPassword ? "text" : "password"} value={form.password} onChange={(e) => update("password", e.target.value)} required minLength={6} />
              <button type="button" onClick={() => setShowPassword((value) => !value)} aria-label="Toggle password visibility">
                {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
              </button>
            </div>
          </label>

          {isRegister && (
            <label>Confirm password<input type="password" value={form.confirmPassword} onChange={(e) => update("confirmPassword", e.target.value)} required minLength={6} /></label>
          )}

          <button className="primary-button full" type="submit" disabled={loading}>{loading ? "Please wait..." : isRegister ? "Create Account" : "Login"}</button>
          <p className="switch-auth">
            {isRegister ? "Already have an account?" : "Need an account?"} <Link to={isRegister ? "/login" : "/register"}>{isRegister ? "Login" : "Register"}</Link>
          </p>
        </form>
      </div>
    </section>
  );
}
