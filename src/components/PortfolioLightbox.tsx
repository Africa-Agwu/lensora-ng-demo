import { useEffect, useRef } from 'react';
import type { PortfolioItem } from '../types';

function toEmbedUrl(rawUrl: string): string | null {
  try {
    const u = new URL(rawUrl);
    const host = u.hostname.toLowerCase();
    if (host.includes('youtube.com')) {
      const v = u.searchParams.get('v');
      if (v) return `https://www.youtube.com/embed/${v}`;
      if (u.pathname.startsWith('/shorts/')) {
        return `https://www.youtube.com/embed/${u.pathname.replace('/shorts/', '')}`;
      }
    }
    if (host === 'youtu.be') {
      const id = u.pathname.replace('/', '');
      if (id) return `https://www.youtube.com/embed/${id}`;
    }
    if (host.includes('vimeo.com')) {
      const id = u.pathname.split('/').filter(Boolean).pop();
      if (id && /^\d+$/.test(id)) return `https://player.vimeo.com/video/${id}`;
    }
  } catch {
    return null;
  }
  return null;
}

export function PortfolioLightbox({
  item,
  onClose,
}: {
  item: PortfolioItem | null;
  onClose: () => void;
}) {
  const dialog = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    dialog.current?.showModal();
    const old = document.body.style.overflow;
    document.body.style.overflow = 'hidden';
    return () => {
      document.body.style.overflow = old;
    };
  }, []);

  if (!item) return null;

  const videoSource = item.videoUrl || item.mediaUrl;
  const embedUrl = item.type === 'video' ? toEmbedUrl(videoSource) : null;

  return (
    <dialog
      ref={dialog}
      className="booking-dialog media-dialog"
      aria-label="Portfolio media preview"
      onCancel={onClose}
    >
      <div className="dialog-head">
        <div>
          <p className="eyebrow">
            {item.category.toUpperCase()} · {item.year}
          </p>
          <h2>{item.title}</h2>
        </div>
        <button
          className="close-button"
          onClick={onClose}
          aria-label="Close preview"
        >
          ×
        </button>
      </div>
      <div className="dialog-content">
        {item.type === 'video' ? (
          embedUrl ? (
            <div style={{ position: 'relative', paddingTop: '56.25%' }}>
              <iframe
                src={embedUrl}
                title={item.title}
                allow="autoplay; fullscreen; picture-in-picture"
                allowFullScreen
                style={{
                  position: 'absolute',
                  inset: 0,
                  width: '100%',
                  height: '100%',
                  border: 0,
                  borderRadius: '8px',
                }}
              />
            </div>
          ) : (
            <video
              src={videoSource}
              poster={item.thumbnailUrl}
              controls
              autoPlay
              playsInline
              style={{ width: '100%', maxHeight: '65dvh', borderRadius: '8px' }}
            />
          )
        ) : (
          <img src={item.mediaUrl} alt={item.title} />
        )}
        {item.clientName && (
          <p className="muted" style={{ marginTop: '0.75rem' }}>
            Client / Project: {item.clientName}
          </p>
        )}
      </div>
    </dialog>
  );
}
