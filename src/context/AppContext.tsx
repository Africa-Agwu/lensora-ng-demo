import React, { createContext, useContext, useEffect, useRef, useState } from 'react';
import * as signalR from '@microsoft/signalr';
import {
  buildPath,
  getDocumentTitle,
  parsePathname,
  syncHistoryUrl,
  type StudioTab,
} from '../lib/router';
import {
  apiClient,
  type AuthUserDto,
  type BackendGalleryDto,
  type BackendMessageDto,
  type BackendStudioDto,
  type BackendThreadDto,
  type InitializePaymentResponse,
  type NotificationDto,
  type NotificationPreferenceDto,
  type StudioEarningsSummaryDto,
  type StudioScheduleDto,
  type StudioSubscriptionDto,
  type SubscriptionPlanDto,
  type UpdateStudioPayload,
} from '../api/client';
import {
  ensureUtcIso,
  mapAuthUser,
  mapBooking,
  mapCreative,
  mapMessagesFromThreads,
} from '../api/mappers';
import type {
  Booking,
  BookingStatus,
  Creative,
  CurrentUser,
  Message,
  PortfolioItem,
  ServicePackage,
  UserRole,
} from '../types';

export type { StudioTab };

type State = {
  creatives: Creative[];
  bookings: Booking[];
  myGalleries: BackendGalleryDto[];
  messages: Message[];
  threads: BackendThreadDto[];
  currentUser: CurrentUser;
  authUser: AuthUserDto | null;
  myStudio: BackendStudioDto | null;
  studioEarnings: StudioEarningsSummaryDto | null;
  mySubscription: StudioSubscriptionDto | null;
  subscriptionPlans: SubscriptionPlanDto[];
  notifications: NotificationDto[];
  unreadNotifications: number;
  notificationPreferences: NotificationPreferenceDto | null;
};

type Filters = {
  query: string;
  category: string;
  serviceType: string;
  maxPrice: number;
  location: string;
  sortBy: 'featured' | 'rating' | 'price-asc' | 'price-desc' | 'shoots';
};

const defaults: Filters = {
  query: '',
  category: 'All',
  serviceType: 'all',
  maxPrice: 2000000,
  location: '',
  sortBy: 'featured',
};

const initial: State = {
  creatives: [],
  bookings: [],
  myGalleries: [],
  messages: [],
  threads: [],
  currentUser: { id: 'guest', name: 'Guest', role: 'guest', avatar: '', email: '' },
  authUser: null,
  myStudio: null,
  studioEarnings: null,
  mySubscription: null,
  subscriptionPlans: [],
  notifications: [],
  unreadNotifications: 0,
  notificationPreferences: null,
};

const SAVED_CREATIVES_KEY = 'lensora_saved_creatives';
function readSavedCreativeIds(): string[] {
  try {
    const raw = window.localStorage.getItem(SAVED_CREATIVES_KEY);
    if (!raw) return [];
    const parsed = JSON.parse(raw);
    return Array.isArray(parsed) ? parsed.filter((x) => typeof x === 'string') : [];
  } catch {
    return [];
  }
}

function mapFrontendStatusToBackend(status: BookingStatus): string {
  switch (status) {
    case 'confirmed':
      return 'Confirmed';
    case 'in_production':
      return 'InProgress';
    case 'gallery_delivered':
    case 'completed':
      return 'Completed';
    case 'cancelled':
      return 'Cancelled';
    default:
      return 'Confirmed';
  }
}

