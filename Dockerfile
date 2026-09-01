# Multi-stage Dockerfile for .NET Web API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files and restore dependencies
COPY CoreWebApi.slnx ./
COPY CoreWebApi.Domain/CoreWebApi.Domain.csproj CoreWebApi.Domain/
COPY CoreWebApi.Application/CoreWebApi.Application.csproj CoreWebApi.Application/
COPY CoreWebApi.Infrastructure/CoreWebApi.Infrastructure.csproj CoreWebApi.Infrastructure/
COPY CoreWebApi.Api/CoreWebApi.Api.csproj CoreWebApi.Api/

RUN dotnet restore CoreWebApi.Api/CoreWebApi.Api.csproj

# Copy source code and build
COPY . .
WORKDIR /src/CoreWebApi.Api
RUN dotnet publish CoreWebApi.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CoreWebApi.Api.dll"]
