import { useEffect, useMemo, useRef, useState } from 'react';
import { ArrowLeft, Check, Pencil, Search, Send, X } from 'lucide-react';
import { useApp } from '../context/AppContext';

const EDIT_WINDOW_MS = 10 * 60 * 1000;

function isWithinEditWindow(timestampIso: string, nowMs: number): boolean {
  const sentMs = new Date(timestampIso).getTime();
  if (Number.isNaN(sentMs)) return false;
  return nowMs - sentMs <= EDIT_WINDOW_MS;
}

const FALLBACK_AVATAR =
  'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80';

function formatChatTime(iso?: string): string {
  if (!iso) return '';
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return '';
  const now = new Date();
  const sameDay = d.toDateString() === now.toDateString();
  if (sameDay) {
    return d.toLocaleTimeString('en-NG', {
      timeZone: 'Africa/Lagos',
      hour: '2-digit',
      minute: '2-digit',
    });
  }
  return d.toLocaleDateString('en-NG', {
    timeZone: 'Africa/Lagos',
    month: 'short',
    day: 'numeric',
  });
}

export function MessagesView() {
  const a = useApp();
  const [draft, setDraft] = useState('');
  const [search, setSearch] = useState('');
  const [editingId, setEditingId] = useState<string | null>(null);
  const [editDraft, setEditDraft] = useState('');
  const [editSaving, setEditSaving] = useState(false);
  const [nowMs, setNowMs] = useState(() => Date.now());
  const mobileChatOpen = Boolean(a.activeContactId);
  const logRef = useRef<HTMLDivElement>(null);
  const refreshRef = useRef(a.refreshMessages);

  useEffect(() => {
    const timer = window.setInterval(() => setNowMs(Date.now()), 15_000);
    return () => window.clearInterval(timer);
  }, []);

  useEffect(() => {
    refreshRef.current = a.refreshMessages;
  }, [a.refreshMessages]);

  // Fallback sync ONLY if SignalR WebSocket happens to be disconnected
  useEffect(() => {
    if (a.mode !== 'production' || a.currentUser.role === 'guest' || a.realtimeConnected) {
      return;
    }
    const timer = window.setInterval(() => {
      void refreshRef.current();
    }, 30000);
    return () => window.clearInterval(timer);
  }, [a.mode, a.currentUser.role, a.realtimeConnected]);

  const myPartyId =
    a.mode === 'production' && a.currentUser.role === 'creative'
      ? a.currentUser.creativeId || a.currentUser.id
      : a.currentUser.id;

  const contacts = useMemo(() => {
    const raw: { id: string; name: string; avatar: string; subtitle?: string }[] =
      a.mode === 'demo'
        ? a.currentUser.role === 'client'
          ? a.creatives.map((c) => ({
              id: c.id,
              name: c.name,
              avatar: c.avatar || FALLBACK_AVATAR,
              subtitle: c.category,
            }))
          : [
              {
                id: 'usr-sophia-reed',
                name: 'Ada Johnson',
                avatar: a.creatives[4]?.avatar || FALLBACK_AVATAR,
                subtitle: 'Demo Client',
              },
            ]
        : a.currentUser.role === 'client'
        ? a.creatives.map((c) => ({
            id: c.id,
            name: c.name,
            avatar: c.avatar || FALLBACK_AVATAR,
            subtitle: c.category,
          }))
        : (() => {
            const byId = new Map<
              string,
              { id: string; name: string; avatar: string; subtitle?: string }
            >();
            for (const t of a.threads) {
              if (!byId.has(t.customerUserId)) {
                byId.set(t.customerUserId, {
                  id: t.customerUserId,
                  name: t.customerName || 'Client',
                  avatar: FALLBACK_AVATAR,
                  subtitle: t.subject,
                });
              }
            }
            for (const b of a.bookings) {
              if (!byId.has(b.clientId)) {
                byId.set(b.clientId, {
                  id: b.clientId,
                  name: b.clientName || 'Booked Client',
                  avatar: FALLBACK_AVATAR,
                  subtitle: b.packageName,
                });
              }
            }
            return Array.from(byId.values());
          })();

    // Attach last message preview + timestamp and sort newest chats first
    const enriched = raw.map((c) => {
      const chatMsgs = a.messages
        .filter(
          (m) =>
            (m.senderId === myPartyId && m.receiverId === c.id) ||
            (m.senderId === c.id && m.receiverId === myPartyId)
        )
        .sort(
          (x, y) =>
            new Date(x.timestamp).getTime() - new Date(y.timestamp).getTime()
        );
      const lastMsg = chatMsgs[chatMsgs.length - 1];
      return {
        ...c,
        lastMsg,
        lastTimeMs: lastMsg ? new Date(lastMsg.timestamp).getTime() : 0,
      };
    });

    enriched.sort((x, y) => y.lastTimeMs - x.lastTimeMs);

    if (!search.trim()) return enriched;
    const q = search.trim().toLowerCase();
    return enriched.filter(
      (c) =>
        c.name.toLowerCase().includes(q) ||
        (c.lastMsg?.content || '').toLowerCase().includes(q)
    );
  }, [a.mode, a.currentUser.role, a.creatives, a.threads, a.bookings, a.messages, myPartyId, search]);

  const activeContact =
    contacts.find((c) => c.id === a.activeContactId) || contacts[0];

  const activeMessages = useMemo(() => {
    if (!activeContact) return [];
    return a.messages
      .filter(
        (m) =>
          (m.senderId === myPartyId && m.receiverId === activeContact.id) ||
          (m.senderId === activeContact.id && m.receiverId === myPartyId)
      )
      .sort(
        (x, y) =>
          new Date(x.timestamp).getTime() - new Date(y.timestamp).getTime()
      );
  }, [a.messages, activeContact, myPartyId]);

  useEffect(() => {
    if (logRef.current) {
      logRef.current.scrollTop = logRef.current.scrollHeight;
    }
  }, [activeMessages.length, activeContact?.id, mobileChatOpen]);

  if (a.mode === 'production' && a.currentUser.role === 'guest') {
    return (
      <div className="page-shell">
        <div className="empty-state">
          <h2>Sign in to message creatives</h2>
          <p>
            Discuss shoot briefs, dates, and deliverables directly on Lensora without
            exposing private phone numbers.
          </p>
          <button className="primary" onClick={a.openAuthModal}>
            Sign in
          </button>
        </div>
      </div>
    );
  }

  if (!contacts.length && !search) {
    return (
      <div className="page-shell">
        <p className="eyebrow">CHATS</p>
        <h1>Messages</h1>
        <div className="empty-state">
          <h3>No conversations yet</h3>
          <p>
            {a.currentUser.role === 'creative'
              ? 'When clients message your studio or book a package, their conversations will appear here.'
              : 'Browse creatives and open a profile to start a conversation.'}
          </p>
          {a.currentUser.role === 'client' && (
            <button className="primary" onClick={() => a.setCurrentView('explore')}>
              Find a creative
            </button>
          )}
        </div>
      </div>
    );
  }

  const selectChat = (contactId: string) => {
    a.setActiveContactId(contactId);
    setDraft('');
  };

  const handleBackMobile = () => {
    a.setActiveContactId(null);
  };

  const submit = (e: React.FormEvent) => {
    e.preventDefault();
    const text = draft.trim();
    if (!text || !activeContact) return;
    // Clear input immediately and dispatch in background
    setDraft('');
    void a.sendMessage(activeContact.id, text);
  };

  return (
    <div className="page-shell wa-shell">
      <div className={`wa-header-intro ${mobileChatOpen ? 'wa-hide-mobile' : ''}`}>
        <div style={{ display: 'flex', alignItems: 'center', gap: '10px', flexWrap: 'wrap' }}>
          <p className="eyebrow" style={{ margin: 0 }}>
            CHATS
          </p>
          {a.mode === 'production' && (
            <span
              className="status-badge"
              style={{
                fontSize: '0.68rem',
                padding: '2px 8px',
                borderColor: a.realtimeConnected ? 'rgba(72,187,120,.45)' : 'rgba(225,188,112,.35)',
                color: a.realtimeConnected ? '#7ee2a8' : '#e1bc70',
              }}
            >
              {a.realtimeConnected ? '● Live' : 'Connecting live…'}
            </span>
          )}
        </div>
        <h1>Messages</h1>
      </div>

      <div
        className={`wa-layout ${
          mobileChatOpen ? 'wa-mobile-chat-active' : 'wa-mobile-list-active'
        }`}
      >
        {/* LEFT SIDEBAR (DESKTOP) / FULL CHAT LIST (MOBILE) */}
        <aside className="wa-sidebar" aria-label="Chats">
          <div className="wa-search-box">
            <Search size={16} />
            <input
              aria-label="Search chats"
              placeholder="Search chats…"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>

          <div className="wa-chat-list">
            {contacts.map((c) => {
              const isSelected = activeContact?.id === c.id;
              const previewText = c.lastMsg
                ? `${c.lastMsg.senderId === myPartyId ? 'You: ' : ''}${
                    c.lastMsg.content
                  }`
                : c.subtitle || 'Tap to start chatting';

              return (
                <button
                  type="button"
                  key={c.id}
                  className="wa-chat-item"
                  aria-pressed={isSelected}
                  onClick={() => selectChat(c.id)}
                >
                  <img src={c.avatar || FALLBACK_AVATAR} alt="" />
                  <div className="wa-chat-meta">
                    <div className="wa-chat-top">
                      <strong>{c.name}</strong>
                      <time>{formatChatTime(c.lastMsg?.timestamp)}</time>
                    </div>
                    <p className="wa-chat-preview">{previewText}</p>
                  </div>
                </button>
              );
            })}
            {!contacts.length && (
              <p className="muted" style={{ padding: '16px', textAlign: 'center' }}>
                No chats match &ldquo;{search}&rdquo;.
              </p>
            )}
          </div>
        </aside>

        {/* RIGHT CONVERSATION PANE (DESKTOP) / FULL-SCREEN CHAT (MOBILE) */}
        {activeContact ? (
          <section className="wa-thread" aria-label={`Chat with ${activeContact.name}`}>
            <header className="wa-thread-head">
              <button
                type="button"
                className="wa-back-btn"
                aria-label="Back to chats"
                onClick={handleBackMobile}
              >
                <ArrowLeft size={20} />
              </button>
              <img src={activeContact.avatar || FALLBACK_AVATAR} alt="" />
              <div style={{ minWidth: 0 }}>
                <h2>{activeContact.name}</h2>
                {activeContact.subtitle && (
                  <p className="muted" style={{ margin: 0, fontSize: '0.78rem' }}>
                    {activeContact.subtitle}
                  </p>
                )}
              </div>
            </header>

            <div className="wa-log" ref={logRef} role="log" aria-live="polite">
              {activeMessages.map((m) => {
                const isMine = m.senderId === myPartyId;
                const isOptimistic = m.id.startsWith('opt-');
                const canEdit =
                  isMine &&
                  !isOptimistic &&
                  isWithinEditWindow(m.timestamp, nowMs);
                const isEditing = editingId === m.id;

                return (
                  <article
                    key={m.id}
                    className={isMine ? 'bubble mine' : 'bubble'}
                  >
                    {isEditing ? (
                      <form
                        onSubmit={async (e) => {
                          e.preventDefault();
                          const nextText = editDraft.trim();
                          if (!nextText) return;
                          setEditSaving(true);
                          try {
                            await a.editMessage(m.id, nextText);
                            setEditingId(null);
                          } finally {
                            setEditSaving(false);
                          }
                        }}
                        style={{ display: 'flex', flexDirection: 'column', gap: '8px' }}
                      >
                        <input
                          autoFocus
                          maxLength={4000}
                          value={editDraft}
                          onChange={(e) => setEditDraft(e.target.value)}
                          onKeyDown={(e) => {
                            if (e.key === 'Escape') {
                              setEditingId(null);
                            }
                          }}
                          style={{ padding: '7px 10px', fontSize: '0.9rem' }}
                        />
                        <div style={{ display: 'flex', gap: '6px', justifyContent: 'flex-end' }}>
                          <button
                            type="button"
                            className="secondary"
                            style={{ padding: '4px 9px', fontSize: '0.76rem' }}
                            disabled={editSaving}
                            onClick={() => setEditingId(null)}
                          >
                            <X size={13} /> Cancel
                          </button>
                          <button
                            type="submit"
                            className="primary"
                            style={{ padding: '4px 10px', fontSize: '0.76rem' }}
                            disabled={editSaving || !editDraft.trim()}
                          >
                            <Check size={13} /> {editSaving ? 'Saving…' : 'Save'}
                          </button>
                        </div>
                      </form>
                    ) : (
                      <>
                        <p>{m.content}</p>
                        <small className="wa-bubble-time" style={{ display: 'flex', justifyContent: 'flex-end', alignItems: 'center', gap: '8px' }}>
                          <span>
                            {formatChatTime(m.timestamp)}
                            {m.editedAt && ' · Edited'}
                            {isMine && (
                              <span style={{ marginLeft: '6px' }}>
                                {isOptimistic ? '· Sending' : '· ✓'}
                              </span>
                            )}
                          </span>
                          {canEdit && (
                            <button
                              type="button"
                              aria-label="Edit message"
                              title="Edit within 10 minutes"
                              onClick={() => {
                                setEditingId(m.id);
                                setEditDraft(m.content);
                              }}
                              style={{
                                display: 'inline-flex',
                                alignItems: 'center',
                                gap: '3px',
                                fontSize: '0.72rem',
                                color: '#e1bc70',
                                padding: '1px 4px',
                              }}
                            >
                              <Pencil size={11} /> Edit
                            </button>
                          )}
                        </small>
                      </>
                    )}
                  </article>
                );
              })}
              {!activeMessages.length && (
                <div className="empty-state" style={{ margin: 'auto' }}>
                  <h3>Say hello to {activeContact.name}</h3>
                  <p>Share your shoot idea, date, or ask a question.</p>
                </div>
              )}
            </div>

            <form className="message-compose" onSubmit={submit}>
              <label className="sr-only" htmlFor="message-input">
                Type a message
              </label>
              <input
                id="message-input"
                maxLength={4000}
                value={draft}
                onChange={(e) => setDraft(e.target.value)}
                placeholder="Type a message…"
                autoComplete="off"
              />
              <button
                type="submit"
                className="primary"
                disabled={!draft.trim()}
                aria-label="Send message"
              >
                <Send size={16} /> Send
              </button>
            </form>
          </section>
        ) : (
          <section className="wa-thread wa-empty-thread">
            <div className="empty-state" style={{ margin: 'auto' }}>
              <h3>Select a chat</h3>
              <p>Pick a conversation from the left to view messages.</p>
            </div>
          </section>
        )}
      </div>
    </div>
  );
}
