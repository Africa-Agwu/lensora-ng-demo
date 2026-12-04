import { useEffect, useRef, useState } from 'react';
import { useApp } from '../context/AppContext';

export function AuthModal({ onClose }: { onClose: () => void }) {
  const app = useApp();
  const dialog = useRef<HTMLDialogElement>(null);
  const [mode, setMode] = useState<'login' | 'register'>('login');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');
  const [role, setRole] = useState<'Customer' | 'StudioOwner'>('Customer');
  const [studioName, setStudioName] = useState('');
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');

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

  const submit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setBusy(true);
    try {
      if (mode === 'login') {
        await app.login(email, password);
      } else {
        await app.register({
          email,
          password,
          firstName,
          lastName,
          role,
          studioName: role === 'StudioOwner' ? studioName : undefined,
        });
      }
      onClose();
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setBusy(false);
    }
  };

  const quickFill = (demoEmail: string) => {
    setMode('login');
    setEmail(demoEmail);
    setPassword('Password123!');
  };

  return (
    <dialog
      ref={dialog}
      className="booking-dialog"
      onCancel={(e) => {
        if (busy) e.preventDefault();
        else onClose();
      }}
      aria-labelledby="auth-title"
    >
      <div className="dialog-head">
        <div>
          <p className="eyebrow">LENSORA ACCOUNT</p>
          <h2 id="auth-title">{mode === 'login' ? 'Sign in to Lensora' : 'Create your account'}</h2>
        </div>
        <button
          type="button"
          className="close-button"
          aria-label="Close sign in"
          disabled={busy}
          onClick={onClose}
        >
          ×
        </button>
      </div>

      <form onSubmit={submit}>
        <div className="dialog-content">
          <div className="category-row" style={{ marginBottom: '1rem' }}>
            <button
              type="button"
              aria-pressed={mode === 'login'}
              onClick={() => {
                setMode('login');
                setError('');
              }}
            >
              Sign in
            </button>
            <button
              type="button"
              aria-pressed={mode === 'register'}
              onClick={() => {
                setMode('register');
                setError('');
              }}
            >
              Create account
            </button>
          </div>

          {mode === 'register' && (
            <>
              <div className="form-grid">
                <label>
                  First name
                  <input
                    required
                    value={firstName}
                    onChange={(e) => setFirstName(e.target.value)}
                    placeholder="Amara"
                  />
                </label>
                <label>
                  Last name
                  <input
                    required
                    value={lastName}
                    onChange={(e) => setLastName(e.target.value)}
                    placeholder="Okonkwo"
                  />
                </label>
              </div>
              <label>
                Account type
                <select
                  value={role}
                  onChange={(e) => setRole(e.target.value as 'Customer' | 'StudioOwner')}
                >
                  <option value="Customer">Client (Book creatives)</option>
                  <option value="StudioOwner">Studio Owner (Offer services)</option>
                </select>
              </label>
              {role === 'StudioOwner' && (
                <label>
                  Studio name
                  <input
                    required
                    value={studioName}
                    onChange={(e) => setStudioName(e.target.value)}
                    placeholder="e.g. Ade Visuals"
                  />
                </label>
              )}
            </>
          )}

          <label>
            Email address
            <input
              required
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="you@example.com"
            />
          </label>
          <label>
            Password
            <input
              required
              type="password"
              minLength={8}
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="At least 8 characters"
            />
          </label>

          {mode === 'login' && (
            <div className="panel" style={{ marginTop: '0.75rem' }}>
              <p className="muted" style={{ marginBottom: '0.5rem' }}>
                Seeded test accounts (password: <code>Password123!</code>):
              </p>
              <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap' }}>
                <button
                  type="button"
                  className="secondary"
                  onClick={() => quickFill('client@lensora.com')}
                >
                  Client · Amara Okonkwo
                </button>
                <button
                  type="button"
                  className="secondary"
                  onClick={() => quickFill('creative@lensora.com')}
                >
                  Studio · Ade Visuals
                </button>
              </div>
            </div>
          )}

          {error && (
            <p className="error-text" role="alert">
              {error}
            </p>
          )}
        </div>

        <div className="dialog-actions">
          <button type="button" className="secondary" disabled={busy} onClick={onClose}>
            Cancel
          </button>
          <button type="submit" className="primary" disabled={busy}>
            {busy
              ? 'Please wait…'
              : mode === 'login'
              ? 'Sign in'
              : 'Create account'}
          </button>
        </div>
      </form>
    </dialog>
  );
}
