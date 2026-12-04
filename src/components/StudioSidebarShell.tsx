import React, { useState } from 'react';
import {
  Bell,
  Briefcase,
  Calendar,
  Camera,
  Copy,
  CreditCard,
  DollarSign,
  ExternalLink,
  Film,
  Globe,
  LayoutDashboard,
  LogOut,
  Menu,
  MessageSquare,
  Package,
  Sliders,
  Users,
  X,
} from 'lucide-react';
import { useApp, type StudioTab } from '../context/AppContext';

export function StudioSidebarShell({ children }: { children: React.ReactNode }) {
  const a = useApp();
  const [mobileOpen, setMobileOpen] = useState(false);
  const [copyToast, setCopyToast] = useState('');
  const [busyMode, setBusyMode] = useState(false);

  const studio = a.creatives.find(
    (item) => item.id === (a.currentUser.creativeId || a.currentUser.id)
  );
  const studioBookingsCount = studio
    ? a.bookings.filter((b) => b.creativeId === studio.id).length
    : 0;

  const uniqueClientsCount = studio
    ? new Set(
        a.bookings
          .filter((b) => b.creativeId === studio.id)
          .map((b) =>
            b.source === 'External'
              ? `ext-${b.clientName.toLowerCase()}`
              : b.clientId
          )
      ).size
    : 0;

  const isStudioDashboard =
    !a.selectedCreativeId && a.currentView === 'creative-dashboard';

  const openStudioSection = (tab: StudioTab) => {
    a.setStudioTab(tab);
    setMobileOpen(false);
  };

  const openView = (viewName: string) => {
    if (viewName === 'messages') {
      a.setActiveContactId(null);
    }
    a.setCurrentView(viewName);
    setMobileOpen(false);
  };

  const handleCopyLink = async () => {
    if (!studio) return;
    const url = `${window.location.origin}${
      a.myStudio?.bookingUrl || `/studio/${studio.handle.replace(/^@/, '')}`
    }`;
    try {
      await navigator.clipboard.writeText(url);
      setCopyToast('Booking link copied');
    } catch {
      setCopyToast(url);
    }
    window.setTimeout(() => setCopyToast(''), 2800);
  };

  const handleSwitchMode = async (value: string) => {
    setBusyMode(true);
    try {
      if (value === 'production') {
        await a.switchToProductionMode();
      } else {
        await a.switchUserRole(
          value === 'client' ? 'client' : 'creative',
          value === 'client' ? undefined : value
        );
      }
      setMobileOpen(false);
    } finally {
      setBusyMode(false);
    }
  };

  const opsItems: {
    id: StudioTab;
    label: string;
    icon: React.ReactNode;
    badge?: number;
  }[] = [
    { id: 'overview', label: 'Overview', icon: <LayoutDashboard size={17} /> },
    {
      id: 'bookings',
      label: 'Bookings Pipeline',
      icon: <Briefcase size={17} />,
      badge: studioBookingsCount,
    },
    {
      id: 'clients',
      label: 'Clients CRM',
      icon: <Users size={17} />,
      badge: uniqueClientsCount,
    },
    { id: 'earnings', label: 'Earnings & Ledger', icon: <DollarSign size={17} /> },
  ];

  const storefrontItems: {
    id: StudioTab;
    label: string;
    icon: React.ReactNode;
    badge?: number;
  }[] = [
    {
      id: 'portfolio',
      label: 'Portfolio & Reels',
      icon: <Film size={17} />,
      badge: studio?.portfolio.length,
    },
    {
      id: 'services',
      label: 'Services & Rates',
      icon: <Package size={17} />,
      badge: studio?.packages.length,
    },
    { id: 'availability', label: 'Availability', icon: <Calendar size={17} /> },
    { id: 'profile', label: 'Studio Profile', icon: <Sliders size={17} /> },
    { id: 'billing', label: 'Plan & Commission', icon: <CreditCard size={17} /> },
  ];

  const sidebarInner = (
    <>
      <div className="studio-brand-head">
        <button
          type="button"
          className="brand"
          style={{ fontSize: '1.35rem', padding: 0 }}
          onClick={() => openStudioSection('overview')}
        >
          <Camera size={20} /> lensora<span>NG</span>
        </button>
        <div style={{ marginTop: '10px' }}>
          <span className="studio-role-chip">STUDIO COCKPIT</span>
          <h2 style={{ margin: '6px 0 2px', fontSize: '1.08rem' }}>
            {studio?.name || a.myStudio?.name || 'My Studio'}
          </h2>
          <p className="muted" style={{ margin: 0, fontSize: '0.78rem' }}>
            {a.studioEarnings?.currentPlanName || a.mySubscription?.planName || 'Starter Studio'} ·{' '}
            {a.studioEarnings?.currentCommissionRatePercent ??
              a.mySubscription?.commissionRatePercent ??
              12}
            % fee
          </p>
        </div>
      </div>

      {/* Essentials moved from Top Nav into Sidebar */}
      <div className="studio-nav-section">
        <span className="studio-nav-title">Workspace</span>
        {opsItems.map((item) => (
          <button
            key={item.id}
            type="button"
            className="studio-nav-btn"
            aria-current={isStudioDashboard && a.studioTab === item.id ? 'page' : undefined}
            onClick={() => openStudioSection(item.id)}
          >
            <span className="nav-left">
              {item.icon}
              {item.label}
            </span>
            {typeof item.badge === 'number' && <span className="nav-pill">{item.badge}</span>}
          </button>
        ))}
      </div>

      <div className="studio-nav-section">
        <span className="studio-nav-title">Inbox &amp; Alerts</span>
        <button
          type="button"
          className="studio-nav-btn"
          aria-current={!a.selectedCreativeId && a.currentView === 'messages' ? 'page' : undefined}
          onClick={() => openView('messages')}
        >
          <span className="nav-left">
            <MessageSquare size={17} />
            Messages
          </span>
          {a.threads.length > 0 && <span className="nav-pill">{a.threads.length}</span>}
        </button>
        <button
          type="button"
          className="studio-nav-btn"
          aria-current={
            !a.selectedCreativeId && a.currentView === 'notifications' ? 'page' : undefined
          }
          onClick={() => openView('notifications')}
        >
          <span className="nav-left">
            <Bell size={17} />
            Notifications
          </span>
          {a.unreadNotifications > 0 && (
            <span className="nav-pill gold">{a.unreadNotifications}</span>
          )}
        </button>
      </div>

      <div className="studio-nav-section">
        <span className="studio-nav-title">Storefront &amp; Settings</span>
        {storefrontItems.map((item) => (
          <button
            key={item.id}
            type="button"
            className="studio-nav-btn"
            aria-current={isStudioDashboard && a.studioTab === item.id ? 'page' : undefined}
            onClick={() => openStudioSection(item.id)}
          >
            <span className="nav-left">
              {item.icon}
              {item.label}
            </span>
            {typeof item.badge === 'number' && <span className="nav-pill">{item.badge}</span>}
          </button>
        ))}
      </div>

      <div className="studio-nav-section" style={{ marginTop: 'auto', paddingTop: '12px', borderTop: '1px solid #252e41' }}>
        {studio && (
          <div style={{ display: 'grid', gap: '6px', marginBottom: '8px' }}>
            <button
              type="button"
              className="secondary"
              style={{ width: '100%', padding: '8px 10px', fontSize: '0.8rem' }}
              onClick={() => void handleCopyLink()}
            >
              <Copy size={14} /> {copyToast || 'Copy studio link'}
            </button>
            <button
              type="button"
              className="secondary"
              style={{ width: '100%', padding: '8px 10px', fontSize: '0.8rem' }}
              onClick={() => {
                a.setSelectedCreativeId(studio.id);
                setMobileOpen(false);
              }}
            >
              <ExternalLink size={14} /> Preview public page
            </button>
            <button
              type="button"
              className="studio-nav-btn"
              aria-current={!a.selectedCreativeId && a.currentView === 'explore' ? 'page' : undefined}
              onClick={() => openView('explore')}
            >
              <span className="nav-left">
                <Globe size={16} />
                Marketplace directory
              </span>
            </button>
          </div>
        )}

        <div className="studio-account-box">
          <div className="studio-account-meta">
            {a.currentUser.avatar ? (
              <img src={a.currentUser.avatar} alt={a.currentUser.name} />
            ) : (
              <span className="studio-avatar-fallback">
                {a.currentUser.name.slice(0, 2).toUpperCase()}
              </span>
            )}
            <div style={{ minWidth: 0 }}>
              <strong style={{ display: 'block', fontSize: '0.86rem', whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                {a.currentUser.name}
              </strong>
              <small className="muted" style={{ display: 'block', fontSize: '0.73rem', whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                {a.currentUser.email || (a.mode === 'demo' ? 'Demo studio session' : '')}
              </small>
            </div>
          </div>

          {a.mode === 'production' ? (
            <button
              type="button"
              className="secondary"
              style={{ width: '100%', padding: '8px 10px', fontSize: '0.82rem' }}
              onClick={() => {
                setMobileOpen(false);
                void a.logout();
              }}
            >
              <LogOut size={14} /> Sign out
            </button>
          ) : (
            <span className="muted" style={{ fontSize: '0.75rem' }}>
              Interactive Demo Mode
            </span>
          )}

          <details className="studio-mode-switch">
            <summary>Mode · {a.mode === 'production' ? 'Production API' : 'Demo'}</summary>
            <select
              disabled={busyMode}
              value={a.mode === 'production' ? 'production' : a.currentUser.id}
              onChange={(e) => void handleSwitchMode(e.target.value)}
            >
              <option value="production">Production API (Real Accounts)</option>
              <option value="client">Demo · Client View</option>
              {a.creatives.map((c) => (
                <option key={c.id} value={c.id}>
                  Demo · {c.name}
                </option>
              ))}
            </select>
          </details>
        </div>
      </div>
    </>
  );

  return (
    <div className="studio-app-shell">
      {/* Mobile Navigation Top Bar (Replaces desktop customer navbar on mobile) */}
      <header className="studio-mobile-bar">
        <button
          type="button"
          className="brand"
          style={{ fontSize: '1.25rem', padding: 0 }}
          onClick={() => openStudioSection('overview')}
        >
          <Camera size={19} /> lensora<span>NG</span>
        </button>

        <div className="studio-mobile-actions">
          <button
            type="button"
            className={`studio-mobile-icon-btn ${
              !a.selectedCreativeId && a.currentView === 'messages' ? 'is-active' : ''
            }`}
            aria-label="Messages"
            onClick={() => openView('messages')}
          >
            <MessageSquare size={18} />
          </button>
          <button
            type="button"
            className={`studio-mobile-icon-btn ${
              !a.selectedCreativeId && a.currentView === 'notifications' ? 'is-active' : ''
            }`}
            aria-label={`Notifications (${a.unreadNotifications} unread)`}
            onClick={() => openView('notifications')}
          >
            <Bell size={18} />
            {a.unreadNotifications > 0 && (
              <span className="mobile-badge">{a.unreadNotifications}</span>
            )}
          </button>
          <button
            type="button"
            className="studio-mobile-menu-btn"
            aria-label="Open studio navigation"
            aria-expanded={mobileOpen}
            onClick={() => setMobileOpen(true)}
          >
            <Menu size={20} /> Menu
          </button>
        </div>
      </header>

      {/* Desktop Left Sidebar */}
      <aside className="studio-app-sidebar" aria-label="Studio workspace navigation">
        {sidebarInner}
      </aside>

      {/* Mobile Slide-Over Navigation Drawer */}
      {mobileOpen && (
        <div
          className="studio-mobile-backdrop"
          onClick={() => setMobileOpen(false)}
          aria-hidden="true"
        />
      )}
      <aside
        className={`studio-mobile-drawer ${mobileOpen ? 'is-open' : ''}`}
        aria-label="Mobile studio navigation"
      >
        <div style={{ display: 'flex', justifyContent: 'flex-end', marginBottom: '4px' }}>
          <button
            type="button"
            className="studio-mobile-icon-btn"
            aria-label="Close studio navigation"
            onClick={() => setMobileOpen(false)}
          >
            <X size={20} />
          </button>
        </div>
        {sidebarInner}
      </aside>

      {/* Main SaaS Workspace Content */}
      <main className="studio-app-content">{children}</main>
    </div>
  );
}
