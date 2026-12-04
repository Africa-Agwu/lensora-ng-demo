import { Bookmark } from 'lucide-react';
import { useApp } from '../context/AppContext';
import { money } from '../lib/format';

export function CreativeProfileView({ creativeId }: { creativeId: string }) {
  const a = useApp();
  const c = a.creatives.find((item) => item.id === creativeId);
  if (!c) return <p className="page-shell">Creative not found.</p>;

  const isGuestInProd = a.mode === 'production' && a.currentUser.role === 'guest';
  const isCreativeRole = a.currentUser.role === 'creative';
  const canBookNow = c.availabilitySchedule.acceptingBookings && !isCreativeRole;
  const isSaved = a.savedCreativeIds.includes(c.id);

  const handleBookClick = (pkg?: (typeof c.packages)[number]) => {
    if (isGuestInProd) {
      a.openAuthModal();
      return;
    }
    a.openBookingModal(c, pkg);
  };

  return (
    <div className="page-shell">
      <button className="text-button" onClick={() => a.setSelectedCreativeId(null)}>
        Back to creatives
      </button>

      <section className="profile-intro">
        <div>
          <p className="eyebrow">
            {c.category} · {c.location.city}
          </p>
          <h1>{c.name}</h1>
          <p>{c.bio}</p>
          <p className="muted">
            {a.mode === 'demo'
              ? 'Sample profile and portfolio · Prices are illustrative'
              : `${c.rating.toFixed(1)} ★ (${c.reviewCount} reviews) · ${c.completedShoots} completed shoots`}
          </p>
          <button
            className="primary"
            disabled={!canBookNow || c.packages.length === 0}
            onClick={() => handleBookClick()}
          >
            {isCreativeRole
              ? 'Switch to client account to book'
              : !c.availabilitySchedule.acceptingBookings
              ? 'Not accepting bookings'
              : c.packages.length === 0
              ? 'No packages published yet'
              : isGuestInProd
              ? 'Sign in to book'
              : 'Choose a package'}
          </button>
          <button
            className="secondary"
            onClick={() => {
              if (isGuestInProd) {
                a.openAuthModal();
                return;
              }
              a.setActiveContactId(c.id);
              a.setCurrentView('messages');
            }}
          >
            Ask a question
          </button>
          {!isCreativeRole && (
            <button
              type="button"
              className="secondary"
              aria-pressed={isSaved}
              onClick={() => a.toggleSavedCreative(c.id)}
              style={{ marginLeft: '12px' }}
            >
              <Bookmark size={16} fill={isSaved ? 'currentColor' : 'none'} />
              {isSaved ? 'Shortlisted' : 'Save creative'}
            </button>
          )}
        </div>
        <img src={c.coverImage} alt={`${c.category} showcase`} />
      </section>

      <section className="content-section">
        <p className="eyebrow">A FEEL FOR THE WORK</p>
        <h2>Portfolio &amp; Film Showcase</h2>
        <div className="portfolio-grid">
          {c.portfolio.map((p) => (
            <button
              key={p.id}
              onClick={() => a.openLightbox(p)}
              aria-label={`Open ${p.title}`}
            >
              <img loading="lazy" src={p.thumbnailUrl} alt={p.title} />
              <span>
                {p.type === 'video' ? '▶ Play video' : 'View photo'} · {p.title}
              </span>
            </button>
          ))}
        </div>
      </section>

      <section className="content-section" id="packages">
        <p className="eyebrow">KNOW WHAT YOU’RE BOOKING</p>
        <h2>Packages &amp; pricing</h2>
        {c.packages.length === 0 ? (
          <div className="empty-state">
            <h3>No packages published yet</h3>
            <p>Message {c.name} directly to request a custom quote.</p>
          </div>
        ) : (
          <div className="package-grid">
            {c.packages.map((p) => (
              <article className="panel package" key={p.id}>
                <h3>{p.name}</h3>
                <p className="price">{money(p.price)}</p>
                <p>
                  {p.durationHours} hours · Delivery in {p.turnaroundDays} days
                </p>
                <ul>
                  {p.deliverables.map((d) => (
                    <li key={d}>{d}</li>
                  ))}
                </ul>
                <button
                  className="primary"
                  disabled={!canBookNow}
                  onClick={() => handleBookClick(p)}
                >
                  {isGuestInProd ? 'Sign in to book' : 'Book this package'}
                </button>
              </article>
            ))}
          </div>
        )}
        <p className="muted">
          {a.mode === 'demo'
            ? 'Demo checkout simulates a 35% deposit. No money is collected.'
            : 'Bookings require a 35% upfront deposit via Paystack to lock your shoot date.'}
        </p>
      </section>

      {c.reviews.length > 0 && (
        <section className="content-section">
          <h2>Client reviews ({c.reviews.length})</h2>
          <div className="booking-list">
            {c.reviews.map((r) => (
              <article className="panel" key={r.id}>
                <strong>
                  {r.authorName} · {r.rating}/5 ★
                </strong>
                <p>{r.comment}</p>
              </article>
            ))}
          </div>
        </section>
      )}
    </div>
  );
}
