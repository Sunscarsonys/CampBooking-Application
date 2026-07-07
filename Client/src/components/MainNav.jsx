import { useState } from "react";
import {
  LogOut,
  MapPin,
  ShieldCheck,
  Trees,
  UserRound,
  Menu,
  X,
  CalendarDays,
} from "lucide-react";
import { useDispatch, useSelector } from "react-redux";
import { Link, NavLink, useNavigate } from "react-router-dom";
import { logout } from "../store/authSlice.js";

export default function MainNav() {
  const dispatch = useDispatch();
  const navigate = useNavigate();

  const { isAuthenticated, user } = useSelector((state) => state.auth);

  const [isOpen, setIsOpen] = useState(false);

  const closeMenu = () => setIsOpen(false);

  const navClass = ({ isActive }) =>
    isActive ? "nav-item active" : "nav-item";

  function handleLogout() {
    dispatch(logout());
    closeMenu();
    navigate("/");
  }

  return (
    <header className="site-header-wrap">
      <div className="site-header">
        <div className="header-top">
          <Link
            to="/"
            className="brand"
            aria-label="CampNest Home"
            onClick={closeMenu}
          >
            <span className="brand-mark">
              <Trees size={22} strokeWidth={1.8} />
            </span>

            <div className="brand-text">
              <span className="brand-title">CampNest</span>
              <span className="brand-subtitle">
                Explore • Book • Camp
              </span>
            </div>
          </Link>

          <button
            type="button"
            className="hamburger-menu"
            onClick={() => setIsOpen((prev) => !prev)}
            aria-expanded={isOpen}
            aria-label="Toggle navigation"
          >
            {isOpen ? <X size={24} /> : <Menu size={24} />}
          </button>
        </div>

        <nav className={`nav-links ${isOpen ? "open" : ""}`}>
          <NavLink to="/" className={navClass} onClick={closeMenu}>
            <MapPin size={17} />
            <span>Discover Camps</span>
          </NavLink>

          <NavLink
            to="/manage-booking"
            className={navClass}
            onClick={closeMenu}
          >
            <CalendarDays size={17} />
            <span>My Bookings</span>
          </NavLink>

          {user?.isAdmin && (
            <NavLink
              to="/admin/camps"
              className={navClass}
              onClick={closeMenu}
            >
              <ShieldCheck size={17} />
              <span>Admin Dashboard</span>
            </NavLink>
          )}

          {isAuthenticated && (
            <div className="nav-user">
              Welcome,&nbsp;
              <strong>{user?.name || "Explorer"}</strong>
            </div>
          )}

          {!isAuthenticated ? (
            <NavLink
              to="/login"
              className="nav-cta-link"
              onClick={closeMenu}
            >
              <UserRound size={17} />
              <span>Sign In</span>
            </NavLink>
          ) : (
            <button
              type="button"
              className="icon-text-button nav-cta-link"
              onClick={handleLogout}
            >
              <LogOut size={17} />
              <span>Logout</span>
            </button>
          )}
        </nav>
      </div>
    </header>
  );
}