import { Booking } from '../types';

export const INITIAL_BOOKINGS: Booking[] = [
  {
    id: 'bk-101',
    bookingReference: 'LEN-89421',
    creativeId: 'cr-julian-vance',
    creativeName: 'Julian Vance',
    creativeAvatar: 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80',
    creativeCategory: 'Editorial',
    clientId: 'usr-sophia-reed',
    clientName: 'Sophia Reed',
    clientEmail: 'sophia.reed@atelier-lumiere.com',
    clientPhone: '+1 (555) 392-8190',
    packageId: 'pkg-jv-1',
    packageName: 'The Editorial Lookbook & Cover Story',
    packageDuration: 6,
    selectedAddOns: [
      {
        id: 'addon-jv-rush',
        name: 'Express 48-Hour Delivery',
        price: 600
      },
      {
        id: 'addon-jv-analog',
        name: 'Medium Format 120mm Film Rolls (5 rolls)',
        price: 450
      }
    ],
    shootDate: '2026-12-14',
    timeSlot: '10:00 AM - 04:00 PM',
    location: {
      type: 'studio',
      address: 'Studio Daylight 4B, 18 Rue du Faubourg Saint-Honoré',
      city: 'Paris'
    },
    shootType: 'Autumn/Winter Capsule Collection Campaign',
    creativeBrief: 'Editorial shoot focusing on textured cashmere, architectural trench coats, and sharp high-contrast lighting against brutalist concrete studio backdrops.',
    moodboardLinks: ['https://pin.it/editorial-moodboard-capsule'],
    pricing: {
      basePrice: 3200,
      addOnsTotal: 1050,
      serviceFee: 150,
      tax: 220,
      depositPaid: 1500,
      totalAmount: 4620,
      balanceRemaining: 3120,
      paymentStatus: 'deposit_paid'
    },
    status: 'confirmed',
    createdAt: '2026-11-18T14:32:00Z',
    timeline: [
      {
        timestamp: '2026-11-18 14:32',
        title: 'Booking Requested & Deposit Secured',
        description: 'Deposit of $1,500 held in Lensora Escrow.',
        completed: true
      },
      {
        timestamp: '2026-11-19 09:15',
        title: 'Creative Accepted & Production Call Held',
        description: 'Julian Vance accepted the brief and confirmed studio location.',
        completed: true
      },
      {
        timestamp: '2026-12-14 10:00',
        title: 'Shoot Day Scheduled',
        description: 'Call time 10:00 AM at Studio Daylight 4B, Paris.',
        completed: false
      },
      {
        timestamp: '2026-12-16',
        title: 'Master Gallery Delivery',
        description: 'Express 48-hour retouched gallery turnaround.',
        completed: false
      }
    ]
  },
  {
    id: 'bk-102',
    bookingReference: 'LEN-76203',
    creativeId: 'cr-elena-rostova',
    creativeName: 'Elena Rostova',
    creativeAvatar: 'https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?auto=format&fit=crop&w=400&q=80',
    creativeCategory: 'Cinematography',
    clientId: 'usr-sophia-reed',
    clientName: 'Sophia Reed',
    clientEmail: 'sophia.reed@atelier-lumiere.com',
    clientPhone: '+1 (555) 392-8190',
    packageId: 'pkg-er-brand',
    packageName: 'The Cinematic 4K Brand Film',
    packageDuration: 8,
    selectedAddOns: [
      {
        id: 'addon-er-drone',
        name: 'Licensed FPV & Heavy-Lift 6K Drone Coverage',
        price: 850
      }
    ],
    shootDate: '2026-11-10',
    timeSlot: '08:00 AM - 05:00 PM',
    location: {
      type: 'on_location',
      address: 'Somerset House & River Thames North Bank',
      city: 'London'
    },
    shootType: 'Global Brand Anthem & Architectural Manifesto',
    creativeBrief: 'High production cinema spot featuring early morning fog, moving camera track, and dynamic anamorphic lens flares.',
    pricing: {
      basePrice: 4800,
      addOnsTotal: 850,
      serviceFee: 200,
      tax: 280,
      depositPaid: 6130,
      totalAmount: 6130,
      balanceRemaining: 0,
      paymentStatus: 'paid_in_full'
    },
    status: 'in_production',
    createdAt: '2026-10-25T11:00:00Z',
    timeline: [
      {
        timestamp: '2026-10-25 11:00',
        title: 'Booking Confirmed',
        description: 'Contract executed and 100% payment funded to Escrow.',
        completed: true
      },
      {
        timestamp: '2026-11-10 08:00',
        title: 'Principal Photography Wrapped',
        description: 'Captured 8 hours on ARRI Alexa Mini LF + Inspire 3 Drone.',
        completed: true
      },
      {
        timestamp: '2026-11-15 16:00',
        title: 'Post-Production & DaVinci Resolve Grade',
        description: 'Elena is currently color grading in ACES and finishing sound mix.',
        completed: true
      },
      {
        timestamp: '2026-11-25',
        title: 'Estimated Master 4K Delivery',
        description: 'Director cut link will be unlocked in your Client Gallery portal.',
        completed: false
      }
    ]
  },
  {
    id: 'bk-103',
    bookingReference: 'LEN-55109',
    creativeId: 'cr-mateo-silva',
    creativeName: 'Mateo & Chloe Silva',
    creativeAvatar: 'https://images.unsplash.com/photo-1522075469751-3a6694fb2f61?auto=format&fit=crop&w=400&q=80',
    creativeCategory: 'Weddings',
    clientId: 'usr-sophia-reed',
    clientName: 'Sophia Reed',
    clientEmail: 'sophia.reed@atelier-lumiere.com',
    clientPhone: '+1 (555) 392-8190',
    packageId: 'pkg-ms-full',
    packageName: 'The Villa Romance — Photo + Cinema Hybrid',
    packageDuration: 10,
    selectedAddOns: [
      {
        id: 'addon-ms-album',
        name: 'Handcrafted Italian Leather Flush Mount Album',
        price: 850
      }
    ],
    shootDate: '2026-09-18',
    timeSlot: '01:00 PM - 11:00 PM',
    location: {
      type: 'destination',
      address: 'Villa Balbianello, Tremezzina',
      city: 'Lake Como, Italy'
    },
    shootType: 'Lake Como Destination Wedding & Sunset Reception',
    creativeBrief: 'Intimate villa ceremony overlooking the lake followed by boat ride and candlelit garden reception.',
    pricing: {
      basePrice: 5900,
      addOnsTotal: 850,
      serviceFee: 250,
      tax: 300,
      depositPaid: 7300,
      totalAmount: 7300,
      balanceRemaining: 0,
      paymentStatus: 'paid_in_full'
    },
    status: 'gallery_delivered',
    createdAt: '2026-07-12T09:00:00Z',
    timeline: [
      {
        timestamp: '2026-07-12',
        title: 'Booking Confirmed',
        description: 'Villa Balbianello date reserved.',
        completed: true
      },
      {
        timestamp: '2026-09-18',
        title: 'Wedding Day Successfully Documented',
        description: 'Mateo & Chloe captured 10 hours of stills and Super 8 motion.',
        completed: true
      },
      {
        timestamp: '2026-10-02',
        title: 'Delivered Full Client Gallery',
        description: '640 master photos and 4K Highlight Film available to download.',
        completed: true
      }
    ],
    gallery: {
      status: 'delivered',
      title: 'Sophia & William — Lake Como Elegance',
      coverPhoto: 'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1600&q=85',
      downloadUrl: '#download-gallery-zip',
      pinCode: '7492',
      deliveredAt: '2026-10-02',
      videos: [
        {
          id: 'vid-del-1',
          title: 'Cinematic 4K Wedding Highlight Film',
          videoUrl: 'https://assets.mixkit.co/videos/preview/mixkit-set-of-plateaus-seen-from-the-sky-in-a-sunset-26070-large.mp4',
          duration: '8:42 min',
          thumbnail: 'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=800&q=80'
        }
      ],
      photos: [
        {
          id: 'gp-1',
          title: 'The Balcony Kiss over Como Waters',
          url: 'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1600&q=85',
          favorite: true
        },
        {
          id: 'gp-2',
          title: 'Bridal Portrait in Chantilly Lace',
          url: 'https://images.unsplash.com/photo-1583939003579-730e3918a45a?auto=format&fit=crop&w=1600&q=85',
          favorite: true
        },
        {
          id: 'gp-3',
          title: 'Twilight Garden Dance under Festoon Bulbs',
          url: 'https://images.unsplash.com/photo-1469371670807-013ccf25f16a?auto=format&fit=crop&w=1600&q=85',
          favorite: false
        },
        {
          id: 'gp-4',
          title: 'Wooden Riva Boat Crossing',
          url: 'https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=1600&q=85',
          favorite: true
        },
        {
          id: 'gp-5',
          title: 'Exchange of Vows at the Loggia',
          url: 'https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=1600&q=85',
          favorite: false
        },
        {
          id: 'gp-6',
          title: 'Champagne Tower Celebration',
          url: 'https://images.unsplash.com/photo-1520854221256-17451cc331bf?auto=format&fit=crop&w=1600&q=85',
          favorite: true
        }
      ]
    }
  }
];
