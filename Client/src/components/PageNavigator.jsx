import { ChevronLeft, ChevronRight } from "lucide-react";

export default function PageNavigator({ page, totalPages, onPage }) {
  if (totalPages <= 1) return null;

  return (
    <div className="pagination" aria-label="Camp listings pagination">
      <button type="button" onClick={() => onPage(page - 1)} disabled={page === 1} aria-label="Previous page">
        <ChevronLeft size={18} />
      </button>
      <span>Page {page} of {totalPages}</span>
      <button type="button" onClick={() => onPage(page + 1)} disabled={page === totalPages} aria-label="Next page">
        <ChevronRight size={18} />
      </button>
    </div>
  );
}
