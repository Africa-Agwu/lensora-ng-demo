export type StudioTab =
  | 'overview'
  | 'bookings'
  | 'clients'
  | 'earnings'
  | 'portfolio'
  | 'services'
  | 'availability'
  | 'profile'
  | 'billing';

export interface ParsedRoute {
  currentView: string;
  studioTab: StudioTab;
  studioSlug: string | null;
  galleryBookingId: string | null;
  contactId: string | null;
}

const VALID_STUDIO_TABS: StudioTab[] = [
  'overview',
  'bookings',
  'clients',
  'earnings',
  'portfolio',
  'services',
  'availability',
  'profile',
  'billing',
];

const STUDIO_TAB_TITLES: Record<StudioTab, string> = {
  overview: 'Studio Overview',
  bookings: 'Bookings Pipeline',
  clients: 'Clients CRM',
  earnings: 'Earnings & Ledger',
  portfolio: 'Portfolio & Reels',
  services: 'Services & Rates',
  availability: 'Availability',
  profile: 'Studio Profile',
  billing: 'Plan & Commission',
};

export function parsePathname(pathname: string): ParsedRoute {
  const clean = pathname.replace(/\/+$/, '') || '/';
  const lower = clean.toLowerCase();

  if (lower === '/dashboard' || lower === '/creative-dashboard') {
    return {
      currentView: 'creative-dashboard',
      studioTab: 'overview',
      studioSlug: null,
      galleryBookingId: null,
      contactId: null,
    };
  }

  const dashMatch = clean.match(/^\/dashboard\/([^/]+)$/i);
  if (dashMatch) {
    const rawTab = dashMatch[1].toLowerCase() as StudioTab;
    return {
      currentView: 'creative-dashboard',
      studioTab: VALID_STUDIO_TABS.includes(rawTab) ? rawTab : 'overview',
      studioSlug: null,
      galleryBookingId: null,
      contactId: null,
    };
  }

  if (lower === '/bookings' || lower === '/client-dashboard') {
    return {
      currentView: 'client-dashboard',
      studioTab: 'overview',
      studioSlug: null,
      galleryBookingId: null,
      contactId: null,
    };
  }

  const galMatch = clean.match(/^\/galleries\/([^/]+)$/i);
  if (galMatch) {
    return {
      currentView: 'client-gallery',
      studioTab: 'overview',
      studioSlug: null,
      galleryBookingId: decodeURIComponent(galMatch[1]),
      contactId: null,
    };
  }

  if (lower === '/messages') {
    return {
      currentView: 'messages',
      studioTab: 'overview',
      studioSlug: null,
      galleryBookingId: null,
      contactId: null,
    };
  }

  const msgMatch = clean.match(/^\/messages\/([^/]+)$/i);
  if (msgMatch) {
    return {
      currentView: 'messages',
      studioTab: 'overview',
      studioSlug: null,
      galleryBookingId: null,
      contactId: decodeURIComponent(msgMatch[1]),
    };
  }

  if (lower === '/notifications') {
    return {
      currentView: 'notifications',
      studioTab: 'overview',
      studioSlug: null,
      galleryBookingId: null,
      contactId: null,
    };
  }

  if (lower === '/how-it-works') {
    return {
      currentView: 'how-it-works',
      studioTab: 'overview',
      studioSlug: null,
      galleryBookingId: null,
      contactId: null,
    };
  }

  const studioMatch = clean.match(/^\/studio\/([^/]+)$/i);
  if (studioMatch) {
    return {
      currentView: 'explore',
      studioTab: 'overview',
      studioSlug: decodeURIComponent(studioMatch[1]).toLowerCase(),
      galleryBookingId: null,
      contactId: null,
    };
  }

  if (lower === '/explore') {
    return {
      currentView: 'explore',
      studioTab: 'overview',
      studioSlug: null,
      galleryBookingId: null,
      contactId: null,
    };
  }

  return {
    currentView: 'explore',
    studioTab: 'overview',
    studioSlug: null,
    galleryBookingId: null,
    contactId: null,
  };
}

export function buildPath(params: {
  currentView: string;
  studioTab?: StudioTab;
  studioSlug?: string | null;
  galleryBookingId?: string | null;
  contactId?: string | null;
  useExplicitExplorePath?: boolean;
}): string {
  if (params.studioSlug) {
    return `/studio/${encodeURIComponent(params.studioSlug)}`;
  }

  switch (params.currentView) {
    case 'creative-dashboard':
      return params.studioTab && params.studioTab !== 'overview'
        ? `/dashboard/${params.studioTab}`
        : '/dashboard';
    case 'client-dashboard':
      return '/bookings';
    case 'client-gallery':
      return params.galleryBookingId
        ? `/galleries/${encodeURIComponent(params.galleryBookingId)}`
        : '/bookings';
    case 'messages':
      return params.contactId
        ? `/messages/${encodeURIComponent(params.contactId)}`
        : '/messages';
    case 'notifications':
      return '/notifications';
    case 'how-it-works':
      return '/how-it-works';
    case 'explore':
    default:
      return params.useExplicitExplorePath ? '/explore' : '/';
  }
}

export function getDocumentTitle(params: {
  currentView: string;
  studioTab: StudioTab;
  studioName?: string | null;
}): string {
  if (params.studioName) {
    return `${params.studioName} — Lensora`;
  }
  switch (params.currentView) {
    case 'creative-dashboard':
      return `${STUDIO_TAB_TITLES[params.studioTab]} — Lensora Studio`;
    case 'client-dashboard':
      return 'My Bookings — Lensora';
    case 'client-gallery':
      return 'Proofing Gallery — Lensora';
    case 'messages':
      return 'Messages — Lensora';
    case 'notifications':
      return 'Notifications — Lensora';
    case 'how-it-works':
      return 'How It Works — Lensora';
    default:
      return 'Lensora — Find your creative in Nigeria';
  }
}

export function syncHistoryUrl(path: string, title: string, replace = false) {
  document.title = title;
  const current = window.location.pathname + window.location.search;
  if (current === path) return;
  if (replace) {
    window.history.replaceState(null, title, path);
  } else {
    window.history.pushState(null, title, path);
  }
}
