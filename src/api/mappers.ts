import type {
  Booking,
  BookingStatus,
  Creative,
  CreativeCategory,
  CurrentUser,
  DeliveredGallery,
  Message,
  Review,
  ServicePackage,
} from '../types';
import type {
  AuthUserDto,
  BackendBookingDto,
  BackendGalleryDto,
  BackendMessageDto,
  BackendPackageDto,
  BackendReviewDto,
  BackendThreadDto,
  DiscoveryCreativeCardDto,
  StudioPortfolioItemDto,
} from './client';

function mapCategory(raw: string): CreativeCategory {
  const lower = raw.toLowerCase();
  if (lower.includes('wedding')) return 'Weddings';
  if (lower.includes('fashion')) return 'Fashion';
  if (lower.includes('cinema')) return 'Cinematography';
  if (lower.includes('drone') || lower.includes('aerial')) return 'Drone & Aerial';
  if (lower.includes('commercial') || lower.includes('brand')) return 'Commercial & Brand';
  if (lower.includes('portrait')) return 'Portraits';
  if (lower.includes('music')) return 'Music Videos';
  return 'Editorial';
}

function mapBookingStatus(raw: string): BookingStatus {
  const lower = raw.toLowerCase();
  if (lower === 'pendingpayment' || lower === 'pending' || lower === 'draft') return 'pending';
  if (lower === 'confirmed') return 'confirmed';
  if (lower === 'inprogress' || lower === 'in_production') return 'in_production';
  if (lower === 'delivered' || lower === 'gallerydelivered' || lower === 'gallery_delivered')
    return 'gallery_delivered';
  if (lower === 'completed') return 'completed';
  if (lower === 'cancelled') return 'cancelled';
  return 'confirmed';
}

export function mapAuthUser(user: AuthUserDto | null, studioId?: string): CurrentUser {
  if (!user) {
    return {
      id: 'guest',
      name: 'Guest',
      role: 'guest',
      avatar: '',
      email: '',
    };
  }
  const isCreative =
    user.role === 'StudioOwner' ||
    user.role === 'StudioManager' ||
    user.role === 'StudioTeamMember' ||
    user.role === 'creative';

  return {
    id: user.id,
    name: user.fullName || `${user.firstName} ${user.lastName}`.trim(),
    role: isCreative ? 'creative' : 'client',
    avatar:
      user.avatarUrl ||
      'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80',
    email: user.email,
    creativeId: studioId,
  };
}

export function mapPackage(p: BackendPackageDto): ServicePackage {
  return {
    id: p.id,
    name: p.name,
    tagline: p.tagline,
    price: p.priceMajor,
    durationHours: p.durationHours,
    deliverables: p.deliverables,
    turnaroundDays: p.turnaroundDays,
    popular: p.isPopular,
    addOns: p.addOns.map((a) => ({
      id: a.id,
      name: a.name,
      price: a.priceMajor,
      description: a.description,
    })),
  };
}

export function mapReview(r: BackendReviewDto): Review {
  return {
    id: r.id,
    authorName: r.authorName,
    authorAvatar: r.authorAvatarUrl,
    authorRole: 'Verified client',
    rating: r.rating,
    date: r.createdAtUtc,
    comment: r.comment,
    shootType: r.shootType,
  };
}

const DEFAULT_AVATAR =
  'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80';
const DEFAULT_COVER =
  'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1600&q=80';

