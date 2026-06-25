# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore (leverages layer caching)
COPY SimpleBlogApi.sln ./
COPY src/SimpleBlogApi.Domain/SimpleBlogApi.Domain.csproj src/SimpleBlogApi.Domain/
COPY src/SimpleBlogApi.Infrastructure/SimpleBlogApi.Infrastructure.csproj src/SimpleBlogApi.Infrastructure/
COPY src/SimpleBlogApi.Application/SimpleBlogApi.Application.csproj src/SimpleBlogApi.Application/
COPY src/SimpleBlogApi/SimpleBlogApi.csproj src/SimpleBlogApi/
RUN dotnet restore src/SimpleBlogApi/SimpleBlogApi.csproj

# Build & publish
COPY . .
RUN dotnet publish src/SimpleBlogApi/SimpleBlogApi.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "SimpleBlogApi.dll"]
