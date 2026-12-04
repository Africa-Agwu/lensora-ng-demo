using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;
using Lensora.Modules.Galleries.Contracts;
using Lensora.Modules.Galleries.Features.Seed;
using Lensora.Modules.Messaging.Contracts;
using Lensora.Modules.Messaging.Features.Seed;
using Lensora.Modules.Reviews.Contracts;
using Lensora.Modules.Reviews.Features.Seed;
using Lensora.Modules.Studios.Contracts;
using Lensora.Modules.Studios.Features.Seed;

namespace Lensora.IntegrationTests.Endpoints;

public class MessagingGalleriesReviewsTests : IClassFixture<LensoraApiFactory>
{
    private readonly HttpClient _client;

    public MessagingGalleriesReviewsTests(LensoraApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetThreads_ReturnsSeededThreads()
    {
        // Act
        var response = await _client.GetAsync("/api/messages/threads");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var threads = await response.Content.ReadFromJsonAsync<List<MessageThreadDto>>();
        threads.Should().NotBeNull();
        threads.Should().NotBeEmpty();

        var demoThread = threads!.FirstOrDefault(t => t.Id == MessagingSeedService.DemoThreadId);
        demoThread.Should().NotBeNull();
        demoThread!.Subject.Should().Contain("Wedding Shoot Moodboard");
        demoThread.LatestMessage.Should().NotBeNull();
    }

    [Fact]
    public async Task SendMessage_AddsMessageToThread()
    {
        // Arrange
        var request = new SendMessageRequest(
            StudioId: StudioSeedService.DemoStudioId,
            ThreadId: MessagingSeedService.DemoThreadId,
            BookingId: null,
            Content: "Hi Ade, what time should the makeup artist be ready on Saturday?"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/messages", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var message = await response.Content.ReadFromJsonAsync<MessageDto>();
        message.Should().NotBeNull();
        message!.Content.Should().Be("Hi Ade, what time should the makeup artist be ready on Saturday?");
        message.ThreadId.Should().Be(MessagingSeedService.DemoThreadId);
    }

    [Fact]
    public async Task GetGalleries_ReturnsSeededGalleries()
    {
        // Act
        var response = await _client.GetAsync("/api/galleries");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var galleries = await response.Content.ReadFromJsonAsync<List<GalleryDto>>();
        galleries.Should().NotBeNull();
        galleries.Should().NotBeEmpty();

        var demoGallery = galleries!.FirstOrDefault(g => g.Id == GalleriesSeedService.DemoGalleryId);
        demoGallery.Should().NotBeNull();
        demoGallery!.Slug.Should().Be("amara-tunde-wedding");
        demoGallery.MediaCount.Should().BeGreaterThanOrEqualTo(3);
        demoGallery.Media.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ToggleFavorite_InvertsMediaFavoriteStatus()
    {
        // Arrange
        var galleryId = GalleriesSeedService.DemoGalleryId;
        var mediaId = GalleriesSeedService.DemoMedia1Id;

        // Act 1: Toggle favorite
        var response1 = await _client.PostAsync($"/api/galleries/{galleryId}/media/{mediaId}/favorite", null);
        response1.StatusCode.Should().Be(HttpStatusCode.OK);
        var result1 = await response1.Content.ReadFromJsonAsync<ToggleFavoriteResponse>();
        result1.Should().NotBeNull();
        bool firstState = result1!.IsFavorite;

        // Act 2: Toggle favorite again (should invert)
        var response2 = await _client.PostAsync($"/api/galleries/{galleryId}/media/{mediaId}/favorite", null);
        response2.StatusCode.Should().Be(HttpStatusCode.OK);
        var result2 = await response2.Content.ReadFromJsonAsync<ToggleFavoriteResponse>();
        result2.Should().NotBeNull();
        result2!.IsFavorite.Should().Be(!firstState);
    }

    [Fact]
    public async Task GetStudioReviews_ReturnsSeededReviews()
    {
        // Act
        var response = await _client.GetAsync($"/api/studios/{StudioSeedService.DemoStudioId}/reviews");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var reviews = await response.Content.ReadFromJsonAsync<List<ReviewDto>>();
        reviews.Should().NotBeNull();
        reviews!.Count.Should().BeGreaterThanOrEqualTo(2);
        reviews!.All(r => r.Rating >= 4).Should().BeTrue();
    }

    [Fact]
    public async Task CreateReview_PersistsReviewAndRecalculatesRating()
    {
        // Arrange
        var request = new CreateReviewRequest(
            StudioId: StudioSeedService.DemoStudioId,
            BookingId: null,
            Rating: 5,
            Comment: "Exceptional visual storytelling and professional demeanor throughout the day.",
            ShootType: "Editorial"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/reviews", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var review = await response.Content.ReadFromJsonAsync<ReviewDto>();
        review.Should().NotBeNull();
        review!.Comment.Should().Contain("Exceptional visual storytelling");
        review.Rating.Should().Be(5);

        // Check studio rating stats updated
        var studioResponse = await _client.GetAsync("/api/studios/adevisuals");
        studioResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var studio = await studioResponse.Content.ReadFromJsonAsync<StudioDto>();
        studio!.ReviewCount.Should().BeGreaterThan(0);
        studio.RatingAverage.Should().BeGreaterThanOrEqualTo(4.5);
    }
}
