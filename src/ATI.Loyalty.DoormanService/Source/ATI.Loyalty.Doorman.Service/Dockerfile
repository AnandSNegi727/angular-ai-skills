#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["nuget.config", "."]
COPY ["ATI.Loyalty.DoormanService/Source/ATI.Loyalty.Doorman.Service/ATI.Loyalty.Doorman.Service.csproj", "Source/ATI.Loyalty.Doorman.Service/"]
COPY ["ATI.Loyalty.DoormanService/Source/ATI.Loyalty.Doorman.Business/ATI.Loyalty.Doorman.Business.csproj", "Source/ATI.Loyalty.Doorman.Business/"]
COPY ["ATI.Loyalty.DoormanService/Source/ATI.Loyalty.Doorman.Common/ATI.Loyalty.Doorman.Common.csproj", "Source/ATI.Loyalty.Doorman.Common/"]
COPY ["ATI.Loyalty.DoormanService/Source/ATI.Loyalty.Doorman.Data/ATI.Loyalty.Doorman.Data.csproj", "Source/ATI.Loyalty.Doorman.Data/"]
COPY ["ATI.Loyalty.DoormanService/Source/ATI.Loyalty.Doorman.PlayerInfoGatewayClient/ATI.Loyalty.Doorman.PlayerInfoGatewayClient.csproj", "Source/ATI.Loyalty.Doorman.PlayerInfoGatewayClient/"]
COPY ["ATI.Loyalty.DoormanService/Source/ATI.Loyalty.Doorman.Gateways.IPlayerInfoGateway/ATI.Loyalty.Doorman.Gateways.IPlayerInfoGateway.csproj", "Source/ATI.Loyalty.Doorman.Gateways.IPlayerInfoGateway/"]
RUN dotnet nuget add source "https://nexus.systems.aristocrat.com/repository/nuget-all/" -n "ati-nuget-all"
RUN dotnet restore "./Source/ATI.Loyalty.Doorman.Service/./ATI.Loyalty.Doorman.Service.csproj"
COPY . .
WORKDIR "/src/Source/ATI.Loyalty.Doorman.Service"
RUN dotnet build "./ATI.Loyalty.Doorman.Service.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ATI.Loyalty.Doorman.Service.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ATI.Loyalty.Doorman.Service.dll"]