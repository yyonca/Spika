# Build context is the repository root (src/Spika.Api/../..), because the API
# project references the other src/* projects by relative path.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json ./
COPY src/Spika.Domain/Spika.Domain.csproj src/Spika.Domain/
COPY src/Spika.Application/Spika.Application.csproj src/Spika.Application/
COPY src/Spika.Infrastructure/Spika.Infrastructure.csproj src/Spika.Infrastructure/
COPY src/Spika.Api/Spika.Api.csproj src/Spika.Api/
RUN dotnet restore src/Spika.Api/Spika.Api.csproj

COPY src/ src/
RUN dotnet publish src/Spika.Api/Spika.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Spika.Api.dll"]
