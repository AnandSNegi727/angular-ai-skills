#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:6.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["nuget.config", "."]
COPY ["Source/ATI.Loyalty.UniMergeService.ServiceHost/ATI.Loyalty.UniMergeService.ServiceHost.csproj", "Source/ATI.Loyalty.UniMergeService.ServiceHost/"]
COPY ["Source/ATI.Loyalty.UniMergeService.Business/ATI.Loyalty.UniMergeService.Business.csproj", "Source/ATI.Loyalty.UniMergeService.Business/"]
COPY ["Source/ATI.Loyalty.UniMergeService.DAL/ATI.Loyalty.UniMergeService.DAL.csproj", "Source/ATI.Loyalty.UniMergeService.DAL/"]
RUN dotnet nuget add source "https://nexus.systems.aristocrat.com/repository/nuget-all/" -n "ati-nuget-all"

RUN dotnet restore "Source/ATI.Loyalty.UniMergeService.ServiceHost/ATI.Loyalty.UniMergeService.ServiceHost.csproj"
COPY . .
WORKDIR "/src/Source/ATI.Loyalty.UniMergeService.ServiceHost"
RUN dotnet build "ATI.Loyalty.UniMergeService.ServiceHost.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ATI.Loyalty.UniMergeService.ServiceHost.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ATI.Loyalty.UniMergeService.ServiceHost.dll"]