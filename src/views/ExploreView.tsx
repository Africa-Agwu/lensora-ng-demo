import { useMemo } from 'react';
import { Bookmark, MapPin, Search } from 'lucide-react';
import { useApp } from '../context/AppContext';
import { money } from '../lib/format';

export function ExploreView() {
  const {
    creatives,
    filters,
    setFilters,
    resetFilters,
    setSelectedCreativeId,
    savedCreativeIds,
    toggleSavedCreative,
    currentUser,
    setCurrentView,
  } = useApp();

  const results = useMemo(
    () =>
      creatives
        .filter(
          (c) =>
            (filters.category === 'All' || c.category === filters.category) &&
            (!filters.location || c.location.city === filters.location) &&
            (!filters.query ||
              (c.name + ' ' + c.category + ' ' + c.skills.join(' '))
                .toLowerCase()
                .includes(filters.query.toLowerCase())) &&
            c.startingPrice <= filters.maxPrice
        )
        .sort((a, b) =>
          filters.sortBy === 'price-asc'
            ? a.startingPrice - b.startingPrice
            : filters.sortBy === 'price-desc'
            ? b.startingPrice - a.startingPrice
            : 0
        ),
    [creatives, filters]
  );

  return (
    <div className="discovery">
      {currentUser.role === 'creative' && (
        <div
          className="notice"
          style={{
            maxWidth: '1250px',
            margin: '16px auto 0',
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            gap: '12px',
            flexWrap: 'wrap',
          }}
        >
          <span>
            You&apos;re previewing the public marketplace as a <strong>Studio Owner</strong>.
          </span>
          <button
            type="button"
            className="primary"
            style={{ padding: '8px 16px' }}
            onClick={() => setCurrentView('creative-dashboard')}
          >
            Return to Studio Cockpit
          </button>
        </div>
      )}

      <section className="discovery-hero">
        <div>
          <p className="eyebrow">GOOD PEOPLE. GREAT PICTURES.</p>
          <h1>
            Your next shoot
            <br />
            starts with <em>the right creative.</em>
          </h1>
          <p>
            Find photographers and filmmakers in Nigeria. Compare their work, choose a
            package, and keep every detail in one place.
          </p>
          <a className="primary" href="#creatives">
            Find my creative
          </a>
          <span className="hero-note">Try a booking from start to delivery.</span>
        </div>
        <figure>
          <img
            src={creatives[2]?.coverImage || creatives[0]?.coverImage}
            alt="Sample wedding photography"
          />
          <figcaption>For the moments you want to keep.</figcaption>
        </figure>
      </section>

      <section className="journey" aria-label="Booking journey">
        <div>
          <strong>Find your style</strong>
          <span>Browse work and compare packages</span>
        </div>
        <div>
          <strong>Plan your shoot</strong>
          <span>Pick a day and share your brief</span>
        </div>
        <div>
          <strong>Keep it all together</strong>
          <span>Messages, progress and your gallery</span>
        </div>
      </section>

      <section className="browse-section" id="creatives">
        <div className="section-heading">
          <div>
            <p className="eyebrow">THE PEOPLE BEHIND THE LENS</p>
            <h2>Who&apos;s right for your shoot?</h2>
          </div>
          <p>Verified creative studios · Prices in NGN</p>
        </div>

        <div className="search-row">
          <label>
            <Search size={18} />
            <input
              aria-label="Search creatives"
              placeholder="Search a name, style or service"
              value={filters.query}
              onChange={(e) => setFilters((f) => ({ ...f, query: e.target.value }))}
            />
          </label>
          <label>
            <MapPin size={18} />
            <select
              aria-label="City"
              value={filters.location}
              onChange={(e) => setFilters((f) => ({ ...f, location: e.target.value }))}
            >
              <option value="">All cities</option>
              {[...new Set(creatives.map((c) => c.location.city))].map((city) => (
                <option key={city}>{city}</option>
              ))}
            </select>
          </label>
          <select
            aria-label="Sort creatives"
            value={filters.sortBy}
            onChange={(e) =>
              setFilters((f) => ({
                ...f,
                sortBy: e.target.value as typeof f.sortBy,
              }))
            }
          >
            <option value="featured">Featured</option>
            <option value="price-asc">Price: low to high</option>
            <option value="price-desc">Price: high to low</option>
          </select>
        </div>

        <div className="category-row">
          {['All', ...new Set(creatives.map((c) => c.category))].map((cat) => (
            <button
              key={cat}
              aria-pressed={filters.category === cat}
              onClick={() => setFilters((f) => ({ ...f, category: cat }))}
            >
              {cat === 'All' ? 'All creatives' : cat}
            </button>
          ))}
        </div>

        <p className="result-count">{results.length} creatives to explore</p>

        <div className="creative-grid">
          {results.map((c) => {
            const isSaved = savedCreativeIds.includes(c.id);
            return (
              <article className="creative-tile" key={c.id}>
                <div style={{ position: 'relative' }}>
                  <button
                    className="tile-image"
                    onClick={() => setSelectedCreativeId(c.id)}
                    aria-label={`View ${c.name}`}
                  >
                    <img
                      loading="lazy"
                      src={c.coverImage.replace('w=1600', 'w=700')}
                      alt={`${c.category} sample portfolio`}
                    />
                    <span>{c.category}</span>
                  </button>
                  {currentUser.role !== 'creative' && (
                    <button
                      type="button"
                      className="bookmark-btn"
                      aria-pressed={isSaved}
                      aria-label={isSaved ? `Remove ${c.name} from saved` : `Save ${c.name}`}
                      onClick={(e) => {
                        e.stopPropagation();
                        toggleSavedCreative(c.id);
                      }}
                      style={{ position: 'absolute', top: '12px', right: '12px' }}
                    >
                      <Bookmark size={13} fill={isSaved ? 'currentColor' : 'none'} />
                      {isSaved ? 'Saved' : 'Save'}
                    </button>
                  )}
                </div>
                <div className="tile-body">
                  <p className="tile-location">
                    {c.location.city} ·{' '}
                    {c.serviceType === 'hybrid'
                      ? 'Photo + video'
                      : c.serviceType === 'videography'
                      ? 'Video'
                      : 'Photography'}{' '}
                    · ★ {c.rating.toFixed(1)}
                  </p>
                  <h3>{c.name}</h3>
                  <div className="tile-bottom">
                    <p>
                      From <strong>{money(c.startingPrice)}</strong>
                    </p>
                    <button onClick={() => setSelectedCreativeId(c.id)}>
                      View profile
                    </button>
                  </div>
                </div>
              </article>
            );
          })}
        </div>

        {!results.length && (
          <div className="empty-state">
            <h3>No creatives match yet</h3>
            <p>Try another city or clear your filters.</p>
            <button className="secondary" onClick={resetFilters}>
              Clear filters
            </button>
          </div>
        )}
      </section>
    </div>
  );
}
