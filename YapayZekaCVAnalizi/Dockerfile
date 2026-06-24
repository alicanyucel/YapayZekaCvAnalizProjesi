# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["YapayZekaCVAnalizi/YapayZekaCVAnalizi.WebAPI/YapayZekaCVAnalizi.WebAPI.csproj", "YapayZekaCVAnalizi.WebAPI/"]
COPY ["YapayZekaCVAnalizi/YapayZekaCVAnalizi.Application/YapayZekaCVAnalizi.Application.csproj", "YapayZekaCVAnalizi.Application/"]
COPY ["YapayZekaCVAnalizi/YapayZekaCVAnalizi.Domain/YapayZekaCVAnalizi.Domain.csproj", "YapayZekaCVAnalizi.Domain/"]
COPY ["YapayZekaCVAnalizi/YapayZekaCVAnalizi.Infrastructure/YapayZekaCVAnalizi.Infrastructure.csproj", "YapayZekaCVAnalizi.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "YapayZekaCVAnalizi.WebAPI/YapayZekaCVAnalizi.WebAPI.csproj"

# Copy remaining source code
COPY . .

# Build the application
WORKDIR "/src/YapayZekaCVAnalizi/YapayZekaCVAnalizi.WebAPI"
RUN dotnet build "YapayZekaCVAnalizi.WebAPI.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "YapayZekaCVAnalizi.WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 5193 7054

COPY --from=publish /app/publish .

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
	CMD curl -f http://localhost:5193/health || exit 1

ENTRYPOINT ["dotnet", "YapayZekaCVAnalizi.WebAPI.dll"]
