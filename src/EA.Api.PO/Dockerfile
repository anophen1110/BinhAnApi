#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
#RUN ln -s /lib/x86_64-linux-gnu/libdl-2.24.so /lib/x86_64-linux-gnu/libdl.so
RUN apt-get update && apt-get install -y --allow-unauthenticated libgdiplus libc6-dev libx11-dev wget cabextract fontconfig fonts-wqy-zenhei fonts-wqy-microhei fonts-noto-cjk fonts-noto-unhinted fonts-thai-tlwg
RUN ln -s libgdiplus.so gdiplus.dll
RUN mkdir -p /usr/share/fonts/truetype/msttcorefonts
RUN wget -qO /tmp/times32.exe https://sourceforge.net/projects/corefonts/files/the%20fonts/final/times32.exe/download
RUN cabextract -q -d /usr/share/fonts/truetype/msttcorefonts /tmp/times32.exe
RUN fc-cache -f -v
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/EA.Api.PO/EA.Api.PO.csproj", "src/EA.Api.PO/"]
COPY ["src/EA.Application.PO/EA.Application.PO.csproj", "src/EA.Application.PO/"]
COPY ["src/EA.Domain.PO/EA.Domain.PO.csproj", "src/EA.Domain.PO/"]
COPY ["src/EA.NetDevPack/EA.NetDevPack.csproj", "src/EA.NetDevPack/"]
COPY ["src/EA.Infra.PO/EA.Infra.PO.csproj", "src/EA.Infra.PO/"]
RUN dotnet restore "src/EA.Api.PO/EA.Api.PO.csproj"
COPY . .
WORKDIR "/src/src/EA.Api.PO"
RUN dotnet build "EA.Api.PO.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EA.Api.PO.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EA.Api.PO.dll"]
