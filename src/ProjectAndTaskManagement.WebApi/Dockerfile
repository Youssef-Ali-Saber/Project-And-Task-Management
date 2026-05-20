FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ProjectAndTaskManagement.WebApi/ProjectAndTaskManagement.WebApi.csproj", "src/ProjectAndTaskManagement.WebApi/"]
RUN dotnet restore "src/ProjectAndTaskManagement.WebApi/ProjectAndTaskManagement.WebApi.csproj"
COPY . .
WORKDIR "/src/src/ProjectAndTaskManagement.WebApi"
RUN dotnet build "./ProjectAndTaskManagement.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProjectAndTaskManagement.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY ["src/ProjectAndTaskManagement.WebApi/appsettings.json", "./appsettings.json"]
ENTRYPOINT ["dotnet", "ProjectAndTaskManagement.WebApi.dll"]
