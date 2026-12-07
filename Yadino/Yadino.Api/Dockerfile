# Stage 1: Base runtime image (lightweight, runs as non-root user on port 8080)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

# Stage 2: Build & Restore
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only .csproj files first so Docker caches 'dotnet restore' between code edits
COPY ["Yadino.Api/Yadino.Api.csproj", "Yadino.Api/"]
COPY ["Yadino.Application/Yadino.Application.csproj", "Yadino.Application/"]
COPY ["Yadino.Domain/Yadino.Domain.csproj", "Yadino.Domain/"]
COPY ["Yadino.Infrastructure/Yadino.Infrastructure.csproj", "Yadino.Infrastructure/"]

RUN dotnet restore "Yadino.Api/Yadino.Api.csproj"

# Copy remaining source code and compile
COPY . .
WORKDIR "/src/Yadino.Api"
RUN dotnet build "Yadino.Api.csproj" -c Release -o /app/build

# Stage 3: Publish
FROM build AS publish
RUN dotnet publish "Yadino.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 4: Final lean production image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Yadino.Api.dll"]