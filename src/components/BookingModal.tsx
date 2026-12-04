import { useEffect, useRef, useState } from 'react';
import type { Creative, ServicePackage, Booking } from '../types';
import { useApp } from '../context/AppContext';
import { money, localDate } from '../lib/format';

export function BookingModal({
  creative,
  initialPackage,
  onClose,
}: {
  creative: Creative;
  initialPackage?: ServicePackage;
  onClose: () => void;
}) {
  const a = useApp();
  const dialog = useRef<HTMLDialogElement>(null);
  const [step, setStep] = useState(1);
  const [pkg, setPkg] = useState(initialPackage || creative.packages[0]);
  const [selectedAddOnIds, setSelectedAddOnIds] = useState<string[]>([]);
  const [date, setDate] = useState('');
  const [address, setAddress] = useState('');
  const [brief, setBrief] = useState('');
  const [name, setName] = useState(a.currentUser.name !== 'Guest' ? a.currentUser.name : '');
  const [email, setEmail] = useState(a.currentUser.email || '');
  const [phone, setPhone] = useState('+2348012345678');
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [booking, setBooking] = useState<Booking | null>(null);
  const [paymentRef, setPaymentRef] = useState<string | null>(null);
  const [paymentConfirmed, setPaymentConfirmed] = useState(false);
  const [agreed, setAgreed] = useState(false);

  useEffect(() => {
    const d = dialog.current;
    d?.showModal();
    const old = document.body.style.overflow;
    document.body.style.overflow = 'hidden';
    return () => {
      document.body.style.overflow = old;
      d?.close();
    };
  }, []);

  const addOnsTotal = (pkg?.addOns || [])
    .filter((addOn) => selectedAddOnIds.includes(addOn.id))
    .reduce((sum, addOn) => sum + addOn.price, 0);
  const subtotal = (pkg?.price || 0) + addOnsTotal;
  const depositAmount = Math.round(subtotal * 0.35);

  const toggleAddOn = (id: string) => {
    setSelectedAddOnIds((prev) =>
      prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]
    );
  };

  const submit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    if (step === 1) {
      setStep(2);
      return;
    }
    if (step === 2) {
      setStep(3);
      return;
    }
    if (a.mode === 'production' && a.currentUser.role === 'guest') {
      a.openAuthModal();
      return;
    }

    setBusy(true);
    try {
      const b = await a.createBooking({
        creativeId: creative.id,
        packageId: pkg.id,
        selectedAddOnIds,
        shootDate: date,
        address,
        creativeBrief: brief,
        clientName: name,
        clientEmail: email,
        clientPhone: phone,
      });

      if (a.mode === 'production') {
        const payInit = await a.initializeDepositPayment(b.id, email);
        setPaymentRef(payInit.reference);
      } else {
        setPaymentConfirmed(true);
      }
      setBooking(b);
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setBusy(false);
    }
  };

  const completePaystackPayment = async () => {
    if (!paymentRef) return;
    setBusy(true);
    setError('');
    try {
      await a.verifyDepositPayment(paymentRef);
      setPaymentConfirmed(true);
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setBusy(false);
    }
  };

  return (
    <dialog
      ref={dialog}
      className="booking-dialog"
      onCancel={(e) => {
        if (busy) e.preventDefault();
        else onClose();
      }}
      aria-labelledby="booking-title"
    >
      <div className="dialog-head">
        <div>
          <p className="eyebrow">
            {booking
              ? paymentConfirmed
                ? 'BOOKING CONFIRMED'
                : 'DEPOSIT CHECKOUT'
              : 'BOOK A SHOOT'}
          </p>
          <h2 id="booking-title">
            {booking
              ? paymentConfirmed
                ? 'You’re booked in.'
                : 'Complete 35% deposit'
              : creative.name}
          </h2>
        </div>
        <button
          type="button"
          className="close-button"
          aria-label="Close booking"
          disabled={busy}
          onClick={onClose}
        >
          ×
        </button>
      </div>

      {booking ? (
        <div className="dialog-content">
          {paymentConfirmed ? (
            <>
              <p>
                Your booking <strong>{booking.bookingReference}</strong> is confirmed and
                saved.
              </p>
              <div className="panel">
                <h3>{pkg.name}</h3>
                <p>{date} · 10:00 AM WAT</p>
                <p>{address}</p>
                <p>Deposit paid: {money(depositAmount)}</p>
              </div>
              <p className="muted">
                Open My bookings to message your creative, track production, and access
                your delivered gallery.
              </p>
              <button
                className="primary"
                onClick={() => {
                  onClose();
                  a.setCurrentView('client-dashboard');
                }}
              >
                View my booking
              </button>
            </>
          ) : (
            <>
              <p>
                Booking <strong>{booking.bookingReference}</strong> reserved. Complete
                your 35% Paystack deposit to confirm the shoot date.
              </p>
              <div className="panel">
                <h3>{pkg.name}</h3>
                <p>Reference: <code>{paymentRef}</code></p>
                <p>Deposit due now (35%): <strong>{money(depositAmount)}</strong></p>
                <p>Balance due on delivery: {money(subtotal - depositAmount)}</p>
              </div>
              {error && (
                <p className="error-text" role="alert">
                  {error}
                </p>
              )}
              <div className="dialog-actions" style={{ padding: 0, marginTop: '1rem' }}>
                <button
                  type="button"
                  className="primary"
                  disabled={busy}
                  onClick={() => void completePaystackPayment()}
                >
                  {busy ? 'Verifying Paystack payment…' : `Pay ${money(depositAmount)} via Paystack`}
                </button>
              </div>
            </>
          )}
        </div>
      ) : (
        <form onSubmit={submit}>
          <ol className="booking-steps">
            {['Package', 'Shoot details', 'Review'].map((s, i) => (
              <li key={s} aria-current={step === i + 1 ? 'step' : undefined}>
                {s}
              </li>
            ))}
          </ol>

          <div className="dialog-content">
            {step === 1 && (
              <>
                <h3>What coverage do you need?</h3>
                {creative.packages.map((p) => (
                  <label className="package-choice" key={p.id}>
                    <input
                      type="radio"
                      name="package"
                      checked={pkg?.id === p.id}
                      onChange={() => {
                        setPkg(p);
                        setSelectedAddOnIds([]);
                      }}
                    />
                    <span>
                      <strong>{p.name}</strong>
                      <small>
                        {p.durationHours} hours · {p.turnaroundDays}-day delivery
                      </small>
                    </span>
                    <strong>{money(p.price)}</strong>
                  </label>
                ))}

                {pkg?.addOns?.length > 0 && (
                  <div style={{ marginTop: '1rem' }}>
                    <h4>Optional add-ons</h4>
                    {pkg.addOns.map((addOn) => (
                      <label className="package-choice" key={addOn.id}>
                        <input
                          type="checkbox"
                          checked={selectedAddOnIds.includes(addOn.id)}
                          onChange={() => toggleAddOn(addOn.id)}
                        />
                        <span>
                          <strong>{addOn.name}</strong>
                          <small>{addOn.description}</small>
                        </span>
                        <strong>+{money(addOn.price)}</strong>
                      </label>
                    ))}
                  </div>
                )}
              </>
            )}

            {step === 2 && (
              <>
                <h3>Tell us about your shoot</h3>
                <div className="form-grid">
                  <label>
                    Date
                    <input
                      required
                      type="date"
                      min={localDate()}
                      value={date}
                      onChange={(e) => setDate(e.target.value)}
                    />
                  </label>
                  <label>
                    Start time
                    <input readOnly value="10:00 AM · West Africa Time" />
                  </label>
                </div>
                <label>
                  Shoot address
                  <input
                    required
                    maxLength={300}
                    placeholder={'Street, area, ' + creative.location.city}
                    value={address}
                    onChange={(e) => setAddress(e.target.value)}
                  />
                </label>
                <label>
                  Your brief
                  <textarea
                    required
                    maxLength={2000}
                    placeholder="What’s the occasion? What would you like to create?"
                    value={brief}
                    onChange={(e) => setBrief(e.target.value)}
                  />
                </label>
                <div className="form-grid">
                  <label>
                    Your name
                    <input
                      required
                      maxLength={100}
                      value={name}
                      onChange={(e) => setName(e.target.value)}
                    />
                  </label>
                  <label>
                    Email
                    <input
                      required
                      type="email"
                      value={email}
                      onChange={(e) => setEmail(e.target.value)}
                    />
                  </label>
                </div>
                <label>
                  Phone number
                  <input
                    required
                    type="tel"
                    placeholder="+2348012345678"
                    value={phone}
                    onChange={(e) => setPhone(e.target.value)}
                  />
                </label>
              </>
            )}

            {step === 3 && (
              <>
                <h3>Review your booking</h3>
                <div className="panel">
                  <strong>{pkg.name}</strong>
                  <p>{date} · 10:00 AM WAT</p>
                  <p>{address}</p>
                  <p>{brief}</p>
                  <hr />
                  <p>
                    Package & add-ons total <strong>{money(subtotal)}</strong>
                  </p>
                  <p>
                    35% deposit due now <strong>{money(depositAmount)}</strong>
                  </p>
                  <p>
                    Balance after deposit{' '}
                    <strong>{money(subtotal - depositAmount)}</strong>
                  </p>
                </div>
                {a.mode === 'production' && a.currentUser.role === 'guest' && (
                  <p className="notice">
                    You will be prompted to sign in or create an account to confirm this
                    booking.
                  </p>
                )}
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    required
                    checked={agreed}
                    onChange={(e) => setAgreed(e.target.checked)}
                  />{' '}
                  I confirm the shoot details and 35% deposit terms.
                </label>
              </>
            )}

            {error && (
              <p className="error-text" role="alert">
                {error}
              </p>
            )}
          </div>

          <div className="dialog-actions">
            {step > 1 && (
              <button
                type="button"
                className="secondary"
                disabled={busy}
                onClick={() => setStep(step - 1)}
              >
                Back
              </button>
            )}
            <button className="primary" type="submit" disabled={busy}>
              {busy
                ? 'Creating booking…'
                : step === 3
                ? a.mode === 'production' && a.currentUser.role === 'guest'
                  ? 'Sign in to book'
                  : 'Proceed to deposit'
                : 'Continue'}
            </button>
          </div>
        </form>
      )}
    </dialog>
  );
}
