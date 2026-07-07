import { Edit3, Plus, Trash2, X, Tent, Ticket } from "lucide-react";
import { useEffect, useState } from "react";
import toast from "react-hot-toast";
import { api } from "../api/client.js";
import { money } from "../utils/date.js";

const emptyCamp = {
  name: "",
  description: "",
  location: "",
  capacity: 2,
  pricePerNight: "",
  imageUrl: ""
};

const emptyCoupon = {
  code: "",
  discountAmount: "",
  minimumStayNights: ""
};

export default function AdminCampsPage() {
  const [activeTab, setActiveTab] = useState("camps"); // "camps" | "coupons"
  
  // Camps State
  const [camps, setCamps] = useState([]);
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState(emptyCamp);
  const [loading, setLoading] = useState(true);

  // Coupons State
  const [coupons, setCoupons] = useState([]);
  const [couponForm, setCouponForm] = useState(emptyCoupon);
  const [loadingCoupons, setLoadingCoupons] = useState(false);
  const [submittingCoupon, setSubmittingCoupon] = useState(false);

  async function loadCamps() {
    setLoading(true);
    try {
      const data = await api.getAdminCamps();
      setCamps(data || []);
    } catch (error) {
      toast.error(error.message);
    } finally {
      setLoading(false);
    }
  }

  async function loadCoupons() {
    setLoadingCoupons(true);
    try {
      const data = await api.getCoupons();
      setCoupons(data || []);
    } catch (error) {
      toast.error(error.message || "Failed to load coupons.");
    } finally {
      setLoadingCoupons(false);
    }
  }

  useEffect(() => {
    if (activeTab === "camps") {
      loadCamps();
    } else {
      loadCoupons();
    }
  }, [activeTab]);

  function startEdit(camp) {
    setEditing(camp.id);
    setForm({ ...camp });
    window.scrollTo({ top: 0, behavior: "smooth" });
  }

  function resetForm() {
    setEditing(null);
    setForm(emptyCamp);
  }

  async function saveCamp(event) {
    event.preventDefault();
    const payload = {
      ...form,
      capacity: Number(form.capacity),
      pricePerNight: Number(form.pricePerNight)
    };

    try {
      if (editing) {
        await api.updateCamp(editing, { ...payload, id: editing });
        toast.success("Camp updated.");
      } else {
        await api.createCamp(payload);
        toast.success("Camp created.");
      }
      resetForm();
      loadCamps();
    } catch (error) {
      toast.error(error.message);
    }
  }

  async function deleteCamp(id) {
    if (!window.confirm("Delete this camp?")) return;
    try {
      await api.deleteCamp(id);
      toast.success("Camp deleted.");
      loadCamps();
    } catch (error) {
      toast.error(error.message);
    }
  }

  async function saveCoupon(event) {
    event.preventDefault();
    setSubmittingCoupon(true);
    const payload = {
      code: couponForm.code.toUpperCase().trim(),
      discountAmount: Number(couponForm.discountAmount),
      minimumStayNights: Number(couponForm.minimumStayNights)
    };

    try {
      await api.createCoupon(payload);
      toast.success("Coupon created successfully.");
      setCouponForm(emptyCoupon);
      loadCoupons();
    } catch (error) {
      toast.error(error.message || "Failed to create coupon.");
    } finally {
      setSubmittingCoupon(false);
    }
  }

  return (
    <section className="admin-layout content-shell">
      <div className="section-heading">
        <div>
          <p className="eyebrow">Admin console</p>
          <h1>Management Portal</h1>
        </div>
      </div>

      {/* Tabs */}
      <div className="bookings-tabs">
        <button
          className={`tab-button ${activeTab === "camps" ? "active" : ""}`}
          onClick={() => setActiveTab("camps")}
        >
          <Tent size={18} />
          Manage Camps ({camps.length})
        </button>
        <button
          className={`tab-button ${activeTab === "coupons" ? "active" : ""}`}
          onClick={() => setActiveTab("coupons")}
        >
          <Ticket size={18} />
          Manage Coupons ({coupons.length})
        </button>
      </div>

      {/* TAB A: Manage Camps */}
      {activeTab === "camps" && (
        <>
          <form className="form-card wide" onSubmit={saveCamp}>
            <div className="form-title">
              <span>{editing ? <Edit3 size={20} /> : <Plus size={20} />}</span>
              <div>
                <h2>{editing ? "Update camp" : "Add new camp"}</h2>
                <p>All fields are mandatory, including the image URL.</p>
              </div>
              {editing && <button className="ghost-icon" type="button" onClick={resetForm} aria-label="Cancel edit"><X size={18} /></button>}
            </div>
            <div className="two-col">
              <label>Name<input value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} required /></label>
              <label>Location<input value={form.location} onChange={(e) => setForm({ ...form, location: e.target.value })} required /></label>
              <label>Capacity<input type="number" min="1" value={form.capacity} onChange={(e) => setForm({ ...form, capacity: e.target.value })} required /></label>
              <label>Price per night<input type="number" min="1" step="0.01" value={form.pricePerNight} onChange={(e) => setForm({ ...form, pricePerNight: e.target.value })} required /></label>
            </div>
            <label>Image URL<input type="url" value={form.imageUrl} onChange={(e) => setForm({ ...form, imageUrl: e.target.value })} required /></label>
            <label>Description<textarea rows="4" value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} required minLength={12} /></label>
            <button className="primary-button full" type="submit">{editing ? "Save Changes" : "Add Camp"}</button>
          </form>

          <div className="admin-list">
            {loading ? <div className="state-panel">Loading camps...</div> : camps.map((camp) => (
              <article className="admin-row" key={camp.id}>
                <img src={camp.imageUrl} alt={camp.name} />
                <div>
                  <h3>{camp.name}</h3>
                  <p>{camp.location} · Up to {camp.capacity} guests · {money(camp.pricePerNight)}</p>
                </div>
                <div className="row-actions">
                  <button type="button" onClick={() => startEdit(camp)} aria-label={`Edit ${camp.name}`}><Edit3 size={18} /></button>
                  <button type="button" onClick={() => deleteCamp(camp.id)} aria-label={`Delete ${camp.name}`}><Trash2 size={18} /></button>
                </div>
              </article>
            ))}
          </div>
        </>
      )}

      {/* TAB B: Manage Coupons */}
      {activeTab === "coupons" && (
        <>
          <form className="form-card wide" onSubmit={saveCoupon}>
            <div className="form-title">
              <span><Ticket size={20} /></span>
              <div>
                <h2>Create new coupon</h2>
                <p>Generate a discount code to share with visitors.</p>
              </div>
            </div>
            <div className="three-col-coupon">
              <label>
                Coupon Code
                <input 
                  value={couponForm.code} 
                  onChange={(e) => setCouponForm({ ...couponForm, code: e.target.value.toUpperCase() })} 
                  placeholder="e.g. AUTUMN30" 
                  required 
                />
              </label>
              <label>
                Discount Amount ($)
                <input 
                  type="number" 
                  min="1" 
                  value={couponForm.discountAmount} 
                  onChange={(e) => setCouponForm({ ...couponForm, discountAmount: e.target.value })} 
                  placeholder="e.g. 30" 
                  required 
                />
              </label>
              <label>
                Minimum Stay Nights
                <input 
                  type="number" 
                  min="1" 
                  value={couponForm.minimumStayNights} 
                  onChange={(e) => setCouponForm({ ...couponForm, minimumStayNights: e.target.value })} 
                  placeholder="e.g. 3" 
                  required 
                />
              </label>
            </div>
            <button className="primary-button full" type="submit" disabled={submittingCoupon}>
              {submittingCoupon ? "Creating..." : "Add Coupon"}
            </button>
          </form>

          <div className="admin-list">
            {loadingCoupons ? (
              <div className="state-panel">Loading coupons...</div>
            ) : coupons.length === 0 ? (
              <div className="state-panel">No coupons have been created yet.</div>
            ) : (
              coupons.map((coupon) => (
                <article className="admin-row coupon-item-row" key={coupon.id}>
                  <div className="coupon-visual">
                    <Ticket size={24} />
                  </div>
                  <div className="coupon-info">
                    <h3>{coupon.code}</h3>
                    <p>
                      <strong>{money(coupon.discountAmount)} off</strong> · Requires minimum stay of <strong>{coupon.minimumStayNights} nights</strong>
                    </p>
                  </div>
                  <div className="coupon-status-cell">
                    <span className={`status-badge ${coupon.isActive ? "confirmed" : "cancelled"}`}>
                      {coupon.isActive ? "Active" : "Inactive"}
                    </span>
                  </div>
                </article>
              ))
            )}
          </div>
        </>
      )}
    </section>
  );
}
