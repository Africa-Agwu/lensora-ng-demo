# Multi-stage Dockerfile for Lensora ASP.NET Core 10 Web API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy solution and project files
COPY backend/Lensora.slnx ./backend/
COPY backend/src/Lensora.SharedKernel/Lensora.SharedKernel.csproj ./backend/src/Lensora.SharedKernel/
COPY backend/src/Lensora.Infrastructure/Lensora.Infrastructure.csproj ./backend/src/Lensora.Infrastructure/
COPY backend/src/Lensora.Modules/Identity/Lensora.Modules.Identity.csproj ./backend/src/Lensora.Modules/Identity/
COPY backend/src/Lensora.Modules/Studios/Lensora.Modules.Studios.csproj ./backend/src/Lensora.Modules/Studios/
COPY backend/src/Lensora.Modules/Services/Lensora.Modules.Services.csproj ./backend/src/Lensora.Modules/Services/
COPY backend/src/Lensora.Modules/Availability/Lensora.Modules.Availability.csproj ./backend/src/Lensora.Modules/Availability/
COPY backend/src/Lensora.Modules/Discovery/Lensora.Modules.Discovery.csproj ./backend/src/Lensora.Modules/Discovery/
COPY backend/src/Lensora.Modules/Bookings/Lensora.Modules.Bookings.csproj ./backend/src/Lensora.Modules/Bookings/
COPY backend/src/Lensora.Modules/Payments/Lensora.Modules.Payments.csproj ./backend/src/Lensora.Modules/Payments/
COPY backend/src/Lensora.Modules/Messaging/Lensora.Modules.Messaging.csproj ./backend/src/Lensora.Modules/Messaging/
COPY backend/src/Lensora.Modules/Galleries/Lensora.Modules.Galleries.csproj ./backend/src/Lensora.Modules/Galleries/
COPY backend/src/Lensora.Modules/Reviews/Lensora.Modules.Reviews.csproj ./backend/src/Lensora.Modules/Reviews/
COPY backend/src/Lensora.Modules/Subscriptions/Lensora.Modules.Subscriptions.csproj ./backend/src/Lensora.Modules/Subscriptions/
COPY backend/src/Lensora.Modules/Notifications/Lensora.Modules.Notifications.csproj ./backend/src/Lensora.Modules/Notifications/
COPY backend/src/Lensora.Modules/Administration/Lensora.Modules.Administration.csproj ./backend/src/Lensora.Modules/Administration/
COPY backend/src/Lensora.Api/Lensora.Api.csproj ./backend/src/Lensora.Api/
COPY backend/tests/Lensora.UnitTests/Lensora.UnitTests.csproj ./backend/tests/Lensora.UnitTests/
COPY backend/tests/Lensora.IntegrationTests/Lensora.IntegrationTests.csproj ./backend/tests/Lensora.IntegrationTests/

RUN dotnet restore backend/src/Lensora.Api/Lensora.Api.csproj

# Copy source code and seed files
COPY backend/ ./backend/
COPY server/seed.json ./server/seed.json

WORKDIR /app/backend/src/Lensora.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production

RUN adduser --disabled-password --home /app --gecos '' lensora && chown -R lensora:lensora /app
USER lensora

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "Lensora.Api.dll"]
