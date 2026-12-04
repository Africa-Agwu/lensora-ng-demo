import { useEffect, useMemo, useState } from 'react';
import { Plus, Send } from 'lucide-react';
import { useApp } from '../context/AppContext';
import type { Booking, BookingStatus, ServicePackage } from '../types';
import { money } from '../lib/format';

type PipelineFilter = 'all' | 'pending' | 'active' | 'completed' | 'cancelled';

const CATEGORIES = [
  'Weddings & Portraits',
  'Editorial',
  'Fashion',
  'Cinematography',
  'Drone & Aerial',
  'Commercial & Brand',
  'Portraits',
  'Music Videos',
];

const WEEKDAYS = [
  { day: 0, label: 'Sun' },
  { day: 1, label: 'Mon' },
  { day: 2, label: 'Tue' },
  { day: 3, label: 'Wed' },
  { day: 4, label: 'Thu' },
  { day: 5, label: 'Fri' },
  { day: 6, label: 'Sat' },
];

export function CreativeDashboardView() {
  const a = useApp();
  const c = a.creatives.find(
    (item) => item.id === (a.currentUser.creativeId || a.currentUser.id)
  );

  const tab = a.studioTab;
  const setTab = a.setStudioTab;
  const [pipelineFilter, setPipelineFilter] = useState<PipelineFilter>('all');
  const [busy, setBusy] = useState('');
  const [feedback, setFeedback] = useState('');
  const [formError, setFormError] = useState('');

  // Studio profile state
  const [studioName, setStudioName] = useState('');
  const [tagline, setTagline] = useState('');
  const [bio, setBio] = useState('');
  const [category, setCategory] = useState('Weddings & Portraits');
  const [city, setCity] = useState('Lagos');
  const [stateName, setStateName] = useState('Lagos');
  const [country, setCountry] = useState('Nigeria');
  const [address, setAddress] = useState('');
  const [contactPhone, setContactPhone] = useState('');
  const [instagramHandle, setInstagramHandle] = useState('');
  const [profileImageUrl, setProfileImageUrl] = useState('');
  const [coverImageUrl, setCoverImageUrl] = useState('');
  const [acceptsBookings, setAcceptsBookings] = useState(true);

  // Personal user profile state
  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');
  const [userPhone, setUserPhone] = useState('');

  // External booking form state
  const [showExternalForm, setShowExternalForm] = useState(false);
  const [extPackageId, setExtPackageId] = useState('');
  const [extCustomName, setExtCustomName] = useState('');
  const [extPriceMajor, setExtPriceMajor] = useState('250000');
  const [extDepositMajor, setExtDepositMajor] = useState('100000');
  const [extClientName, setExtClientName] = useState('');
  const [extClientEmail, setExtClientEmail] = useState('');
  const [extClientPhone, setExtClientPhone] = useState('');
  const [extShootDate, setExtShootDate] = useState(() =>
    new Date(Date.now() + 7 * 86400_000).toISOString().slice(0, 10)
  );
  const [extShootTime, setExtShootTime] = useState('11:00');
  const [extLocation, setExtLocation] = useState('');
  const [extNotes, setExtNotes] = useState('');

  // Deliver Gallery state
  const [deliverBooking, setDeliverBooking] = useState<Booking | null>(null);
  const [deliverTitle, setDeliverTitle] = useState('');
  const [deliverUrls, setDeliverUrls] = useState('');
  const [deliverMarkCompleted, setDeliverMarkCompleted] = useState(true);

  // New Package form
  const [newPkgName, setNewPkgName] = useState('');
  const [newPkgTagline, setNewPkgTagline] = useState('');
  const [newPkgPrice, setNewPkgPrice] = useState('150000');
  const [newPkgHours, setNewPkgHours] = useState('4');
  const [newPkgTurnaround, setNewPkgTurnaround] = useState('7');
  const [newPkgDeliverables, setNewPkgDeliverables] = useState(
    '50 high-resolution retouched photos\nPrivate online client gallery'
  );
  const [newPkgPopular, setNewPkgPopular] = useState(false);

  // Editing package state
  const [editingPkgId, setEditingPkgId] = useState<string | null>(null);
  const [editPkgName, setEditPkgName] = useState('');
  const [editPkgTagline, setEditPkgTagline] = useState('');
  const [editPkgPrice, setEditPkgPrice] = useState('');
  const [editPkgHours, setEditPkgHours] = useState('');
  const [editPkgTurnaround, setEditPkgTurnaround] = useState('');
  const [editPkgDeliverables, setEditPkgDeliverables] = useState('');
  const [editPkgPopular, setEditPkgPopular] = useState(false);

  // Add-on form per package
  const [addOnTargetPkgId, setAddOnTargetPkgId] = useState<string | null>(null);
  const [addOnName, setAddOnName] = useState('');
  const [addOnDesc, setAddOnDesc] = useState('');
  const [addOnPrice, setAddOnPrice] = useState('50000');

  // Availability state
  const [workingDays, setWorkingDays] = useState<number[]>([1, 2, 3, 4, 5, 6]);
  const [blackoutDates, setBlackoutDates] = useState<string[]>([]);
  const [newBlackoutDate, setNewBlackoutDate] = useState('');

  // Portfolio showcase state
  const [pfTitle, setPfTitle] = useState('');
  const [pfCategory, setPfCategory] = useState('Weddings');
  const [pfType, setPfType] = useState<'image' | 'video'>('image');
  const [pfMediaUrl, setPfMediaUrl] = useState('');
  const [pfThumbUrl, setPfThumbUrl] = useState('');
  const [pfClientName, setPfClientName] = useState('');
  const [pfYear, setPfYear] = useState('2026');
  const [pfAspect, setPfAspect] = useState<'landscape' | 'portrait' | 'square'>('landscape');

  useEffect(() => {
    if (a.myStudio) {
      setStudioName(a.myStudio.name || '');
      setTagline(a.myStudio.tagline || '');
      setBio(a.myStudio.bio || '');
      setCategory(a.myStudio.category || 'Weddings & Portraits');
      setCity(a.myStudio.city || 'Lagos');
      setStateName(a.myStudio.state || 'Lagos');
      setCountry(a.myStudio.country || 'Nigeria');
      setAddress(a.myStudio.address || '');
      setContactPhone(a.myStudio.contactPhone || '');
      setInstagramHandle(a.myStudio.instagramHandle || '');
      setProfileImageUrl(a.myStudio.profileImageUrl || '');
      setCoverImageUrl(a.myStudio.coverImageUrl || '');
      setAcceptsBookings(a.myStudio.acceptsBookings);
    } else if (c) {
      setStudioName(c.name);
      setTagline(c.bio);
      setBio(c.philosophy);
      setCategory(c.category);
      setCity(c.location.city);
      setCountry(c.location.country);
      setProfileImageUrl(c.avatar);
      setCoverImageUrl(c.coverImage);
      setAcceptsBookings(c.availabilitySchedule.acceptingBookings);
    }

    if (c) {
      setWorkingDays(c.availabilitySchedule.workingDays);
      setBlackoutDates(c.availabilitySchedule.blackoutDates);
    }
  }, [a.myStudio, c]);

  useEffect(() => {
    if (a.authUser) {
      setFirstName(a.authUser.firstName);
      setLastName(a.authUser.lastName);
      setUserPhone(a.authUser.phoneNumber || '');
    }
  }, [a.authUser]);

  const bookings = useMemo(
    () => (c ? a.bookings.filter((b) => b.creativeId === c.id) : []),
    [a.bookings, c]
  );

  // Derived CRM client list aggregated from studio bookings
  const clientsList = useMemo(() => {
    const map = new Map<
      string,
      {
        key: string;
        clientId: string;
        name: string;
        email: string;
        phone: string;
        source: string;
        shoots: number;
        totalSpent: number;
        lastShootDate: string;
        isExternal: boolean;
      }
    >();

    for (const b of bookings) {
      const key =
        b.source === 'External'
          ? `ext-${b.clientName.toLowerCase()}-${b.clientEmail || b.clientPhone}`
          : b.clientId;
      const existing = map.get(key);
      if (existing) {
        existing.shoots += 1;
        if (b.status !== 'cancelled') existing.totalSpent += b.pricing.totalAmount;
        if (b.shootDate > existing.lastShootDate) existing.lastShootDate = b.shootDate;
      } else {
        map.set(key, {
          key,
          clientId: b.clientId,
          name: b.clientName,
          email: b.clientEmail || '—',
          phone: b.clientPhone || '—',
          source: b.source || 'Marketplace',
          shoots: 1,
          totalSpent: b.status !== 'cancelled' ? b.pricing.totalAmount : 0,
          lastShootDate: b.shootDate,
          isExternal: b.source === 'External',
        });
      }
    }
    return Array.from(map.values()).sort((x, y) => y.totalSpent - x.totalSpent);
  }, [bookings]);

  if (a.mode === 'production' && a.currentUser.role === 'guest') {
    return (
      <div className="page-shell">
        <div className="empty-state">
          <h2>Sign in to access your Studio Cockpit</h2>
          <p>
            Manage client pipelines, deliver proofing galleries, track net earnings, and
            configure your studio storefront.
          </p>
          <button className="primary" onClick={a.openAuthModal}>
            Sign in / Create studio account
          </button>
        </div>
      </div>
    );
  }

  if (!c) {
    return (
      <div className="page-shell">
        <div className="empty-state">
          <h2>No studio workspace linked</h2>
          <p>
            Your account is registered as a Client. To manage a photography or filmmaking
            business, register a Studio Owner account or switch perspective in Demo controls.
          </p>
          <button className="primary" onClick={() => a.setCurrentView('explore')}>
            Explore creatives
          </button>
        </div>
      </div>
    );
  }

  const next: Partial<Record<BookingStatus, { status: BookingStatus; label: string }>> = {
    confirmed: { status: 'in_production', label: 'Start production' },
    in_production: { status: 'gallery_delivered', label: 'Mark gallery ready' },
    gallery_delivered: { status: 'completed', label: 'Mark completed' },
  };

  const runAction = async (id: string, successMsg: string, fn: () => Promise<void>) => {
    setBusy(id);
    setFeedback('');
    setFormError('');
    try {
      await fn();
      if (successMsg) setFeedback(successMsg);
    } catch (err) {
      setFormError((err as Error).message);
    } finally {
      setBusy('');
    }
  };

  // Fallback KPI math when backend earnings endpoint is unavailable (Demo Mode)
  const fallbackGross = bookings
    .filter((b) => b.status !== 'cancelled' && b.status !== 'pending')
    .reduce((s, b) => s + b.pricing.totalAmount, 0);
  const fallbackNet = Math.round(fallbackGross * 0.88);
  const fallbackPending = bookings
    .filter((b) => b.status !== 'cancelled')
    .reduce((s, b) => s + b.pricing.balanceRemaining, 0);

  const earnings = a.studioEarnings;
  const netEarningsMajor = earnings ? earnings.netStudioEarningsMajor : fallbackNet;
  const grossMajor = earnings ? earnings.totalGrossMajor : fallbackGross;
  const pendingBalanceMajor = earnings
    ? earnings.pendingClientBalancesMajor
    : fallbackPending;
  const commissionMinorPaid = earnings
    ? earnings.platformCommissionMajor
    : fallbackGross - fallbackNet;
  const collectedMajor = earnings
    ? earnings.collectedFromClientsMajor
    : bookings.reduce((s, b) => s + b.pricing.depositPaid, 0);
  const activeCount = earnings
    ? earnings.activeBookingsCount
    : bookings.filter((b) => ['confirmed', 'in_production', 'gallery_delivered'].includes(b.status))
        .length;
  const completedCount = earnings
    ? earnings.completedBookingsCount
    : bookings.filter((b) => b.status === 'completed').length;

  const filteredBookings = bookings.filter((b) => {
    if (pipelineFilter === 'pending') return b.status === 'pending';
    if (pipelineFilter === 'active')
      return b.status === 'confirmed' || b.status === 'in_production';
    if (pipelineFilter === 'completed')
      return b.status === 'gallery_delivered' || b.status === 'completed';
    if (pipelineFilter === 'cancelled') return b.status === 'cancelled';
    return true;
  });

  const handleCopyBookingLink = async () => {
    const url = `${window.location.origin}${
      a.myStudio?.bookingUrl || `/studio/${c.handle.replace(/^@/, '')}`
    }`;
    try {
      await navigator.clipboard.writeText(url);
      setFeedback(`Studio direct link copied: ${url}`);
    } catch {
      setFeedback(`Share link: ${url}`);
    }
  };

  const handleCreateExternalBooking = async (e: React.FormEvent) => {
    e.preventDefault();
    await runAction('ext-booking', 'External client shoot added to calendar!', async () => {
      await a.createExternalBooking({
        packageId: extPackageId || undefined,
        customPackageName: extPackageId ? undefined : extCustomName,
        customPriceMinorUnits: extPackageId
          ? undefined
          : Math.round(Number(extPriceMajor) * 100),
        currency: 'NGN',
        clientName: extClientName,
        clientEmail: extClientEmail || undefined,
        clientPhone: extClientPhone || undefined,
        shootDate: extShootDate,
        shootTime: extShootTime,
        locationAddress: extLocation,
        depositPaidMinorUnits: Math.round(Number(extDepositMajor || 0) * 100),
        notes: extNotes || undefined,
      });
      setShowExternalForm(false);
      setExtClientName('');
      setExtClientEmail('');
      setExtClientPhone('');
      setExtLocation('');
      setExtNotes('');
    });
  };

  const handleDeliverGallerySubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!deliverBooking) return;
    const urls = deliverUrls
      .split('\n')
      .map((u) => u.trim())
      .filter(Boolean);
    if (!urls.length) {
      setFormError('Paste or upload at least one proof URL.');
      return;
    }

    await runAction(
      `deliver-${deliverBooking.id}`,
      `Proofing gallery delivered to ${deliverBooking.clientName}!`,
      async () => {
        await a.deliverBookingGallery({
          bookingId: deliverBooking.id,
          title: deliverTitle || `${deliverBooking.packageName} — Proofs`,
          coverImageUrl: urls[0],
          items: urls.map((url, idx) => ({
            title: `${deliverBooking.packageName} · Select ${idx + 1}`,
            mediaUrl: url,
            thumbnailUrl: url,
            aspectRatio: 'landscape',
            category: 'Delivered Proof',
          })),
          markBookingCompleted: deliverMarkCompleted,
        });
        setDeliverBooking(null);
        setDeliverTitle('');
        setDeliverUrls('');
      }
    );
  };

  const startEditingPackage = (pkg: ServicePackage) => {
    setEditingPkgId(pkg.id);
    setEditPkgName(pkg.name);
    setEditPkgTagline(pkg.tagline);
    setEditPkgPrice(String(pkg.price));
    setEditPkgHours(String(pkg.durationHours));
    setEditPkgTurnaround(String(pkg.turnaroundDays));
    setEditPkgDeliverables(pkg.deliverables.join('\n'));
    setEditPkgPopular(Boolean(pkg.popular));
  };

  const saveProfile = async (e: React.FormEvent) => {
    e.preventDefault();
    if (a.mode === 'demo') {
      await runAction('profile', 'Availability saved in demo.', () =>
        a.updateCreativeProfile(c.id, {
          availabilitySchedule: { ...c.availabilitySchedule, acceptingBookings: acceptsBookings },
        })
      );
      return;
    }

    await runAction('profile', 'Studio profile saved!', async () => {
      await a.updateStudioProfile(a.myStudio?.id || c.id, {
        name: studioName,
        tagline,
        bio,
        category,
        city,
        state: stateName,
        country,
        address,
        contactPhone,
        instagramHandle: instagramHandle || undefined,
        profileImageUrl: profileImageUrl || undefined,
        coverImageUrl: coverImageUrl || undefined,
        acceptsBookings,
      });
    });
  };

  const saveAccountProfile = async (e: React.FormEvent) => {
    e.preventDefault();
    await runAction('account', 'Account details updated!', () =>
      a.updateUserProfile({
        firstName,
        lastName,
        phoneNumber: userPhone || undefined,
        avatarUrl: profileImageUrl || undefined,
      })
    );
  };

  const handleCreatePackage = async (e: React.FormEvent) => {
    e.preventDefault();
    const deliverables = newPkgDeliverables
      .split('\n')
      .map((s) => s.trim())
      .filter(Boolean);

    await runAction('new-pkg', 'New service package created!', async () => {
      await a.createStudioPackage(c.id, {
        name: newPkgName,
        tagline: newPkgTagline,
        priceMajor: Number(newPkgPrice),
        durationHours: Number(newPkgHours),
        turnaroundDays: Number(newPkgTurnaround),
        deliverables,
        isPopular: newPkgPopular,
      });
      setNewPkgName('');
      setNewPkgTagline('');
    });
  };

  const handleUpdatePackage = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!editingPkgId) return;
    const deliverables = editPkgDeliverables
      .split('\n')
      .map((s) => s.trim())
      .filter(Boolean);

    await runAction(`edit-${editingPkgId}`, 'Service package updated!', async () => {
      await a.updateStudioPackage(editingPkgId, {
        name: editPkgName,
        tagline: editPkgTagline,
        priceMajor: Number(editPkgPrice),
        durationHours: Number(editPkgHours),
        turnaroundDays: Number(editPkgTurnaround),
        deliverables,
        isPopular: editPkgPopular,
      });
      setEditingPkgId(null);
    });
  };

  const handleAddAddOn = async (e: React.FormEvent, packageId: string) => {
    e.preventDefault();
    await runAction(`addon-${packageId}`, 'Add-on added to package!', async () => {
      await a.addPackageAddOn(packageId, {
        name: addOnName,
        description: addOnDesc,
        priceMajor: Number(addOnPrice),
      });
      setAddOnTargetPkgId(null);
      setAddOnName('');
      setAddOnDesc('');
    });
  };

  const toggleDay = (day: number) => {
    setWorkingDays((prev) =>
      prev.includes(day) ? prev.filter((d) => d !== day) : [...prev, day].sort()
    );
  };

  const addBlackout = () => {
    if (!newBlackoutDate || blackoutDates.includes(newBlackoutDate)) return;
    setBlackoutDates((prev) => [...prev, newBlackoutDate].sort());
    setNewBlackoutDate('');
  };

  const saveSchedule = async () => {
    await runAction('schedule', 'Availability schedule saved!', () =>
      a.updateStudioSchedule(c.id, { workingDays, blackoutDates })
    );
  };

  const handleUploadFile = async (
    file: File | undefined,
    onDone: (url: string, mediaType: 'image' | 'video') => void
  ) => {
    if (!file || a.mode !== 'production') return;
    await runAction('upload', 'Media uploaded!', async () => {
      const res = await a.uploadStudioMedia(c.id, file);
      onDone(res.url, res.mediaType);
    });
  };

  const handleAddPortfolioItem = async (e: React.FormEvent) => {
    e.preventDefault();
    await runAction('portfolio-add', 'Added to your portfolio showcase!', async () => {
      await a.addPortfolioItem(c.id, {
        title: pfTitle,
        category: pfCategory,
        mediaType: pfType,
        mediaUrl: pfMediaUrl,
        thumbnailUrl: pfThumbUrl || undefined,
        videoUrl: pfType === 'video' ? pfMediaUrl : undefined,
        clientName: pfClientName || undefined,
        year: pfYear || '2026',
        aspect: pfAspect,
      });
      setPfTitle('');
      setPfMediaUrl('');
      setPfThumbUrl('');
      setPfClientName('');
    });
  };

  return (
    <div className="studio-main">
      <header className="studio-header-bar">
          <div>
            <p className="eyebrow" style={{ margin: 0 }}>
              {c.category} · {c.location.city}, {c.location.country}
            </p>
            <h1>
              {tab === 'overview' && 'Executive Studio Overview'}
              {tab === 'bookings' && 'Bookings & Production Pipeline'}
              {tab === 'clients' && 'Studio Clients CRM'}
              {tab === 'earnings' && 'Earnings & Commission Ledger'}
              {tab === 'portfolio' && 'Portfolio & Film Showcase'}
              {tab === 'services' && 'Service Packages & Rates'}
              {tab === 'availability' && 'Working Days & Blackouts'}
              {tab === 'profile' && 'Studio Profile & Branding'}
              {tab === 'billing' && 'Subscription Plan & Commission'}
            </h1>
          </div>
          <div style={{ display: 'flex', gap: '10px', flexWrap: 'wrap' }}>
            {a.mode === 'production' && (
              <button
                type="button"
                className="primary"
                onClick={() => {
                  setTab('bookings');
                  setShowExternalForm(true);
                }}
              >
                <Plus size={16} /> Log external shoot
              </button>
            )}
            <button
              type="button"
              className="secondary"
              disabled={!!busy}
              onClick={() =>
                void runAction('availability-toggle', 'Booking acceptance updated!', () =>
                  a.updateCreativeProfile(c.id, {
                    availabilitySchedule: {
                      ...c.availabilitySchedule,
                      acceptingBookings: !c.availabilitySchedule.acceptingBookings,
                    },
                  })
                )
              }
            >
              {c.availabilitySchedule.acceptingBookings
                ? 'Accepting bookings ✓'
                : 'Bookings paused'}
            </button>
          </div>
        </header>

        {feedback && (
          <p className="notice" role="status" style={{ margin: 0 }}>
            {feedback}
          </p>
        )}
        {formError && (
          <p className="error-text" role="alert" style={{ margin: 0 }}>
            {formError}
          </p>
        )}

        {/* TAB 0: OVERVIEW COCKPIT */}
        {tab === 'overview' && (
          <div style={{ display: 'grid', gap: '20px' }}>
            <section className="kpi-grid" aria-label="Studio KPIs">
              <article className="kpi-card accent">
                <span className="kpi-label">Net Studio Earnings</span>
                <strong className="kpi-value">{money(netEarningsMajor)}</strong>
                <span className="kpi-sub">After marketplace fees</span>
              </article>
              <article className="kpi-card">
                <span className="kpi-label">Pending Client Balances</span>
                <strong className="kpi-value">{money(pendingBalanceMajor)}</strong>
                <span className="kpi-sub">Outstanding 65% shoot balances</span>
              </article>
              <article className="kpi-card">
                <span className="kpi-label">Active Shoots Pipeline</span>
                <strong className="kpi-value">{activeCount}</strong>
                <span className="kpi-sub">
                  {earnings?.awaitingDepositCount ??
                    bookings.filter((b) => b.status === 'pending').length}{' '}
                  awaiting deposit
                </span>
              </article>
              <article className="kpi-card">
                <span className="kpi-label">Completed &amp; Rating</span>
                <strong className="kpi-value">
                  {completedCount} · {c.rating.toFixed(1)}★
                </strong>
                <span className="kpi-sub">{c.reviewCount} verified reviews</span>
              </article>
            </section>

            {/* Channel Attribution Breakdown */}
            <section className="panel">
              <div
                style={{
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center',
                  gap: '12px',
                  flexWrap: 'wrap',
                  marginBottom: '14px',
                }}
              >
                <div>
                  <p className="eyebrow" style={{ margin: 0 }}>
                    ACQUISITION ATTRIBUTION
                  </p>
                  <h2 style={{ margin: '4px 0 0', fontSize: '1.3rem' }}>
                    Where your shoots come from
                  </h2>
                </div>
                <button
                  type="button"
                  className="secondary"
                  style={{ padding: '8px 14px', fontSize: '0.82rem' }}
                  onClick={() => void handleCopyBookingLink()}
                >
                  Share /studio/{c.handle.replace(/^@/, '')}
                </button>
              </div>
              <div className="attribution-grid">
                {(
                  earnings?.attribution ?? [
                    {
                      source: 'Marketplace',
                      bookingsCount: bookings.filter((b) => b.source !== 'External').length,
                      grossMajor: grossMajor,
                      netStudioEarningsMajor: netEarningsMajor,
                      grossMinorUnits: 0,
                      netStudioEarningsMinorUnits: 0,
                    },
                    {
                      source: 'StudioLink',
                      bookingsCount: 0,
                      grossMajor: 0,
                      netStudioEarningsMajor: 0,
                      grossMinorUnits: 0,
                      netStudioEarningsMinorUnits: 0,
                    },
                    {
                      source: 'External',
                      bookingsCount: bookings.filter((b) => b.source === 'External').length,
                      grossMajor: 0,
                      netStudioEarningsMajor: 0,
                      grossMinorUnits: 0,
                      netStudioEarningsMinorUnits: 0,
                    },
                  ]
                ).map((attr) => (
                  <article className="attribution-card" key={attr.source}>
                    <span
                      className={`source-badge ${
                        attr.source === 'StudioLink'
                          ? 'studiolink'
                          : attr.source === 'External'
                          ? 'external'
                          : ''
                      }`}
                    >
                      {attr.source === 'StudioLink'
                        ? 'Direct Studio Link'
                        : attr.source === 'External'
                        ? 'External Off-Platform'
                        : 'Lensora Marketplace'}
                    </span>
                    <p style={{ margin: '10px 0 2px', fontSize: '1.25rem', fontWeight: 700 }}>
                      {money(attr.netStudioEarningsMajor)}
                    </p>
                    <small className="muted">
                      {attr.bookingsCount} confirmed booking{attr.bookingsCount === 1 ? '' : 's'} ·
                      Gross {money(attr.grossMajor)}
                    </small>
                  </article>
                ))}
              </div>
            </section>

            {/* Next Upcoming Shoots */}
            <section className="panel">
              <div
                style={{
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center',
                  marginBottom: '12px',
                }}
              >
                <h2 style={{ margin: 0, fontSize: '1.3rem' }}>
                  Next Shoots Requiring Action
                </h2>
                <button
                  type="button"
                  className="text-button"
                  onClick={() => setTab('bookings')}
                >
                  Open full pipeline →
                </button>
              </div>
              {bookings.length === 0 ? (
                <p className="muted">
                  No shoots booked yet. Share your studio booking link or log an external shoot to
                  fill your calendar.
                </p>
              ) : (
                <div style={{ display: 'grid', gap: '12px' }}>
                  {bookings.slice(0, 4).map((b) => (
                    <div
                      key={b.id}
                      style={{
                        display: 'flex',
                        justifyContent: 'space-between',
                        alignItems: 'center',
                        gap: '12px',
                        flexWrap: 'wrap',
                        padding: '12px 14px',
                        borderRadius: '10px',
                        background: '#0e131e',
                        border: '1px solid #263146',
                      }}
                    >
                      <div>
                        <div style={{ display: 'flex', gap: '8px', alignItems: 'center', flexWrap: 'wrap' }}>
                          <strong>
                            {b.clientName} · {b.packageName}
                          </strong>
                          <span className="status-badge">{b.status.replaceAll('_', ' ')}</span>
                          <span
                            className={`source-badge ${
                              b.source === 'StudioLink'
                                ? 'studiolink'
                                : b.source === 'External'
                                ? 'external'
                                : ''
                            }`}
                          >
                            {b.source || 'Marketplace'}
                          </span>
                        </div>
                        <small className="muted">
                          {b.shootDate} · {b.timeSlot} · {b.location.address}
                        </small>
                      </div>
                      <div style={{ display: 'flex', gap: '8px', alignItems: 'center' }}>
                        {next[b.status] && (
                          <button
                            type="button"
                            className="secondary"
                            style={{ padding: '7px 12px', fontSize: '0.82rem' }}
                            disabled={!!busy}
                            onClick={() =>
                              void runAction(b.id, 'Booking stage updated!', () =>
                                a.updateBookingStatus(b.id, next[b.status]!.status)
                              )
                            }
                          >
                            {next[b.status]!.label}
                          </button>
                        )}
                        {a.mode === 'production' &&
                          (b.status === 'confirmed' || b.status === 'in_production') && (
                            <button
                              type="button"
                              className="primary"
                              style={{ padding: '7px 12px', fontSize: '0.82rem' }}
                              onClick={() => {
                                setDeliverBooking(b);
                                setDeliverTitle(`${b.packageName} — ${b.clientName}`);
                                setTab('bookings');
                              }}
                            >
                              Deliver gallery
                            </button>
                          )}
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </section>
          </div>
        )}

        {/* TAB 1: BOOKINGS PIPELINE + EXTERNAL BOOKING + DELIVER GALLERY */}
        {tab === 'bookings' && (
          <div style={{ display: 'grid', gap: '1.25rem' }}>
            {showExternalForm && a.mode === 'production' && (
              <form className="panel studio-form" onSubmit={handleCreateExternalBooking}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                  <div>
                    <p className="eyebrow" style={{ margin: 0 }}>
                      0% PLATFORM COMMISSION
                    </p>
                    <h2>Log External Client Booking</h2>
                  </div>
                  <button
                    type="button"
                    className="secondary"
                    onClick={() => setShowExternalForm(false)}
                  >
                    Close
                  </button>
                </div>
                <div className="form-grid-3">
                  <label>
                    Client full name
                    <input
                      required
                      placeholder="e.g. Chidi & Ada Eze"
                      value={extClientName}
                      onChange={(e) => setExtClientName(e.target.value)}
                    />
                  </label>
                  <label>
                    Client email (optional)
                    <input
                      type="email"
                      placeholder="client@example.com"
                      value={extClientEmail}
                      onChange={(e) => setExtClientEmail(e.target.value)}
                    />
                  </label>
                  <label>
                    Client phone (optional)
                    <input
                      placeholder="+234 803..."
                      value={extClientPhone}
                      onChange={(e) => setExtClientPhone(e.target.value)}
                    />
                  </label>
                </div>

                <div className="form-grid-3">
                  <label>
                    Studio package (or custom below)
                    <select
                      value={extPackageId}
                      onChange={(e) => setExtPackageId(e.target.value)}
                    >
                      <option value="">Custom shoot package</option>
                      {c.packages.map((p) => (
                        <option key={p.id} value={p.id}>
                          {p.name} ({money(p.price)})
                        </option>
                      ))}
                    </select>
                  </label>
                  {!extPackageId && (
                    <>
                      <label>
                        Custom shoot title
                        <input
                          required={!extPackageId}
                          placeholder="e.g. Executive Headshots"
                          value={extCustomName}
                          onChange={(e) => setExtCustomName(e.target.value)}
                        />
                      </label>
                      <label>
                        Total fee (NGN)
                        <input
                          required={!extPackageId}
                          type="number"
                          min={1000}
                          value={extPriceMajor}
                          onChange={(e) => setExtPriceMajor(e.target.value)}
                        />
                      </label>
                    </>
                  )}
                  <label>
                    Deposit already received (NGN)
                    <input
                      type="number"
                      min={0}
                      value={extDepositMajor}
                      onChange={(e) => setExtDepositMajor(e.target.value)}
                    />
                  </label>
                </div>

                <div className="form-grid-3">
                  <label>
                    Shoot date
                    <input
                      required
                      type="date"
                      value={extShootDate}
                      onChange={(e) => setExtShootDate(e.target.value)}
                    />
                  </label>
                  <label>
                    Start time
                    <input
                      required
                      value={extShootTime}
                      onChange={(e) => setExtShootTime(e.target.value)}
                    />
                  </label>
                  <label>
                    Location / Venue
                    <input
                      required
                      placeholder="e.g. Ikoyi, Lagos"
                      value={extLocation}
                      onChange={(e) => setExtLocation(e.target.value)}
                    />
                  </label>
                </div>

                <label>
                  Production notes
                  <textarea
                    rows={2}
                    placeholder="Deliverables, call sheet reminders..."
                    value={extNotes}
                    onChange={(e) => setExtNotes(e.target.value)}
                  />
                </label>

                <div className="button-row" style={{ marginTop: 0 }}>
                  <button type="submit" className="primary" disabled={!!busy}>
                    {busy === 'ext-booking' ? 'Adding to calendar…' : 'Save external booking'}
                  </button>
                </div>
              </form>
            )}

            {deliverBooking && (
              <form className="panel studio-form" onSubmit={handleDeliverGallerySubmit}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                  <div>
                    <p className="eyebrow" style={{ margin: 0 }}>
                      CLIENT PROOFING DELIVERY · {deliverBooking.bookingReference}
                    </p>
                    <h2>Deliver Gallery to {deliverBooking.clientName}</h2>
                  </div>
                  <button
                    type="button"
                    className="secondary"
                    onClick={() => setDeliverBooking(null)}
                  >
                    Cancel
                  </button>
                </div>
                <label>
                  Gallery collection title
                  <input
                    required
                    value={deliverTitle}
                    onChange={(e) => setDeliverTitle(e.target.value)}
                  />
                </label>
                <div className="form-grid">
                  <label>
                    Proof image or video URLs (one URL per line)
                    <textarea
                      rows={4}
                      required
                      placeholder="https://...\nhttps://..."
                      value={deliverUrls}
                      onChange={(e) => setDeliverUrls(e.target.value)}
                    />
                  </label>
                  <label>
                    Or upload proof files directly (multiple allowed)
                    <input
                      type="file"
                      multiple
                      accept="image/jpeg,image/png,image/webp,video/mp4,video/webm"
                      style={{ padding: '8px' }}
                      onChange={(e) => {
                        const files = Array.from(e.target.files || []);
                        for (const f of files) {
                          void handleUploadFile(f, (url) =>
                            setDeliverUrls((prev) => (prev ? `${prev}\n${url}` : url))
                          );
                        }
                      }}
                    />
                  </label>
                </div>
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    checked={deliverMarkCompleted}
                    onChange={(e) => setDeliverMarkCompleted(e.target.checked)}
                  />{' '}
                  Mark booking as Completed &amp; notify client immediately
                </label>
                <div className="button-row" style={{ marginTop: 0 }}>
                  <button type="submit" className="primary" disabled={!!busy}>
                    <Send size={15} />{' '}
                    {busy === `deliver-${deliverBooking.id}`
                      ? 'Publishing gallery…'
                      : 'Publish & deliver gallery'}
                  </button>
                </div>
              </form>
            )}

            <div className="category-row" style={{ margin: 0 }}>
              {[
                ['all', `All (${bookings.length})`],
                ['pending', `Awaiting Deposit (${bookings.filter((b) => b.status === 'pending').length})`],
                [
                  'active',
                  `Active Shoots (${bookings.filter((b) => b.status === 'confirmed' || b.status === 'in_production').length})`,
                ],
                [
                  'completed',
                  `Delivered / Done (${bookings.filter((b) => b.status === 'gallery_delivered' || b.status === 'completed').length})`,
                ],
              ].map(([id, label]) => (
                <button
                  key={id}
                  aria-pressed={pipelineFilter === id}
                  onClick={() => setPipelineFilter(id as PipelineFilter)}
                >
                  {label}
                </button>
              ))}
            </div>

            <div className="booking-list">
              {filteredBookings.map((b) => (
                <article className="panel" key={b.id}>
                  <div
                    style={{
                      display: 'flex',
                      justifyContent: 'space-between',
                      gap: '10px',
                      flexWrap: 'wrap',
                      alignItems: 'center',
                    }}
                  >
                    <div style={{ display: 'flex', gap: '8px', alignItems: 'center', flexWrap: 'wrap' }}>
                      <span className="status-badge">{b.status.replaceAll('_', ' ')}</span>
                      <span
                        className={`source-badge ${
                          b.source === 'StudioLink'
                            ? 'studiolink'
                            : b.source === 'External'
                            ? 'external'
                            : ''
                        }`}
                      >
                        {b.source || 'Marketplace'}
                      </span>
                    </div>
                    <strong style={{ color: '#e9c785' }}>
                      Net {money(b.pricing.studioEarnings ?? Math.round(b.pricing.totalAmount * 0.88))}
                    </strong>
                  </div>
                  <h3>
                    {b.clientName} · {b.packageName}
                  </h3>
                  <p>
                    {b.shootDate} · {b.timeSlot} · {b.location.address}
                  </p>
                  <p>{b.creativeBrief}</p>
                  <p className="muted">
                    {b.bookingReference} · Gross {money(b.pricing.totalAmount)} · Paid{' '}
                    {money(b.pricing.depositPaid)} · Balance due{' '}
                    {money(b.pricing.balanceRemaining)}
                  </p>
                  <div className="button-row">
                    {b.source !== 'External' && (
                      <button
                        className="secondary"
                        onClick={() => {
                          a.setActiveContactId(b.clientId);
                          a.setCurrentView('messages');
                        }}
                      >
                        Message client
                      </button>
                    )}
                    {next[b.status] && (
                      <button
                        className="secondary"
                        disabled={!!busy}
                        onClick={() =>
                          void runAction(b.id, 'Booking status updated!', () =>
                            a.updateBookingStatus(b.id, next[b.status]!.status)
                          )
                        }
                      >
                        {busy === b.id ? 'Saving…' : next[b.status]!.label}
                      </button>
                    )}
                    {a.mode === 'production' &&
                      b.status !== 'pending' &&
                      b.status !== 'cancelled' &&
                      !b.gallery && (
                        <button
                          className="primary"
                          onClick={() => {
                            setDeliverBooking(b);
                            setDeliverTitle(`${b.packageName} — ${b.clientName}`);
                          }}
                        >
                          Deliver proofing gallery
                        </button>
                      )}
                    {b.gallery && (
                      <button
                        className="secondary"
                        onClick={() => a.openGallery(b.id)}
                      >
                        Preview delivered gallery
                      </button>
                    )}
                  </div>
                </article>
              ))}
            </div>
            {!filteredBookings.length && (
              <div className="empty-state">
                <h3>No shoots in this pipeline stage</h3>
                <p>
                  Share your studio link or click &ldquo;Log external shoot&rdquo; to track client
                  sessions here.
                </p>
              </div>
            )}
          </div>
        )}

        {/* TAB 2: CLIENTS CRM */}
        {tab === 'clients' && (
          <div style={{ display: 'grid', gap: '16px' }}>
            {clientsList.length === 0 ? (
              <div className="empty-state">
                <h3>No studio clients yet</h3>
                <p>Booked marketplace clients and external off-platform clients appear here.</p>
              </div>
            ) : (
              <div className="table-wrap">
                <table className="cockpit-table">
                  <thead>
                    <tr>
                      <th>Client</th>
                      <th>Channel</th>
                      <th>Shoots</th>
                      <th>Last Shoot</th>
                      <th>Total Value</th>
                      <th>Action</th>
                    </tr>
                  </thead>
                  <tbody>
                    {clientsList.map((cl) => (
                      <tr key={cl.key}>
                        <td>
                          <strong>{cl.name}</strong>
                          <div className="muted" style={{ fontSize: '0.78rem' }}>
                            {cl.email} {cl.phone !== '—' ? `· ${cl.phone}` : ''}
                          </div>
                        </td>
                        <td>
                          <span
                            className={`source-badge ${
                              cl.source === 'StudioLink'
                                ? 'studiolink'
                                : cl.source === 'External'
                                ? 'external'
                                : ''
                            }`}
                          >
                            {cl.source}
                          </span>
                        </td>
                        <td>{cl.shoots}</td>
                        <td>{cl.lastShootDate}</td>
                        <td>
                          <strong>{money(cl.totalSpent)}</strong>
                        </td>
                        <td>
                          {!cl.isExternal ? (
                            <button
                              type="button"
                              className="secondary"
                              style={{ padding: '6px 12px', fontSize: '0.8rem' }}
                              onClick={() => {
                                a.setActiveContactId(cl.clientId);
                                a.setCurrentView('messages');
                              }}
                            >
                              Message
                            </button>
                          ) : (
                            <span className="muted" style={{ fontSize: '0.8rem' }}>
                              Direct client
                            </span>
                          )}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        )}

        {/* TAB 3: EARNINGS & PAYOUT LEDGER */}
        {tab === 'earnings' && (
          <div style={{ display: 'grid', gap: '18px' }}>
            <div className="kpi-grid">
              <article className="kpi-card accent">
                <span className="kpi-label">Net Studio Payable</span>
                <strong className="kpi-value">{money(netEarningsMajor)}</strong>
                <span className="kpi-sub">Gross {money(grossMajor)}</span>
              </article>
              <article className="kpi-card">
                <span className="kpi-label">Collected in Escrow</span>
                <strong className="kpi-value">{money(collectedMajor)}</strong>
                <span className="kpi-sub">Deposits &amp; balance payments</span>
              </article>
              <article className="kpi-card">
                <span className="kpi-label">Client Balances Due</span>
                <strong className="kpi-value">{money(pendingBalanceMajor)}</strong>
                <span className="kpi-sub">Due upon shoot completion</span>
              </article>
              <article className="kpi-card">
                <span className="kpi-label">Platform Commission</span>
                <strong className="kpi-value">{money(commissionMinorPaid)}</strong>
                <span className="kpi-sub">
                  Current rate: {earnings?.currentCommissionRatePercent ?? 12}%
                </span>
              </article>
            </div>

            <div className="panel" style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: '12px' }}>
              <div>
                <strong>
                  Keep up to 95% of your bookings on Pro (8%) or Enterprise (5%)
                </strong>
                <p className="muted" style={{ margin: '4px 0 0' }}>
                  Current tier: {earnings?.currentPlanName || a.mySubscription?.planName || 'Starter Studio'}.
                  External bookings recorded here incur 0% marketplace commission.
                </p>
              </div>
              <button type="button" className="secondary" onClick={() => setTab('billing')}>
                Upgrade plan
              </button>
            </div>

            {earnings?.transactions && earnings.transactions.length > 0 ? (
              <div className="table-wrap">
                <table className="cockpit-table">
                  <thead>
                    <tr>
                      <th>Transaction Ref</th>
                      <th>Booking</th>
                      <th>Client</th>
                      <th>Purpose</th>
                      <th>Status</th>
                      <th>Amount</th>
                    </tr>
                  </thead>
                  <tbody>
                    {earnings.transactions.map((tx) => (
                      <tr key={tx.id}>
                        <td>
                          <code>{tx.reference}</code>
                        </td>
                        <td>
                          <strong>{tx.bookingReference}</strong>
                          <div className="muted" style={{ fontSize: '0.78rem' }}>
                            {tx.packageName}
                          </div>
                        </td>
                        <td>{tx.clientName}</td>
                        <td>{tx.purpose}</td>
                        <td>
                          <span className="status-badge">{tx.status}</span>
                        </td>
                        <td>
                          <strong>{money(tx.amountMajor)}</strong>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            ) : (
              <div className="empty-state">
                <h3>No settled gateway transactions yet</h3>
                <p>
                  Paystack deposits and remaining balance settlements appear in this ledger
                  automatically.
                </p>
              </div>
            )}
          </div>
        )}

        {/* TAB 4: STUDIO PROFILE */}
        {tab === 'profile' && (
          <div style={{ display: 'grid', gap: '1.5rem' }}>
            <form className="panel studio-form" onSubmit={saveProfile}>
              <div>
                <h2>Edit Studio Profile</h2>
                <p className="muted" style={{ margin: '4px 0 0' }}>
                  Customize how clients discover and book your studio across the marketplace.
                </p>
              </div>

              {a.mode === 'demo' && (
                <p className="notice" style={{ margin: 0 }}>
                  In Demo Mode only booking availability persists. Switch to Production API
                  to edit all studio profile fields.
                </p>
              )}

              <div className="form-grid">
                <label>
                  Studio / Brand name
                  <input
                    required
                    value={studioName}
                    disabled={a.mode === 'demo'}
                    onChange={(e) => setStudioName(e.target.value)}
                  />
                </label>
                <label>
                  Primary category
                  <select
                    value={category}
                    disabled={a.mode === 'demo'}
                    onChange={(e) => setCategory(e.target.value)}
                  >
                    {CATEGORIES.map((cat) => (
                      <option key={cat} value={cat}>
                        {cat}
                      </option>
                    ))}
                  </select>
                </label>
              </div>

              <label>
                Tagline (short headline shown on search cards)
                <input
                  value={tagline}
                  disabled={a.mode === 'demo'}
                  placeholder="e.g. Editorial & wedding photography capturing unforgettable stories."
                  onChange={(e) => setTagline(e.target.value)}
                />
              </label>

              <label>
                Studio bio &amp; creative philosophy
                <textarea
                  rows={4}
                  value={bio}
                  disabled={a.mode === 'demo'}
                  placeholder="Describe your experience, style, and what clients can expect..."
                  onChange={(e) => setBio(e.target.value)}
                />
              </label>

              <hr className="section-divider" />

              <div className="form-grid-3">
                <label>
                  City
                  <input
                    required
                    value={city}
                    disabled={a.mode === 'demo'}
                    onChange={(e) => setCity(e.target.value)}
                  />
                </label>
                <label>
                  State / Region
                  <input
                    required
                    value={stateName}
                    disabled={a.mode === 'demo'}
                    onChange={(e) => setStateName(e.target.value)}
                  />
                </label>
                <label>
                  Country
                  <input
                    required
                    value={country}
                    disabled={a.mode === 'demo'}
                    onChange={(e) => setCountry(e.target.value)}
                  />
                </label>
              </div>

              <label>
                Studio / Business address
                <input
                  value={address}
                  disabled={a.mode === 'demo'}
                  placeholder="Street address, area"
                  onChange={(e) => setAddress(e.target.value)}
                />
              </label>

              <div className="form-grid">
                <label>
                  Contact phone (shared only after booking deposit confirmation)
                  <input
                    value={contactPhone}
                    disabled={a.mode === 'demo'}
                    placeholder="+234 802 987 6543"
                    onChange={(e) => setContactPhone(e.target.value)}
                  />
                </label>
                <label>
                  Instagram handle
                  <input
                    value={instagramHandle}
                    disabled={a.mode === 'demo'}
                    placeholder="@adevisuals"
                    onChange={(e) => setInstagramHandle(e.target.value)}
                  />
                </label>
              </div>

              <hr className="section-divider" />

              <div className="form-grid">
                <div className="media-preview-row">
                  <img
                    className="media-preview-avatar"
                    src={profileImageUrl || c.avatar}
                    alt="Studio avatar preview"
                  />
                  <label>
                    Profile avatar URL
                    <input
                      value={profileImageUrl}
                      disabled={a.mode === 'demo'}
                      placeholder="https://..."
                      onChange={(e) => setProfileImageUrl(e.target.value)}
                    />
                    {a.mode === 'production' && (
                      <input
                        type="file"
                        accept="image/jpeg,image/png,image/webp"
                        style={{ marginTop: '6px', padding: '6px' }}
                        onChange={(e) =>
                          void handleUploadFile(e.target.files?.[0], (url) =>
                            setProfileImageUrl(url)
                          )
                        }
                      />
                    )}
                  </label>
                </div>
                <div className="media-preview-row">
                  <img
                    className="media-preview-thumb"
                    src={coverImageUrl || c.coverImage}
                    alt="Studio cover preview"
                  />
                  <label>
                    Cover portfolio banner URL
                    <input
                      value={coverImageUrl}
                      disabled={a.mode === 'demo'}
                      placeholder="https://..."
                      onChange={(e) => setCoverImageUrl(e.target.value)}
                    />
                    {a.mode === 'production' && (
                      <input
                        type="file"
                        accept="image/jpeg,image/png,image/webp"
                        style={{ marginTop: '6px', padding: '6px' }}
                        onChange={(e) =>
                          void handleUploadFile(e.target.files?.[0], (url) =>
                            setCoverImageUrl(url)
                          )
                        }
                      />
                    )}
                  </label>
                </div>
              </div>

              <label className="checkbox-label">
                <input
                  type="checkbox"
                  checked={acceptsBookings}
                  onChange={(e) => setAcceptsBookings(e.target.checked)}
                />{' '}
                Accepting new bookings on marketplace
              </label>

              <div className="button-row" style={{ marginTop: 0 }}>
                <button type="submit" className="primary" disabled={!!busy}>
                  {busy === 'profile' ? 'Saving studio profile…' : 'Save studio profile'}
                </button>
              </div>
            </form>

            {a.mode === 'production' && a.authUser && (
              <form className="panel studio-form" onSubmit={saveAccountProfile}>
                <h2>Personal Account Details</h2>
                <div className="form-grid-3">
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
                  <label>
                    Phone number
                    <input
                      value={userPhone}
                      onChange={(e) => setUserPhone(e.target.value)}
                    />
                  </label>
                </div>
                <div className="button-row" style={{ marginTop: 0 }}>
                  <button type="submit" className="secondary" disabled={!!busy}>
                    {busy === 'account' ? 'Updating account…' : 'Update personal details'}
                  </button>
                </div>
              </form>
            )}
          </div>
        )}

        {/* TAB 5: PORTFOLIO GALLERY & VIDEOS */}
        {tab === 'portfolio' && (
          <div style={{ display: 'grid', gap: '1.5rem' }}>
            {a.mode === 'demo' ? (
              <p className="notice">
                Switch to Production API in Demo controls to upload your own photography
                and video showcase pieces.
              </p>
            ) : (
              <form className="panel studio-form" onSubmit={handleAddPortfolioItem}>
                <div>
                  <h2>Showcase Photo or Video Reel</h2>
                  <p className="muted" style={{ margin: '4px 0 0' }}>
                    Upload a photo/video file (up to 100 MB) or paste an image, MP4,
                    YouTube, or Vimeo link to display on your public profile.
                  </p>
                </div>

                <div className="form-grid-3">
                  <label>
                    Work title
                    <input
                      required
                      placeholder="e.g. Ikoyi Garden Wedding Film"
                      value={pfTitle}
                      onChange={(e) => setPfTitle(e.target.value)}
                    />
                  </label>
                  <label>
                    Media type
                    <select
                      value={pfType}
                      onChange={(e) => setPfType(e.target.value as 'image' | 'video')}
                    >
                      <option value="image">Photo</option>
                      <option value="video">Video / Film Reel</option>
                    </select>
                  </label>
                  <label>
                    Category
                    <select
                      value={pfCategory}
                      onChange={(e) => setPfCategory(e.target.value)}
                    >
                      {CATEGORIES.map((cat) => (
                        <option key={cat} value={cat}>
                          {cat}
                        </option>
                      ))}
                    </select>
                  </label>
                </div>

                <div className="form-grid">
                  <label>
                    {pfType === 'video' ? 'Video URL (MP4, YouTube, or Vimeo)' : 'Photo URL'}
                    <input
                      required
                      placeholder={
                        pfType === 'video'
                          ? 'https://...mp4 or https://youtu.be/...'
                          : 'https://...'
                      }
                      value={pfMediaUrl}
                      onChange={(e) => setPfMediaUrl(e.target.value)}
                    />
                  </label>
                  <label>
                    Upload {pfType === 'video' ? 'video or photo' : 'photo'} from device
                    <input
                      type="file"
                      accept="image/jpeg,image/png,image/webp,video/mp4,video/webm,video/quicktime"
                      style={{ padding: '7px' }}
                      onChange={(e) =>
                        void handleUploadFile(e.target.files?.[0], (url, detectedType) => {
                          setPfMediaUrl(url);
                          setPfType(detectedType);
                        })
                      }
                    />
                  </label>
                </div>

                {pfType === 'video' && (
                  <div className="form-grid">
                    <label>
                      Video cover thumbnail URL (optional)
                      <input
                        placeholder="https://... (poster frame shown in portfolio grid)"
                        value={pfThumbUrl}
                        onChange={(e) => setPfThumbUrl(e.target.value)}
                      />
                    </label>
                    <label>
                      Upload cover thumbnail image
                      <input
                        type="file"
                        accept="image/jpeg,image/png,image/webp"
                        style={{ padding: '7px' }}
                        onChange={(e) =>
                          void handleUploadFile(e.target.files?.[0], (url) =>
                            setPfThumbUrl(url)
                          )
                        }
                      />
                    </label>
                  </div>
                )}

                <div className="form-grid-3">
                  <label>
                    Client / Project name (optional)
                    <input
                      placeholder="e.g. Amara & Tunde"
                      value={pfClientName}
                      onChange={(e) => setPfClientName(e.target.value)}
                    />
                  </label>
                  <label>
                    Year
                    <input value={pfYear} onChange={(e) => setPfYear(e.target.value)} />
                  </label>
                  <label>
                    Frame aspect
                    <select
                      value={pfAspect}
                      onChange={(e) =>
                        setPfAspect(e.target.value as 'landscape' | 'portrait' | 'square')
                      }
                    >
                      <option value="landscape">Landscape</option>
                      <option value="portrait">Portrait</option>
                      <option value="square">Square</option>
                    </select>
                  </label>
                </div>

                <div className="button-row" style={{ marginTop: 0 }}>
                  <button type="submit" className="primary" disabled={!!busy}>
                    {busy === 'portfolio-add'
                      ? 'Publishing to portfolio…'
                      : busy === 'upload'
                      ? 'Uploading file…'
                      : `Add ${pfType === 'video' ? 'video' : 'photo'} to portfolio`}
                  </button>
                </div>
              </form>
            )}

            <section>
              <h2>Published Portfolio ({c.portfolio.length})</h2>
              <div className="portfolio-grid">
                {c.portfolio.map((item) => (
                  <article
                    key={item.id}
                    className="panel"
                    style={{ padding: '12px', display: 'flex', flexDirection: 'column', gap: '10px' }}
                  >
                    <button
                      type="button"
                      onClick={() => a.openLightbox(item)}
                      aria-label={`Preview ${item.title}`}
                      style={{ width: '100%' }}
                    >
                      <img loading="lazy" src={item.thumbnailUrl} alt={item.title} />
                      <span>{item.type === 'video' ? '▶ Play video' : 'View photo'}</span>
                    </button>
                    <div
                      style={{
                        display: 'flex',
                        justifyContent: 'space-between',
                        alignItems: 'center',
                        gap: '8px',
                      }}
                    >
                      <div style={{ minWidth: 0 }}>
                        <strong style={{ display: 'block', fontSize: '0.95rem' }}>
                          {item.title}
                        </strong>
                        <small className="muted">
                          {item.category} · {item.year}
                        </small>
                      </div>
                      {a.mode === 'production' && !item.id.endsWith('-cover') && (
                        <button
                          type="button"
                          className="secondary"
                          style={{ padding: '6px 10px', fontSize: '0.8rem' }}
                          disabled={!!busy}
                          onClick={() =>
                            void runAction(`del-pf-${item.id}`, 'Portfolio item removed.', () =>
                              a.deletePortfolioItem(c.id, item.id)
                            )
                          }
                        >
                          Remove
                        </button>
                      )}
                    </div>
                  </article>
                ))}
              </div>
            </section>
          </div>
        )}

        {/* TAB 6: SERVICES & RATES */}
        {tab === 'services' && (
          <div style={{ display: 'grid', gap: '1.5rem' }}>
            {a.mode === 'demo' ? (
              <p className="notice">
                Switch to Production API in Demo controls to add, edit, and price your
                own service packages and add-ons.
              </p>
            ) : (
              <form className="panel studio-form" onSubmit={handleCreatePackage}>
                <h2>Add Service Package &amp; Set Rate</h2>
                <div className="form-grid">
                  <label>
                    Package name
                    <input
                      required
                      placeholder="e.g. Signature Editorial Shoot"
                      value={newPkgName}
                      onChange={(e) => setNewPkgName(e.target.value)}
                    />
                  </label>
                  <label>
                    Rate (NGN)
                    <input
                      required
                      type="number"
                      min={1000}
                      step={500}
                      value={newPkgPrice}
                      onChange={(e) => setNewPkgPrice(e.target.value)}
                    />
                  </label>
                </div>

                <label>
                  Short tagline
                  <input
                    required
                    placeholder="What makes this package ideal for clients?"
                    value={newPkgTagline}
                    onChange={(e) => setNewPkgTagline(e.target.value)}
                  />
                </label>

                <div className="form-grid">
                  <label>
                    Coverage duration (hours)
                    <input
                      required
                      type="number"
                      min={1}
                      max={48}
                      value={newPkgHours}
                      onChange={(e) => setNewPkgHours(e.target.value)}
                    />
                  </label>
                  <label>
                    Delivery turnaround (days)
                    <input
                      required
                      type="number"
                      min={1}
                      max={90}
                      value={newPkgTurnaround}
                      onChange={(e) => setNewPkgTurnaround(e.target.value)}
                    />
                  </label>
                </div>

                <label>
                  Deliverables (one per line)
                  <textarea
                    rows={3}
                    value={newPkgDeliverables}
                    onChange={(e) => setNewPkgDeliverables(e.target.value)}
                  />
                </label>

                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    checked={newPkgPopular}
                    onChange={(e) => setNewPkgPopular(e.target.checked)}
                  />{' '}
                  Highlight as &ldquo;Most Popular&rdquo; package
                </label>

                <div className="button-row" style={{ marginTop: '1rem' }}>
                  <button type="submit" className="primary" disabled={!!busy}>
                    {busy === 'new-pkg' ? 'Creating package…' : 'Publish service package'}
                  </button>
                </div>
              </form>
            )}

            <section>
              <h2>Your Active Packages ({c.packages.length})</h2>
              {!c.packages.length && (
                <div className="empty-state">
                  <h3>No service packages yet</h3>
                  <p>Add your first service package and rate above so clients can book you.</p>
                </div>
              )}

              <div className="booking-list">
                {c.packages.map((p) => (
                  <article className="panel" key={p.id}>
                    {editingPkgId === p.id ? (
                      <form className="studio-form" onSubmit={handleUpdatePackage}>
                        <h3>Edit {p.name}</h3>
                        <div className="form-grid">
                          <label>
                            Package name
                            <input
                              required
                              value={editPkgName}
                              onChange={(e) => setEditPkgName(e.target.value)}
                            />
                          </label>
                          <label>
                            Rate (NGN)
                            <input
                              required
                              type="number"
                              min={1000}
                              step={500}
                              value={editPkgPrice}
                              onChange={(e) => setEditPkgPrice(e.target.value)}
                            />
                          </label>
                        </div>
                        <label>
                          Tagline
                          <input
                            required
                            value={editPkgTagline}
                            onChange={(e) => setEditPkgTagline(e.target.value)}
                          />
                        </label>
                        <div className="form-grid">
                          <label>
                            Duration (hours)
                            <input
                              required
                              type="number"
                              min={1}
                              value={editPkgHours}
                              onChange={(e) => setEditPkgHours(e.target.value)}
                            />
                          </label>
                          <label>
                            Turnaround (days)
                            <input
                              required
                              type="number"
                              min={1}
                              value={editPkgTurnaround}
                              onChange={(e) => setEditPkgTurnaround(e.target.value)}
                            />
                          </label>
                        </div>
                        <label>
                          Deliverables (one per line)
                          <textarea
                            rows={3}
                            value={editPkgDeliverables}
                            onChange={(e) => setEditPkgDeliverables(e.target.value)}
                          />
                        </label>
                        <label className="checkbox-label">
                          <input
                            type="checkbox"
                            checked={editPkgPopular}
                            onChange={(e) => setEditPkgPopular(e.target.checked)}
                          />{' '}
                          Most Popular badge
                        </label>
                        <div className="button-row" style={{ marginTop: '1rem' }}>
                          <button type="submit" className="primary" disabled={!!busy}>
                            Save changes
                          </button>
                          <button
                            type="button"
                            className="secondary"
                            onClick={() => setEditingPkgId(null)}
                          >
                            Cancel
                          </button>
                        </div>
                      </form>
                    ) : (
                      <>
                        <div
                          style={{
                            display: 'flex',
                            justifyContent: 'space-between',
                            alignItems: 'baseline',
                            gap: '1rem',
                            flexWrap: 'wrap',
                          }}
                        >
                          <div>
                            <h3>
                              {p.name} {p.popular && <span className="status-badge">Popular</span>}
                            </h3>
                            <p className="muted">{p.tagline}</p>
                          </div>
                          <strong>{money(p.price)}</strong>
                        </div>
                        <p>
                          {p.durationHours} hours · {p.turnaroundDays}-day delivery
                        </p>
                        <ul>
                          {p.deliverables.map((d, idx) => (
                            <li key={idx}>{d}</li>
                          ))}
                        </ul>

                        {p.addOns.length > 0 && (
                          <div style={{ marginTop: '0.75rem' }}>
                            <strong>Optional Add-ons:</strong>
                            <ul>
                              {p.addOns.map((ao) => (
                                <li key={ao.id}>
                                  {ao.name} (+{money(ao.price)}){' '}
                                  {a.mode === 'production' && (
                                    <button
                                      type="button"
                                      className="secondary"
                                      style={{ marginLeft: '0.5rem', padding: '0.15rem 0.5rem' }}
                                      onClick={() =>
                                        void runAction(
                                          `del-ao-${ao.id}`,
                                          'Add-on removed.',
                                          () => a.deletePackageAddOn(p.id, ao.id)
                                        )
                                      }
                                    >
                                      Remove
                                    </button>
                                  )}
                                </li>
                              ))}
                            </ul>
                          </div>
                        )}

                        {a.mode === 'production' && (
                          <>
                            <div className="button-row" style={{ marginTop: '0.75rem' }}>
                              <button
                                type="button"
                                className="secondary"
                                onClick={() => startEditingPackage(p)}
                              >
                                Edit rate &amp; details
                              </button>
                              <button
                                type="button"
                                className="secondary"
                                onClick={() =>
                                  setAddOnTargetPkgId(
                                    addOnTargetPkgId === p.id ? null : p.id
                                  )
                                }
                              >
                                + Add extra / add-on
                              </button>
                              <button
                                type="button"
                                className="secondary"
                                disabled={!!busy}
                                onClick={() =>
                                  void runAction(`del-${p.id}`, 'Package removed.', () =>
                                    a.deleteStudioPackage(p.id)
                                  )
                                }
                              >
                                Delete package
                              </button>
                            </div>

                            {addOnTargetPkgId === p.id && (
                              <form
                                className="studio-form"
                                onSubmit={(e) => void handleAddAddOn(e, p.id)}
                                style={{
                                  marginTop: '1rem',
                                  paddingTop: '1rem',
                                  borderTop: '1px solid rgba(255,255,255,0.1)',
                                }}
                              >
                                <h4>New Add-on for {p.name}</h4>
                                <div className="form-grid">
                                  <label>
                                    Add-on name
                                    <input
                                      required
                                      placeholder="e.g. Drone Aerial Coverage"
                                      value={addOnName}
                                      onChange={(e) => setAddOnName(e.target.value)}
                                    />
                                  </label>
                                  <label>
                                    Rate (NGN)
                                    <input
                                      required
                                      type="number"
                                      min={500}
                                      value={addOnPrice}
                                      onChange={(e) => setAddOnPrice(e.target.value)}
                                    />
                                  </label>
                                </div>
                                <label>
                                  Description
                                  <input
                                    required
                                    placeholder="What does this add-on include?"
                                    value={addOnDesc}
                                    onChange={(e) => setAddOnDesc(e.target.value)}
                                  />
                                </label>
                                <div className="button-row" style={{ marginTop: '0.5rem' }}>
                                  <button type="submit" className="primary" disabled={!!busy}>
                                    Save add-on
                                  </button>
                                </div>
                              </form>
                            )}
                          </>
                        )}
                      </>
                    )}
                  </article>
                ))}
              </div>
            </section>
          </div>
        )}

        {/* TAB 7: AVAILABILITY */}
        {tab === 'availability' && (
          <div className="panel studio-form">
            <div>
              <h2>Weekly Working Days &amp; Blackout Dates</h2>
              <p className="muted" style={{ margin: '4px 0 0' }}>
                Select the days your studio accepts bookings and block out unavailable dates.
              </p>
            </div>

            <div className="category-row" style={{ margin: 0 }}>
              {WEEKDAYS.map((w) => (
                <button
                  key={w.day}
                  type="button"
                  aria-pressed={workingDays.includes(w.day)}
                  onClick={() => toggleDay(w.day)}
                >
                  {w.label}
                </button>
              ))}
            </div>

            <div className="form-grid" style={{ alignItems: 'end' }}>
              <label>
                Add blackout date
                <input
                  type="date"
                  value={newBlackoutDate}
                  onChange={(e) => setNewBlackoutDate(e.target.value)}
                />
              </label>
              <button
                type="button"
                className="secondary"
                style={{ justifySelf: 'start' }}
                onClick={addBlackout}
              >
                Block date
              </button>
            </div>

            {blackoutDates.length > 0 && (
              <div style={{ marginBottom: '1rem' }}>
                <strong>Blocked dates:</strong>
                <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap', marginTop: '0.5rem' }}>
                  {blackoutDates.map((d) => (
                    <button
                      key={d}
                      type="button"
                      className="secondary"
                      onClick={() =>
                        setBlackoutDates((prev) => prev.filter((item) => item !== d))
                      }
                    >
                      {d} ×
                    </button>
                  ))}
                </div>
              </div>
            )}

            <button
              type="button"
              className="primary"
              disabled={!!busy || a.mode === 'demo'}
              onClick={() => void saveSchedule()}
            >
              {busy === 'schedule' ? 'Saving schedule…' : 'Save availability schedule'}
            </button>
          </div>
        )}

        {/* TAB 8: SUBSCRIPTION PLAN & COMMISSION */}
        {tab === 'billing' && (
          <div style={{ display: 'grid', gap: '1.5rem' }}>
            {a.mySubscription && (
              <div className="panel">
                <p className="eyebrow">ACTIVE STUDIO PLAN</p>
                <h2>
                  {a.mySubscription.planName}{' '}
                  <span className="status-badge">{a.mySubscription.status}</span>
                </h2>
                <p>
                  Marketplace commission: <strong>{a.mySubscription.commissionRatePercent}%</strong> ·
                  Up to {a.mySubscription.maxPackages} packages · {a.mySubscription.maxGalleryStorageGb} GB storage
                </p>
                {a.mySubscription.cancelAtPeriodEnd && (
                  <p className="notice">
                    Cancellation scheduled at end of billing period (
                    {a.mySubscription.currentPeriodEndUtc.slice(0, 10)}).
                  </p>
                )}
                {a.mySubscription.planCode !== 'starter' &&
                  !a.mySubscription.cancelAtPeriodEnd && (
                    <button
                      type="button"
                      className="secondary"
                      disabled={!!busy}
                      onClick={() =>
                        void runAction('cancel-sub', 'Subscription scheduled to cancel.', () =>
                          a.cancelStudioSubscription(false)
                        )
                      }
                    >
                      Cancel at period end
                    </button>
                  )}
              </div>
            )}

            <div className="package-grid">
              {a.subscriptionPlans.map((plan) => {
                const isCurrent = a.mySubscription?.planCode === plan.code;
                return (
                  <article className="panel" key={plan.id}>
                    <h3>{plan.name}</h3>
                    <p className="muted">{plan.description}</p>
                    <p>
                      <strong>
                        {plan.monthlyPriceMajor === 0
                          ? 'Free'
                          : `${money(plan.monthlyPriceMajor)} / mo`}
                      </strong>
                    </p>
                    <ul>
                      <li>{plan.commissionRatePercent}% marketplace commission</li>
                      <li>Up to {plan.maxPackages} packages</li>
                      <li>{plan.maxTeamMembers} team seats</li>
                      <li>{plan.maxGalleryStorageGb} GB gallery storage</li>
                    </ul>
                    <div className="button-row" style={{ marginTop: '0.75rem' }}>
                      <button
                        type="button"
                        className={isCurrent ? 'secondary' : 'primary'}
                        disabled={!!busy || isCurrent}
                        onClick={() =>
                          void runAction(`sub-${plan.code}`, `Switched to ${plan.name}!`, () =>
                            a.subscribeStudioPlan(plan.code, 'Monthly')
                          )
                        }
                      >
                        {isCurrent ? 'Current plan' : `Select ${plan.name}`}
                      </button>
                    </div>
                  </article>
                );
              })}
            </div>
          </div>
        )}
    </div>
  );
}
