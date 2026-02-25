FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/NeMeS_OS.Host/NeMeS_OS.Host.csproj", "src/NeMeS_OS.Host/"]
COPY ["src/NeMeS_OS.Core/NeMeS_OS.Core.csproj", "src/NeMeS_OS.Core/"]
RUN dotnet restore "src/NeMeS_OS.Host/NeMeS_OS.Host.csproj"
COPY . .
WORKDIR "/src/src/NeMeS_OS.Host"
RUN dotnet build "NeMeS_OS.Host.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "NeMeS_OS.Host.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NeMeS_OS.Host.dll"]
