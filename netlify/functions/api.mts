import { randomBytes, randomUUID } from 'node:crypto';
import type { Config, Context } from '@netlify/functions';
import { getStore } from '@netlify/blobs';
import seed from '../../server/seed.json';

type DemoState = typeof seed & { currentUser: Record<string, unknown> };

const CLIENT_USER = {
  id: 'usr-sophia-reed',
  name: 'Ada Johnson',
  role: 'client',
  email: 'ada@example.test',
  avatar: seed.creatives[4]?.avatar || seed.creatives[0]?.avatar || '',
};

const EDIT_WINDOW_MS = 10 * 60 * 1000;
const memoryFallbackStore = new Map<string, { state: DemoState; expires: number }>();

function freshState(): DemoState {
  return {
    ...(structuredClone(seed) as typeof seed),
    currentUser: { ...CLIENT_USER },
  };
}

function fail(message: string, status = 400): never {
  throw Object.assign(new Error(message), { status });
}

function cleanText(v: unknown, name: string, max = 2000): string {
  if (typeof v !== 'string' || !v.trim() || v.length > max) {
    fail(`Enter a valid ${name}`);
  }
  return v.trim();
}

function todayLagos(): string {
  return new Intl.DateTimeFormat('en-CA', {
    timeZone: 'Africa/Lagos',
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).format(new Date());
}

async function readSession(token: string): Promise<{ state: DemoState; expires: number } | null> {
  try {
    const store = getStore('lensora-demo-sessions');
    const record = (await store.get(token, { type: 'json' })) as {
      state: DemoState;
      expires: number;
    } | null;
    if (!record || record.expires <= Date.now()) return null;
    return record;
  } catch {
    const local = memoryFallbackStore.get(token);
    if (!local || local.expires <= Date.now()) return null;
    return local;
  }
}

async function writeSession(token: string, state: DemoState): Promise<void> {
  const payload = { state, expires: Date.now() + 7 * 86_400_000 };
  try {
    const store = getStore('lensora-demo-sessions');
    await store.setJSON(token, payload);
  } catch {
    memoryFallbackStore.set(token, payload);
  }
}

export default async (req: Request, context: Context) => {
  const url = new URL(req.url);
  const pathname = url.pathname;

  if (req.method === 'GET' && pathname === '/api/health') {
    return Response.json(
      { ok: true, runtime: 'netlify-functions', storage: 'netlify-blobs' },
      { headers: { 'Cache-Control': 'no-store' } }
    );
  }

  // Signal to frontend AppContext that this deployment runs in Netlify standalone demo mode
  if (
    pathname === '/api/auth/me' ||
    pathname === '/api/discovery' ||
    pathname.startsWith('/api/discovery/')
  ) {
    return Response.json(
      { demoOnly: true, message: 'Hosted on Netlify Interactive Demo API.' },
      { status: 404, headers: { 'Cache-Control': 'no-store' } }
    );
  }

  try {
    let token = context.cookies.get('lensora_session') || '';
    const existing = token && /^[a-f0-9]{64}$/.test(token) ? await readSession(token) : null;

    let state: DemoState;
    if (!existing) {
      if (!(req.method === 'GET' && pathname === '/api/state')) {
        return Response.json(
          { error: 'Demo session expired. Reload to start again.' },
          { status: 401, headers: { 'Cache-Control': 'no-store' } }
        );
      }
      token = randomBytes(32).toString('hex');
      state = freshState();
      await writeSession(token, state);
      context.cookies.set({
        name: 'lensora_session',
        value: token,
        httpOnly: true,
        sameSite: 'Lax',
        path: '/',
        maxAge: 604800,
      });
    } else {
      state = existing.state;
    }

    if (req.method === 'GET' && pathname === '/api/state') {
      return Response.json(state, { headers: { 'Cache-Control': 'no-store' } });
    }

    if (req.method !== 'POST' && req.method !== 'PUT') {
      return Response.json({ error: 'Method not allowed' }, { status: 405 });
    }

    const body = (await req.json().catch(() => null)) as Record<string, unknown> | null;
    if (!body || typeof body !== 'object') {
      fail('Invalid JSON body');
    }

    let result: unknown = null;

    const ownBooking = () => {
      const b = state.bookings.find((item: any) => item.id === body.bookingId) as any;
      if (!b) fail('Booking not found', 404);
      const userRole = String(state.currentUser.role || 'client');
      const userId = String(state.currentUser.id || '');
      if (userRole === 'creative' ? b.creativeId !== userId : b.clientId !== userId) {
        fail('Access denied', 403);
      }
      return b;
    };

    const requireRole = (role: string) => {
      if (state.currentUser.role !== role) {
        fail(`Switch to the ${role} demo view first`, 403);
      }
    };

    switch (pathname) {
      case '/api/role': {
        if (body.role === 'client') {
          state.currentUser = { ...CLIENT_USER };
        } else if (body.role === 'creative') {
          const creative =
            state.creatives.find((c: any) => c.id === body.creativeId) ||
            state.creatives[0];
          state.currentUser = {
            id: creative.id,
            creativeId: creative.id,
            name: creative.name,
            role: 'creative',
            avatar: creative.avatar,
            email: 'studio@lensora.demo',
          };
        } else {
          fail('Unknown demo role');
        }
        break;
      }

      case '/api/reset': {
        state = freshState();
        break;
      }

      case '/api/bookings': {
        requireRole('client');
        const creative = state.creatives.find((c: any) => c.id === body.creativeId) as any;
        if (!creative) fail('Creative not found', 404);
        const pkg = creative.packages.find((p: any) => p.id === body.packageId) as any;
        if (!pkg) fail('Choose a package');

        const shootDate = cleanText(body.shootDate, 'shoot date', 10);
        if (
          !/^\d{4}-\d{2}-\d{2}$/.test(shootDate) ||
          Number.isNaN(Date.parse(shootDate)) ||
          shootDate < todayLagos()
        ) {
          fail('Choose today or a future date');
        }
        if (
          !creative.availabilitySchedule.acceptingBookings ||
          creative.availabilitySchedule.blackoutDates.includes(shootDate) ||
          !creative.availabilitySchedule.workingDays.includes(
            new Date(`${shootDate}T12:00:00Z`).getUTCDay()
          )
        ) {
          fail('Creative is unavailable on this date', 409);
        }

        const name = cleanText(body.clientName, 'name', 100);
        const email = cleanText(body.clientEmail, 'email', 254);
        const phone = cleanText(body.clientPhone, 'Nigerian phone number', 20);
        const address = cleanText(body.address, 'shoot address', 300);
        const brief = cleanText(body.creativeBrief, 'shoot brief', 2000);

        const id = randomUUID();
        const total = Number(pkg.price);
        const deposit = Math.round(total * 0.35);
        result = {
          id,
          bookingReference: `LEN-${id.slice(0, 8).toUpperCase()}`,
          source: 'Marketplace',
          creativeId: creative.id,
          creativeName: creative.name,
          creativeAvatar: creative.avatar,
          creativeCategory: creative.category,
          creativePhone: '+234 802 987 6543',
          clientId: CLIENT_USER.id,
          clientName: name,
          clientEmail: email,
          clientPhone: phone,
          packageId: pkg.id,
          packageName: pkg.name,
          packageDuration: pkg.durationHours,
          selectedAddOns: [],
          shootDate,
          timeSlot: '10:00 AM (WAT)',
          location: { type: 'on_location', city: creative.location.city, address },
          shootType: `${creative.category} shoot`,
          creativeBrief: brief,
          pricing: {
            basePrice: total,
            addOnsTotal: 0,
            serviceFee: 0,
            tax: 0,
            depositPaid: deposit,
            depositRequired: deposit,
            totalAmount: total,
            balanceRemaining: total - deposit,
            paymentStatus: 'deposit_paid',
          },
          status: 'confirmed',
          createdAt: new Date().toISOString(),
          timeline: [
            {
              timestamp: new Date().toISOString(),
              title: 'Demo booking confirmed',
              description: '35% deposit simulated. No money collected.',
              completed: true,
            },
          ],
        };
        (state.bookings as any[]).unshift(result);
        break;
      }

      case '/api/status': {
        requireRole('creative');
        const b = ownBooking();
        const nextMap: Record<string, string> = {
          confirmed: 'in_production',
          in_production: 'gallery_delivered',
          gallery_delivered: 'completed',
        };
        const expected = nextMap[b.status];
        if (body.status !== expected) {
          fail('Invalid booking status transition');
        }
        b.status = expected;
        b.timeline.push({
          timestamp: new Date().toISOString(),
          title: expected.replaceAll('_', ' '),
          description: 'Updated in Studio Cockpit demo.',
          completed: true,
        });
        if (expected === 'gallery_delivered' && !b.gallery) {
          const creative = state.creatives.find((c: any) => c.id === b.creativeId) as any;
          b.gallery = {
            status: 'delivered',
            title: `${b.clientName} — Sample Proofs`,
            coverPhoto: creative?.coverImage || '',
            deliveredAt: new Date().toISOString(),
            photos: (creative?.portfolio || []).map((p: any) => ({
              id: p.id,
              title: p.title,
              url: p.mediaUrl,
              favorite: false,
            })),
          };
        }
        break;
      }

      case '/api/messages': {
        const content = cleanText(body.content, 'message', 4000);
        const receiver = String(body.receiverId || '');
        const isClient = state.currentUser.role === 'client';
        if (isClient ? !state.creatives.some((c: any) => c.id === receiver) : receiver !== CLIENT_USER.id) {
          fail('Unknown recipient');
        }
        const msg = {
          id: randomUUID(),
          senderId: String(state.currentUser.id),
          receiverId: receiver,
          senderName: String(state.currentUser.name),
          senderAvatar: String(state.currentUser.avatar || ''),
          content,
          timestamp: new Date().toISOString(),
          isRead: false,
        };
        (state.messages as any[]).push(msg);
        result = msg;
        break;
      }

      case '/api/messages-edit': {
        const messageId = cleanText(body.messageId, 'messageId', 100);
        const content = cleanText(body.content, 'message', 4000);
        const msg = (state.messages as any[]).find((m) => m.id === messageId);
        if (!msg) fail('Message not found', 404);
        if (msg.senderId !== state.currentUser.id) fail('Access denied', 403);
        const ageMs = Date.now() - new Date(msg.timestamp).getTime();
        if (ageMs > EDIT_WINDOW_MS) {
          fail('Messages can only be edited within 10 minutes of sending.', 400);
        }
        msg.content = content;
        msg.editedAt = new Date().toISOString();
        result = msg;
        break;
      }

      case '/api/profile': {
        requireRole('creative');
        if (body.creativeId !== state.currentUser.id) fail('Access denied', 403);
        const creative = state.creatives.find((c: any) => c.id === body.creativeId) as any;
        if (!creative) fail('Creative not found', 404);
        if (typeof body.acceptingBookings === 'boolean') {
          creative.availabilitySchedule.acceptingBookings = body.acceptingBookings;
        }
        break;
      }

      case '/api/favorite': {
        requireRole('client');
        const b = ownBooking();
        const photo = b.gallery?.photos?.find((p: any) => p.id === body.photoId);
        if (!photo) fail('Photo not found', 404);
        photo.favorite = !photo.favorite;
        break;
      }

      case '/api/review': {
        requireRole('client');
        const b = ownBooking();
        if (!['gallery_delivered', 'completed'].includes(b.status)) {
          fail('Review after delivery');
        }
        if (!Number.isInteger(body.rating) || Number(body.rating) < 1 || Number(body.rating) > 5) {
          fail('Choose a rating');
        }
        const creative = state.creatives.find((c: any) => c.id === b.creativeId) as any;
        if (creative.reviews.some((r: any) => r.id === b.id)) {
          fail('This booking already has a review');
        }
        creative.reviews.push({
          id: b.id,
          authorName: state.currentUser.name,
          authorAvatar: state.currentUser.avatar,
          authorRole: 'Demo client',
          rating: body.rating,
          date: new Date().toISOString(),
          comment: cleanText(body.comment, 'review', 1000),
          shootType: b.shootType,
        });
        break;
      }

      default:
        return Response.json({ error: 'Not found' }, { status: 404 });
    }

    await writeSession(token, state);
    return Response.json({ state, result }, { headers: { 'Cache-Control': 'no-store' } });
  } catch (err: any) {
    const status = typeof err?.status === 'number' ? err.status : 500;
    return Response.json(
      { error: err?.status ? err.message : 'Unable to save demo state.' },
      { status, headers: { 'Cache-Control': 'no-store' } }
    );
  }
};

export const config: Config = {
  path: '/api/*',
};