function useStore() {
  const [mode, setMode] = useState<'production' | 'demo'>('production');
  const [productionApiAvailable, setProductionApiAvailable] = useState(true);
  const [state, setState] = useState<State>(initial);
  const [loading, setLoading] = useState(true);
  const [realtimeConnected, setRealtimeConnected] = useState(false);
  const [error, setError] = useState('');
  const [authModalOpen, setAuthModalOpen] = useState(false);

  const initialRoute = parsePathname(window.location.pathname);

  const [currentView, view] = useState(initialRoute.currentView);
  const [studioTab, setStudioTabState] = useState<StudioTab>(initialRoute.studioTab);
  const [selectedCreativeId, select] = useState<string | null>(null);
  const [bookingModalData, modal] = useState<{
    creative: Creative;
    package?: ServicePackage;
  } | null>(null);
  const [lightboxMedia, lightbox] = useState<PortfolioItem | null>(null);
  const [activeGalleryBookingId, gallery] = useState<string | null>(
    initialRoute.galleryBookingId
  );
  const [filters, setFilters] = useState(defaults);
  const [activeContactId, setActiveContactIdState] = useState<string | null>(
    initialRoute.contactId
  );
  const [savedCreativeIds, setSavedCreativeIds] = useState<string[]>(readSavedCreativeIds);
  const [bookingSource, setBookingSource] = useState<'Marketplace' | 'StudioLink'>(() =>
    initialRoute.studioSlug ? 'StudioLink' : 'Marketplace'
  );

  const creativesRef = useRef<Creative[]>([]);
  const studioTabRef = useRef<StudioTab>(initialRoute.studioTab);
  const activeContactIdRef = useRef<string | null>(initialRoute.contactId);
  const currentViewRef = useRef<string>(initialRoute.currentView);

  useEffect(() => {
    creativesRef.current = state.creatives;
  }, [state.creatives]);

  useEffect(() => {
    const handlePopState = () => {
      const parsed = parsePathname(window.location.pathname);
      if (parsed.studioSlug) {
        const matched = creativesRef.current.find(
          (c) => c.handle.toLowerCase() === `@${parsed.studioSlug}`
        );
        select(matched?.id ?? null);
        setBookingSource('StudioLink');
        document.title = getDocumentTitle({
          currentView: parsed.currentView,
          studioTab: parsed.studioTab,
          studioName: matched?.name ?? null,
        });
      } else {
        select(null);
        view(parsed.currentView);
        setStudioTabState(parsed.studioTab);
        gallery(parsed.galleryBookingId);
        setActiveContactIdState(parsed.contactId);
        document.title = getDocumentTitle({
          currentView: parsed.currentView,
          studioTab: parsed.studioTab,
        });
      }
    };

    window.addEventListener('popstate', handlePopState);
    return () => window.removeEventListener('popstate', handlePopState);
  }, []);

  const loadProduction = async () => {
    setLoading(true);
    try {
      const [authRes, discoveryRes, plans] = await Promise.all([
        apiClient.getMe(),
        apiClient.searchCreatives({ pageSize: 50 }),
        apiClient.getSubscriptionPlans().catch(() => []),
      ]);

      let myStudio: BackendStudioDto | null = null;
      let studioEarnings: StudioEarningsSummaryDto | null = null;
      let mySubscription: StudioSubscriptionDto | null = null;
      if (authRes.isAuthenticated && authRes.user) {
        try {
          myStudio = await apiClient.getMyStudio();
          [mySubscription, studioEarnings] = await Promise.all([
            apiClient.getMySubscription().catch(() => null),
            apiClient.getStudioEarnings().catch(() => null),
          ]);
        } catch {
          myStudio = null;
        }
      }

      const currentUser = mapAuthUser(authRes.user, myStudio?.id);

      const creatives = await Promise.all(
        discoveryRes.items.map(async (card) => {
          const [packages, reviews, availability, portfolio] = await Promise.all([
            apiClient.getStudioPackages(card.id).catch(() => []),
            apiClient.getStudioReviews(card.id).catch(() => []),
            apiClient.getStudioSchedule(card.id).catch(() => undefined),
            apiClient.getStudioPortfolio(card.id).catch(() => []),
          ]);
          return mapCreative(card, packages, reviews, availability, portfolio);
        })
      );

      // Resolve current URL route on initial load / reload
      const routeNow = parsePathname(window.location.pathname);
      if (routeNow.studioSlug) {
        const matched = creatives.find(
          (c) => c.handle.toLowerCase() === `@${routeNow.studioSlug}`
        );
        if (matched) {
          select(matched.id);
          setBookingSource('StudioLink');
          document.title = getDocumentTitle({
            currentView: 'explore',
            studioTab: 'overview',
            studioName: matched.name,
          });
        }
      } else {
        // Auto-land authenticated studio owners from bare root '/' into '/dashboard'
        const isRootPath = window.location.pathname === '/' || window.location.pathname === '';
        const resolvedView =
          currentUser.role === 'creative' && isRootPath
            ? 'creative-dashboard'
            : routeNow.currentView;

        currentViewRef.current = resolvedView;
        studioTabRef.current = routeNow.studioTab;
        view(resolvedView);
        setStudioTabState(routeNow.studioTab);
        if (routeNow.galleryBookingId) {
          gallery(routeNow.galleryBookingId);
        }
        if (routeNow.contactId) {
          activeContactIdRef.current = routeNow.contactId;
          setActiveContactIdState(routeNow.contactId);
        }
        // Normalize aliases & root routing cleanly
        const canonicalPath = buildPath({
          currentView: resolvedView,
          studioTab: routeNow.studioTab,
          galleryBookingId: routeNow.galleryBookingId,
          contactId: routeNow.contactId,
          useExplicitExplorePath: window.location.pathname.toLowerCase() === '/explore',
        });
        syncHistoryUrl(
          canonicalPath,
          getDocumentTitle({
            currentView: resolvedView,
            studioTab: routeNow.studioTab,
          }),
          true
        );
      }

      let bookings: Booking[] = [];
      let myGalleries: BackendGalleryDto[] = [];
      let messages: Message[] = [];
      let threads: BackendThreadDto[] = [];
      let notifications: NotificationDto[] = [];
      let unreadNotifications = 0;
      let notificationPreferences: NotificationPreferenceDto | null = null;

      if (authRes.isAuthenticated) {
        const [rawBookings, rawThreads, rawMyGalleries, rawPublicGalleries, notifRes, prefRes] =
          await Promise.all([
            apiClient.getMyBookings().catch(() => []),
            apiClient.getThreads().catch(() => []),
            apiClient.getMyGalleries().catch(() => []),
            apiClient.getGalleries().catch(() => []),
            apiClient.getNotifications(false).catch(() => ({ unreadCount: 0, totalCount: 0, items: [] })),
            apiClient.getNotificationPreferences().catch(() => null),
          ]);

        const galleryMap = new Map<string, BackendGalleryDto>();
        for (const g of [...rawPublicGalleries, ...rawMyGalleries]) {
          galleryMap.set(g.id, g);
        }
        const mergedGalleries = Array.from(galleryMap.values());
        myGalleries = rawMyGalleries;
        threads = rawThreads;
        bookings = rawBookings.map((b) =>
          mapBooking(b, creatives, mergedGalleries, currentUser)
        );

        const threadMessages = await Promise.all(
          rawThreads.map(async (thread) => ({
            thread,
            messages: await apiClient.getThreadMessages(thread.id).catch(() => []),
          }))
        );
        messages = mapMessagesFromThreads(rawThreads, threadMessages);
        notifications = notifRes.items;
        unreadNotifications = notifRes.unreadCount;
        notificationPreferences = prefRes;
      }

      setState({
        creatives,
        bookings,
        myGalleries,
        messages,
        threads,
        currentUser,
        authUser: authRes.user,
        myStudio,
        studioEarnings,
        mySubscription,
        subscriptionPlans: plans,
        notifications,
        unreadNotifications,
        notificationPreferences,
      });
      setError('');
      return currentUser;
    } catch (e) {
      // If production .NET endpoints aren't present (e.g. Netlify standalone demo deploy), switch cleanly to Interactive Demo
      try {
        const stateRes = await fetch('/api/state', { credentials: 'include' });
        if (stateRes.ok) {
          const demo = await stateRes.json();
          setProductionApiAvailable(false);
          setMode('demo');
          setState({
            ...initial,
            ...demo,
          });
          setError('');
          const routeNow = parsePathname(window.location.pathname);
          if (routeNow.studioSlug && Array.isArray(demo?.creatives)) {
            const matched = (demo.creatives as Creative[]).find(
              (c) => c.handle.toLowerCase() === `@${routeNow.studioSlug}`
            );
            if (matched) {
              select(matched.id);
            }
          }
          return demo?.currentUser ?? null;
        }
      } catch {
        // fall through to show error if even /api/state failed
      }
      setError((e as Error).message);
      return null;
    } finally {
      setLoading(false);
    }
  };

  const refreshMessages = async () => {
    if (mode !== 'production' || !state.authUser) return;
    try {
      const [rawThreads, notifRes] = await Promise.all([
        apiClient.getThreads().catch(() => null),
        apiClient.getNotifications(false).catch(() => null),
      ]);
      if (!rawThreads) return;

      const threadMessages = await Promise.all(
        rawThreads.map(async (thread) => ({
          thread,
          messages: await apiClient.getThreadMessages(thread.id).catch(() => []),
        }))
      );
      const serverMessages = mapMessagesFromThreads(rawThreads, threadMessages);

      setState((prev) => {
        const pendingOptimistic = prev.messages.filter((m) =>
          m.id.startsWith('opt-')
        );
        // Keep optimistic messages only if not yet reflected in serverMessages
        const remainingOptimistic = pendingOptimistic.filter(
          (opt) =>
            !serverMessages.some(
              (srv) =>
                srv.content === opt.content &&
                srv.senderId === opt.senderId &&
                Math.abs(
                  new Date(srv.timestamp).getTime() -
                    new Date(opt.timestamp).getTime()
                ) < 120_000
            )
        );
        return {
          ...prev,
          threads: rawThreads,
          messages: [...serverMessages, ...remainingOptimistic],
          notifications: notifRes ? notifRes.items : prev.notifications,
          unreadNotifications: notifRes
            ? notifRes.unreadCount
            : prev.unreadNotifications,
        };
      });
    } catch {
      // silent background sync
    }
  };

  const loadDemo = async () => {
    setLoading(true);
    try {
      const r = await fetch('/api/state', { credentials: 'include' });
      if (!r.ok) throw new Error('Could not connect to the Lensora API.');
      const demo = await r.json();
      setState({
        ...initial,
        ...demo,
      });
      setError('');
    } catch (e) {
      setError((e as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const load = async (targetMode: 'production' | 'demo' = mode) => {
    if (targetMode === 'demo') {
      await loadDemo();
    } else {
      await loadProduction();
    }
  };

  useEffect(() => {
    void loadProduction();
  }, []);

  // SignalR Real-Time Messaging & Notifications Hub (zero polling needed)
  useEffect(() => {
    if (mode !== 'production' || !state.authUser?.id) {
      setRealtimeConnected(false);
      return;
    }

    let cancelled = false;
    const connection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/realtime', { withCredentials: true })
      .withAutomaticReconnect([0, 2000, 5000, 10000])
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    connection.onreconnecting(() => {
      if (!cancelled) setRealtimeConnected(false);
    });
    connection.onreconnected(() => {
      if (!cancelled) {
        setRealtimeConnected(true);
        void refreshMessages();
      }
    });
    connection.onclose(() => {
      if (!cancelled) setRealtimeConnected(false);
    });

    connection.on(
      'MessageReceived',
      (payload: { message?: BackendMessageDto; thread?: BackendThreadDto }) => {
        const msg = payload?.message;
        const thread = payload?.thread;
        if (!msg || !thread || cancelled) return;

        const isFromCustomer =
          msg.senderUserId === thread.customerUserId ||
          msg.senderRole.toLowerCase() === 'customer';
        const mapped: Message = {
          id: msg.id,
          bookingId: thread.bookingId ?? undefined,
          senderId: isFromCustomer ? thread.customerUserId : thread.studioId,
          receiverId: isFromCustomer ? thread.studioId : thread.customerUserId,
          senderName: isFromCustomer ? thread.customerName : thread.studioName,
          senderAvatar: '',
          content: msg.content,
          timestamp: ensureUtcIso(msg.createdAtUtc),
          isRead: Boolean(msg.readAtUtc),
        };

        setState((prev) => {
          const alreadyExists = prev.messages.some((m) => m.id === mapped.id);
          let nextMessages = prev.messages;

          if (!alreadyExists) {
            const mappedMs = new Date(mapped.timestamp).getTime();
            let replacedOptimistic = false;
            nextMessages = prev.messages.map((m) => {
              if (
                !replacedOptimistic &&
                m.id.startsWith('opt-') &&
                m.content === mapped.content &&
                m.senderId === mapped.senderId &&
                Math.abs(new Date(m.timestamp).getTime() - mappedMs) < 120_000
              ) {
                replacedOptimistic = true;
                return mapped;
              }
              return m;
            });
            if (!replacedOptimistic) {
              nextMessages = [...nextMessages, mapped];
            }
          }

          const hasThread = prev.threads.some((t) => t.id === thread.id);
          const nextThreads = hasThread
            ? [thread, ...prev.threads.filter((t) => t.id !== thread.id)]
            : [thread, ...prev.threads];

          return {
            ...prev,
            messages: nextMessages,
            threads: nextThreads,
          };
        });
      }
    );

    connection.on(
      'MessageUpdated',
      (payload: { message?: BackendMessageDto }) => {
        const msg = payload?.message;
        if (!msg || cancelled) return;
        const editedIso = msg.editedAtUtc ? ensureUtcIso(msg.editedAtUtc) : new Date().toISOString();

        setState((prev) => ({
          ...prev,
          messages: prev.messages.map((m) =>
            m.id === msg.id
              ? { ...m, content: msg.content, editedAt: editedIso }
              : m
          ),
          threads: prev.threads.map((t) =>
            t.latestMessage && t.latestMessage.id === msg.id
              ? {
                  ...t,
                  latestMessage: {
                    ...t.latestMessage,
                    content: msg.content,
                    editedAtUtc: editedIso,
                  },
                }
              : t
          ),
        }));
      }
    );

    connection.on(
      'NotificationReceived',
      (payload: { notification?: NotificationDto; unreadCount?: number }) => {
        const notif = payload?.notification;
        if (!notif || cancelled) return;

        setState((prev) => {
          const exists = prev.notifications.some((n) => n.id === notif.id);
          const nextList = exists
            ? prev.notifications.map((n) => (n.id === notif.id ? notif : n))
            : [notif, ...prev.notifications];
          return {
            ...prev,
            notifications: nextList,
            unreadNotifications:
              typeof payload.unreadCount === 'number'
                ? payload.unreadCount
                : prev.unreadNotifications + (exists ? 0 : 1),
          };
        });

        // Silently sync bookings / galleries / studio earnings on real-time domain events
        if (
          notif.category === 'Booking' ||
          notif.category === 'Gallery' ||
          notif.category === 'Payment'
        ) {
          void Promise.all([
            apiClient.getMyBookings().catch(() => null),
            apiClient.getMyGalleries().catch(() => null),
            apiClient.getStudioEarnings().catch(() => null),
          ]).then(([rawBookings, rawMyGalleries, earnings]) => {
            if (cancelled) return;
            setState((prev) => {
              const mergedGalleries = rawMyGalleries ?? prev.myGalleries;
              return {
                ...prev,
                myGalleries: mergedGalleries,
                studioEarnings: earnings ?? prev.studioEarnings,
                bookings: rawBookings
                  ? rawBookings.map((b) =>
                      mapBooking(b, prev.creatives, mergedGalleries, prev.currentUser)
                    )
                  : prev.bookings,
              };
            });
          });
        }
      }
    );

    void connection
      .start()
      .then(() => {
        if (!cancelled) setRealtimeConnected(true);
      })
      .catch(() => {
        if (!cancelled) setRealtimeConnected(false);
      });

    return () => {
      cancelled = true;
      setRealtimeConnected(false);
      void connection.stop();
    };
  }, [mode, state.authUser?.id]);

  const mutateDemo = async (endpoint: string, body: unknown) => {
    try {
      const r = await fetch('/api/' + endpoint, {
        method: 'POST',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
      });
      const data = await r.json();
      if (!r.ok) throw new Error(data.error || 'Request failed');
      setState((prev) => ({ ...prev, ...data.state }));
      setError('');
      return data.result;
    } catch (e) {
      setError((e as Error).message);
      throw e;
    }
  };

  const setCurrentView = (v: string) => {
    select(null);
    currentViewRef.current = v;
    view(v);
    const activeTab = v === 'creative-dashboard' ? studioTabRef.current : 'overview';
    const nextPath = buildPath({
      currentView: v,
      studioTab: activeTab,
      galleryBookingId: v === 'client-gallery' ? activeGalleryBookingId : null,
      contactId: v === 'messages' ? activeContactIdRef.current : null,
      useExplicitExplorePath: v === 'explore' && state.currentUser.role === 'creative',
    });
    syncHistoryUrl(
      nextPath,
      getDocumentTitle({ currentView: v, studioTab: activeTab }),
      false
    );
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const setStudioTab = (nextTab: StudioTab) => {
    select(null);
    currentViewRef.current = 'creative-dashboard';
    studioTabRef.current = nextTab;
    view('creative-dashboard');
    setStudioTabState(nextTab);
    const nextPath = buildPath({
      currentView: 'creative-dashboard',
      studioTab: nextTab,
    });
    syncHistoryUrl(
      nextPath,
      getDocumentTitle({ currentView: 'creative-dashboard', studioTab: nextTab }),
      false
    );
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const setActiveContactId = (id: string | null) => {
    activeContactIdRef.current = id;
    setActiveContactIdState(id);
    if (currentViewRef.current === 'messages' && !selectedCreativeId) {
      const nextPath = buildPath({ currentView: 'messages', contactId: id });
      syncHistoryUrl(
        nextPath,
        getDocumentTitle({ currentView: 'messages', studioTab: studioTabRef.current }),
        false
      );
    }
  };

  const setSelectedCreativeId = (id: string | null) => {
    select(id);
    if (id) {
      const target = state.creatives.find((c) => c.id === id);
      const slug = target?.handle.startsWith('@') ? target.handle.slice(1) : null;
      if (slug) {
        syncHistoryUrl(
          buildPath({ currentView: 'explore', studioSlug: slug }),
          getDocumentTitle({
            currentView: 'explore',
            studioTab: studioTabRef.current,
            studioName: target?.name ?? null,
          }),
          false
        );
      }
    } else {
      const nextPath = buildPath({
        currentView: currentViewRef.current,
        studioTab: studioTabRef.current,
        galleryBookingId: activeGalleryBookingId,
        contactId: activeContactIdRef.current,
      });
      syncHistoryUrl(
        nextPath,
        getDocumentTitle({
          currentView: currentViewRef.current,
          studioTab: studioTabRef.current,
        }),
        false
      );
    }
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  return {
    ...state,
    mode,
    productionApiAvailable,
    loading,
    realtimeConnected,
    error,
    authModalOpen,
    openAuthModal: () => setAuthModalOpen(true),
    closeAuthModal: () => setAuthModalOpen(false),
    clearError: () => setError(''),
    retry: () => load(mode),

    switchToProductionMode: async () => {
      setMode('production');
      await loadProduction();
      setCurrentView('explore');
    },
    switchToDemoMode: async () => {
      setMode('demo');
      await loadDemo();
      setCurrentView('explore');
    },

    login: async (email: string, password: string) => {
      await apiClient.login(email, password);
      setMode('production');
      const user = await loadProduction();
      if (user?.role === 'creative') {
        setStudioTab('overview');
      } else if (
        user?.role === 'client' &&
        (window.location.pathname === '/' || window.location.pathname === '/dashboard')
      ) {
        setCurrentView('client-dashboard');
      }
    },
    register: async (payload: {
      email: string;
      password: string;
      firstName: string;
      lastName: string;
      role: string;
      studioName?: string;
    }) => {
      await apiClient.register(payload);
      setMode('production');
      await loadProduction();
      if (payload.role === 'StudioOwner') {
        setCurrentView('creative-dashboard');
      }
    },
    logout: async () => {
      await apiClient.logout();
      setMode('production');
      await loadProduction();
      setCurrentView('explore');
    },

    updateUserProfile: async (payload: {
      firstName: string;
      lastName: string;
      phoneNumber?: string;
      avatarUrl?: string;
    }) => {
      await apiClient.updateMyProfile(payload);
      await loadProduction();
    },

    updateStudioProfile: async (studioId: string, payload: UpdateStudioPayload) => {
      await apiClient.updateStudio(studioId, payload);
      await loadProduction();
    },

    createStudioPackage: async (
      studioId: string,
      payload: {
        name: string;
        tagline: string;
        priceMajor: number;
        durationHours: number;
        turnaroundDays: number;
        deliverables: string[];
        isPopular?: boolean;
      }
    ) => {
      await apiClient.createPackage({ studioId, ...payload });
      await loadProduction();
    },

    updateStudioPackage: async (
      packageId: string,
      payload: {
        name: string;
        tagline: string;
        priceMajor: number;
        durationHours: number;
        turnaroundDays: number;
        deliverables: string[];
        isPopular: boolean;
      }
    ) => {
      await apiClient.updatePackage(packageId, payload);
      await loadProduction();
    },

    deleteStudioPackage: async (packageId: string) => {
      await apiClient.deletePackage(packageId);
      await loadProduction();
    },

    addPackageAddOn: async (
      packageId: string,
      payload: { name: string; description: string; priceMajor: number }
    ) => {
      await apiClient.addPackageAddOn(packageId, payload);
      await loadProduction();
    },

    deletePackageAddOn: async (packageId: string, addOnId: string) => {
      await apiClient.deletePackageAddOn(packageId, addOnId);
      await loadProduction();
    },

    updateStudioSchedule: async (studioId: string, schedule: StudioScheduleDto) => {
      await apiClient.updateStudioSchedule(studioId, schedule);
      await loadProduction();
    },

    subscribeStudioPlan: async (
      planCode: string,
      billingInterval: 'Monthly' | 'Annual'
    ) => {
      await apiClient.subscribeStudio(planCode, billingInterval);
      await loadProduction();
    },

    cancelStudioSubscription: async (immediate = false) => {
      await apiClient.cancelSubscription(immediate);
      await loadProduction();
    },

    markNotificationRead: async (id: string) => {
      await apiClient.markNotificationRead(id);
      await loadProduction();
    },

    markAllNotificationsRead: async () => {
      await apiClient.markAllNotificationsRead();
      await loadProduction();
    },

    updateNotificationPreferences: async (payload: {
      emailBookings: boolean;
      emailMessages: boolean;
      emailMarketing: boolean;
      inAppAll: boolean;
    }) => {
      await apiClient.updateNotificationPreferences(payload);
      await loadProduction();
    },

    uploadStudioMedia: async (studioId: string, file: File) => {
      return apiClient.uploadStudioMedia(studioId, file);
    },

    addPortfolioItem: async (
      studioId: string,
      payload: {
        title: string;
        category: string;
        mediaType: 'image' | 'video';
        mediaUrl: string;
        thumbnailUrl?: string;
        videoUrl?: string;
        clientName?: string;
        year?: string;
        aspect?: 'landscape' | 'portrait' | 'square';
      }
    ) => {
      await apiClient.addPortfolioItem(studioId, payload);
      await loadProduction();
    },

    deletePortfolioItem: async (studioId: string, itemId: string) => {
      await apiClient.deletePortfolioItem(studioId, itemId);
      await loadProduction();
    },

    currentView,
    setCurrentView,
    studioTab,
    setStudioTab,
    selectedCreativeId,
    setSelectedCreativeId,
    bookingModalData,
    openBookingModal: (creative: Creative, pkg?: ServicePackage) =>
      modal({ creative, package: pkg }),
    closeBookingModal: () => modal(null),
    lightboxMedia,
    openLightbox: lightbox,
    closeLightbox: () => lightbox(null),
    activeGalleryBookingId,
    openGallery: (id: string) => {
      select(null);
      gallery(id);
      view('client-gallery');
      syncHistoryUrl(
        buildPath({ currentView: 'client-gallery', galleryBookingId: id }),
        getDocumentTitle({ currentView: 'client-gallery', studioTab }),
        false
      );
      window.scrollTo({ top: 0, behavior: 'smooth' });
    },
    closeGallery: () =>
      setCurrentView(
        state.currentUser.role === 'creative'
          ? 'creative-dashboard'
          : 'client-dashboard'
      ),
    filters,
    setFilters,
    resetFilters: () => setFilters(defaults),
    activeContactId,
    setActiveContactId,
    savedCreativeIds,
    toggleSavedCreative: (creativeId: string) => {
      setSavedCreativeIds((prev) => {
        const next = prev.includes(creativeId)
          ? prev.filter((id) => id !== creativeId)
          : [...prev, creativeId];
        try {
          window.localStorage.setItem(SAVED_CREATIVES_KEY, JSON.stringify(next));
        } catch {
          // ignore storage failure
        }
        return next;
      });
    },

    switchUserRole: async (role: UserRole, creativeId?: string) => {
      setMode('demo');
      await mutateDemo('role', { role, creativeId });
      setCurrentView(role === 'creative' ? 'creative-dashboard' : 'client-dashboard');
    },

    createBooking: async (data: Record<string, unknown>): Promise<Booking> => {
      if (mode === 'demo') {
        return mutateDemo('bookings', data);
      }

      if (state.currentUser.role === 'guest') {
        setAuthModalOpen(true);
        throw new Error('Please sign in or create an account to complete your booking.');
      }

      const created = await apiClient.createBooking({
        studioId: String(data.creativeId),
        packageId: String(data.packageId),
        selectedAddOnIds: Array.isArray(data.selectedAddOnIds)
          ? (data.selectedAddOnIds as string[])
          : [],
        shootDate: String(data.shootDate),
        shootTime: '10:00 AM WAT',
        locationAddress: String(data.address),
        notes: String(data.creativeBrief || ''),
        source: bookingSource,
      });

      const mapped = mapBooking(created, state.creatives, state.myGalleries, state.currentUser);
      await loadProduction();
      return mapped;
    },

    createExternalBooking: async (payload: Parameters<typeof apiClient.createExternalBooking>[0]) => {
      await apiClient.createExternalBooking(payload);
      await loadProduction();
    },

    deliverBookingGallery: async (payload: Parameters<typeof apiClient.deliverBookingGallery>[0]) => {
      await apiClient.deliverBookingGallery(payload);
      await loadProduction();
    },

    initializeDepositPayment: async (
      bookingId: string,
      email: string
    ): Promise<InitializePaymentResponse> => {
      return apiClient.initializePayment({
        bookingId,
        email: email || state.currentUser.email || 'client@lensora.com',
        currency: 'NGN',
      });
    },

    initializeBalancePayment: async (bookingId: string): Promise<InitializePaymentResponse> => {
      return apiClient.initializeBalancePayment({ bookingId });
    },

    verifyDepositPayment: async (reference: string) => {
      const res = await apiClient.verifyPayment(reference);
      await loadProduction();
      return res;
    },

    updateBookingStatus: async (bookingId: string, status: BookingStatus) => {
      if (mode === 'demo') {
        await mutateDemo('status', { bookingId, status });
        return;
      }
      await apiClient.updateBookingStatus(
        bookingId,
        mapFrontendStatusToBackend(status)
      );
      await loadProduction();
    },

    toggleGalleryFavorite: async (bookingId: string, photoId: string) => {
      if (mode === 'demo') {
        await mutateDemo('favorite', { bookingId, photoId });
        return;
      }
      const booking = state.bookings.find((b) => b.id === bookingId);
      const galleryId = booking?.gallery?.pinCode;
      if (!galleryId) {
        throw new Error('Gallery ID not found.');
      }
      await apiClient.toggleGalleryFavorite(galleryId, photoId);
      await loadProduction();
    },

    refreshMessages,

    sendMessage: async (
      receiverId: string,
      content: string,
      bookingId?: string
    ) => {
      if (mode === 'demo') {
        await mutateDemo('messages', { receiverId, content });
        return;
      }

      const isStudioSender = state.currentUser.role === 'creative';
      const studioId = isStudioSender
        ? state.myStudio?.id || state.currentUser.creativeId || receiverId
        : receiverId;

      const existingThread = isStudioSender
        ? state.threads.find(
            (t) => t.customerUserId === receiverId && t.studioId === studioId
          )
        : state.threads.find((t) => t.studioId === studioId);

      const myPartyId = isStudioSender ? studioId : state.currentUser.id;
      const optId = `opt-${Date.now()}-${Math.random().toString(36).slice(2, 7)}`;
      const nowIso = new Date().toISOString();

      const optimisticMsg: Message = {
        id: optId,
        bookingId,
        senderId: myPartyId,
        receiverId,
        senderName: isStudioSender
          ? state.myStudio?.name || state.currentUser.name
          : state.currentUser.name,
        senderAvatar: state.currentUser.avatar,
        content,
        timestamp: nowIso,
        isRead: false,
      };

      // Optimistic instant update (non-blocking)
      setState((prev) => ({
        ...prev,
        messages: [...prev.messages, optimisticMsg],
        threads: existingThread
          ? prev.threads.map((t) =>
              t.id === existingThread.id
                ? {
                    ...t,
                    lastMessageAtUtc: nowIso,
                    latestMessage: {
                      id: optId,
                      threadId: t.id,
                      senderUserId: prev.currentUser.id,
                      senderRole: isStudioSender ? 'Studio' : 'Customer',
                      content,
                      createdAtUtc: nowIso,
                    },
                  }
                : t
            )
          : prev.threads,
      }));

      // Send asynchronously in background and swap optimistic id immediately on ack
      void apiClient
        .sendMessage({
          studioId,
          threadId: existingThread?.id,
          recipientUserId: isStudioSender ? receiverId : undefined,
          bookingId,
          content,
        })
        .then((saved) => {
          setState((prev) => {
            const alreadyBySignalR = prev.messages.some((m) => m.id === saved.id);
            return {
              ...prev,
              messages: alreadyBySignalR
                ? prev.messages.filter((m) => m.id !== optId)
                : prev.messages.map((m) =>
                    m.id === optId
                      ? {
                          ...m,
                          id: saved.id,
                          timestamp: ensureUtcIso(saved.createdAtUtc),
                          isRead: true,
                        }
                      : m
                  ),
            };
          });
          if (!realtimeConnected) {
            void refreshMessages();
          }
        })
        .catch((err) => {
          setState((prev) => ({
            ...prev,
            messages: prev.messages.filter((m) => m.id !== optId),
          }));
          setError((err as Error).message || 'Failed to send message.');
        });
    },

    editMessage: async (messageId: string, content: string) => {
      const trimmed = content.trim();
      if (!trimmed) return;
      const prevMsg = state.messages.find((m) => m.id === messageId);
      const nowIso = new Date().toISOString();

      // Optimistic live update
      setState((prev) => ({
        ...prev,
        messages: prev.messages.map((m) =>
          m.id === messageId ? { ...m, content: trimmed, editedAt: nowIso } : m
        ),
        threads: prev.threads.map((t) =>
          t.latestMessage && t.latestMessage.id === messageId
            ? {
                ...t,
                latestMessage: {
                  ...t.latestMessage,
                  content: trimmed,
                  editedAtUtc: nowIso,
                },
              }
            : t
        ),
      }));

      if (mode === 'demo') {
        try {
          await mutateDemo('messages-edit', { messageId, content: trimmed });
        } catch (err) {
          if (prevMsg) {
            setState((prev) => ({
              ...prev,
              messages: prev.messages.map((m) =>
                m.id === messageId ? prevMsg : m
              ),
            }));
          }
          throw err;
        }
        return;
      }

      try {
        const updated = await apiClient.editMessage(messageId, trimmed);
        const editedIso = updated.editedAtUtc
          ? ensureUtcIso(updated.editedAtUtc)
          : nowIso;
        setState((prev) => ({
          ...prev,
          messages: prev.messages.map((m) =>
            m.id === updated.id
              ? { ...m, content: updated.content, editedAt: editedIso }
              : m
          ),
        }));
      } catch (err) {
        if (prevMsg) {
          setState((prev) => ({
            ...prev,
            messages: prev.messages.map((m) =>
              m.id === messageId ? prevMsg : m
            ),
          }));
        }
        setError((err as Error).message || 'Failed to edit message.');
        throw err;
      }
    },

    updateCreativeProfile: async (
      creativeId: string,
      updates: Partial<Creative>
    ) => {
      if (mode === 'demo') {
        await mutateDemo('profile', {
          creativeId,
          acceptingBookings: updates.availabilitySchedule?.acceptingBookings,
        });
        return;
      }
      if (!state.myStudio) return;
      await apiClient.updateStudio(state.myStudio.id, {
        name: state.myStudio.name,
        tagline: state.myStudio.tagline ?? '',
        bio: state.myStudio.bio ?? '',
        category: state.myStudio.category,
        city: state.myStudio.city,
        state: state.myStudio.state,
        country: state.myStudio.country,
        address: state.myStudio.address ?? '',
        contactPhone: state.myStudio.contactPhone ?? '',
        instagramHandle: state.myStudio.instagramHandle ?? undefined,
        profileImageUrl: state.myStudio.profileImageUrl ?? undefined,
        coverImageUrl: state.myStudio.coverImageUrl ?? undefined,
        acceptsBookings:
          updates.availabilitySchedule?.acceptingBookings ??
          state.myStudio.acceptsBookings,
      });
      await loadProduction();
    },

    submitReview: async (
      bookingId: string,
      rating: number,
      comment: string
    ) => {
      if (mode === 'demo') {
        await mutateDemo('review', { bookingId, rating, comment });
        return;
      }
      const booking = state.bookings.find((b) => b.id === bookingId);
      if (!booking) throw new Error('Booking not found.');
      await apiClient.submitReview({
        studioId: booking.creativeId,
        bookingId,
        rating,
        comment,
        shootType: booking.shootType,
      });
      await loadProduction();
    },

    resetDemoData: async () => {
      setMode('demo');
      await mutateDemo('reset', {});
      modal(null);
      gallery(null);
      setFilters(defaults);
      setCurrentView('explore');
    },
  };
}

const AppContext = createContext<ReturnType<typeof useStore> | undefined>(
  undefined
);

export const AppProvider: React.FC<{ children: React.ReactNode }> = ({
  children,
}) => <AppContext.Provider value={useStore()}>{children}</AppContext.Provider>;

export const useApp = () => {
  const value = useContext(AppContext);
  if (!value) throw new Error('AppProvider required');
  return value;
};