export function mapCreative(
  card: DiscoveryCreativeCardDto,
  packages: BackendPackageDto[],
  reviews: BackendReviewDto[],
  availability?: { workingDays: number[]; blackoutDates: string[] },
  portfolioItems: StudioPortfolioItemDto[] = []
): Creative {
  const avatar = card.profileImageUrl?.trim() || DEFAULT_AVATAR;
  const coverImage = card.coverImageUrl?.trim() || DEFAULT_COVER;
  const mappedPortfolio =
    portfolioItems.length > 0
      ? portfolioItems.map((item) => ({
          id: item.id,
          title: item.title,
          type: item.mediaType,
          mediaUrl: item.mediaUrl,
          thumbnailUrl: item.thumbnailUrl || item.mediaUrl,
          videoUrl: item.videoUrl ?? undefined,
          category: item.category,
          clientName: item.clientName ?? undefined,
          year: item.year,
          aspect: item.aspect,
        }))
      : [
          {
            id: `${card.id}-cover`,
            title: `${card.name} — Signature Work`,
            type: 'image' as const,
            mediaUrl: coverImage,
            thumbnailUrl: coverImage,
            category: card.category,
            year: '2026',
            aspect: 'landscape' as const,
          },
        ];

  return {
    id: card.id,
    name: card.name,
    handle: `@${card.slug}`,
    title: card.category,
    avatar,
    coverImage,
    category: mapCategory(card.category),
    serviceType: mappedPortfolio.some((p) => p.type === 'video') ? 'hybrid' : 'photography',
    skills: [card.category, 'Editorial', 'Portraits'],
    location: {
      city: card.city,
      country: card.country,
      availableForTravel: true,
    },
    rating: card.ratingAverage,
    reviewCount: card.reviewCount,
    completedShoots: card.completedShootsCount,
    startingPrice: card.startingPriceMajor,
    currency: card.currency,
    verified: card.isVerified,
    featured: true,
    bio: card.tagline || 'Professional photography & cinematography studio.',
    philosophy: card.tagline || 'Crafting memorable visual stories.',
    gearBag: [],
    awards: [],
    socials: {},
    packages: packages.map(mapPackage),
    portfolio: mappedPortfolio,
    reviews: reviews.map(mapReview),
    availabilitySchedule: {
      workingDays: availability?.workingDays ?? [1, 2, 3, 4, 5, 6],
      blackoutDates: availability?.blackoutDates ?? [],
      acceptingBookings: card.acceptsBookings,
    },
  };
}

export function mapGallery(g: BackendGalleryDto): DeliveredGallery {
  return {
    status: 'delivered',
    title: g.title,
    coverPhoto: g.coverImageUrl,
    deliveredAt: g.shootDate ? ensureUtcIso(`${g.shootDate}T00:00:00`) : new Date().toISOString(),
    photos: g.media.map((m) => ({
      id: m.id,
      url: m.mediaUrl || m.thumbnailUrl,
      title: m.title,
      favorite: m.isFavorite,
    })),
  };
}

