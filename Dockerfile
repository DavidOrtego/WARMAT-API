# Etapa 1: compilación y publicación (.NET 10 SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY WARMAT-API.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish WARMAT-API.csproj -c Release -o /app/publish --no-restore

# Etapa 2: imagen final ligera (ASP.NET Core 10 Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "WARMAT-API.dll"]
