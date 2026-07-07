import {
  CalendarCheck2,
  CalendarDays,
  Search,
  UsersRound,
} from "lucide-react";

export default function StaySearchPanel({
  filters,
  onChange,
  onSubmit,
  compact = false,
}) {
  return (
    <form
      className={`search-panel ${compact ? "compact" : ""}`}
      onSubmit={onSubmit}
    >
      <div className="search-fields">
        <label className="search-field">
          <span className="search-label">
            <CalendarDays size={16} />
            Check In
          </span>
          <input
            type="date"
            value={filters.checkIn}
            onChange={(e) => onChange({ checkIn: e.target.value })}
            required
          />
        </label>

        <label className="search-field">
          <span className="search-label">
            <CalendarCheck2 size={16} />
            Check Out
          </span>
          <input
            type="date"
            value={filters.checkOut}
            min={filters.checkIn || undefined}
            onChange={(e) => onChange({ checkOut: e.target.value })}
            required
          />
        </label>

        <label className="search-field">
          <span className="search-label">
            <UsersRound size={16} />
            Guests
          </span>

          <select
            value={filters.capacity}
            onChange={(e) => onChange({ capacity: e.target.value })}
          >
            <option value="">Select Guests</option>
            <option value="1">1 Guest</option>
            <option value="2">2 Guests</option>
            <option value="4">4 Guests</option>
            <option value="6">6 Guests</option>
            <option value="8">8+ Guests</option>
          </select>
        </label>
      </div>

      <div className="search-actions">
        <button className="primary-button search-submit" type="submit">
          <Search size={18} />
          Search Camps
        </button>
      </div>
    </form>
  );
}