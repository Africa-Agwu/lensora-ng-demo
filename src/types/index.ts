export type CreativeCategory = 
  | 'Editorial'
  | 'Weddings'
  | 'Fashion'
  | 'Cinematography'
  | 'Drone & Aerial'
  | 'Commercial & Brand'
  | 'Portraits'
  | 'Music Videos';

export type ServiceType = 'photography' | 'videography' | 'hybrid';

export interface ExifData {
  camera: string;
  lens: string;
  focalLength: string;
  aperture: string;
  shutter: string;
  iso: string;
}

export interface PortfolioItem {
  id: string;
  title: string;
  type: 'image' | 'video';
  mediaUrl: string;
  thumbnailUrl: string;
  videoUrl?: string; // e.g. direct mp4 or embed
  category: string;
  clientName?: string;
  year: string;
  aspect: 'landscape' | 'portrait' | 'square';
  exif?: ExifData;
}

export interface ServiceAddOn {
  id: string;
  name: string;
  price: number;
  description: string;
}

export interface ServicePackage {
  id: string;
  name: string;
  tagline: string;
  price: number;
  durationHours: number;
  deliverables: string[];
  turnaroundDays: number;
  popular?: boolean;
  addOns: ServiceAddOn[];
}

export interface Review {
  id: string;
  authorName: string;
  authorAvatar: string;
  authorRole: string;
  rating: number;
  date: string;
  comment: string;
  shootType: string;
}

export interface Creative {
  id: string;
  name: string;
  handle: string;
  title: string;
  avatar: string;
  coverImage: string;
  category: CreativeCategory;
  serviceType: ServiceType;
  skills: string[];
  location: {
    city: string;
    country: string;
    availableForTravel: boolean;
  };
  rating: number;
  reviewCount: number;
  completedShoots: number;
  startingPrice: number;
  currency: string;
  verified: boolean;
  featured: boolean;
  bio: string;
  philosophy: string;
  gearBag: {
    category: string;
    items: string[];
  }[];
  awards: string[];
  socials: {
    instagram?: string;
    vimeo?: string;
    youtube?: string;
    website?: string;
  };
  packages: ServicePackage[];
  portfolio: PortfolioItem[];
  reviews: Review[];
  availabilitySchedule: {
    workingDays: number[]; // 0=Sun, 1=Mon, ..., 6=Sat
    blackoutDates: string[]; // 'YYYY-MM-DD'
    acceptingBookings: boolean;
  };
}

export type BookingStatus = 
  | 'pending'
  | 'confirmed'
  | 'in_production'
  | 'gallery_delivered'
  | 'completed'
  | 'cancelled';

export interface BookingTimelineItem {
  timestamp: string;
  title: string;
  description: string;
  completed: boolean;
}

export interface DeliveredPhoto {
  id: string;
  url: string;
  title: string;
  favorite?: boolean;
}

export interface DeliveredVideo {
  id: string;
  title: string;
  videoUrl: string;
  duration: string;
  thumbnail: string;
}

export interface DeliveredGallery {
  status: 'draft' | 'ready' | 'delivered';
  title: string;
  coverPhoto: string;
  downloadUrl?: string;
  pinCode?: string;
  deliveredAt: string;
  photos: DeliveredPhoto[];
  videos?: DeliveredVideo[];
}

export interface Booking {
  id: string;
  bookingReference: string;
  source?: 'Marketplace' | 'StudioLink' | 'External';
  creativeId: string;
  creativeName: string;
  creativeAvatar: string;
  creativeCategory: CreativeCategory;
  creativePhone?: string;
  studioAddress?: string;
  clientId: string;
  clientName: string;
  clientEmail: string;
  clientPhone: string;
  packageId: string;
  packageName: string;
  packageDuration: number;
  selectedAddOns: { id: string; name: string; price: number }[];
  shootDate: string; // 'YYYY-MM-DD'
  timeSlot: string;
  location: {
    type: 'studio' | 'on_location' | 'destination';
    address: string;
    city: string;
  };
  shootType: string;
  creativeBrief: string;
  moodboardLinks?: string[];
  pricing: {
    basePrice: number;
    addOnsTotal: number;
    serviceFee: number;
    tax: number;
    depositPaid: number;
    depositRequired?: number;
    studioEarnings?: number;
    platformCommission?: number;
    commissionRate?: number;
    totalAmount: number;
    balanceRemaining: number;
    paymentStatus: 'pending_deposit' | 'deposit_paid' | 'paid_in_full' | 'refunded';
  };
  status: BookingStatus;
  createdAt: string;
  timeline: BookingTimelineItem[];
  gallery?: DeliveredGallery;
}

export interface Message {
  id: string;
  bookingId?: string;
  senderId: string;
  receiverId: string;
  senderName: string;
  senderAvatar: string;
  content: string;
  timestamp: string;
  editedAt?: string;
  isRead: boolean;
  attachments?: { name: string; url: string; size: string }[];
}

export type UserRole = 'guest' | 'client' | 'creative';

export interface CurrentUser {
  id: string;
  name: string;
  role: UserRole;
  avatar: string;
  email: string;
  creativeId?: string; // If role is creative, points to creative entity
}
