import { CalendarCheck, Leaf, ShieldCheck, Sparkles } from "lucide-react";
import { useEffect, useState } from "react";
import toast from "react-hot-toast";
import { api } from "../api/client.js";
import CampStayCard from "../components/CampStayCard.jsx";
import PageNavigator from "../components/PageNavigator.jsx";
import StaySearchPanel from "../components/StaySearchPanel.jsx";
import { addDays, toDateInput } from "../utils/date.js";

const defaultCheckIn = toDateInput();

export default function DashboardPage() {
  const [filters, setFilters] = useState({
    checkIn: defaultCheckIn,
    checkOut: addDays(defaultCheckIn, 1),
    capacity: "",
  });

  const [appliedFilters, setAppliedFilters] = useState(filters);
  const [camps, setCamps] = useState([]);
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function loadCamps() {
      setLoading(true);

      try {
        const data = await api.searchCamps({
          checkIn: appliedFilters.checkIn,
          checkOut: appliedFilters.checkOut,
          capacity: appliedFilters.capacity,
          page,
          pageSize: 6,
        });

        setCamps(data.camps || []);
        setTotalCount(data.totalCount || 0);
      } catch (error) {
        toast.error(error.message);
      } finally {
        setLoading(false);
      }
    }

    loadCamps();
  }, [appliedFilters, page]);

  function updateFilters(next) {
    const merged = { ...filters, ...next };

    if (next.checkIn && merged.checkOut <= next.checkIn) {
      merged.checkOut = addDays(next.checkIn, 1);
    }

    setFilters(merged);
  }

  function handleSearch(event) {
    event.preventDefault();

    if (filters.checkOut <= filters.checkIn) {
      toast.error("Check-out date must be after check-in date.");
      return;
    }

    setPage(1);
    setAppliedFilters(filters);
  }

  const totalPages = Math.ceil(totalCount / 6);

  return (
    <div className="dashboard-page">
      <section className="hero">
        <div className="hero-overlay">
          <div className="hero-center">

            <h1>
              Discover your next
              <br />
              unforgettable camping experience.
            </h1>

            <p className="hero-copy">
              Explore premium campsites, compare amenities, check live
              availability, and reserve your perfect outdoor getaway in minutes.
            </p>

            <div className="hero-search">
              <StaySearchPanel
                filters={filters}
                onChange={updateFilters}
                onSubmit={handleSearch}
              />
            </div>
          </div>
        </div>
      </section>

      <section className="content-shell">
        <div className="section-heading">
          <div style={{marginBottom: "3rem"}}>
            <p className="eyebrow">Available Camps</p>
            <h2>{totalCount} stays available</h2>
          </div>
        </div>

        {loading ? (
          <div className="state-panel">
            Loading available camps...
          </div>
        ) : camps.length === 0 ? (
          <div className="state-panel">
            No camps are available for your selected dates. Try adjusting your
            search criteria.
          </div>
        ) : (
          <div className="camp-grid">
            {camps.map((camp) => (
              <CampStayCard
                key={camp.id}
                camp={camp}
                filters={appliedFilters}
              />
            ))}
          </div>
        )}

        <PageNavigator
          page={page}
          totalPages={totalPages}
          onPage={setPage}
        />
      </section>
    </div>
  );
}