# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TaskTrackerAPI.csproj", "."]
RUN dotnet restore "TaskTrackerAPI.csproj"
COPY . .
RUN dotnet build "TaskTrackerAPI.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "TaskTrackerAPI.csproj" -c Release -o /app/publish

# Stage 3: Final lightweight image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaskTrackerAPI.dll"]