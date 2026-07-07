import { Star } from "lucide-react";

export default function RatingStars({ value, onChange }) {
  return (
    <div className="stars" role="radiogroup" aria-label="Star rating">
      {[1, 2, 3, 4, 5].map((star) => (
        <button
          key={star}
          type="button"
          className={star <= value ? "active" : ""}
          onClick={() => onChange(star)}
          aria-label={`${star} stars`}
        >
          <Star size={22} fill="currentColor" />
        </button>
      ))}
    </div>
  );
}
