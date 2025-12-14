# Use official .NET runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Production-Grade-C#-Web-API.csproj", "./"]
RUN dotnet restore "./Production-Grade-C#-Web-API.csproj"
COPY . .
RUN dotnet build "Production-Grade-C#-Web-API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "Production-Grade-C#-Web-API.csproj" -c Release -o /app/publish

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Production-Grade-C#-Web-API.dll"]


