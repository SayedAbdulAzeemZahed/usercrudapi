# -------- build stage --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy csproj and restore first (better caching)
COPY *.sln ./
COPY */*.csproj ./
RUN for f in $(ls *.csproj); do mkdir -p $(basename $f .csproj) && mv $f $(basename $f .csproj)/; done || true
RUN dotnet restore

# copy everything and publish
COPY . .
RUN dotnet publish -c Release -o /app/publish

# -------- runtime stage --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# ASP.NET in containers commonly uses 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "UserCrudApi.dll"]
