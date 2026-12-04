import { Message } from '../types';

export const INITIAL_MESSAGES: Message[] = [
  {
    id: 'msg-1',
    bookingId: 'bk-101',
    senderId: 'usr-sophia-reed',
    receiverId: 'cr-julian-vance',
    senderName: 'Sophia Reed',
    senderAvatar: 'https://images.unsplash.com/photo-1544005313-94ddf0286df2?auto=format&fit=crop&w=150&q=80',
    content: 'Hi Julian! We just locked in Studio Daylight 4B in Paris for December 14th. The natural north light through the glass roof is breathtaking.',
    timestamp: '2026-11-19T10:14:00Z',
    isRead: true
  },
  {
    id: 'msg-2',
    bookingId: 'bk-101',
    senderId: 'cr-julian-vance',
    receiverId: 'usr-sophia-reed',
    senderName: 'Julian Vance',
    senderAvatar: 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80',
    content: 'Bonjour Sophia! Outstanding choice. Studio 4B has that exact soft falloff we need for the cashmere pieces. I will bring the Hasselblad H6D and 5 rolls of 120mm Portra 400 for our analog lookbook frames.',
    timestamp: '2026-11-19T10:28:00Z',
    isRead: true
  },
  {
    id: 'msg-3',
    bookingId: 'bk-101',
    senderId: 'usr-sophia-reed',
    receiverId: 'cr-julian-vance',
    senderName: 'Sophia Reed',
    senderAvatar: 'https://images.unsplash.com/photo-1544005313-94ddf0286df2?auto=format&fit=crop&w=150&q=80',
    content: 'Fantastic. Our stylist Camille will arrive at 08:30 AM to prep wardrobe. Looking forward to our call time at 10:00 AM!',
    timestamp: '2026-11-19T10:45:00Z',
    isRead: true
  },
  {
    id: 'msg-4',
    bookingId: 'bk-102',
    senderId: 'cr-elena-rostova',
    receiverId: 'usr-sophia-reed',
    senderName: 'Elena Rostova',
    senderAvatar: 'https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?auto=format&fit=crop&w=400&q=80',
    content: 'Hey Sophia, quick update from London! The drone shots over Somerset House look sublime in the morning mist. I am in the DaVinci color grading suite today polishing the 2.39:1 widescreen master.',
    timestamp: '2026-11-20T16:15:00Z',
    isRead: false
  }
];
