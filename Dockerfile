# Stage 1: Build Vue 3 frontend
FROM node:22-alpine AS frontend-build
WORKDIR /src/frontend
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

# Stage 2: Build & publish ASP.NET Core API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /src/backend
COPY backend/MovieShowcase.Api/MovieShowcase.Api.csproj MovieShowcase.Api/
RUN dotnet restore MovieShowcase.Api/MovieShowcase.Api.csproj
COPY backend/MovieShowcase.Api/ MovieShowcase.Api/
RUN dotnet publish MovieShowcase.Api/MovieShowcase.Api.csproj -c Release -o /app/publish --no-restore

# Stage 3: Runtime image with FFmpeg and fonts
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update && apt-get install -y --no-install-recommends \
    ffmpeg \
    fonts-dejavu-core \
  && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=backend-build /app/publish ./
COPY --from=backend-build /src/backend/MovieShowcase.Api/Data ./Data
COPY --from=backend-build /src/backend/MovieShowcase.Api/Assets ./Assets
COPY --from=frontend-build /src/frontend/dist ./wwwroot

ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
EXPOSE 8080

CMD ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} exec dotnet MovieShowcase.Api.dll"]
