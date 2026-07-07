import { Navigate, Route, Routes } from "react-router-dom";
import MainNav from "./components/MainNav.jsx";
import ProtectedRoute from "./components/ProtectedRoute.jsx";
import AdminCampsPage from "./pages/AdminCampsPage.jsx";
import AuthPage from "./pages/AuthPage.jsx";
import BookingPage from "./pages/BookingPage.jsx";
import ConfirmationPage from "./pages/ConfirmationPage.jsx";
import DashboardPage from "./pages/DashboardPage.jsx";
import ManageBookingPage from "./pages/ManageBookingPage.jsx";

export default function App() {
  return (
    <div className="app-shell">
      <MainNav />
      <main className="app-main">
        <Routes>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/login" element={<AuthPage mode="login" />} />
          <Route path="/register" element={<AuthPage mode="register" />} />
          <Route
            path="/book/:campId"
            element={
              <ProtectedRoute>
                <BookingPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/confirmation/:reference"
            element={<ConfirmationPage />}
          />
          <Route path="/manage-booking" element={<ManageBookingPage />} />
          <Route
            path="/admin/camps"
            element={
              <ProtectedRoute requireAdmin>
                <AdminCampsPage />
              </ProtectedRoute>
            }
          />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
      <footer className="site-footer">
        <div className="footer-content">
          <div className="footer-brand">
            <h3>CampNest</h3>
            <p>
              Premium outdoor booking platform for unforgettable camping
              experiences.
            </p>
          </div>

          <div className="footer-links">
            <span>
              Developed by <strong>Sanskar Soni</strong>
            </span>

            <div className="footer-socials">
              <a
                href="https://sunscar.dev"
                target="_blank"
                rel="noopener noreferrer"
              >
                Portfolio
              </a>

              <a
                href="https://github.com/sunscarsonys"
                target="_blank"
                rel="noopener noreferrer"
              >
                GitHub
              </a>
            </div>
          </div>
        </div>

        <div className="footer-bottom">
          <p>
            © {new Date().getFullYear()} CampNest. Built for seamless
            reservations, cancellations, and stay reviews.
          </p>
        </div>
      </footer>
    </div>
  );
}
