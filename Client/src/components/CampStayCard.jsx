import { ArrowRight, MapPin, Star, UsersRound } from "lucide-react";
import { Link } from "react-router-dom";
import { money } from "../utils/date.js";

export default function CampStayCard({ camp, filters }) {
  const query = new URLSearchParams({
    checkIn: filters.checkIn,
    checkOut: filters.checkOut,
  }).toString();

  return (
    <article className="camp-card">
      <div className="camp-image-wrapper">
        <img src={camp.imageUrl} alt={camp.name} loading="lazy" />

        <div className="rating-pill">
          <Star size={14} fill="currentColor" />
          <span>{Number(camp.averageRating || 0).toFixed(1)}</span>
        </div>
      </div>

      <div className="camp-card-body">
        <div className="camp-header">
          <div>
            <h3>{camp.name}</h3>

            <p className="camp-location">
              <MapPin size={15} />
              {camp.location}
            </p>
          </div>
        </div>

        <p className="camp-description">
          {camp.description}
        </p>

        <div className="camp-footer">
          <div className="camp-info">
            <span>
              <UsersRound size={16} />
              {camp.capacity} Guests
            </span>

            <span className="review-count">
              {camp.ratingCount} Reviews
            </span>
          </div>

          <div className="camp-price">
            <strong>{money(camp.pricePerNight)}</strong>
            <span>/ night</span>
          </div>
        </div>

        <Link
          className="secondary-button full reserve-button"
          to={`/book/${camp.id}?${query}`}
        >
          Reserve Camp
          <ArrowRight size={17} />
        </Link>
      </div>
    </article>
  );
}