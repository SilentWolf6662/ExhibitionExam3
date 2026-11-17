# Build stage, publisher Blazor WASM til statiske filer
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# Kopierer hele Exhibition mappen, så ContractsLib kommer med
COPY . .
RUN dotnet publish src/Exhibition.Web/Exhibition.Web.csproj -c Release -o /app/publish

# Blazor WASM kører i browseren, så nginx skal bare servere filerne
FROM nginx:alpine
COPY src/Exhibition.Web/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
EXPOSE 80
