import React, { useState } from 'react';
import { 
  Star, 
  MapPin, 
  ShieldCheck, 
  ArrowRight, 
  Camera, 
  Video, 
  Plane, 
  Sparkles,
  ChevronLeft,
  ChevronRight
} from 'lucide-react';
import { Creative } from '../types';
import { useApp } from '../context/AppContext';

interface CreativeCardProps {
  creative: Creative;
}

export const CreativeCard: React.FC<CreativeCardProps> = ({ creative }) => {
  const { setSelectedCreativeId, openBookingModal } = useApp();
  const [activePhotoIdx, setActivePhotoIdx] = useState(0);

  // Use cover + portfolio images for cycling preview
  const previewImages = [
    creative.coverImage,
    ...creative.portfolio.map(p => p.mediaUrl)
  ].slice(0, 4);

  const nextPhoto = (e: React.MouseEvent) => {
    e.stopPropagation();
    setActivePhotoIdx((prev) => (prev + 1) % previewImages.length);
  };

  const prevPhoto = (e: React.MouseEvent) => {
    e.stopPropagation();
    setActivePhotoIdx((prev) => (prev - 1 + previewImages.length) % previewImages.length);
  };

  return (
    <div 
      onClick={() => setSelectedCreativeId(creative.id)}
      className="group relative bg-lensora-900/90 rounded-2xl border border-lensora-800 hover:border-gold-500/40 overflow-hidden shadow-dark-float transition-all duration-300 hover:-translate-y-1.5 flex flex-col cursor-pointer"
    >
      {/* Visual Showcase / Image Slider */}
      <div className="relative aspect-[4/3] w-full overflow-hidden bg-lensora-950">
        <img
          src={previewImages[activePhotoIdx]}
          alt={creative.name}
          className="w-full h-full object-cover transition-transform duration-700 group-hover:scale-105"
        />

        {/* Gradient Overlay */}
        <div className="absolute inset-0 bg-gradient-to-t from-lensora-950 via-transparent to-black/30 pointer-events-none" />

        {/* Top Badges */}
        <div className="absolute top-3 left-3 right-3 flex items-center justify-between pointer-events-none">
          <div className="flex items-center gap-1.5 bg-lensora-950/80 backdrop-blur-md px-2.5 py-1 rounded-full border border-white/10 text-xs font-medium text-white">
            {creative.serviceType === 'videography' ? (
              <Video className="w-3.5 h-3.5 text-gold-400" />
            ) : creative.serviceType === 'hybrid' ? (
              <Sparkles className="w-3.5 h-3.5 text-gold-400" />
            ) : (
              <Camera className="w-3.5 h-3.5 text-gold-400" />
            )}
            <span className="capitalize">{creative.category}</span>
          </div>

          {creative.verified && (
            <div className="flex items-center gap-1 bg-gold-500/90 backdrop-blur-md px-2 py-0.5 rounded-full text-[11px] font-bold text-lensora-950 shadow-glow-sm">
              <ShieldCheck className="w-3.5 h-3.5" />
              <span>Vetted Pro</span>
            </div>
          )}
        </div>

        {/* Image Carousel Controls on hover */}
        {previewImages.length > 1 && (
          <div className="absolute inset-x-2 top-1/2 -translate-y-1/2 flex justify-between opacity-0 group-hover:opacity-100 transition-opacity pointer-events-auto">
            <button
              onClick={prevPhoto}
              className="w-8 h-8 rounded-full bg-lensora-950/70 hover:bg-lensora-950 text-white flex items-center justify-center backdrop-blur-sm border border-white/10 transition-colors"
              aria-label="Previous portfolio image"
            >
              <ChevronLeft className="w-4 h-4" />
            </button>
            <button
              onClick={nextPhoto}
              className="w-8 h-8 rounded-full bg-lensora-950/70 hover:bg-lensora-950 text-white flex items-center justify-center backdrop-blur-sm border border-white/10 transition-colors"
              aria-label="Next portfolio image"
            >
              <ChevronRight className="w-4 h-4" />
            </button>
          </div>
        )}

        {/* Dots indicator */}
        <div className="absolute bottom-3 left-0 right-0 flex justify-center gap-1.5 pointer-events-none">
          {previewImages.map((_, idx) => (
            <span
              key={idx}
              className={`h-1.5 rounded-full transition-all duration-300 ${
                activePhotoIdx === idx ? 'w-5 bg-gold-400' : 'w-1.5 bg-white/40'
              }`}
            />
          ))}
        </div>
      </div>

      {/* Content Body */}
      <div className="p-5 flex-1 flex flex-col justify-between">
        <div>
          {/* Header & Rating */}
          <div className="flex items-start justify-between gap-3 mb-2">
            <div className="flex items-center gap-2.5">
              <img
                src={creative.avatar}
                alt={creative.name}
                className="w-10 h-10 rounded-full object-cover border border-gold-500/40"
              />
              <div>
                <h3 className="text-white font-serif font-bold text-lg leading-tight group-hover:text-gold-300 transition-colors">
                  {creative.name}
                </h3>
                <span className="text-xs text-lensora-400">{creative.handle}</span>
              </div>
            </div>

            <div className="flex items-center gap-1 bg-lensora-800/80 px-2 py-1 rounded-md text-xs font-semibold text-white border border-lensora-700">
              <Star className="w-3.5 h-3.5 text-gold-400 fill-gold-400" />
              <span>{creative.rating.toFixed(2)}</span>
              <span className="text-lensora-400 font-normal">({creative.reviewCount})</span>
            </div>
          </div>

          {/* Subtitle / Bio snippet */}
          <p className="text-xs text-lensora-300 line-clamp-2 mt-2 leading-relaxed">
            {creative.title} — {creative.bio}
          </p>

          {/* Location & Travel */}
          <div className="flex items-center gap-2 mt-3 text-xs text-lensora-400">
            <MapPin className="w-3.5 h-3.5 text-gold-500/80 shrink-0" />
            <span className="truncate">{creative.location.city}</span>
            {creative.location.availableForTravel && (
              <span className="flex items-center gap-1 text-[11px] text-lensora-400 bg-lensora-800/60 px-2 py-0.5 rounded-full shrink-0">
                <Plane className="w-3 h-3 text-gold-400" /> Travel Ready
              </span>
            )}
          </div>

          {/* Skills / Gear Tags */}
          <div className="flex flex-wrap gap-1.5 mt-3">
            {creative.skills.slice(0, 3).map((skill, idx) => (
              <span
                key={idx}
                className="text-[10px] px-2 py-0.5 rounded-md bg-lensora-800 text-lensora-300 border border-lensora-700/60"
              >
                {skill}
              </span>
            ))}
            {creative.skills.length > 3 && (
              <span className="text-[10px] px-1.5 py-0.5 text-lensora-400">
                +{creative.skills.length - 3}
              </span>
            )}
          </div>
        </div>

        {/* Pricing & Footer Actions */}
        <div className="pt-4 mt-4 border-t border-lensora-800 flex items-center justify-between gap-2">
          <div>
            <span className="text-[10px] uppercase tracking-wider text-lensora-400 block">Starting from</span>
            <div className="text-white font-bold text-base">
              ${creative.startingPrice.toLocaleString()}
              <span className="text-xs text-lensora-400 font-normal"> / session</span>
            </div>
          </div>

          <div className="flex items-center gap-2">
            <button
              onClick={(e) => {
                e.stopPropagation();
                openBookingModal(creative);
              }}
              className="px-3.5 py-2 rounded-lg bg-gradient-to-r from-gold-600 to-gold-500 hover:from-gold-500 hover:to-gold-400 text-lensora-950 text-xs font-bold transition-all shadow-glow-sm hover:shadow-glow-gold flex items-center gap-1.5"
            >
              <span>Book</span>
              <ArrowRight className="w-3.5 h-3.5" />
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};