export function mapBooking(
  b: BackendBookingDto,
  creatives: Creative[],
  galleries: BackendGalleryDto[],
  currentUser: CurrentUser
): Booking {
  const creative = creatives.find((c) => c.id === b.studioId);
  const matchedGallery =
    galleries.find((g) => g.bookingId === b.id) ||
    galleries.find((g) => g.studioId === b.studioId && g.customerUserId === b.customerUserId);
  const status = mapBookingStatus(b.status);
  const balanceRemaining = b.financials.balanceRemainingMajor ?? 0;
  const depositPaid = b.financials.depositPaidMajor ?? 0;

  return {
    id: b.id,
    bookingReference: b.reference,
    source: b.source ?? 'Marketplace',
    creativeId: b.studioId,
    creativeName: b.studioName || creative?.name || 'Studio',
    creativeAvatar: creative?.avatar ?? '',
    creativeCategory: creative?.category ?? 'Editorial',
    creativePhone: b.studioPhone || undefined,
    studioAddress: b.studioAddress || undefined,
    clientId: b.customerUserId,
    clientName: b.customerName || (currentUser.role === 'client' ? currentUser.name : 'Client'),
    clientEmail: b.customerEmail || currentUser.email || 'client@lensora.com',
    clientPhone: b.customerPhone || '',
    packageId: b.packageId,
    packageName: b.packageName,
    packageDuration: 4,
    selectedAddOns: [],
    shootDate: b.shootDate.slice(0, 10),
    timeSlot: b.shootTime || '10:00 AM',
    location: {
      type: 'on_location',
      address: b.locationAddress,
      city: b.studioCity || creative?.location.city || 'Lagos',
    },
    shootType: b.packageName,
    creativeBrief: b.notes || 'Production booking',
    pricing: {
      basePrice: b.financials.packagePriceMajor,
      addOnsTotal: b.financials.addOnsTotalMajor,
      serviceFee: 0,
      tax: 0,
      depositPaid,
      depositRequired: b.financials.depositRequiredMajor,
      studioEarnings: b.financials.studioEarningsMajor,
      platformCommission: b.financials.commissionAmountMajor,
      commissionRate: b.financials.commissionRatePercentage,
      totalAmount: b.financials.subtotalMajor,
      balanceRemaining,
      paymentStatus:
        balanceRemaining <= 0
          ? 'paid_in_full'
          : depositPaid > 0
          ? 'deposit_paid'
          : 'pending_deposit',
    },
    status,
    createdAt: ensureUtcIso(b.createdAtUtc),
    timeline: [
      {
        timestamp: ensureUtcIso(b.createdAtUtc),
        title: 'Booking Requested',
        description: `Reference ${b.reference} via ${b.source || 'Marketplace'}`,
        completed: true,
      },
      {
        timestamp: b.confirmedAtUtc ? ensureUtcIso(b.confirmedAtUtc) : '',
        title: '35% Deposit Confirmed',
        description: depositPaid > 0 ? 'Date locked in studio calendar' : 'Awaiting deposit checkout',
        completed: Boolean(b.confirmedAtUtc) || status !== 'pending',
      },
      {
        timestamp: b.shootDate,
        title: 'In Production / Shoot Day',
        description: `${b.shootDate} · ${b.locationAddress}`,
        completed: status === 'in_production' || status === 'gallery_delivered' || status === 'completed',
      },
      {
        timestamp: b.completedAtUtc ? ensureUtcIso(b.completedAtUtc) : '',
        title: 'Proofing Gallery Delivered',
        description: matchedGallery ? `${matchedGallery.mediaCount} selects published` : 'Pending delivery',
        completed: Boolean(matchedGallery) || status === 'completed' || status === 'gallery_delivered',
      },
    ],
    gallery:
      matchedGallery &&
      (Boolean(matchedGallery.bookingId) || status === 'gallery_delivered' || status === 'completed')
        ? { ...mapGallery(matchedGallery), pinCode: matchedGallery.id }
        : undefined,
  };
}

export function ensureUtcIso(iso: string): string {
  if (!iso) return new Date().toISOString();
  if (iso.endsWith('Z') || /[+-]\d{2}:\d{2}$/.test(iso)) return iso;
  return `${iso}Z`;
}

export function mapMessagesFromThreads(
  _threads: BackendThreadDto[],
  threadMessages: { thread: BackendThreadDto; messages: BackendMessageDto[] }[]
): Message[] {
  const result: Message[] = [];
  for (const { thread, messages } of threadMessages) {
    for (const m of messages) {
      const isFromCustomer =
        m.senderUserId === thread.customerUserId ||
        m.senderRole.toLowerCase() === 'customer';
      result.push({
        id: m.id,
        bookingId: thread.bookingId ?? undefined,
        senderId: isFromCustomer ? thread.customerUserId : thread.studioId,
        receiverId: isFromCustomer ? thread.studioId : thread.customerUserId,
        senderName: isFromCustomer ? thread.customerName : thread.studioName,
        senderAvatar: '',
        content: m.content,
        timestamp: ensureUtcIso(m.createdAtUtc),
        editedAt: m.editedAtUtc ? ensureUtcIso(m.editedAtUtc) : undefined,
        isRead: Boolean(m.readAtUtc),
      });
    }
  }
  return result;
}
