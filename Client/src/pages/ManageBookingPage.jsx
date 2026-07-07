import { useEffect, useState } from "react";
import { 
  Search, 
  XCircle, 
  CalendarDays, 
  MapPin, 
  Phone, 
  User, 
  Copy, 
  Check, 
  Clock, 
  Compass, 
  Calendar, 
  DollarSign, 
  MessageSquare,
  Sparkles,
  ArrowLeft,
  Star
} from "lucide-react";
import toast from "react-hot-toast";
import { useSelector } from "react-redux";
import { api } from "../api/client.js";
import RatingStars from "../components/RatingStars.jsx";
import { isPast, money } from "../utils/date.js";

export default function ManageBookingPage() {
  const { isAuthenticated, user } = useSelector((state) => state.auth);

  // Lookup-by-reference states
  const [reference, setReference] = useState("");
  const [lookupBooking, setLookupBooking] = useState(null);
  const [lookupRating, setLookupRating] = useState({ stars: 5, review: "" });
  const [showLookupView, setShowLookupView] = useState(false);

  // Authenticated dashboard states
  const [bookings, setBookings] = useState([]);
  const [loadingDashboard, setLoadingDashboard] = useState(false);
  const [activeTab, setActiveTab] = useState("current"); // "current" | "history"
  const [copiedRef, setCopiedRef] = useState("");
  const [ratingTarget, setRatingTarget] = useState(null); // campId of the stay being rated
  const [ratingForm, setRatingForm] = useState({ stars: 5, review: "" });
  const [submittingRating, setSubmittingRating] = useState(false);

  useEffect(() => {
    if (isAuthenticated) {
      fetchDashboardData();
    } else {
      setBookings([]);
      setShowLookupView(true);
    }
  }, [isAuthenticated, user]);

  async function fetchDashboardData() {
    setLoadingDashboard(true);
    try {
      const data = user?.isAdmin ? await api.getAllBookings() : await api.getUserBookings();
      const sorted = (data || []).sort(
        (a, b) => new Date(b.createdAt) - new Date(a.createdAt)
      );
      setBookings(sorted);
    } catch (error) {
      toast.error(error.message || "Failed to load dashboard bookings.");
    } finally {
      setLoadingDashboard(false);
    }
  }

  // Lookup API actions
  async function findBooking(event) {
    event.preventDefault();
    try {
      const data = await api.getBooking(reference.trim());
      setLookupBooking(data);
      toast.success("Booking loaded.");
      setShowLookupView(true);
      
      // If completed, pre-load existing rating if any
      if (isPast(data.checkOutDate) && data.ratingStars) {
        setLookupRating({
          stars: data.ratingStars,
          review: data.ratingReview || ""
        });
      } else {
        setLookupRating({ stars: 5, review: "" });
      }
    } catch (error) {
      setLookupBooking(null);
      toast.error(error.message);
    }
  }

  async function cancelLookupBooking() {
    if (!window.confirm("Are you sure you want to cancel this booking?")) {
      return;
    }
    try {
      await api.cancelBooking(lookupBooking.bookingReference);
      toast.success("Booking cancelled.");
      setLookupBooking({ ...lookupBooking, status: "Cancelled" });
      if (isAuthenticated) {
        fetchDashboardData();
      }
    } catch (error) {
      toast.error(error.message);
    }
  }

  async function submitLookupRating(event) {
    event.preventDefault();
    try {
      await api.rateCamp({
        campId: lookupBooking.campId,
        stars: lookupRating.stars,
        review: lookupRating.review
      });
      toast.success("Rating saved.");
      // Refresh lookup booking
      const updated = await api.getBooking(lookupBooking.bookingReference);
      setLookupBooking(updated);
      if (isAuthenticated) {
        fetchDashboardData();
      }
    } catch (error) {
      toast.error(error.message);
    }
  }

  // Dashboard API actions
  async function handleCancelDashboardBooking(ref) {
    if (!window.confirm("Are you sure you want to cancel this booking?")) {
      return;
    }
    try {
      await api.cancelBooking(ref);
      toast.success("Booking cancelled successfully.");
      fetchDashboardData();
    } catch (error) {
      toast.error(error.message || "Could not cancel booking.");
    }
  }

  function startDashboardRating(booking) {
    setRatingTarget(booking.campId);
    setRatingForm({
      stars: booking.ratingStars || 5,
      review: booking.ratingReview || ""
    });
  }

  async function submitDashboardRating(event, campId) {
    event.preventDefault();
    setSubmittingRating(true);
    try {
      await api.rateCamp({
        campId,
        stars: ratingForm.stars,
        review: ratingForm.review
      });
      toast.success("Thank you for your rating!");
      setRatingTarget(null);
      fetchDashboardData();
    } catch (error) {
      toast.error(error.message || "Failed to submit rating.");
    } finally {
      setSubmittingRating(false);
    }
  }

  const copyToClipboard = (text) => {
    navigator.clipboard.writeText(text);
    setCopiedRef(text);
    toast.success("Reference copied!");
    setTimeout(() => setCopiedRef(""), 2000);
  };

  // Filtering dashboard bookings
  const currentBookings = bookings.filter(
    (b) => b.status !== "Cancelled" && !isPast(b.checkOutDate)
  );
  const historyBookings = bookings.filter(
    (b) => b.status === "Cancelled" || isPast(b.checkOutDate)
  );
  const displayBookings = activeTab === "current" ? currentBookings : historyBookings;

  const canCancelLookup = lookupBooking && !isPast(lookupBooking.checkInDate) && lookupBooking.status !== "Cancelled";
  const canRateLookup = lookupBooking && isPast(lookupBooking.checkOutDate) && isAuthenticated;

  const backToDashboard = () => {
    setLookupBooking(null);
    setReference("");
    setShowLookupView(false);
  };

  return (
    <section className="manage-layout content-shell">
      {/* HEADER SECTION */}
      <div className="section-heading">
        <div>
          <p className="eyebrow">{user?.isAdmin ? "Admin Console" : "Reservations"}</p>
          <h1>{user?.isAdmin ? "All Reservations" : "Manage Booking"}</h1>
        </div>
        {isAuthenticated && showLookupView && (
          <button className="secondary-button" type="button" onClick={backToDashboard}>
            <ArrowLeft size={16} /> Back to Dashboard
          </button>
        )}
      </div>

      {/* RENDER MODE A: Lookup Result view is active */}
      {showLookupView && lookupBooking ? (
        <div className="booking-result">
          <div className="section-heading">
            <div>
              <span className="booking-ref-badge" onClick={() => copyToClipboard(lookupBooking.bookingReference)}>
                Ref: {lookupBooking.bookingReference}
                {copiedRef === lookupBooking.bookingReference ? (
                  <Check size={13} className="copy-icon text-success" />
                ) : (
                  <Copy size={13} className="copy-icon" />
                )}
              </span>
              <h2>{lookupBooking.campName}</h2>
            </div>
            {canCancelLookup && (
              <button className="danger-button" type="button" onClick={cancelLookupBooking}>
                <XCircle size={17} /> Cancel Reservation
              </button>
            )}
          </div>
          <div className="detail-grid">
            <span>Guest<strong>{lookupBooking.userFullName}</strong></span>
            <span>Dates<strong>{lookupBooking.checkInDate} to {lookupBooking.checkOutDate}</strong></span>
            <span>Status<strong className={`status-${lookupBooking.status.toLowerCase()}`}>{lookupBooking.status}</strong></span>
            <span>Total<strong>{money(lookupBooking.totalAmount)}</strong></span>
            <span>Address<strong>{lookupBooking.billingAddress}</strong></span>
            <span>Phone<strong>{lookupBooking.phoneNumber}</strong></span>
          </div>

          {canRateLookup && (
            <form className="rating-panel" onSubmit={submitLookupRating}>
              <h3>Rate your stay</h3>
              <RatingStars 
                value={lookupRating.stars} 
                onChange={(stars) => setLookupRating((curr) => ({ ...curr, stars }))} 
              />
              <textarea 
                rows="3" 
                value={lookupRating.review} 
                onChange={(e) => setLookupRating((curr) => ({ ...curr, review: e.target.value }))} 
                placeholder="Share a short review" 
              />
              <button className="primary-button" type="submit">Save Rating</button>
            </form>
          )}
          {lookupBooking && isPast(lookupBooking.checkOutDate) && !isAuthenticated && (
            <p className="note">Login to add or edit a rating for this completed stay.</p>
          )}
        </div>
      ) : (
        /* RENDER MODE B: Main view (Dashboard for Logged-In, Search Form for Guest) */
        <>
          {!isAuthenticated ? (
            /* Guest View: Standard Lookup Form + Login Prompt */
            <div className="guest-lookup-container">
              <form className="lookup-panel" onSubmit={findBooking}>
                <p className="eyebrow">Guest Lookup</p>
                <h2>Find your reservation</h2>
                <div className="lookup-row">
                  <input 
                    value={reference} 
                    onChange={(e) => setReference(e.target.value.toUpperCase())} 
                    placeholder="8-digit reference" 
                    required 
                    minLength={6} 
                  />
                  <button className="primary-button" type="submit">
                    <Search size={18} /> Search
                  </button>
                </div>
              </form>
              <div className="state-panel login-prompt-box">
                <Compass size={36} className="prompt-icon" />
                <h3>Looking for all your trips?</h3>
                <p>Log in to your account to view history, manage cancellations, and review completed stays easily.</p>
              </div>
            </div>
          ) : (
            /* Authenticated User/Admin Dashboard */
            <div className="dashboard-container">
              {/* Tabs & Reference Search Trigger row */}
              <div className="dashboard-controls-row">
                <div className="bookings-tabs">
                  <button
                    className={`tab-button ${activeTab === "current" ? "active" : ""}`}
                    onClick={() => {
                      setActiveTab("current");
                      setRatingTarget(null);
                    }}
                  >
                    <Compass size={18} />
                    Current & Upcoming ({currentBookings.length})
                  </button>
                  <button
                    className={`tab-button ${activeTab === "history" ? "active" : ""}`}
                    onClick={() => {
                      setActiveTab("history");
                      setRatingTarget(null);
                    }}
                  >
                    <Clock size={18} />
                    Booking History ({historyBookings.length})
                  </button>
                </div>

                {/* Inline Reference Search Form */}
                <form className="dashboard-search-form" onSubmit={findBooking}>
                  <input
                    value={reference}
                    onChange={(e) => setReference(e.target.value.toUpperCase())}
                    placeholder="Search any ref code..."
                    required
                  />
                  <button className="primary-button compact-btn" type="submit">
                    <Search size={14} /> Search
                  </button>
                </form>
              </div>

              {loadingDashboard ? (
                <div className="state-panel">
                  <p>Loading reservations...</p>
                </div>
              ) : displayBookings.length === 0 ? (
                <div className="state-panel empty-bookings">
                  <Calendar size={48} className="empty-icon" />
                  <h3>No bookings found</h3>
                  <p>
                    {activeTab === "current"
                      ? "There are no upcoming or ongoing bookings."
                      : "Booking history is empty."}
                  </p>
                </div>
              ) : (
                <div className="bookings-list">
                  {displayBookings.map((booking) => {
                    const hasStayOver = isPast(booking.checkOutDate);
                    const isCancelled = booking.status === "Cancelled";
                    const hasRating = booking.ratingStars !== null && booking.ratingStars !== undefined;
                    const canCancel = !isPast(booking.checkInDate) && !isCancelled;
                    const canRate = hasStayOver && !isCancelled;

                    return (
                      <div key={booking.id} className="booking-card-item">
                        <div className="booking-card-header">
                          <div>
                            <span className="booking-ref-badge" onClick={() => copyToClipboard(booking.bookingReference)}>
                              Ref: {booking.bookingReference}
                              {copiedRef === booking.bookingReference ? (
                                <Check size={13} className="copy-icon text-success" />
                              ) : (
                                <Copy size={13} className="copy-icon" />
                              )}
                            </span>
                            <h3>{booking.campName}</h3>
                          </div>

                          <div className="status-container">
                            {isCancelled ? (
                              <span className="status-badge cancelled">Cancelled</span>
                            ) : hasStayOver ? (
                              <span className="status-badge completed">Completed</span>
                            ) : (
                              <span className="status-badge confirmed">Upcoming</span>
                            )}
                          </div>
                        </div>

                        <div className="booking-card-body">
                          <div className="info-grid">
                            <div className="info-item">
                              <CalendarDays className="info-icon" size={16} />
                              <div>
                                <small>Dates of Stay</small>
                                <strong>{booking.checkInDate} to {booking.checkOutDate}</strong>
                              </div>
                            </div>

                            <div className="info-item">
                              <DollarSign className="info-icon" size={16} />
                              <div>
                                <small>Total Amount</small>
                                <strong className="price-tag">{money(booking.totalAmount)}</strong>
                              </div>
                            </div>

                            <div className="info-item">
                              <User className="info-icon" size={16} />
                              <div>
                                <small>Guest Name</small>
                                <strong>{booking.userFullName}</strong>
                              </div>
                            </div>

                            <div className="info-item">
                              <Phone className="info-icon" size={16} />
                              <div>
                                <small>Phone Number</small>
                                <strong>{booking.phoneNumber}</strong>
                              </div>
                            </div>
                          </div>

                          <div className="address-block">
                            <MapPin className="info-icon" size={16} />
                            <div>
                              <small>Billing Address</small>
                              <p>{booking.billingAddress}</p>
                            </div>
                          </div>
                        </div>

                        {/* Footer Section: Actions */}
                        <div className="booking-card-footer">
                          {canCancel && (
                            <button
                              className="danger-button text-button"
                              type="button"
                              onClick={() => handleCancelDashboardBooking(booking.bookingReference)}
                            >
                              <XCircle size={16} /> Cancel Reservation
                            </button>
                          )}

                          {canRate && (
                            <div className="rating-action-area">
                              {hasRating ? (
                                <div className="existing-rating">
                                  <div className="stars-display">
                                    {[1, 2, 3, 4, 5].map((s) => (
                                      <Star
                                        key={s}
                                        size={16}
                                        fill={s <= booking.ratingStars ? "var(--gold)" : "transparent"}
                                        stroke={s <= booking.ratingStars ? "var(--gold)" : "#c8c1b6"}
                                      />
                                    ))}
                                  </div>
                                  {booking.ratingReview && (
                                    <p className="review-quote">
                                      <MessageSquare size={12} /> "{booking.ratingReview}"
                                    </p>
                                  )}
                                  <button
                                    className="secondary-button compact-btn"
                                    type="button"
                                    onClick={() => startDashboardRating(booking)}
                                  >
                                    <Sparkles size={14} /> Edit Review
                                  </button>
                                </div>
                              ) : (
                                ratingTarget !== booking.campId && (
                                  <button
                                    className="primary-button compact-btn"
                                    type="button"
                                    onClick={() => startDashboardRating(booking)}
                                  >
                                    <Star size={14} /> Rate stay
                                  </button>
                                )
                              )}
                            </div>
                          )}
                        </div>

                        {/* Dashboard Rating Form Panel */}
                        {ratingTarget === booking.campId && (
                          <form
                            className="rating-form-panel"
                            onSubmit={(e) => submitDashboardRating(e, booking.campId)}
                          >
                            <h4>{hasRating ? "Edit your rating" : "Rate your stay at " + booking.campName}</h4>
                            <div className="form-group">
                              <label>
                                <span>Rating Stars</span>
                                <RatingStars
                                  value={ratingForm.stars}
                                  onChange={(stars) => setRatingForm((prev) => ({ ...prev, stars }))}
                                />
                              </label>
                            </div>
                            <div className="form-group">
                              <label>
                                <span>Your Review</span>
                                <textarea
                                  rows="3"
                                  value={ratingForm.review}
                                  onChange={(e) => setRatingForm((prev) => ({ ...prev, review: e.target.value }))}
                                  placeholder="Tell us about your experience..."
                                  required
                                />
                              </label>
                            </div>
                            <div className="rating-form-actions">
                              <button
                                className="secondary-button"
                                type="button"
                                onClick={() => setRatingTarget(null)}
                              >
                                Cancel
                              </button>
                              <button
                                className="primary-button"
                                type="submit"
                                disabled={submittingRating}
                              >
                                {submittingRating ? "Saving..." : "Save Rating"}
                              </button>
                            </div>
                          </form>
                        )}
                      </div>
                    );
                  })}
                </div>
              )}
            </div>
          )}
        </>
      )}
    </section>
  );
}
