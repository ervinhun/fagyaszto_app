# 0. Adjust DOTNET_OS_VERSION as desired
ARG DOTNET_OS_VERSION="-alpine"
ARG DOTNET_SDK_VERSION=9.0

# 1. Build stage
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_SDK_VERSION}${DOTNET_OS_VERSION} AS build

# 2. Set workdir and copy everything
WORKDIR /src
COPY . .

# 3. Restore dependencies (solution level)
RUN dotnet restore ./server.sln

# 4. Build
RUN dotnet publish -c Release -o /app

# 5. Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_SDK_VERSION}
WORKDIR /app
COPY --from=build /app .

# 6. Environment
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

# 7. Run Api
ENTRYPOINT ["dotnet", "api.dll"]
