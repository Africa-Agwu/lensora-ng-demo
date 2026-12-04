import { useEffect, useState } from 'react';
import { Bell, CheckCheck } from 'lucide-react';
import { useApp } from '../context/AppContext';

export function NotificationsView() {
  const a = useApp();
  const [filter, setFilter] = useState<'all' | 'unread'>('all');
  const [busy, setBusy] = useState(false);
  const [savedMsg, setSavedMsg] = useState('');

  const [emailBookings, setEmailBookings] = useState(true);
  const [emailMessages, setEmailMessages] = useState(true);
  const [emailMarketing, setEmailMarketing] = useState(false);
  const [inAppAll, setInAppAll] = useState(true);

  useEffect(() => {
    if (a.notificationPreferences) {
      setEmailBookings(a.notificationPreferences.emailBookings);
      setEmailMessages(a.notificationPreferences.emailMessages);
      setEmailMarketing(a.notificationPreferences.emailMarketing);
      setInAppAll(a.notificationPreferences.inAppAll);
    }
  }, [a.notificationPreferences]);

  if (a.mode === 'production' && a.currentUser.role === 'guest') {
    return (
      <div className="page-shell">
        <div className="empty-state">
          <h2>Sign in to view notifications</h2>
          <p>
            Stay updated on booking confirmations, messages, and gallery deliveries.
          </p>
          <button className="primary" onClick={a.openAuthModal}>
            Sign in
          </button>
        </div>
      </div>
    );
  }

  const visibleNotifications =
    filter === 'unread'
      ? a.notifications.filter((n) => !n.isRead)
      : a.notifications;

  const openAction = async (id: string, isRead: boolean, actionUrl?: string | null) => {
    if (!isRead) {
      await a.markNotificationRead(id);
    }
    if (!actionUrl) return;
    if (actionUrl.includes('messages')) {
      a.setCurrentView('messages');
    } else if (actionUrl.includes('creative-dashboard')) {
      a.setCurrentView('creative-dashboard');
    } else if (actionUrl.includes('client-dashboard') || actionUrl.includes('galleries')) {
      a.setCurrentView('client-dashboard');
    } else {
      a.setCurrentView('explore');
    }
  };

  const savePreferences = async (e: React.FormEvent) => {
    e.preventDefault();
    setBusy(true);
    setSavedMsg('');
    try {
      await a.updateNotificationPreferences({
        emailBookings,
        emailMessages,
        emailMarketing,
        inAppAll,
      });
      setSavedMsg('Notification preferences saved.');
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="page-shell">
      <div className="section-heading">
        <div>
          <p className="eyebrow">ACTIVITY &amp; ALERTS</p>
          <h1>Notifications</h1>
          <p>
            {a.unreadNotifications > 0
              ? `You have ${a.unreadNotifications} unread notification${a.unreadNotifications === 1 ? '' : 's'}.`
              : 'You’re caught up across bookings, messages, and galleries.'}
          </p>
        </div>
        {a.unreadNotifications > 0 && (
          <button
            className="secondary"
            disabled={busy}
            onClick={() => void a.markAllNotificationsRead()}
          >
            <CheckCheck size={16} /> Mark all read
          </button>
        )}
      </div>

      <div className="category-row" style={{ marginBottom: '1.25rem' }}>
        <button
          aria-pressed={filter === 'all'}
          onClick={() => setFilter('all')}
        >
          All ({a.notifications.length})
        </button>
        <button
          aria-pressed={filter === 'unread'}
          onClick={() => setFilter('unread')}
        >
          Unread ({a.unreadNotifications})
        </button>
      </div>

      {visibleNotifications.length === 0 ? (
        <div className="empty-state">
          <Bell size={28} style={{ margin: '0 auto 10px', opacity: 0.6 }} />
          <h3>
            {filter === 'unread' ? 'No unread notifications' : 'No notifications yet'}
          </h3>
          <p>
            Updates about bookings, client messages, and delivered galleries will appear
            here.
          </p>
        </div>
      ) : (
        <div className="booking-list">
          {visibleNotifications.map((n) => (
            <article
              key={n.id}
              className="panel"
              style={{
                borderColor: n.isRead ? '#2a3242' : '#e1bc70',
                background: n.isRead ? '#131824' : '#181e2c',
              }}
            >
              <div
                style={{
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center',
                  gap: '12px',
                  flexWrap: 'wrap',
                }}
              >
                <span className="status-badge">
                  {n.category} · {n.isRead ? 'Read' : 'Unread'}
                </span>
                <small className="muted">
                  {new Date(n.createdAtUtc).toLocaleString('en-NG', {
                    timeZone: 'Africa/Lagos',
                    dateStyle: 'medium',
                    timeStyle: 'short',
                  })}{' '}
                  WAT
                </small>
              </div>
              <h2 style={{ fontSize: '1.2rem', margin: '10px 0 6px' }}>{n.title}</h2>
              <p style={{ margin: '0 0 14px' }}>{n.body}</p>
              <div className="button-row" style={{ marginTop: 0 }}>
                {n.actionUrl && (
                  <button
                    className="primary"
                    onClick={() => void openAction(n.id, n.isRead, n.actionUrl)}
                  >
                    Open
                  </button>
                )}
                {!n.isRead && (
                  <button
                    className="secondary"
                    onClick={() => void a.markNotificationRead(n.id)}
                  >
                    Mark as read
                  </button>
                )}
              </div>
            </article>
          ))}
        </div>
      )}

      {a.mode === 'production' && (
        <form
          className="panel studio-form"
          onSubmit={savePreferences}
          style={{ marginTop: '2.5rem' }}
        >
          <div>
            <h2>Notification Preferences</h2>
            <p className="muted" style={{ margin: '4px 0 0' }}>
              Choose how you receive updates across Lensora.
            </p>
          </div>
          {savedMsg && (
            <p className="notice" style={{ margin: 0 }}>
              {savedMsg}
            </p>
          )}
          <label className="checkbox-label">
            <input
              type="checkbox"
              checked={inAppAll}
              onChange={(e) => setInAppAll(e.target.checked)}
            />{' '}
            In-app activity notifications
          </label>
          <label className="checkbox-label">
            <input
              type="checkbox"
              checked={emailBookings}
              onChange={(e) => setEmailBookings(e.target.checked)}
            />{' '}
            Email alerts for booking confirmations &amp; gallery deliveries
          </label>
          <label className="checkbox-label">
            <input
              type="checkbox"
              checked={emailMessages}
              onChange={(e) => setEmailMessages(e.target.checked)}
            />{' '}
            Email alerts for direct messages
          </label>
          <label className="checkbox-label">
            <input
              type="checkbox"
              checked={emailMarketing}
              onChange={(e) => setEmailMarketing(e.target.checked)}
            />{' '}
            Marketplace highlights &amp; studio tips
          </label>
          <div className="button-row" style={{ marginTop: 0 }}>
            <button type="submit" className="primary" disabled={busy}>
              {busy ? 'Saving…' : 'Save preferences'}
            </button>
          </div>
        </form>
      )}
    </div>
  );
}
