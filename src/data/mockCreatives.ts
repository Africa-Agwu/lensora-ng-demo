import { Creative } from '../types';

export const INITIAL_CREATIVES: Creative[] = [
  {
    id: 'cr-julian-vance',
    name: 'Julian Vance',
    handle: '@julian.vance',
    title: 'High Fashion & Editorial Photographer',
    avatar: 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80',
    coverImage: 'https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=1600&q=85',
    category: 'Editorial',
    serviceType: 'photography',
    skills: ['High Fashion', 'Studio Lighting', 'Medium Format', 'Creative Direction', 'Color Retouching'],
    location: {
      city: 'Paris & New York',
      country: 'France / USA',
      availableForTravel: true,
    },
    rating: 4.98,
    reviewCount: 78,
    completedShoots: 142,
    startingPrice: 1850,
    currency: 'USD',
    verified: true,
    featured: true,
    bio: 'Former Vogue Italia contributor and Harper’s Bazaar cover artist. Specializing in high-concept fashion editorials, avant-garde silhouettes, and timeless medium format film portraiture.',
    philosophy: 'Light is not just illumination; it is narrative architecture. Every frame should feel like a pause in an unspoken cinematic masterpiece.',
    gearBag: [
      {
        category: 'Cameras',
        items: ['Hasselblad H6D-100c', 'Leica M11 Rangefinder', 'Phase One XF IQ4 150MP']
      },
      {
        category: 'Lenses',
        items: ['Hasselblad HC 100mm f/2.2', 'Leica Noctilux-M 50mm f/0.95 ASPH', 'Schneider Kreuznach 80mm LS f/2.8']
      },
      {
        category: 'Lighting & Studio',
        items: ['Profoto Pro-11 2400 AirTTL', 'Briese Focus 140 Parabolic Umbrella', 'Broncolor Scoro 3200']
      }
    ],
    awards: [
      'International Photography Awards — 1st Place Editorial Fashion (2024)',
      'British Fashion Council — Visual Storyteller of the Year Nominee',
      'Prix de la Photographie Paris (PX3) Gold Award'
    ],
    socials: {
      instagram: 'https://instagram.com/julian.vance',
      website: 'https://julianvance.art'
    },
    packages: [
      {
        id: 'pkg-jv-1',
        name: 'The Editorial Lookbook & Cover Story',
        tagline: 'Ideal for designers, fashion labels, and high-profile magazine features.',
        price: 3200,
        durationHours: 6,
        turnaroundDays: 5,
        popular: true,
        deliverables: [
          'Full creative direction & moodboard development',
          '35 high-end color-graded & master retouched selects',
          'Online private client proofing gallery with 4K downloads',
          'Worldwide print & digital commercial usage license',
          'Dedicated digital tech & on-set lighting assistant included'
        ],
        addOns: [
          {
            id: 'addon-jv-rush',
            name: 'Express 48-Hour Delivery',
            price: 600,
            description: 'Guaranteed master gallery delivered within 48 hours of shoot wrap.'
          },
          {
            id: 'addon-jv-analog',
            name: 'Medium Format 120mm Film Rolls (5 rolls)',
            price: 450,
            description: 'Shot on Kodak Portra 400 with lab development & high-res drum scans.'
          },
          {
            id: 'addon-jv-stylist',
            name: 'Wardrobe Stylist & Hair/Makeup Team',
            price: 950,
            description: 'Full on-set luxury styling team for up to 4 distinct look changes.'
          }
        ]
      },
      {
        id: 'pkg-jv-2',
        name: 'Signature Portrait Session',
        tagline: 'Refined, striking portraits for artists, executives, and luxury personal branding.',
        price: 1850,
        durationHours: 3,
        turnaroundDays: 4,
        deliverables: [
          '15 master retouched portrait selects',
          'Studio or luxury architectural location of choice',
          'Personal branding commercial rights',
          'Online selection gallery with fast turnaround'
        ],
        addOns: [
          {
            id: 'addon-jv-rush-2',
            name: 'Express 48-Hour Delivery',
            price: 400,
            description: 'Priority queue turnaround for time-sensitive press releases.'
          },
          {
            id: 'addon-jv-print',
            name: 'Custom Hahnemühle Archival Fine Art Box (10 prints)',
            price: 350,
            description: 'Museum-grade 11x14 cotton rag prints delivered in a linen box.'
          }
        ]
      }
    ],
    portfolio: [
      {
        id: 'p-jv-1',
        title: 'Haute Couture No. 4',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=800&q=80',
        category: 'Editorial',
        clientName: 'Vogue France',
        year: '2025',
        aspect: 'portrait',
        exif: {
          camera: 'Hasselblad H6D-100c',
          lens: 'HC 100mm f/2.2',
          focalLength: '100mm',
          aperture: 'f/2.8',
          shutter: '1/250s',
          iso: '64'
        }
      },
      {
        id: 'p-jv-2',
        title: 'Silhouettes in Velvet & Bronze',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1490481651871-ab68de25d43d?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1490481651871-ab68de25d43d?auto=format&fit=crop&w=800&q=80',
        category: 'Fashion',
        clientName: 'Saint Laurent Campaign',
        year: '2025',
        aspect: 'portrait',
        exif: {
          camera: 'Leica M11',
          lens: 'Noctilux 50mm f/0.95',
          focalLength: '50mm',
          aperture: 'f/1.2',
          shutter: '1/500s',
          iso: '100'
        }
      },
      {
        id: 'p-jv-3',
        title: 'L’Ombre et La Lumière',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?auto=format&fit=crop&w=800&q=80',
        category: 'Editorial',
        clientName: 'Numéro Tokyo',
        year: '2024',
        aspect: 'portrait',
        exif: {
          camera: 'Phase One XF IQ4',
          lens: '80mm LS f/2.8',
          focalLength: '80mm',
          aperture: 'f/4.0',
          shutter: '1/160s',
          iso: '50'
        }
      },
      {
        id: 'p-jv-4',
        title: 'Modern Architecture of the Gown',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1529139574466-a303027c1d8b?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1529139574466-a303027c1d8b?auto=format&fit=crop&w=800&q=80',
        category: 'Fashion',
        clientName: 'Dior Fine Jewelry',
        year: '2024',
        aspect: 'landscape',
        exif: {
          camera: 'Hasselblad H6D-100c',
          lens: 'HC 50mm f/3.5 II',
          focalLength: '50mm',
          aperture: 'f/5.6',
          shutter: '1/125s',
          iso: '100'
        }
      }
    ],
    reviews: [
      {
        id: 'rev-jv-1',
        authorName: 'Camille de Montparnasse',
        authorAvatar: 'https://images.unsplash.com/photo-1544005313-94ddf0286df2?auto=format&fit=crop&w=150&q=80',
        authorRole: 'Creative Director, Atelier Paris',
        rating: 5,
        date: 'October 2025',
        comment: 'Julian delivered our SS26 international campaign flawlessly. His mastery of medium format depth and natural chiaroscuro gave our collection the exact museum-grade elegance we envisioned.',
        shootType: 'The Editorial Lookbook & Cover Story'
      },
      {
        id: 'rev-jv-2',
        authorName: 'Alexander Sterling',
        authorAvatar: 'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=150&q=80',
        authorRole: 'Founder, Sterling Partners',
        rating: 5,
        date: 'December 2025',
        comment: 'The portrait experience was unlike any standard executive shoot. Julian puts you at ease instantly and creates art rather than just business headshots. Worth every penny.',
        shootType: 'Signature Portrait Session'
      }
    ],
    availabilitySchedule: {
      workingDays: [1, 2, 3, 4, 5],
      blackoutDates: ['2026-12-24', '2026-12-25', '2026-12-31'],
      acceptingBookings: true
    }
  },
  {
    id: 'cr-elena-rostova',
    name: 'Elena Rostova',
    handle: '@elena.cinematic',
    title: 'Director of Photography & Commercial Cinematographer',
    avatar: 'https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?auto=format&fit=crop&w=400&q=80',
    coverImage: 'https://images.unsplash.com/photo-1485846234645-a62644f84728?auto=format&fit=crop&w=1600&q=85',
    category: 'Cinematography',
    serviceType: 'videography',
    skills: ['Cinema Cameras', 'Anamorphic Lenses', 'Color Grading', 'Brand Storytelling', 'Drone 6K'],
    location: {
      city: 'London & Milan',
      country: 'UK / Italy',
      availableForTravel: true,
    },
    rating: 4.99,
    reviewCount: 64,
    completedShoots: 98,
    startingPrice: 2400,
    currency: 'USD',
    verified: true,
    featured: true,
    bio: 'BAFTA-longlisted cinematographer and director crafting cinematic brand films, high-end commercial spots, and emotive narrative music videos using ARRI and RED cinema ecosystems.',
    philosophy: 'Movement conveys emotion faster than words. Every camera movement must breathe with the cadence of human experience.',
    gearBag: [
      {
        category: 'Cinema Cameras',
        items: ['ARRI Alexa Mini LF', 'RED V-Raptor 8K VV', 'Sony FX6 Cinema Line']
      },
      {
        category: 'Cinema Glass',
        items: ['Cooke Anamorphic /i Full Frame Plus Prime Set', 'ARRI Signature Primes', 'Atlas Orion 2X Anamorphic']
      },
      {
        category: 'Stabilization & Sound',
        items: ['DJI Ronin 2 Cinema Rig', 'EasyRig Vario 5 w/ Stabil', 'Sound Devices 833 Mixer with Schoeps Boom']
      }
    ],
    awards: [
      'Cannes Lions Bronze — Cinematography for Luxury Automotives (2025)',
      'BSC Emerging Cinematographer Award Winner',
      'Vimeo Staff Pick (x4)'
    ],
    socials: {
      vimeo: 'https://vimeo.com/elenarostova',
      instagram: 'https://instagram.com/elena.cinematic',
      website: 'https://elenarostova.film'
    },
    packages: [
      {
        id: 'pkg-er-brand',
        name: 'The Cinematic 4K Brand Film',
        tagline: 'Complete production of a bespoke 60-90 second cinema-grade brand manifesto.',
        price: 4800,
        durationHours: 8,
        turnaroundDays: 10,
        popular: true,
        deliverables: [
          'Full-day cinema shoot with 2-person production crew',
          '90-second Master Director Cut in DCI 4K (2.39:1 widescreen)',
          'Three vertical 9:16 cuts optimized for social channels',
          'Bespoke audio score licensing & sound design master',
          'Professional DaVinci Resolve color grade (ACES workflow)'
        ],
        addOns: [
          {
            id: 'addon-er-drone',
            name: 'Licensed FPV & Heavy-Lift 6K Drone Coverage',
            price: 850,
            description: 'Licensed aerial cinematographer for sweeping architectural & nature establishing shots.'
          },
          {
            id: 'addon-er-teleprompter',
            name: 'On-set 4K Prompter & Dedicated Audio Engineer',
            price: 550,
            description: 'Flawless dialogue capture and seamless script reading for founders and brand ambassadors.'
          }
        ]
      },
      {
        id: 'pkg-er-half',
        name: 'Half-Day Commercial Vignette',
        tagline: 'A focused production for high-impact social campaigns and product reveals.',
        price: 2600,
        durationHours: 4,
        turnaroundDays: 7,
        deliverables: [
          '4-hour shoot on Sony FX6 or ARRI Mini LF',
          'Two 30-second polished promo deliverables',
          'Licensed commercial score and sound effects',
          'DaVinci Resolve filmic color grading'
        ],
        addOns: [
          {
            id: 'addon-er-rush',
            name: 'Express 72-Hour Rough Cut Delivery',
            price: 500,
            description: 'Review first cut within 3 days.'
          }
        ]
      }
    ],
    portfolio: [
      {
        id: 'p-er-1',
        title: 'Solitude in Monochrome: The Artisan Reel',
        type: 'video',
        mediaUrl: 'https://images.unsplash.com/photo-1492691527719-9d1e07e534b4?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1492691527719-9d1e07e534b4?auto=format&fit=crop&w=800&q=80',
        videoUrl: 'https://assets.mixkit.co/videos/preview/mixkit-photographer-taking-pictures-of-a-model-in-a-studio-41480-large.mp4',
        category: 'Cinematography',
        clientName: 'Aston Martin Lagonda',
        year: '2025',
        aspect: 'landscape',
        exif: {
          camera: 'ARRI Alexa Mini LF',
          lens: 'Cooke Anamorphic 40mm',
          focalLength: '40mm',
          aperture: 'T2.3',
          shutter: '1/48s (180°)',
          iso: '800'
        }
      },
      {
        id: 'p-er-2',
        title: 'Echoes of the Mediterranean',
        type: 'video',
        mediaUrl: 'https://images.unsplash.com/photo-1518173946687-a4c8a383392e?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1518173946687-a4c8a383392e?auto=format&fit=crop&w=800&q=80',
        videoUrl: 'https://assets.mixkit.co/videos/preview/mixkit-set-of-plateaus-seen-from-the-sky-in-a-sunset-26070-large.mp4',
        category: 'Commercial & Brand',
        clientName: 'Aman Resorts Amalfi',
        year: '2025',
        aspect: 'landscape',
        exif: {
          camera: 'RED V-Raptor 8K',
          lens: 'Atlas Orion 65mm T2.0',
          focalLength: '65mm',
          aperture: 'T2.8',
          shutter: '1/48s',
          iso: '250'
        }
      },
      {
        id: 'p-er-3',
        title: 'Choreography of Light',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1508700115892-45ecd05ae2ad?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1508700115892-45ecd05ae2ad?auto=format&fit=crop&w=800&q=80',
        category: 'Music Videos',
        clientName: 'Sony Music UK',
        year: '2024',
        aspect: 'landscape',
        exif: {
          camera: 'ARRI Alexa Mini LF',
          lens: 'ARRI Signature Prime 35mm',
          focalLength: '35mm',
          aperture: 'T1.8',
          shutter: '1/48s',
          iso: '1600'
        }
      }
    ],
    reviews: [
      {
        id: 'rev-er-1',
        authorName: 'Marcus Lindqvist',
        authorAvatar: 'https://images.unsplash.com/photo-1500648767791-00dcc994a43e?auto=format&fit=crop&w=150&q=80',
        authorRole: 'Head of Brand, Polestar Global',
        rating: 5,
        date: 'November 2025',
        comment: 'Elena and her crew operate at the highest Hollywood level. The lighting, tone, and pacing in our launch film generated our most successful engagement metrics to date.',
        shootType: 'The Cinematic 4K Brand Film'
      }
    ],
    availabilitySchedule: {
      workingDays: [1, 2, 3, 4, 5, 6],
      blackoutDates: ['2026-11-28', '2026-11-29'],
      acceptingBookings: true
    }
  },
  {
    id: 'cr-mateo-silva',
    name: 'Mateo & Chloe Silva',
    handle: '@silva.weddings',
    title: 'Destination Wedding Photographers & Filmmakers',
    avatar: 'https://images.unsplash.com/photo-1522075469751-3a6694fb2f61?auto=format&fit=crop&w=400&q=80',
    coverImage: 'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1600&q=85',
    category: 'Weddings',
    serviceType: 'hybrid',
    skills: ['Destination Weddings', 'Documentary Hybrid', 'Super 8mm Film', 'Emotional Storytelling', 'Drone'],
    location: {
      city: 'Lake Como & Santorini',
      country: 'Italy / Greece',
      availableForTravel: true,
    },
    rating: 5.0,
    reviewCount: 112,
    completedShoots: 180,
    startingPrice: 3800,
    currency: 'USD',
    verified: true,
    featured: true,
    bio: 'Husband-and-wife duo documenting the world’s most breathtaking weddings. We blend fine-art documentary stills with authentic Kodak Super 8mm motion film for couples who value genuine emotional resonance.',
    philosophy: 'Weddings should not feel like an endless staged photoshoot. We preserve real laughter, quiet tears, and unscripted intimacy.',
    gearBag: [
      {
        category: 'Photo & Motion',
        items: ['Sony A1 Full Frame (x2)', 'Canon EOS R5 C', 'Beaulieu 4008 ZM Super 8mm Camera']
      },
      {
        category: 'Lenses',
        items: ['Sony GM 35mm f/1.4', 'Sony GM 50mm f/1.2', 'Canon RF 85mm f/1.2L USM']
      },
      {
        category: 'Audio & Drone',
        items: ['DJI Mavic 3 Cine 5.1K Apple ProRes', 'Tentacle Track E 32-bit Float Audio Recorders']
      }
    ],
    awards: [
      'Harper’s Bazaar Top Destination Wedding Photographer (2024 & 2025)',
      'Vogue Wedding Choice Award',
      'Junebug Weddings Best of the Best 2024'
    ],
    socials: {
      instagram: 'https://instagram.com/silva.weddings',
      website: 'https://silvaweddings.com'
    },
    packages: [
      {
        id: 'pkg-ms-full',
        name: 'The Villa Romance — Photo + Cinema Hybrid',
        tagline: 'Comprehensive two-artist coverage for luxury destination multi-day celebrations.',
        price: 5900,
        durationHours: 10,
        turnaroundDays: 14,
        popular: true,
        deliverables: [
          'Full 10-hour two-lead-artist coverage (Mateo photo + Chloe cinema)',
          '700+ meticulously color-graded high-resolution photos',
          '7-10 minute 4K Cinematic Highlight Wedding Film',
          'Full-length ceremony & speeches documentary film',
          'Super 8mm vintage film highlight roll embedded',
          'Luxury linen keepsake box with 50 fine art prints & engraved USB'
        ],
        addOns: [
          {
            id: 'addon-ms-welcome',
            name: 'Welcome Dinner / Rehearsal Shoot (3 Hours)',
            price: 1200,
            description: 'Photo and film coverage of your pre-wedding sunset cocktails and welcome dinner.'
          },
          {
            id: 'addon-ms-album',
            name: 'Handcrafted Italian Leather Flush Mount Album',
            price: 850,
            description: '30-page luxury custom-bound leather wedding album with foil debossing.'
          }
        ]
      },
      {
        id: 'pkg-ms-photo',
        name: 'Fine Art Wedding Photography Collection',
        tagline: 'Pure timeless stills coverage for single-day celebrations and intimate elopements.',
        price: 3800,
        durationHours: 8,
        turnaroundDays: 12,
        deliverables: [
          '8 hours of continuous photo documentary coverage',
          '500+ curated and retouched digital negatives',
          'Private password-protected proofing gallery with print ordering',
          'Full high-resolution print reproduction rights'
        ],
        addOns: [
          {
            id: 'addon-ms-engagement',
            name: 'Golden Hour Elopement or Engagement Session',
            price: 700,
            description: '2-hour intimate romantic shoot before the big day.'
          }
        ]
      }
    ],
    portfolio: [
      {
        id: 'p-ms-1',
        title: 'Sunset at Villa d’Este, Lake Como',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=800&q=80',
        category: 'Weddings',
        clientName: 'Sofia & Liam',
        year: '2025',
        aspect: 'landscape',
        exif: {
          camera: 'Sony A1',
          lens: 'FE 50mm f/1.2 GM',
          focalLength: '50mm',
          aperture: 'f/1.4',
          shutter: '1/2000s',
          iso: '100'
        }
      },
      {
        id: 'p-ms-2',
        title: 'Oia Cliffside Vows',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1583939003579-730e3918a45a?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1583939003579-730e3918a45a?auto=format&fit=crop&w=800&q=80',
        category: 'Weddings',
        clientName: 'Chloe & David',
        year: '2025',
        aspect: 'portrait',
        exif: {
          camera: 'Canon EOS R5 C',
          lens: 'RF 85mm f/1.2L',
          focalLength: '85mm',
          aperture: 'f/1.6',
          shutter: '1/1600s',
          iso: '125'
        }
      },
      {
        id: 'p-ms-3',
        title: 'First Dance Under Tuscan Lights',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1469371670807-013ccf25f16a?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1469371670807-013ccf25f16a?auto=format&fit=crop&w=800&q=80',
        category: 'Weddings',
        clientName: 'Elena & Matteo',
        year: '2024',
        aspect: 'landscape',
        exif: {
          camera: 'Sony A1',
          lens: 'FE 35mm f/1.4 GM',
          focalLength: '35mm',
          aperture: 'f/1.8',
          shutter: '1/250s',
          iso: '800'
        }
      }
    ],
    reviews: [
      {
        id: 'rev-ms-1',
        authorName: 'Victoria & James Kensington',
        authorAvatar: 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=150&q=80',
        authorRole: 'Bride & Groom, Lake Como',
        rating: 5,
        date: 'September 2025',
        comment: 'Booking Mateo & Chloe was the absolute best investment we made for our wedding. The Super 8mm film had our entire family sobbing in joy. The photos look straight out of Vogue Weddings.',
        shootType: 'The Villa Romance — Photo + Cinema Hybrid'
      }
    ],
    availabilitySchedule: {
      workingDays: [4, 5, 6, 0],
      blackoutDates: ['2026-12-20', '2026-12-21'],
      acceptingBookings: true
    }
  },
  {
    id: 'cr-kai-tanaka',
    name: 'Kai Tanaka',
    handle: '@kai.visuals',
    title: 'Architectural, Drone & Automotive Visual Artist',
    avatar: 'https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?auto=format&fit=crop&w=400&q=80',
    coverImage: 'https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=1600&q=85',
    category: 'Drone & Aerial',
    serviceType: 'hybrid',
    skills: ['Heavy Lift Drone', 'Automotive Tracking', 'Architectural Stills', 'Twilight Long Exposures', 'Commercial Aerials'],
    location: {
      city: 'Tokyo & Los Angeles',
      country: 'Japan / USA',
      availableForTravel: true,
    },
    rating: 4.96,
    reviewCount: 52,
    completedShoots: 110,
    startingPrice: 2100,
    currency: 'USD',
    verified: true,
    featured: true,
    bio: 'Pioneering drone visual artist and architectural photographer known for precision perspectives, twilight neon aesthetics, and high-speed automotive chase tracking.',
    philosophy: 'Perspective shifts consciousness. When you elevate the viewpoint beyond ordinary sight, architecture and motion reveal their secret geometry.',
    gearBag: [
      {
        category: 'Drones & Aerial',
        items: ['DJI Inspire 3 with Zenmuse X9-8K Air', 'Custom FPV Cinema Drone with RED Komodo-X', 'DJI Mavic 3 Pro Cine']
      },
      {
        category: 'Architectural Stills',
        items: ['Nikon Z9 with PC NIKKOR 19mm f/4E ED Tilt-Shift', 'Sony A7R V with 24mm Tilt-Shift']
      }
    ],
    awards: [
      'New York Drone Film Festival — Best Aerial Cinematography',
      'Architectural Digest Featured Visualist',
      'Red Bull Illume Semifinalist'
    ],
    socials: {
      youtube: 'https://youtube.com/@kaitanakavisuals',
      instagram: 'https://instagram.com/kai.visuals'
    },
    packages: [
      {
        id: 'pkg-kt-aerial',
        name: 'The Architectural & Aerial Grand Showcase',
        tagline: 'Precision 8K aerials and tilt-shift architectural portfolio for luxury developments.',
        price: 3400,
        durationHours: 6,
        turnaroundDays: 5,
        deliverables: [
          'FAA Part 107 & JCAB certified commercial aerial flights',
          '20 high-res tilt-shift architectural twilight stills',
          '60-second 8K ProRes aerial video reel with sound design',
          'Full global commercial marketing and broadcast rights'
        ],
        addOns: [
          {
            id: 'addon-kt-fpv',
            name: 'FPV Interior Flythrough Experience',
            price: 750,
            description: 'Micro-drone one-shot flythrough from exterior terrace through interior corridors.'
          }
        ]
      }
    ],
    portfolio: [
      {
        id: 'p-kt-1',
        title: 'Shinjuku Twilight Geometry',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1503899036084-c55cdd92da26?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1503899036084-c55cdd92da26?auto=format&fit=crop&w=800&q=80',
        category: 'Drone & Aerial',
        clientName: 'Mori Building Co.',
        year: '2025',
        aspect: 'landscape',
        exif: {
          camera: 'Zenmuse X9-8K Air',
          lens: 'DL 24mm F2.8 LS ASPH',
          focalLength: '24mm',
          aperture: 'f/4.0',
          shutter: '1/60s',
          iso: '400'
        }
      },
      {
        id: 'p-kt-2',
        title: 'Porsche GT3 RS in the Mojave Canyon',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=800&q=80',
        category: 'Commercial & Brand',
        clientName: 'Porsche North America',
        year: '2025',
        aspect: 'landscape',
        exif: {
          camera: 'Nikon Z9',
          lens: 'NIKKOR Z 70-200mm f/2.8 VR S',
          focalLength: '135mm',
          aperture: 'f/3.2',
          shutter: '1/1250s',
          iso: '160'
        }
      }
    ],
    reviews: [
      {
        id: 'rev-kt-1',
        authorName: 'Kenzo Takahashi',
        authorAvatar: 'https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?auto=format&fit=crop&w=150&q=80',
        authorRole: 'Chief Architect, K-Architects Tokyo',
        rating: 5,
        date: 'October 2025',
        comment: 'Kai captured our latest glass tower in Ginza with technical brilliance. The convergence correction and twilight balance were flawless.',
        shootType: 'The Architectural & Aerial Grand Showcase'
      }
    ],
    availabilitySchedule: {
      workingDays: [1, 2, 3, 4, 5, 6],
      blackoutDates: [],
      acceptingBookings: true
    }
  },
  {
    id: 'cr-amara-oke',
    name: 'Amara Oke',
    handle: '@amara.fineart',
    title: 'Celebrity Portrait & Music Video Visualist',
    avatar: 'https://images.unsplash.com/photo-1531746020798-e6953c6e8e04?auto=format&fit=crop&w=400&q=80',
    coverImage: 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=1600&q=85',
    category: 'Portraits',
    serviceType: 'hybrid',
    skills: ['Skin Retouching', 'Rich Melanin Grading', 'Celebrity Stills', 'Bold Color Palettes', 'Music Video Direction'],
    location: {
      city: 'London & Lagos',
      country: 'UK / Nigeria',
      availableForTravel: true,
    },
    rating: 4.97,
    reviewCount: 47,
    completedShoots: 84,
    startingPrice: 1950,
    currency: 'USD',
    verified: true,
    featured: false,
    bio: 'Celebrated portraitist known for radiant skin tones, sculptural studio lighting, and album art for Grammy-nominated musicians across Afrobeats, Neo-Soul, and Jazz.',
    philosophy: 'Human skin is a living canvas reflecting spirit, ancestry, and power. My work honors depth, glow, and authentic presence.',
    gearBag: [
      {
        category: 'Camera & Glass',
        items: ['Canon EOS R5 II', 'Canon RF 50mm f/1.2L', 'Canon RF 135mm f/1.8L IS']
      },
      {
        category: 'Studio Lighting',
        items: ['Elinchrom FIVE Monolights', 'Deep Silver Umbrella with Diffuser', 'Nanlite Forza 500B LED Spot']
      }
    ],
    awards: [
      'Sony World Photography Awards — Portraiture Shortlist',
      'The Face Magazine Emerging Creative Class of 2024'
    ],
    socials: {
      instagram: 'https://instagram.com/amara.fineart'
    },
    packages: [
      {
        id: 'pkg-ao-portrait',
        name: 'The Crown Portrait Experience',
        tagline: 'Tailored luxury portrait session with dedicated skin-tone master retouching.',
        price: 2200,
        durationHours: 4,
        turnaroundDays: 4,
        popular: true,
        deliverables: [
          '4-hour private studio session',
          '20 high-resolution magazine-ready master retouched files',
          'Professional on-site makeup artist & hair touchups',
          'Album cover & press editorial distribution rights'
        ],
        addOns: [
          {
            id: 'addon-ao-rush',
            name: '24-Hour Urgent Press Turnaround',
            price: 500,
            description: 'Top 5 selects delivered in 24 hours.'
          }
        ]
      }
    ],
    portfolio: [
      {
        id: 'p-ao-1',
        title: 'Golden Radiance No. 2',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=800&q=80',
        category: 'Portraits',
        clientName: 'Billboard Magazine UK',
        year: '2025',
        aspect: 'portrait',
        exif: {
          camera: 'Canon EOS R5 II',
          lens: 'RF 85mm f/1.2L',
          focalLength: '85mm',
          aperture: 'f/1.4',
          shutter: '1/320s',
          iso: '100'
        }
      }
    ],
    reviews: [
      {
        id: 'rev-ao-1',
        authorName: 'Seyi Adeleke',
        authorAvatar: 'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=150&q=80',
        authorRole: 'Artist Manager, AfroWave Music',
        rating: 5,
        date: 'January 2026',
        comment: 'Amara made our artist feel like royalty from the minute she walked onto set. The resulting album art is iconic.',
        shootType: 'The Crown Portrait Experience'
      }
    ],
    availabilitySchedule: {
      workingDays: [2, 3, 4, 5, 6],
      blackoutDates: [],
      acceptingBookings: true
    }
  },
  {
    id: 'cr-soren-lind',
    name: 'Søren Lind',
    handle: '@soren.commercial',
    title: 'Nordic Minimalist & Luxury Brand Filmmaker',
    avatar: 'https://images.unsplash.com/photo-1500648767791-00dcc994a43e?auto=format&fit=crop&w=400&q=80',
    coverImage: 'https://images.unsplash.com/photo-1441974231531-c6227db76b6e?auto=format&fit=crop&w=1600&q=85',
    category: 'Commercial & Brand',
    serviceType: 'videography',
    skills: ['Minimalist Aesthetic', 'Product Cinematography', 'Macro 4K', 'Atmospheric Natural Light'],
    location: {
      city: 'Copenhagen & Stockholm',
      country: 'Denmark / Sweden',
      availableForTravel: true,
    },
    rating: 4.95,
    reviewCount: 39,
    completedShoots: 65,
    startingPrice: 2800,
    currency: 'USD',
    verified: true,
    featured: false,
    bio: 'Copenhagen-based filmmaker known for restrained Nordic aesthetics, tactile material closeups, and quiet, mesmerizing visual rhythms for minimalist lifestyle and luxury timepiece brands.',
    philosophy: 'Subtlety speaks louder than noise. The texture of linen, the sweep of a second hand, the breath of Scandinavian wind.',
    gearBag: [
      {
        category: 'Cinema',
        items: ['RED Komodo-X 6K', 'Laowa 24mm f/14 2X Macro Probe Lens', 'Zeiss Supreme Primes']
      }
    ],
    awards: ['Nordic Design Awards — Best Campaign Film (2025)'],
    socials: {
      vimeo: 'https://vimeo.com/sorenlind'
    },
    packages: [
      {
        id: 'pkg-sl-product',
        name: 'The Tactile Luxury Product Showcase',
        tagline: 'High-speed macro and moody cinema for premium goods, horology, and fragrances.',
        price: 3600,
        durationHours: 8,
        turnaroundDays: 8,
        deliverables: [
          'Studio high-speed tabletop macro lighting setup',
          '45-second 4K Cinema Brand Cut with bespoke sound design',
          'Four 15-second product micro-stories',
          'Full digital and commercial broadcast release'
        ],
        addOns: []
      }
    ],
    portfolio: [
      {
        id: 'p-sl-1',
        title: 'Horology: Seconds in Silence',
        type: 'image',
        mediaUrl: 'https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=1600&q=85',
        thumbnailUrl: 'https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=800&q=80',
        category: 'Commercial & Brand',
        clientName: 'Skagen Horology',
        year: '2025',
        aspect: 'landscape',
        exif: {
          camera: 'RED Komodo-X',
          lens: 'Laowa 24mm Macro Probe',
          focalLength: '24mm',
          aperture: 'f/8.0',
          shutter: '1/96s',
          iso: '800'
        }
      }
    ],
    reviews: [],
    availabilitySchedule: {
      workingDays: [1, 2, 3, 4],
      blackoutDates: [],
      acceptingBookings: true
    }
  }
];
