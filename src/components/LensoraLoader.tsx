import React from 'react';
import { Camera } from 'lucide-react';

interface LensoraLoaderProps {
  message?: string;
  subtitle?: string;
  showSkeletons?: boolean;
}

export const LensoraLoader: React.FC<LensoraLoaderProps> = ({
  message = 'Curating studios & portfolios',
  subtitle = 'Preparing creatives, packages, and availability…',
  showSkeletons = true,
}) => {
  return (
    <div className="lensora-loader-screen" role="status" aria-live="polite">
      <div className="lensora-loader-hero">
        <div className="aperture-wrap" aria-hidden="true">
          <div className="aperture-glow" />
          <svg
            className="aperture-ring-outer"
            viewBox="0 0 120 120"
            fill="none"
            xmlns="http://www.w3.org/2000/svg"
          >
            <circle
              cx="60"
              cy="60"
              r="54"
              stroke="rgba(225, 188, 112, 0.22)"
              strokeWidth="1.5"
              strokeDasharray="6 6"
            />
            <path
              d="M60 6 A54 54 0 0 1 114 60"
              stroke="#e1bc70"
              strokeWidth="2.5"
              strokeLinecap="round"
            />
            <path
              d="M60 114 A54 54 0 0 1 6 60"
              stroke="rgba(225, 188, 112, 0.65)"
              strokeWidth="2.5"
              strokeLinecap="round"
            />
          </svg>
          <svg
            className="aperture-ring-inner"
            viewBox="0 0 90 90"
            fill="none"
            xmlns="http://www.w3.org/2000/svg"
          >
            <circle
              cx="45"
              cy="45"
              r="36"
              stroke="rgba(255, 255, 255, 0.14)"
              strokeWidth="1"
            />
            <path
              d="M45 9 A36 36 0 0 1 76.17 27"
              stroke="#f0cf8a"
              strokeWidth="2"
              strokeLinecap="round"
            />
            <path
              d="M45 81 A36 36 0 0 1 13.83 63"
              stroke="#f0cf8a"
              strokeWidth="2"
              strokeLinecap="round"
            />
          </svg>
          <div className="aperture-center">
            <Camera size={24} />
          </div>
        </div>

        <div className="lensora-loader-brand">
          lensora<span>NG</span>
        </div>
        <h1 className="lensora-loader-title">{message}</h1>
        <p className="lensora-loader-subtitle">{subtitle}</p>
        <div className="lensora-progress-track" aria-hidden="true">
          <div className="lensora-progress-bar" />
        </div>
      </div>

      {showSkeletons && (
        <div className="skeleton-grid" aria-hidden="true">
          {[0, 1, 2].map((idx) => (
            <div className="skeleton-card" key={idx}>
              <div className="skeleton-media skeleton-shimmer" />
              <div className="skeleton-body">
                <div className="skeleton-line short skeleton-shimmer" />
                <div className="skeleton-line title skeleton-shimmer" />
                <div className="skeleton-line medium skeleton-shimmer" />
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
