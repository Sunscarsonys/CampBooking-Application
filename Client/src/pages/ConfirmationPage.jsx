import { CheckCircle2, Copy } from "lucide-react";
import { useEffect, useState } from "react";
import toast from "react-hot-toast";
import { Link, useLocation, useParams } from "react-router-dom";
import { api } from "../api/client.js";
import { money } from "../utils/date.js";

export default function ConfirmationPage() {
  const { reference } = useParams();
  const location = useLocation();
  const [booking, setBooking] = useState(location.state?.booking || null);

  useEffect(() => {
    if (!booking) {
      api.getBooking(reference)
        .then(setBooking)
        .catch((error) => toast.error(error.message));
    }
  }, [booking, reference]);

  if (!booking) return <div className="content-shell"><div className="state-panel">Loading confirmation...</div></div>;

  return (
    <section className="confirmation content-shell">
      <div className="success-icon"><CheckCircle2 size={44} /></div>
      <p className="eyebrow">Booking confirmed</p>
      <h1>{booking.campName}</h1>
      <div className="reference-box">
        <span>{booking.bookingReference}</span>
        <button type="button" onClick={() => navigator.clipboard.writeText(booking.bookingReference).then(() => toast.success("Reference copied."))} aria-label="Copy booking reference">
          <Copy size={18} />
        </button>
      </div>
      <div className="detail-grid">
        <span>Guest<strong>{booking.userFullName}</strong></span>
        <span>Dates<strong>{booking.checkInDate} to {booking.checkOutDate}</strong></span>
        <span>Phone<strong>{booking.phoneNumber}</strong></span>
        <span>Status<strong>{booking.status}</strong></span>
        <span>Base amount<strong>{money(booking.baseAmount)}</strong></span>
        <span>Weekend surcharge<strong>{money(booking.weekendSurcharge)}</strong></span>
        <span>Discount<strong>{money(booking.discountAmount)}</strong></span>
        <span>Total charged<strong>{money(booking.totalAmount)}</strong></span>
      </div>
      <Link className="primary-button" to="/manage-booking">Manage Booking</Link>
    </section>
  );
}
