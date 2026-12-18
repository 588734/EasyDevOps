# Stage 1: bouwen met de SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY EasyDevOps.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

# Stage 2: alleen de runtime en de app
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ARG VERSION=onbekend
ENV APP_VERSION=$VERSION
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "EasyDevOps.dll"]
