FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0.301-jammy-amd64 AS build
WORKDIR /src
COPY ["WordCraft.Web/WordCraft.Web.csproj", "WordCraft.Web/"]
RUN dotnet restore "WordCraft.Web/WordCraft.Web.csproj"
COPY . .
WORKDIR "/src/WordCraft.Web"
RUN dotnet build "WordCraft.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "WordCraft.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WordCraft.Web.dll"]
