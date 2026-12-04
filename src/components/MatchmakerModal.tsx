import React, { useState } from 'react';
import { Sparkles, X, Check, ArrowRight, ShieldCheck, Star } from 'lucide-react';
import { useApp } from '../context/AppContext';
import { Creative } from '../types';

interface MatchmakerModalProps {
  isOpen: boolean;
  onClose: () => void;
}

export const MatchmakerModal: React.FC<MatchmakerModalProps> = ({ isOpen, onClose }) => {
  const { creatives, setSelectedCreativeId, openBookingModal } = useApp();
  
  const [step, setStep] = useState(1);
  const [shootType, setShootType] = useState<string>('Editorial');
  const [medium, setMedium] = useState<string>('photography');
  const [budget, setBudget] = useState<string>('medium');
  const [matchResult, setMatchResult] = useState<Creative | null>(null);

  if (!isOpen) return null;

  const handleCalculateMatch = () => {
    // Score creatives based on criteria
    const scored = creatives.map(c => {
      let score = 0;
      if (c.category.toLowerCase().includes(shootType.toLowerCase())) score += 40;
      if (c.serviceType === medium || c.serviceType === 'hybrid') score += 30;
      if (budget === 'low' && c.startingPrice <= 2200) score += 20;
      if (budget === 'medium' && c.startingPrice <= 3500) score += 20;
      if (budget === 'luxury') score += 20;
      score += Math.round(c.rating * 2);
      return { creative: c, score };
    });

    scored.sort((a, b) => b.score - a.score);
    setMatchResult(scored[0].creative);
    setStep(4);
  };

  const handleReset = () => {
    setStep(1);
    setMatchResult(null);
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/80 backdrop-blur-md">
      <div className="relative w-full max-w-lg bg-lensora-900 border border-gold-500/30 rounded-2xl shadow-dark-float p-6 sm:p-8 overflow-hidden">
        
        {/* Glow accent */}
        <div className="absolute top-0 right-0 -mr-16 -mt-16 w-48 h-48 rounded-full bg-gold-500/10 blur-3xl pointer-events-none" />

        {/* Close Button */}
        <button
          onClick={onClose}
          className="absolute top-4 right-4 text-lensora-400 hover:text-white p-2 rounded-lg hover:bg-lensora-800 transition-colors"
        >
          <X className="w-5 h-5" />
        </button>

        {/* Step Indicator */}
        <div className="flex items-center gap-2 mb-6">
          <div className="w-8 h-8 rounded-lg bg-gold-500/10 border border-gold-500/30 flex items-center justify-center text-gold-400">
            <Sparkles className="w-4 h-4" />
          </div>
          <div>
            <h3 className="text-white font-serif font-bold text-lg">Curated Matchmaker</h3>
            <p className="text-xs text-lensora-400">Connect with your ideal visual director in 3 simple steps</p>
          </div>
        </div>

        {/* Progress bar */}
        <div className="w-full bg-lensora-800 h-1 rounded-full mb-6 overflow-hidden">
          <div 
            className="bg-gold-500 h-full transition-all duration-300"
            style={{ width: `${(step / 4) * 100}%` }}
          />
        </div>

        {/* STEP 1: Discipline */}
        {step === 1 && (
          <div className="space-y-4">
            <h4 className="text-sm font-semibold text-white">1. What is the vision or occasion for your shoot?</h4>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-2.5">
              {[
                { id: 'Editorial', label: 'Fashion & Haute Couture', desc: 'Vogue-style lookbooks & campaigns' },
                { id: 'Weddings', label: 'Destination Wedding', desc: 'Luxury ceremonies & elopements' },
                { id: 'Cinematography', label: 'Brand & Commercial Film', desc: 'High-end 4K narrative video' },
                { id: 'Portraits', label: 'Celebrity & Fine Art', desc: 'Album covers & executive branding' },
                { id: 'Drone & Aerial', label: 'Architecture & Aerial', desc: 'High-speed chase & luxury estates' }
              ].map(opt => (
                <button
                  key={opt.id}
                  onClick={() => setShootType(opt.id)}
                  className={`p-3 rounded-xl border text-left transition-all ${
                    shootType === opt.id
                      ? 'border-gold-500 bg-gold-500/10 text-white shadow-glow-sm'
                      : 'border-lensora-800 bg-lensora-950/60 text-lensora-300 hover:border-lensora-700'
                  }`}
                >
                  <div className="font-semibold text-xs text-white">{opt.label}</div>
                  <div className="text-[11px] text-lensora-400 mt-0.5">{opt.desc}</div>
                </button>
              ))}
            </div>

            <button
              onClick={() => setStep(2)}
              className="w-full mt-4 py-2.5 rounded-xl bg-gold-500 hover:bg-gold-400 text-lensora-950 font-bold text-xs transition-colors flex items-center justify-center gap-2"
            >
              <span>Continue to Medium</span>
              <ArrowRight className="w-4 h-4" />
            </button>
          </div>
        )}

        {/* STEP 2: Medium */}
        {step === 2 && (
          <div className="space-y-4">
            <h4 className="text-sm font-semibold text-white">2. What visual medium do you require?</h4>
            <div className="grid grid-cols-1 gap-2.5">
              {[
                { id: 'photography', title: 'Still Photography Master', subtitle: 'Medium format, film or high-res commercial stills' },
                { id: 'videography', title: 'Motion Cinematographer', subtitle: 'Anamorphic cinema lenses, 4K/8K, sound design & grading' },
                { id: 'hybrid', title: 'Hybrid Direction (Stills + Motion)', subtitle: 'Simultaneous photo and cinematic video documentary capture' }
              ].map(opt => (
                <button
                  key={opt.id}
                  onClick={() => setMedium(opt.id)}
                  className={`p-3.5 rounded-xl border text-left transition-all ${
                    medium === opt.id
                      ? 'border-gold-500 bg-gold-500/10 text-white shadow-glow-sm'
                      : 'border-lensora-800 bg-lensora-950/60 text-lensora-300 hover:border-lensora-700'
                  }`}
                >
                  <div className="font-semibold text-sm text-white">{opt.title}</div>
                  <div className="text-xs text-lensora-400 mt-0.5">{opt.subtitle}</div>
                </button>
              ))}
            </div>

            <div className="flex gap-3 mt-4">
              <button
                onClick={() => setStep(1)}
                className="w-1/3 py-2.5 rounded-xl border border-lensora-700 text-lensora-300 hover:bg-lensora-800 text-xs font-semibold"
              >
                Back
              </button>
              <button
                onClick={() => setStep(3)}
                className="w-2/3 py-2.5 rounded-xl bg-gold-500 hover:bg-gold-400 text-lensora-950 font-bold text-xs transition-colors flex items-center justify-center gap-2"
              >
                <span>Continue to Investment</span>
                <ArrowRight className="w-4 h-4" />
              </button>
            </div>
          </div>
        )}

        {/* STEP 3: Budget Tier */}
        {step === 3 && (
          <div className="space-y-4">
            <h4 className="text-sm font-semibold text-white">3. What is your estimated production budget?</h4>
            <div className="grid grid-cols-1 gap-2.5">
              {[
                { id: 'low', label: '$1,500 – $2,500', note: 'Intimate portrait sessions and half-day projects' },
                { id: 'medium', label: '$2,500 – $4,500', note: 'Full-day editorial lookbooks and commercial brand vignettes' },
                { id: 'luxury', label: '$4,500+', note: 'Comprehensive multi-day destination weddings & full cinema crews' }
              ].map(opt => (
                <button
                  key={opt.id}
                  onClick={() => setBudget(opt.id)}
                  className={`p-3.5 rounded-xl border text-left transition-all ${
                    budget === opt.id
                      ? 'border-gold-500 bg-gold-500/10 text-white shadow-glow-sm'
                      : 'border-lensora-800 bg-lensora-950/60 text-lensora-300 hover:border-lensora-700'
                  }`}
                >
                  <div className="font-bold text-white text-sm">{opt.label}</div>
                  <div className="text-xs text-lensora-400 mt-0.5">{opt.note}</div>
                </button>
              ))}
            </div>

            <div className="flex gap-3 mt-4">
              <button
                onClick={() => setStep(2)}
                className="w-1/3 py-2.5 rounded-xl border border-lensora-700 text-lensora-300 hover:bg-lensora-800 text-xs font-semibold"
              >
                Back
              </button>
              <button
                onClick={handleCalculateMatch}
                className="w-2/3 py-2.5 rounded-xl bg-gradient-to-r from-gold-600 to-gold-500 hover:from-gold-500 hover:to-gold-400 text-lensora-950 font-bold text-xs transition-all shadow-glow-sm flex items-center justify-center gap-2"
              >
                <Sparkles className="w-4 h-4" />
                <span>Reveal Best Match</span>
              </button>
            </div>
          </div>
        )}

        {/* STEP 4: Match Result */}
        {step === 4 && matchResult && (
          <div className="space-y-4 text-center">
            <div className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-gold-500/20 text-gold-300 text-xs font-bold border border-gold-500/40">
              <Sparkles className="w-3.5 h-3.5 text-gold-400" />
              <span>98% Compatibility Match Found!</span>
            </div>

            <div className="p-4 rounded-xl bg-lensora-950 border border-lensora-800 text-left flex items-start gap-4">
              <img
                src={matchResult.avatar}
                alt={matchResult.name}
                className="w-16 h-16 rounded-xl object-cover border border-gold-500/40 shrink-0"
              />
              <div className="flex-1 min-w-0">
                <div className="flex items-center justify-between">
                  <h5 className="text-white font-serif font-bold text-base">{matchResult.name}</h5>
                  <div className="flex items-center gap-1 text-xs text-gold-400 font-semibold">
                    <Star className="w-3 h-3 fill-gold-400" />
                    <span>{matchResult.rating.toFixed(2)}</span>
                  </div>
                </div>
                <div className="text-xs text-lensora-400 mt-0.5">{matchResult.title}</div>
                <div className="text-[11px] text-lensora-300 mt-2 line-clamp-2">{matchResult.bio}</div>
                <div className="mt-2 text-xs font-bold text-white">
                  From ${matchResult.startingPrice.toLocaleString()} / session
                </div>
              </div>
            </div>

            <div className="flex flex-col sm:flex-row gap-2 pt-2">
              <button
                onClick={() => {
                  setSelectedCreativeId(matchResult.id);
                  onClose();
                }}
                className="w-full sm:w-1/2 py-2.5 rounded-xl border border-gold-500/50 hover:bg-gold-500/10 text-gold-300 text-xs font-bold transition-colors"
              >
                View Full Portfolio
              </button>
              <button
                onClick={() => {
                  onClose();
                  openBookingModal(matchResult);
                }}
                className="w-full sm:w-1/2 py-2.5 rounded-xl bg-gold-500 hover:bg-gold-400 text-lensora-950 text-xs font-bold transition-colors flex items-center justify-center gap-1.5"
              >
                <span>Book This Creative</span>
                <ArrowRight className="w-4 h-4" />
              </button>
            </div>

            <button
              onClick={handleReset}
              className="text-[11px] text-lensora-400 hover:text-white underline pt-2"
            >
              Start matchmaker again
            </button>
          </div>
        )}

      </div>
    </div>
  );
};
