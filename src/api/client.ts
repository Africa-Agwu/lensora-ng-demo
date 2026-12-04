export interface AuthUserDto {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  role: string;
  phoneNumber?: string | null;
  avatarUrl?: string | null;
}

export interface AuthMeResponse {
  isAuthenticated: boolean;
  user: AuthUserDto | null;
}

export interface DiscoveryCreativeCardDto {
  id: string;
  name: string;
  slug: string;
  tagline: string;
  category: string;
  city: string;
  state: string;
  country: string;
  profileImageUrl: string;
  coverImageUrl: string;
  ratingAverage: number;
  reviewCount: number;
  completedShootsCount: number;
  startingPriceMinorUnits: number;
  startingPriceMajor: number;
  currency: string;
  isVerified: boolean;
  acceptsBookings: boolean;
  bookingUrl: string;
}

export interface DiscoveryPagedResult {
  items: DiscoveryCreativeCardDto[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface BackendAddOnDto {
  id: string;
  packageId: string;
  name: string;
  description: string;
  priceMinorUnits: number;
  priceMajor: number;
  currency: string;
}

export interface BackendPackageDto {
  id: string;
  studioId: string;
  name: string;
  tagline: string;
  priceMinorUnits: number;
  priceMajor: number;
  currency: string;
  durationHours: number;
  turnaroundDays: number;
  deliverables: string[];
  isPopular: boolean;
  addOns: BackendAddOnDto[];
}

export interface BackendBookingFinancialsDto {
  packagePriceMinorUnits: number;
  packagePriceMajor: number;
  addOnsTotalMinorUnits: number;
  addOnsTotalMajor: number;
  subtotalMinorUnits: number;
  subtotalMajor: number;
  depositRequiredMinorUnits: number;
  depositRequiredMajor: number;
  depositPaidMinorUnits: number;
  depositPaidMajor: number;
  balanceRemainingMinorUnits: number;
  balanceRemainingMajor: number;
  commissionRatePercentage: number;
  commissionAmountMinorUnits: number;
  commissionAmountMajor: number;
  studioEarningsMinorUnits: number;
  studioEarningsMajor: number;
  currency: string;
}

export interface BackendBookingDto {
  id: string;
  reference: string;
  customerUserId: string;
  studioId: string;
  packageId: string;
  packageName: string;
  shootDate: string;
  shootTime: string;
  locationAddress: string;
  notes?: string | null;
  status: string;
  createdAtUtc: string;
  confirmedAtUtc?: string | null;
  completedAtUtc?: string | null;
  cancelledAtUtc?: string | null;
  cancellationReason?: string | null;
  source?: 'Marketplace' | 'StudioLink' | 'External';
  studioName?: string | null;
  studioSlug?: string | null;
  studioPhone?: string | null;
  studioCity?: string | null;
  studioAddress?: string | null;
  customerName?: string | null;
  customerEmail?: string | null;
  customerPhone?: string | null;
  financials: BackendBookingFinancialsDto;
}

export interface BookingSourceBreakdownDto {
  source: string;
  bookingsCount: number;
  grossMinorUnits: number;
  grossMajor: number;
  netStudioEarningsMinorUnits: number;
  netStudioEarningsMajor: number;
}

export interface StudioTransactionDto {
  id: string;
  bookingId: string;
  bookingReference: string;
  packageName: string;
  clientName: string;
  reference: string;
  purpose: string;
  status: string;
  amountMinorUnits: number;
  amountMajor: number;
  currency: string;
  createdAtUtc: string;
  paidAtUtc?: string | null;
}

export interface StudioEarningsSummaryDto {
  studioId: string;
  studioName: string;
  currency: string;
  currentPlanCode: string;
  currentPlanName: string;
  currentCommissionRatePercent: number;
  totalGrossMinorUnits: number;
  totalGrossMajor: number;
  netStudioEarningsMinorUnits: number;
  netStudioEarningsMajor: number;
  platformCommissionMinorUnits: number;
  platformCommissionMajor: number;
  collectedFromClientsMinorUnits: number;
  collectedFromClientsMajor: number;
  pendingClientBalancesMinorUnits: number;
  pendingClientBalancesMajor: number;
  awaitingDepositCount: number;
  activeBookingsCount: number;
  completedBookingsCount: number;
  attribution: BookingSourceBreakdownDto[];
  transactions: StudioTransactionDto[];
}

export interface InitializePaymentResponse {
  reference: string;
  authorizationUrl: string;
  amountMinorUnits: number;
  amountMajor: number;
  currency: string;
}

export interface VerifyPaymentResponse {
  success: boolean;
  status: string;
  reference: string;
  bookingId: string;
  message?: string;
}

export interface BackendMessageDto {
  id: string;
  threadId: string;
  senderUserId: string;
  senderRole: string;
  content: string;
  readAtUtc?: string | null;
  editedAtUtc?: string | null;
  createdAtUtc: string;
}

export interface BackendThreadDto {
  id: string;
  studioId: string;
  studioName: string;
  customerUserId: string;
  customerName: string;
  bookingId?: string | null;
  subject: string;
  lastMessageAtUtc: string;
  latestMessage?: BackendMessageDto | null;
}

export interface NotificationPreferenceDto {
  emailBookings: boolean;
  emailMessages: boolean;
  emailMarketing: boolean;
  inAppAll: boolean;
  updatedAtUtc: string;
}

export interface BackendGalleryMediaDto {
  id: string;
  galleryId: string;
  title: string;
  mediaUrl: string;
  thumbnailUrl: string;
  aspectRatio: string;
  category: string;
  isFavorite: boolean;
  sortOrder: number;
}

export interface BackendGalleryDto {
  id: string;
  studioId: string;
  title: string;
  slug: string;
  coverImageUrl: string;
  shootDate?: string | null;
  isPublished: boolean;
  mediaCount: number;
  favoritesCount: number;
  media: BackendGalleryMediaDto[];
  bookingId?: string | null;
  customerUserId?: string | null;
}

export interface BackendReviewDto {
  id: string;
  studioId: string;
  authorName: string;
  authorAvatarUrl: string;
  rating: number;
  comment: string;
  shootType: string;
  createdAtUtc: string;
}

export interface BackendStudioDto {
  id: string;
  ownerUserId: string;
  name: string;
  slug: string;
  tagline?: string | null;
  bio?: string | null;
  category: string;
  city: string;
  state: string;
  country: string;
  address?: string | null;
  contactPhone?: string | null;
  contactEmail?: string | null;
  instagramHandle?: string | null;
  profileImageUrl?: string | null;
  coverImageUrl?: string | null;
  isVerified: boolean;
  acceptsBookings: boolean;
  ratingAverage: number;
  reviewCount: number;
  completedShootsCount: number;
  bookingUrl: string;
}

export interface UpdateStudioPayload {
  name: string;
  tagline?: string;
  bio?: string;
  category: string;
  city: string;
  state: string;
  country: string;
  address?: string;
  contactPhone?: string;
  instagramHandle?: string;
  profileImageUrl?: string;
  coverImageUrl?: string;
  acceptsBookings?: boolean;
}

export interface StudioScheduleDto {
  workingDays: number[];
  blackoutDates: string[];
}

export interface SubscriptionPlanDto {
  id: string;
  code: string;
  name: string;
  description: string;
  monthlyPriceMinorUnits: number;
  monthlyPriceMajor: number;
  annualPriceMinorUnits: number;
  annualPriceMajor: number;
  currency: string;
  commissionRatePercent: number;
  maxPackages: number;
  maxTeamMembers: number;
  maxGalleryStorageGb: number;
  externalBookingsEnabled: boolean;
  analyticsEnabled: boolean;
}

export interface SubscriptionInvoiceDto {
  id: string;
  invoiceNumber: string;
  amountMinorUnits: number;
  amountMajor: number;
  currency: string;
  status: string;
  periodStartUtc: string;
  periodEndUtc: string;
  paidAtUtc?: string | null;
  paymentReference?: string | null;
}

export interface StudioSubscriptionDto {
  id: string;
  studioId: string;
  planCode: string;
  planName: string;
  status: string;
  billingInterval: string;
  currentPeriodStartUtc: string;
  currentPeriodEndUtc: string;
  cancelAtPeriodEnd: boolean;
  commissionRatePercent: number;
  maxPackages: number;
  maxTeamMembers: number;
  maxGalleryStorageGb: number;
  externalBookingsEnabled: boolean;
  analyticsEnabled: boolean;
  recentInvoices: SubscriptionInvoiceDto[];
}

export interface NotificationDto {
  id: string;
  category: string;
  channel: string;
  title: string;
  body: string;
  actionUrl?: string | null;
  referenceId?: string | null;
  isRead: boolean;
  readAtUtc?: string | null;
  createdAtUtc: string;
}

export interface StudioPortfolioItemDto {
  id: string;
  studioId: string;
  title: string;
  category: string;
  mediaType: 'image' | 'video';
  mediaUrl: string;
  thumbnailUrl: string;
  videoUrl?: string | null;
  clientName?: string | null;
  year: string;
  aspect: 'landscape' | 'portrait' | 'square';
  sortOrder: number;
  createdAtUtc: string;
}

export interface MediaUploadResponse {
  url: string;
  mediaType: 'image' | 'video';
  fileName: string;
  sizeBytes: number;
}

export interface NotificationsListResponse {
  unreadCount: number;
  totalCount: number;
  items: NotificationDto[];
}

async function request<T>(url: string, init?: RequestInit): Promise<T> {
  const res = await fetch(url, {
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      ...(init?.headers || {}),
    },
    ...init,
  });

  const text = await res.text();
  const data = text ? JSON.parse(text) : null;

  if (!res.ok) {
    const msg =
      data?.detail ||
      data?.message ||
      data?.error ||
      data?.title ||
      `Request failed (${res.status})`;
    throw new Error(msg);
  }

  return data as T;
}

export const apiClient = {
  // Auth & Profile
  getMe: () => request<AuthMeResponse>('/api/auth/me'),
  login: (email: string, password: string) =>
    request<{ user: AuthUserDto }>('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    }),
  register: (payload: {
    email: string;
    password: string;
    firstName: string;
    lastName: string;
    role: string;
    phoneNumber?: string;
    studioName?: string;
  }) =>
    request<{ user: AuthUserDto }>('/api/auth/register', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  updateMyProfile: (payload: {
    firstName: string;
    lastName: string;
    phoneNumber?: string;
    avatarUrl?: string;
  }) =>
    request<AuthUserDto>('/api/auth/profile', {
      method: 'PUT',
      body: JSON.stringify(payload),
    }),
  logout: () =>
    request<void>('/api/auth/logout', {
      method: 'POST',
    }),

  // Discovery & Studios
  getFeaturedCreatives: () =>
    request<DiscoveryPagedResult>('/api/discovery/featured'),
  searchCreatives: (params?: {
    query?: string;
    city?: string;
    category?: string;
    page?: number;
    pageSize?: number;
  }) => {
    const qs = new URLSearchParams();
    if (params?.query) qs.set('query', params.query);
    if (params?.city) qs.set('city', params.city);
    if (params?.category && params.category !== 'All') qs.set('category', params.category);
    if (params?.page) qs.set('page', String(params.page));
    if (params?.pageSize) qs.set('pageSize', String(params.pageSize));
    const suffix = qs.toString() ? `?${qs.toString()}` : '';
    return request<DiscoveryPagedResult>(`/api/discovery/creatives${suffix}`);
  },
  getMyStudio: () => request<BackendStudioDto>('/api/studios/my'),
  updateStudio: (studioId: string, payload: UpdateStudioPayload) =>
    request<BackendStudioDto>(`/api/studios/${studioId}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    }),
  getStudioPackages: (studioId: string) =>
    request<BackendPackageDto[]>(`/api/studios/${studioId}/packages`),
  getStudioReviews: (studioId: string) =>
    request<BackendReviewDto[]>(`/api/studios/${studioId}/reviews`),
  getStudioSchedule: (studioId: string) =>
    request<StudioScheduleDto>(`/api/studios/${studioId}/availability/schedule`),
  updateStudioSchedule: (studioId: string, payload: StudioScheduleDto) =>
    request<StudioScheduleDto>(`/api/studios/${studioId}/availability/schedule`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    }),

  // Services & Rates
  createPackage: (payload: {
    studioId: string;
    name: string;
    tagline: string;
    priceMajor: number;
    currency?: string;
    durationHours: number;
    turnaroundDays: number;
    deliverables: string[];
    isPopular?: boolean;
  }) =>
    request<BackendPackageDto>('/api/packages', {
      method: 'POST',
      body: JSON.stringify({
        studioId: payload.studioId,
        name: payload.name,
        tagline: payload.tagline,
        priceMinorUnits: Math.round(payload.priceMajor * 100),
        currency: payload.currency ?? 'NGN',
        durationHours: payload.durationHours,
        turnaroundDays: payload.turnaroundDays,
        deliverables: payload.deliverables,
        isPopular: payload.isPopular ?? false,
      }),
    }),
  updatePackage: (
    packageId: string,
    payload: {
      name: string;
      tagline: string;
      priceMajor: number;
      currency?: string;
      durationHours: number;
      turnaroundDays: number;
      deliverables: string[];
      isPopular: boolean;
      isActive?: boolean;
    }
  ) =>
    request<BackendPackageDto>(`/api/packages/${packageId}`, {
      method: 'PUT',
      body: JSON.stringify({
        name: payload.name,
        tagline: payload.tagline,
        priceMinorUnits: Math.round(payload.priceMajor * 100),
        currency: payload.currency ?? 'NGN',
        durationHours: payload.durationHours,
        turnaroundDays: payload.turnaroundDays,
        deliverables: payload.deliverables,
        isPopular: payload.isPopular,
        isActive: payload.isActive ?? true,
      }),
    }),
  deletePackage: (packageId: string) =>
    request<void>(`/api/packages/${packageId}`, { method: 'DELETE' }),
  addPackageAddOn: (
    packageId: string,
    payload: { name: string; description: string; priceMajor: number; currency?: string }
  ) =>
    request<BackendAddOnDto>(`/api/packages/${packageId}/addons`, {
      method: 'POST',
      body: JSON.stringify({
        name: payload.name,
        description: payload.description,
        priceMinorUnits: Math.round(payload.priceMajor * 100),
        currency: payload.currency ?? 'NGN',
      }),
    }),
  deletePackageAddOn: (packageId: string, addOnId: string) =>
    request<void>(`/api/packages/${packageId}/addons/${addOnId}`, {
      method: 'DELETE',
    }),

  // Bookings & Payments
  getMyBookings: () => request<BackendBookingDto[]>('/api/bookings/my'),
  createBooking: (payload: {
    studioId: string;
    packageId: string;
    selectedAddOnIds: string[];
    shootDate: string;
    shootTime: string;
    locationAddress: string;
    notes?: string;
    source?: 'Marketplace' | 'StudioLink';
  }) =>
    request<BackendBookingDto>('/api/bookings', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  createExternalBooking: (payload: {
    packageId?: string | null;
    customPackageName?: string | null;
    customPriceMinorUnits?: number | null;
    currency?: string;
    clientName: string;
    clientEmail?: string | null;
    clientPhone?: string | null;
    shootDate: string;
    shootTime: string;
    locationAddress: string;
    depositPaidMinorUnits?: number;
    notes?: string | null;
  }) =>
    request<BackendBookingDto>('/api/bookings/external', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  updateBookingStatus: (bookingId: string, status: string, reason?: string) =>
    request<BackendBookingDto>(`/api/bookings/${bookingId}/status`, {
      method: 'PATCH',
      body: JSON.stringify({ status, reason }),
    }),
  initializePayment: (payload: {
    bookingId: string;
    email: string;
    currency: string;
    callbackUrl?: string;
  }) =>
    request<InitializePaymentResponse>('/api/payments/initialize', {
      method: 'POST',
      body: JSON.stringify({
        bookingId: payload.bookingId,
        callbackUrl: payload.callbackUrl || window.location.href,
      }),
    }),
  initializeBalancePayment: (payload: {
    bookingId: string;
    callbackUrl?: string;
  }) =>
    request<InitializePaymentResponse>('/api/payments/initialize-balance', {
      method: 'POST',
      body: JSON.stringify({
        bookingId: payload.bookingId,
        callbackUrl: payload.callbackUrl || window.location.href,
      }),
    }),
  verifyPayment: (reference: string) =>
    request<VerifyPaymentResponse>('/api/payments/verify', {
      method: 'POST',
      body: JSON.stringify({ reference }),
    }),
  getStudioEarnings: () =>
    request<StudioEarningsSummaryDto>('/api/payments/studio-earnings'),

  // Messaging
  getThreads: () => request<BackendThreadDto[]>('/api/messages/threads'),
  getThreadMessages: (threadId: string) =>
    request<BackendMessageDto[]>(`/api/messages/threads/${threadId}/messages`),
  sendMessage: (payload: {
    studioId: string;
    content: string;
    threadId?: string;
    bookingId?: string;
    recipientUserId?: string;
  }) =>
    request<BackendMessageDto>('/api/messages', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  editMessage: (messageId: string, content: string) =>
    request<BackendMessageDto>(`/api/messages/${messageId}`, {
      method: 'PUT',
      body: JSON.stringify({ content }),
    }),

  // Galleries & Reviews
  getGalleries: () => request<BackendGalleryDto[]>('/api/galleries'),
  getMyGalleries: () => request<BackendGalleryDto[]>('/api/galleries/my'),
  getGalleryBySlug: (slug: string) =>
    request<BackendGalleryDto>(`/api/galleries/${slug}`),
  deliverBookingGallery: (payload: {
    bookingId: string;
    title?: string;
    coverImageUrl?: string;
    items: {
      title: string;
      mediaUrl: string;
      thumbnailUrl?: string;
      aspectRatio?: string;
      category?: string;
    }[];
    markBookingCompleted?: boolean;
  }) =>
    request<BackendGalleryDto>('/api/galleries/deliver', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  toggleGalleryFavorite: (galleryId: string, mediaId: string) =>
    request<{ isFavorite: boolean }>(
      `/api/galleries/${galleryId}/media/${mediaId}/favorite`,
      { method: 'POST' }
    ),
  submitReview: (payload: {
    studioId: string;
    bookingId?: string;
    rating: number;
    comment: string;
    shootType: string;
  }) =>
    request<BackendReviewDto>('/api/reviews', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),

  // Subscriptions (Studio SaaS)
  getSubscriptionPlans: () =>
    request<SubscriptionPlanDto[]>('/api/subscriptions/plans'),
  getMySubscription: () =>
    request<StudioSubscriptionDto>('/api/subscriptions/my'),
  subscribeStudio: (planCode: string, billingInterval: 'Monthly' | 'Annual' = 'Monthly') =>
    request<StudioSubscriptionDto>('/api/subscriptions/subscribe', {
      method: 'POST',
      body: JSON.stringify({ planCode, billingInterval }),
    }),
  cancelSubscription: (immediate = false) =>
    request<StudioSubscriptionDto>('/api/subscriptions/cancel', {
      method: 'POST',
      body: JSON.stringify({ immediate }),
    }),

  // Notifications
  getNotifications: (unreadOnly = false) =>
    request<NotificationsListResponse>(
      `/api/notifications?unreadOnly=${unreadOnly}`
    ),
  markNotificationRead: (id: string) =>
    request<void>(`/api/notifications/${id}/read`, { method: 'POST' }),
  markAllNotificationsRead: () =>
    request<{ markedCount: number }>('/api/notifications/read-all', {
      method: 'POST',
    }),
  getNotificationPreferences: () =>
    request<NotificationPreferenceDto>('/api/notifications/preferences'),
  updateNotificationPreferences: (payload: {
    emailBookings: boolean;
    emailMessages: boolean;
    emailMarketing: boolean;
    inAppAll: boolean;
  }) =>
    request<NotificationPreferenceDto>('/api/notifications/preferences', {
      method: 'PUT',
      body: JSON.stringify(payload),
    }),

  // Studio Portfolio & Media Upload
  getStudioPortfolio: (studioId: string) =>
    request<StudioPortfolioItemDto[]>(`/api/studios/${studioId}/portfolio`),
  addPortfolioItem: (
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
  ) =>
    request<StudioPortfolioItemDto>(`/api/studios/${studioId}/portfolio`, {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  deletePortfolioItem: (studioId: string, itemId: string) =>
    request<void>(`/api/studios/${studioId}/portfolio/${itemId}`, {
      method: 'DELETE',
    }),
  uploadStudioMedia: async (
    studioId: string,
    file: File
  ): Promise<MediaUploadResponse> => {
    const form = new FormData();
    form.append('file', file);
    const res = await fetch(`/api/studios/${studioId}/media/upload`, {
      method: 'POST',
      credentials: 'include',
      body: form,
    });
    const text = await res.text();
    const data = text ? JSON.parse(text) : null;
    if (!res.ok) {
      throw new Error(data?.message || data?.error || `Upload failed (${res.status})`);
    }
    return data as MediaUploadResponse;
  },
};
