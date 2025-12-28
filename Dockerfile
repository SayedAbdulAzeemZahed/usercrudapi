# Use ASP.NET Core runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Make Kestrel listen on port 8080
ENV ASPNETCORE_URLS=http://+:8080

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["UserCrudApi.csproj", "./"]
RUN dotnet restore "UserCrudApi.csproj"

# Copy the rest of the source
COPY . .

# Build
RUN dotnet build "UserCrudApi.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "UserCrudApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UserCrudApi.dll"]
