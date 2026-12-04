import { useState } from 'react';
import { Bell, Camera, Menu, X } from 'lucide-react';
import { useApp } from '../context/AppContext';

export function Navbar() {
  const app = useApp();
  const [open, setOpen] = useState(false);
  const [notifOpen, setNotifOpen] = useState(false);
  const [busy, setBusy] = useState(false);

  // Creatives get the dedicated SaaS Studio Sidebar + Mobile Nav instead of customer marketplace top navigation
  if (app.currentUser.role === 'creative') {
    return null;
  }

  const role = async (value: string) => {
    setBusy(true);
    try {
      if (value === 'production') {
        await app.switchToProductionMode();
      } else {
        await app.switchUserRole(
          value === 'client' ? 'client' : 'creative',
          value === 'client' ? undefined : value
        );
      }
    } catch {
      // handled by context
    } finally {
      setBusy(false);
    }
  };

  return (
    <>
      <div className="demo-strip">
        <span>{app.mode === 'production' ? 'PRODUCTION API' : 'INTERACTIVE DEMO'}</span>
        {app.mode === 'production'
          ? 'Connected to ASP.NET Core 10 Modular Monolith.'
          : 'Fictional creatives. Sample images. No real payments.'}
        <details>
          <summary>{app.mode === 'production' ? 'Demo / Mode' : 'Demo controls'}</summary>
          <label>
            Mode / Perspective
            <select
              disabled={busy}
              value={
                app.mode === 'production'
                  ? 'production'
                  : app.currentUser.role === 'client'
                  ? 'client'
                  : app.currentUser.id
              }
              onChange={(e) => void role(e.target.value)}
            >
              {app.productionApiAvailable && (
                <option value="production">Production API (Real Accounts)</option>
              )}
              <option value="client">Demo · Client (Ada Johnson)</option>
              {app.mode === 'demo' &&
                app.creatives.map((c) => (
                  <option key={c.id} value={c.id}>
                    Demo · Studio ({c.name})
                  </option>
                ))}
            </select>
          </label>
          {app.mode === 'demo' && (
            <button
              disabled={busy}
              onClick={async () => {
                setBusy(true);
                try {
                  await app.resetDemoData();
                } catch {
                  // handled
                } finally {
                  setBusy(false);
                }
              }}
            >
              Reset my demo
            </button>
          )}
          <p>
            {app.mode === 'production'
              ? 'Switch to Demo to explore pre-populated sandboxes.'
              : 'Changes save to your own demo session.'}
          </p>
        </details>
      </div>

      <header className="site-nav" style={{ position: 'relative' }}>
        <button className="brand" onClick={() => app.setCurrentView('explore')}>
          <Camera size={23} /> lensora<span>NG</span>
        </button>

        <button
          className="mobile-toggle"
          aria-label="Toggle navigation"
          onClick={() => setOpen(!open)}
        >
          {open ? <X /> : <Menu />}
        </button>

        <nav aria-label="Main navigation" className={open ? 'is-open' : ''}>
          {[
            ['explore', 'Find a creative'],
            ['client-dashboard', 'My bookings'],
            ['messages', 'Messages'],
            ['how-it-works', 'How it works'],
          ].map(([id, label]) => (
            <button
              aria-current={app.currentView === id ? 'page' : undefined}
              key={id}
              onClick={() => {
                if (id === 'messages') {
                  app.setActiveContactId(null);
                }
                app.setCurrentView(id);
                setOpen(false);
              }}
            >
              {label}
            </button>
          ))}
        </nav>

        <div style={{ display: 'flex', alignItems: 'center', gap: '0.6rem' }}>
          {app.mode === 'production' ? (
            app.currentUser.role === 'guest' ? (
              <button className="primary" onClick={app.openAuthModal}>
                Sign in
              </button>
            ) : (
              <>
                <button
                  type="button"
                  className="secondary"
                  aria-label="Notifications"
                  onClick={() => setNotifOpen((prev) => !prev)}
                  style={{ display: 'inline-flex', alignItems: 'center', gap: '0.35rem' }}
                >
                  <Bell size={16} />
                  {app.unreadNotifications > 0 && (
                    <span>({app.unreadNotifications})</span>
                  )}
                </button>
                <span className="nav-person">{app.currentUser.name}</span>
                <button
                  className="secondary"
                  disabled={busy}
                  onClick={async () => {
                    setBusy(true);
                    try {
                      await app.logout();
                    } finally {
                      setBusy(false);
                    }
                  }}
                >
                  Sign out
                </button>
              </>
            )
          ) : (
            <span className="nav-person">{app.currentUser.name || 'Connecting…'}</span>
          )}
        </div>

        {notifOpen && app.mode === 'production' && app.currentUser.role !== 'guest' && (
          <div
            className="panel"
            style={{
              position: 'absolute',
              right: '1.5rem',
              top: '100%',
              zIndex: 50,
              width: 'min(24rem, 92vw)',
              marginTop: '0.4rem',
              boxShadow: '0 18px 40px rgba(0,0,0,0.45)',
            }}
          >
            <div
              style={{
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
                marginBottom: '0.75rem',
              }}
            >
              <strong>Notifications</strong>
              {app.unreadNotifications > 0 && (
                <button
                  type="button"
                  className="secondary"
                  onClick={() => void app.markAllNotificationsRead()}
                >
                  Mark all read
                </button>
              )}
            </div>
            {app.notifications.length === 0 ? (
              <p className="muted">You’re all caught up.</p>
            ) : (
              <div style={{ display: 'grid', gap: '0.6rem', maxHeight: '18rem', overflowY: 'auto' }}>
                {app.notifications.slice(0, 6).map((n) => (
                  <div
                    key={n.id}
                    style={{
                      padding: '0.55rem',
                      borderRadius: '8px',
                      background: n.isRead ? 'transparent' : 'rgba(255,255,255,0.06)',
                    }}
                  >
                    <div style={{ display: 'flex', justifyContent: 'space-between', gap: '0.5rem' }}>
                      <strong>{n.title}</strong>
                      {!n.isRead && (
                        <button
                          type="button"
                          className="secondary"
                          style={{ padding: '0.1rem 0.4rem', fontSize: '0.75rem' }}
                          onClick={() => void app.markNotificationRead(n.id)}
                        >
                          Read
                        </button>
                      )}
                    </div>
                    <p className="muted" style={{ fontSize: '0.85rem', margin: '0.2rem 0 0' }}>
                      {n.body}
                    </p>
                  </div>
                ))}
              </div>
            )}
            <div style={{ marginTop: '0.75rem', paddingTop: '0.75rem', borderTop: '1px solid #2a3346' }}>
              <button
                type="button"
                className="primary"
                style={{ width: '100%' }}
                onClick={() => {
                  setNotifOpen(false);
                  app.setCurrentView('notifications');
                }}
              >
                View all notifications ({app.notifications.length})
              </button>
            </div>
          </div>
        )}
      </header>
    </>
  );
}
