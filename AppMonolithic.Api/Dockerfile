FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["AppMonolithic.Api/AppMonolithic.Api.csproj", "AppMonolithic.Api/"]
COPY ["Z_Shared/Z_Shared.csproj", "Z_Shared/"]
RUN dotnet restore "AppMonolithic.Api/AppMonolithic.Api.csproj"
COPY . .
WORKDIR "/src/AppMonolithic.Api"
RUN dotnet publish "AppMonolithic.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AppMonolithic.Api.dll"]
