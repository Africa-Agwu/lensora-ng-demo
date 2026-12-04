import { useEffect, useState } from 'react';
import {
  Bookmark,
  CheckCircle2,
  Clock,
  CreditCard,
  Images,
  MapPin,
  MessageSquare,
  Phone,
  ShieldCheck,
  Star,
} from 'lucide-react';
import { useApp } from '../context/AppContext';
import { money } from '../lib/format';
import type { Booking } from '../types';

type ClientFilter = 'all' | 'upcoming' | 'completed';

const STAGES: { key: string; label: string }[] = [
  { key: 'deposit', label: '1. Request & Deposit' },
  { key: 'confirmed', label: '2. Date Confirmed' },
  { key: 'production', label: '3. Shoot Day' },
  { key: 'delivered', label: '4. Gallery Ready' },
];

function getCompletedStageIndex(b: Booking): number {
  if (b.status === 'cancelled') return -1;
  if (b.status === 'pending') return 0;
  if (b.status === 'confirmed') return 1;
  if (b.status === 'in_production') return 2;
  return 3;
}

export function ClientDashboardView() {
  const a = useApp();
  const [filter, setFilter] = useState<ClientFilter>('all');
  const [editingProfile, setEditingProfile] = useState(false);
  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');
  const [phone, setPhone] = useState('');
  const [avatarUrl, setAvatarUrl] = useState('');
  const [busy, setBusy] = useState('');
  const [statusMsg, setStatusMsg] = useState('');
  const [errorMsg, setErrorMsg] = useState('');

  // Pending Paystack checkout verification reference keyed by bookingId
  const [pendingPayRefs, setPendingPayRefs] = useState<Record<string, { ref: string; amount: number; label: string }>>({});

  // Inline verified review state
  const [reviewBookingId, setReviewBookingId] = useState<string | null>(null);
  const [reviewRating, setReviewRating] = useState(5);
  const [reviewComment, setReviewComment] = useState('');

  useEffect(() => {
    if (a.authUser) {
      setFirstName(a.authUser.firstName);
      setLastName(a.authUser.lastName);
      setPhone(a.authUser.phoneNumber || '');
      setAvatarUrl(a.authUser.avatarUrl || '');
    }
  }, [a.authUser]);

  if (a.mode === 'production' && a.currentUser.role === 'guest') {
    return (
      <div className="page-shell">
        <div className="empty-state">
          <h2>Sign in to track your bookings &amp; galleries</h2>
          <p>
            Follow shoot progress, unlock confirmed studio contacts, pay shoot balances, and
            access high-resolution proofing galleries.
          </p>
          <button className="primary" onClick={a.openAuthModal}>
            Sign in / Create customer account
          </button>
        </div>
      </div>
    );
  }

  const bookings = a.bookings.filter((b) => b.clientId === a.currentUser.id);
  const upcomingShoots = bookings
    .filter((b) => b.status !== 'completed' && b.status !== 'cancelled')
    .sort((x, y) => x.shootDate.localeCompare(y.shootDate));
  const nextShoot = upcomingShoots[0];
  const totalBalanceDue = bookings
    .filter((b) => b.status !== 'cancelled')
    .reduce((sum, b) => sum + b.pricing.balanceRemaining, 0);
  const deliveredGalleries = bookings.filter((b) => Boolean(b.gallery));
  const savedCreatives = a.creatives.filter((c) => a.savedCreativeIds.includes(c.id));

  const visibleBookings = bookings.filter((b) => {
    if (filter === 'upcoming') return b.status !== 'completed' && b.status !== 'cancelled';
    if (filter === 'completed')
      return b.status === 'gallery_delivered' || b.status === 'completed';
    return true;
  });

  const saveProfile = async (e: React.FormEvent) => {
    e.preventDefault();
    setBusy('profile');
    setStatusMsg('');
    setErrorMsg('');
    try {
      await a.updateUserProfile({
        firstName,
        lastName,
        phoneNumber: phone || undefined,
        avatarUrl: avatarUrl || undefined,
      });
      setStatusMsg('Profile updated!');
      setEditingProfile(false);
    } catch (err) {
      setErrorMsg((err as Error).message);
    } finally {
      setBusy('');
    }
  };

  const handleInitPayment = async (b: Booking, isBalance: boolean) => {
    setBusy(`pay-${b.id}`);
    setErrorMsg('');
    setStatusMsg('');
    try {
      const res = isBalance
        ? await a.initializeBalancePayment(b.id)
        : await a.initializeDepositPayment(b.id, a.currentUser.email);
      setPendingPayRefs((prev) => ({
        ...prev,
        [b.id]: {
          ref: res.reference,
          amount: res.amountMajor,
          label: isBalance ? '65% Remaining Balance' : '35% Booking Deposit',
        },
      }));
    } catch (err) {
      setErrorMsg((err as Error).message);
    } finally {
      setBusy('');
    }
  };

  const handleVerifyPayment = async (b: Booking) => {
    const pending = pendingPayRefs[b.id];
    if (!pending) return;
    setBusy(`verify-${b.id}`);
    setErrorMsg('');
    try {
      await a.verifyDepositPayment(pending.ref);
      setPendingPayRefs((prev) => {
        const next = { ...prev };
        delete next[b.id];
        return next;
      });
      setStatusMsg(`${pending.label} verified (${money(pending.amount)}) for ${b.bookingReference}!`);
    } catch (err) {
      setErrorMsg((err as Error).message);
    } finally {
      setBusy('');
    }
  };

  const handleSubmitReview = async (e: React.FormEvent, b: Booking) => {
    e.preventDefault();
    setBusy(`review-${b.id}`);
    setErrorMsg('');
    try {
      await a.submitReview(b.id, reviewRating, reviewComment);
      setReviewBookingId(null);
      setReviewComment('');
      setStatusMsg(`Thank you! Your ${reviewRating}★ verified review for ${b.creativeName} is live.`);
    } catch (err) {
      setErrorMsg((err as Error).message);
    } finally {
      setBusy('');
    }
  };

  return (
    <div className="page-shell">
      <div className="section-heading">
        <div>
          <p className="eyebrow">CUSTOMER MARKETPLACE HUB</p>
          <h1>My Shoots &amp; Galleries</h1>
          <p>
            Track shoot milestones, settle balances securely via Paystack, and download your
            proofs.
          </p>
        </div>
        <div style={{ display: 'flex', gap: '0.6rem', flexWrap: 'wrap' }}>
          {a.mode === 'production' && a.authUser && (
            <button
              className="secondary"
              onClick={() => setEditingProfile((prev) => !prev)}
            >
              {editingProfile ? 'Close profile editor' : 'Edit my profile'}
            </button>
          )}
          <button className="primary" onClick={() => a.setCurrentView('explore')}>
            Book another creative
          </button>
        </div>
      </div>

      {/* Customer Summary KPI Strip */}
      <section className="kpi-grid" aria-label="Customer shoot summary" style={{ marginBottom: '24px' }}>
        <article className="kpi-card accent">
          <span className="kpi-label">Next Upcoming Shoot</span>
          <strong className="kpi-value" style={{ fontSize: '1.25rem' }}>
            {nextShoot ? nextShoot.shootDate : 'None scheduled'}
          </strong>
          <span className="kpi-sub">
            {nextShoot ? `${nextShoot.creativeName} · ${nextShoot.timeSlot}` : 'Browse studios to book'}
          </span>
        </article>
        <article className="kpi-card">
          <span className="kpi-label">Total Balance Due</span>
          <strong className="kpi-value">{money(totalBalanceDue)}</strong>
          <span className="kpi-sub">Remaining on active shoots</span>
        </article>
        <article className="kpi-card">
          <span className="kpi-label">Delivered Galleries</span>
          <strong className="kpi-value">{deliveredGalleries.length}</strong>
          <span className="kpi-sub">High-res proofing collections</span>
        </article>
        <article className="kpi-card">
          <span className="kpi-label">Saved Creatives</span>
          <strong className="kpi-value">{savedCreatives.length}</strong>
          <span className="kpi-sub">Shortlisted studios to compare</span>
        </article>
      </section>

      {statusMsg && (
        <p className="notice" role="status">
          {statusMsg}
        </p>
      )}
      {errorMsg && (
        <p className="error-text" role="alert">
          {errorMsg}
        </p>
      )}

      {editingProfile && a.mode === 'production' && (
        <form className="panel studio-form" onSubmit={saveProfile} style={{ marginBottom: '1.5rem' }}>
          <div>
            <h2>Edit Personal Profile</h2>
            <p className="muted" style={{ margin: '4px 0 0' }}>
              Keep your contact details up to date for photographers and galleries.
            </p>
          </div>
          <div className="form-grid">
            <label>
              First name
              <input
                required
                value={firstName}
                onChange={(e) => setFirstName(e.target.value)}
              />
            </label>
            <label>
              Last name
              <input
                required
                value={lastName}
                onChange={(e) => setLastName(e.target.value)}
              />
            </label>
          </div>
          <div className="form-grid">
            <label>
              Phone number
              <input value={phone} onChange={(e) => setPhone(e.target.value)} />
            </label>
            <label>
              Avatar photo URL
              <input
                value={avatarUrl}
                placeholder="https://..."
                onChange={(e) => setAvatarUrl(e.target.value)}
              />
            </label>
          </div>
          <div className="button-row" style={{ marginTop: 0 }}>
            <button type="submit" className="primary" disabled={busy === 'profile'}>
              {busy === 'profile' ? 'Saving…' : 'Save profile'}
            </button>
          </div>
        </form>
      )}

      {/* Filter Bar */}
      <div className="category-row" style={{ marginTop: 0 }}>
        {[
          ['all', `All Bookings (${bookings.length})`],
          ['upcoming', `Upcoming & Active (${upcomingShoots.length})`],
          [
            'completed',
            `Delivered / Completed (${bookings.filter((b) => b.status === 'gallery_delivered' || b.status === 'completed').length})`,
          ],
        ].map(([id, label]) => (
          <button
            key={id}
            aria-pressed={filter === id}
            onClick={() => setFilter(id as ClientFilter)}
          >
            {label}
          </button>
        ))}
      </div>

      <div className="booking-list">
        {visibleBookings.map((b) => {
          const stageIdx = getCompletedStageIndex(b);
          const pendingPay = pendingPayRefs[b.id];
          const isConfirmedOrLater = b.status !== 'pending' && b.status !== 'cancelled';

          return (
            <article className="panel booking-card" key={b.id}>
              {b.creativeAvatar ? (
                <img src={b.creativeAvatar} alt={b.creativeName} />
              ) : (
                <div
                  style={{
                    width: '65px',
                    height: '65px',
                    borderRadius: '50%',
                    background: '#1e2738',
                    display: 'grid',
                    placeItems: 'center',
                    fontWeight: 700,
                    color: '#e1bc70',
                  }}
                >
                  {b.creativeName.slice(0, 2).toUpperCase()}
                </div>
              )}
              <div>
                <div
                  style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'center',
                    gap: '10px',
                    flexWrap: 'wrap',
                  }}
                >
                  <span className="status-badge">{b.status.replaceAll('_', ' ')}</span>
                  <span className="muted" style={{ fontSize: '0.82rem' }}>
                    Ref: <code>{b.bookingReference}</code>
                  </span>
                </div>

                <h2>
                  <button
                    type="button"
                    className="text-button"
                    style={{ fontSize: 'inherit', padding: 0, color: '#f4f5f8' }}
                    onClick={() => a.setSelectedCreativeId(b.creativeId)}
                  >
                    {b.creativeName}
                  </button>
                </h2>
                <p>
                  <strong>{b.packageName}</strong> · <Clock size={14} style={{ display: 'inline' }} />{' '}
                  {b.shootDate} ({b.timeSlot}) · <MapPin size={14} style={{ display: 'inline' }} />{' '}
                  {b.location.address}
                </p>

                {/* Interactive Booking Progress Stepper */}
                {b.status !== 'cancelled' && (
                  <div className="booking-stepper" aria-label="Shoot milestone progress">
                    {STAGES.map((st, idx) => (
                      <div
                        key={st.key}
                        className={`step-node ${idx <= stageIdx ? 'done' : ''} ${
                          idx === stageIdx ? 'current' : ''
                        }`}
                      >
                        <CheckCircle2 size={14} />
                        <span>{st.label}</span>
                      </div>
                    ))}
                  </div>
                )}

                {/* Post-Confirmation Studio Contact Reveal (Privacy Gate) */}
                {isConfirmedOrLater ? (
                  b.creativePhone && (
                    <div className="contact-reveal-card">
                      <span style={{ display: 'inline-flex', alignItems: 'center', gap: '8px' }}>
                        <Phone size={15} color="#e1bc70" />
                        <strong>Studio direct phone unlocked:</strong> {b.creativePhone}
                        {b.studioAddress ? ` · ${b.studioAddress}` : ''}
                      </span>
                      <span className="muted" style={{ fontSize: '0.78rem' }}>
                        Unlocked via confirmed deposit
                      </span>
                    </div>
                  )
                ) : (
                  b.status === 'pending' && (
                    <div className="contact-locked-note">
                      <ShieldCheck size={16} color="#e1bc70" />
                      <span>
                        Studio direct phone unlocks automatically as soon as your 35% deposit is
                        confirmed. Use on-platform Messages for pre-booking questions.
                      </span>
                    </div>
                  )
                )}

                {/* Financial Breakdown */}
                <p className="muted">
                  Total Package: <strong>{money(b.pricing.totalAmount)}</strong> · Paid so far:{' '}
                  <strong>{money(b.pricing.depositPaid)}</strong> · Remaining Balance:{' '}
                  <strong style={{ color: b.pricing.balanceRemaining > 0 ? '#e9c785' : '#8fd9a8' }}>
                    {b.pricing.balanceRemaining > 0
                      ? money(b.pricing.balanceRemaining)
                      : 'Settled in full ✓'}
                  </strong>
                </p>

                {/* Inline Paystack Sandbox Confirmation */}
                {pendingPay && (
                  <div className="notice" style={{ margin: '12px 0' }}>
                    <p style={{ margin: '0 0 8px' }}>
                      <strong>{pendingPay.label} Ready ({money(pendingPay.amount)})</strong> · Ref:{' '}
                      <code>{pendingPay.ref}</code>
                    </p>
                    <button
                      type="button"
                      className="primary"
                      disabled={busy === `verify-${b.id}`}
                      onClick={() => void handleVerifyPayment(b)}
                    >
                      {busy === `verify-${b.id}`
                        ? 'Verifying Paystack settlement…'
                        : 'Confirm & Verify Paystack Payment'}
                    </button>
                  </div>
                )}

                <div className="button-row">
                  <button
                    className="secondary"
                    onClick={() => {
                      a.setActiveContactId(b.creativeId);
                      a.setCurrentView('messages');
                    }}
                  >
                    <MessageSquare size={15} /> Message studio
                  </button>

                  {a.mode === 'production' && b.status === 'pending' && !pendingPay && (
                    <button
                      className="primary"
                      disabled={busy === `pay-${b.id}`}
                      onClick={() => void handleInitPayment(b, false)}
                    >
                      <CreditCard size={15} />{' '}
                      {busy === `pay-${b.id}`
                        ? 'Preparing checkout…'
                        : `Pay 35% Deposit (${money(b.pricing.depositRequired || Math.round(b.pricing.totalAmount * 0.35))})`}
                    </button>
                  )}

                  {a.mode === 'production' &&
                    isConfirmedOrLater &&
                    b.pricing.balanceRemaining > 0 &&
                    !pendingPay && (
                      <button
                        className="primary"
                        disabled={busy === `pay-${b.id}`}
                        onClick={() => void handleInitPayment(b, true)}
                      >
                        <CreditCard size={15} />{' '}
                        {busy === `pay-${b.id}`
                          ? 'Preparing checkout…'
                          : `Pay Remaining Balance (${money(b.pricing.balanceRemaining)})`}
                      </button>
                    )}

                  {b.gallery && (
                    <button className="primary" onClick={() => a.openGallery(b.id)}>
                      <Images size={15} /> Open proofing gallery
                    </button>
                  )}

                  {a.mode === 'production' &&
                    (b.status === 'completed' || b.status === 'gallery_delivered') && (
                      <button
                        type="button"
                        className="secondary"
                        onClick={() =>
                          setReviewBookingId(reviewBookingId === b.id ? null : b.id)
                        }
                      >
                        <Star size={15} /> Leave verified review
                      </button>
                    )}
                </div>

                {reviewBookingId === b.id && (
                  <form
                    className="studio-form"
                    style={{
                      marginTop: '14px',
                      paddingTop: '14px',
                      borderTop: '1px solid #2b3549',
                    }}
                    onSubmit={(e) => void handleSubmitReview(e, b)}
                  >
                    <div className="form-grid">
                      <label>
                        Rating
                        <select
                          value={reviewRating}
                          onChange={(e) => setReviewRating(Number(e.target.value))}
                        >
                          <option value={5}>5 ★ — Exceptional</option>
                          <option value={4}>4 ★ — Great</option>
                          <option value={3}>3 ★ — Good</option>
                          <option value={2}>2 ★ — Fair</option>
                          <option value={1}>1 ★ — Needs improvement</option>
                        </select>
                      </label>
                      <label>
                        Your verified review
                        <input
                          required
                          placeholder="Share how your shoot and gallery turned out..."
                          value={reviewComment}
                          onChange={(e) => setReviewComment(e.target.value)}
                        />
                      </label>
                    </div>
                    <div className="button-row" style={{ marginTop: 0 }}>
                      <button
                        type="submit"
                        className="primary"
                        disabled={busy === `review-${b.id}`}
                      >
                        Publish verified review
                      </button>
                    </div>
                  </form>
                )}
              </div>
            </article>
          );
        })}
      </div>

      {!visibleBookings.length && (
        <div className="empty-state">
          <h2>Your first shoot starts here</h2>
          <p>Choose a creative and a package to make your first booking.</p>
          <button className="primary" onClick={() => a.setCurrentView('explore')}>
            Browse creatives
          </button>
        </div>
      )}

      {/* Delivered Galleries Shelf */}
      {a.myGalleries.length > 0 && (
        <section className="content-section" style={{ marginTop: '42px' }}>
          <p className="eyebrow">PRIVATE PROOFING VAULT</p>
          <h2>My Delivered Galleries ({a.myGalleries.length})</h2>
          <div className="saved-grid">
            {a.myGalleries.map((gal) => {
              const linkedBooking = bookings.find(
                (b) => b.id === gal.bookingId || b.creativeId === gal.studioId
              );
              return (
                <article className="panel" key={gal.id} style={{ padding: '16px' }}>
                  <img
                    src={gal.coverImageUrl}
                    alt={gal.title}
                    style={{
                      width: '100%',
                      height: '180px',
                      objectFit: 'cover',
                      borderRadius: '8px',
                      marginBottom: '12px',
                    }}
                  />
                  <h3 style={{ margin: '0 0 4px' }}>{gal.title}</h3>
                  <p className="muted" style={{ margin: '0 0 12px' }}>
                    {gal.mediaCount} selects · {gal.favoritesCount} favourited
                  </p>
                  {linkedBooking && (
                    <button
                      type="button"
                      className="primary"
                      style={{ width: '100%' }}
                      onClick={() => a.openGallery(linkedBooking.id)}
                    >
                      Open proofs &amp; select favourites
                    </button>
                  )}
                </article>
              );
            })}
          </div>
        </section>
      )}

      {/* Saved / Shortlisted Creatives Comparison */}
      <section className="content-section" style={{ marginTop: '42px' }}>
        <p className="eyebrow">YOUR SHORTLIST</p>
        <h2>Saved Creatives ({savedCreatives.length})</h2>
        {savedCreatives.length === 0 ? (
          <div className="empty-state" style={{ padding: '30px 20px' }}>
            <p style={{ margin: 0 }}>
              Tap <strong>Save</strong> on any creative in the marketplace to shortlist and compare
              rates side-by-side here.
            </p>
          </div>
        ) : (
          <div className="saved-grid">
            {savedCreatives.map((sc) => (
              <article className="panel" key={sc.id} style={{ padding: '18px' }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', gap: '8px' }}>
                  <span className="status-badge">{sc.category}</span>
                  <button
                    type="button"
                    className="bookmark-btn"
                    aria-pressed="true"
                    onClick={() => a.toggleSavedCreative(sc.id)}
                  >
                    <Bookmark size={12} fill="currentColor" /> Saved
                  </button>
                </div>
                <h3 style={{ margin: '10px 0 4px' }}>{sc.name}</h3>
                <p className="muted" style={{ margin: '0 0 10px' }}>
                  {sc.location.city} · ★ {sc.rating.toFixed(1)} ({sc.reviewCount} reviews) ·{' '}
                  {sc.completedShoots} shoots
                </p>
                <p style={{ margin: '0 0 14px' }}>
                  Starting from <strong>{money(sc.startingPrice)}</strong> · {sc.packages.length}{' '}
                  packages
                </p>
                <button
                  type="button"
                  className="primary"
                  style={{ width: '100%' }}
                  onClick={() => a.setSelectedCreativeId(sc.id)}
                >
                  Compare &amp; Book
                </button>
              </article>
            ))}
          </div>
        )}
      </section>
    </div>
  );
}
