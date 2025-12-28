FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY UserCrudApi.sln .
COPY UserCrudApi.csproj .

# Restore dependencies
RUN dotnet restore UserCrudApi.sln

# Copy everything else
COPY . .

# Build & publish
RUN dotnet publish UserCrudApi.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .
EXPOSE 80

ENTRYPOINT ["dotnet", "UserCrudApi.dll"]
