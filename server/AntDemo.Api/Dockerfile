# 1. Base stage for running the app
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# 2. Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["server/AntDemo.sln", "server/"]
COPY ["server/AntDemo.Api/AntDemo.Api.csproj", "server/AntDemo.Api/"]
COPY ["server/AntDemo.Core/AntDemo.Core.csproj", "server/AntDemo.Core/"]
COPY ["server/AntDemo.Infrastructure/AntDemo.Infrastructure.csproj", "server/AntDemo.Infrastructure/"]

RUN dotnet restore "server/AntDemo.sln"

# Now, copy the rest of the source code
COPY . .

# Build the specific API project
WORKDIR "/src/server/AntDemo.Api"
RUN dotnet build "AntDemo.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# 3. Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "AntDemo.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# 4. Final stage - take the published app from the 'publish' stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AntDemo.Api.dll"]

