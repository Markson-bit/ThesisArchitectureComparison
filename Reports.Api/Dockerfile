FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Reports.Api/Reports.Api.csproj", "Reports.Api/"]
COPY ["Z_Shared/Z_Shared.csproj", "Z_Shared/"]
RUN dotnet restore "Reports.Api/Reports.Api.csproj"
COPY . .
WORKDIR "/src/Reports.Api"
RUN dotnet publish "Reports.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Reports.Api.dll"]
