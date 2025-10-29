# API Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore ./MathBridge.Api.csproj
RUN dotnet publish ./MathBridge.Api.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out .
EXPOSE 8080
ENTRYPOINT [ "dotnet", "MathBridge.Api.dll", "--urls", "http://0.0.0.0:8080" ]
