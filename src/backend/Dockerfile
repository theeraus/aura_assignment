#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/backend/ClinicPOS.WebAPI/ClinicPOS.WebAPI.csproj", "src/backend/ClinicPOS.WebAPI/"]
COPY ["src/backend/ClinicPOS.Application/ClinicPOS.Application.csproj", "src/backend/ClinicPOS.Application/"]
COPY ["src/backend/ClinicPOS.Domain/ClinicPOS.Domain.csproj", "src/backend/ClinicPOS.Domain/"]
COPY ["src/backend/ClinicPOS.Infrastructure/ClinicPOS.Infrastructure.csproj", "src/backend/ClinicPOS.Infrastructure/"]
RUN dotnet restore "src/backend/ClinicPOS.WebAPI/ClinicPOS.WebAPI.csproj"

COPY . .
WORKDIR "/src/src/backend/ClinicPOS.WebAPI"
RUN dotnet build "ClinicPOS.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ClinicPOS.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ClinicPOS.WebAPI.dll"]
