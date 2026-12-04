import React from 'react';
import { AppProvider, useApp } from './context/AppContext';
import { Navbar } from './components/Navbar';
import { Footer } from './components/Footer';
import { StudioSidebarShell } from './components/StudioSidebarShell';
import { ExploreView } from './views/ExploreView';
import { CreativeProfileView } from './views/CreativeProfileView';
import { ClientDashboardView } from './views/ClientDashboardView';
import { CreativeDashboardView } from './views/CreativeDashboardView';
import { ClientGalleryView } from './views/ClientGalleryView';
import { MessagesView } from './views/MessagesView';
import { NotificationsView } from './views/NotificationsView';
import { HowItWorksView } from './views/HowItWorksView';
import { BookingModal } from './components/BookingModal';
import { AuthModal } from './components/AuthModal';
import { PortfolioLightbox } from './components/PortfolioLightbox';
import { LensoraLoader } from './components/LensoraLoader';

const MainContent: React.FC = () => {
  const {
    loading,
    creatives,
    currentUser,
    error,
    clearError,
    retry,
    currentView,
    selectedCreativeId,
    bookingModalData,
    closeBookingModal,
    authModalOpen,
    closeAuthModal,
    lightboxMedia,
    closeLightbox,
    activeGalleryBookingId,
  } = useApp();

  if (loading && creatives.length === 0) {
    return <LensoraLoader />;
  }

  const isCreativeWorkspace = currentUser.role === 'creative';

  const renderView = () => {
    if (selectedCreativeId) {
      return <CreativeProfileView creativeId={selectedCreativeId} />;
    }

    if (currentView === 'client-gallery' && activeGalleryBookingId) {
      return <ClientGalleryView bookingId={activeGalleryBookingId} />;
    }

    switch (currentView) {
      case 'client-dashboard':
        return <ClientDashboardView />;
      case 'creative-dashboard':
        return <CreativeDashboardView />;
      case 'messages':
        return <MessagesView />;
      case 'notifications':
        return <NotificationsView />;
      case 'how-it-works':
        return <HowItWorksView />;
      case 'explore':
      default:
        return <ExploreView />;
    }
  };

  return (
    <div className="min-h-screen flex flex-col bg-lensora-950 text-lensora-100 font-sans selection:bg-gold-500/30 selection:text-gold-400">
      {loading && <div className="lensora-top-progress" aria-label="Refreshing data" />}
      {!isCreativeWorkspace && <Navbar />}

      {error && (
        <div className="api-error" role="alert">
          <span>{error}</span>
          <button onClick={() => void retry()}>Reconnect</button>
          <button onClick={clearError}>Dismiss</button>
        </div>
      )}

      {isCreativeWorkspace ? (
        <StudioSidebarShell>{renderView()}</StudioSidebarShell>
      ) : (
        <main className="flex-1">{renderView()}</main>
      )}

      {!isCreativeWorkspace && currentView !== 'client-gallery' && <Footer />}

      {bookingModalData && (
        <BookingModal
          creative={bookingModalData.creative}
          initialPackage={bookingModalData.package}
          onClose={closeBookingModal}
        />
      )}

      {authModalOpen && <AuthModal onClose={closeAuthModal} />}

      {lightboxMedia && (
        <PortfolioLightbox item={lightboxMedia} onClose={closeLightbox} />
      )}
    </div>
  );
};

export default function App() {
  return (
    <AppProvider>
      <MainContent />
    </AppProvider>
  );
}
