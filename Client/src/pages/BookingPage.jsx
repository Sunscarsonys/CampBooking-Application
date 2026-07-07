import { BadgePercent, CalendarDays, Phone, ReceiptText } from "lucide-react";
import { useEffect, useMemo, useState } from "react";
import toast from "react-hot-toast";
import { useNavigate, useParams, useSearchParams } from "react-router-dom";
import { api } from "../api/client.js";
import { addDays, money, nightsBetween, toDateInput } from "../utils/date.js";

export default function BookingPage() {
  const { campId } = useParams();
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const initialCheckIn = searchParams.get("checkIn") || toDateInput();
  const [form, setForm] = useState({
    checkInDate: initialCheckIn,
    checkOutDate: searchParams.get("checkOut") || addDays(initialCheckIn, 1),
    billingAddress: "",
    phoneNumber: "",
    couponCode: ""
  });
  const [camp, setCamp] = useState(null);
  const [coupon, setCoupon] = useState(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    api.getCamp(campId)
      .then(setCamp)
      .catch((error) => toast.error(error.message));
  }, [campId]);

  const nights = nightsBetween(form.checkInDate, form.checkOutDate);
  const baseAmount = useMemo(() => (camp ? nights * Number(camp.pricePerNight) : 0), [camp, nights]);
  const discount = coupon && nights >= coupon.minimumStayNights ? Number(coupon.discountAmount) : 0;
  const total = Math.max(0, baseAmount - discount);

  function update(field, value) {
    setForm((current) => ({ ...current, [field]: value }));
    if (field === "couponCode") setCoupon(null);
  }

  async function validateCoupon() {
    if (!form.couponCode.trim()) return;
    try {
      const data = await api.validateCoupon(form.couponCode.trim());
      setCoupon(data);
      if (nights < data.minimumStayNights) {
        toast.error(`Coupon requires at least ${data.minimumStayNights} nights.`);
      } else {
        toast.success("Coupon applied.");
      }
    } catch (error) {
      setCoupon(null);
      toast.error(error.message);
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();
    if (nights < 1) {
      toast.error("Check-out date must be after check-in date.");
      return;
    }

    setLoading(true);
    try {
      const booking = await api.createBooking({
        campId: Number(campId),
        checkInDate: form.checkInDate,
        checkOutDate: form.checkOutDate,
        billingAddress: form.billingAddress,
        phoneNumber: form.phoneNumber,
        couponCode: (coupon && nights >= coupon.minimumStayNights) ? coupon.code : null
      });
      toast.success("Booking confirmed.");
      navigate(`/confirmation/${booking.bookingReference}`, { state: { booking } });
    } catch (error) {
      toast.error(error.message);
    } finally {
      setLoading(false);
    }
  }

  if (!camp) return <div className="content-shell"><div className="state-panel">Loading camp details...</div></div>;

  return (
    <section className="booking-layout content-shell">
      <form className="form-card wide" onSubmit={handleSubmit}>
        <div className="form-title">
          <span><CalendarDays size={20} /></span>
          <div>
            <h1>Reserve {camp.name}</h1>
            <p>Complete your stay details. Payment is collected at check-in.</p>
          </div>
        </div>

        <div className="two-col">
          <label>Check-in<input type="date" value={form.checkInDate} min={toDateInput()} onChange={(e) => update("checkInDate", e.target.value)} required /></label>
          <label>Check-out<input type="date" value={form.checkOutDate} min={addDays(form.checkInDate, 1)} onChange={(e) => update("checkOutDate", e.target.value)} required /></label>
        </div>
        <label>Billing address<textarea value={form.billingAddress} onChange={(e) => update("billingAddress", e.target.value)} required minLength={8} rows="4" /></label>
        <label>Cell phone number<input value={form.phoneNumber} onChange={(e) => update("phoneNumber", e.target.value)} required pattern="[0-9+() -]{7,20}" /></label>
        <label>
          Coupon code (optional)
          <div className="coupon-row">
            <input value={form.couponCode} onChange={(e) => update("couponCode", e.target.value.toUpperCase())} placeholder="CAMP20" />
            <button className="secondary-button" type="button" onClick={validateCoupon}><BadgePercent size={17} /> Apply</button>
          </div>
        </label>

        <button className="primary-button full" type="submit" disabled={loading}>{loading ? "Confirming..." : "Confirm Booking"}</button>
      </form>

      <aside className="summary-panel">
        <img src={camp.imageUrl} alt={camp.name} />
        <h2>{camp.name}</h2>
        <p>{camp.location}</p>
        <div className="price-lines">
          <span><ReceiptText size={17} /> {money(camp.pricePerNight)} x {nights} nights <strong>{money(baseAmount)}</strong></span>
          <span>Discount <strong>-{money(discount)}</strong></span>
          <span className="total">Total <strong>{money(total)}</strong></span>
        </div>
        <p className="note"><Phone size={16} /> Keep your reference number for cancellation and rating after stay.</p>
      </aside>
    </section>
  );
}
