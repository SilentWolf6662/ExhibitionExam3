# Build stage, bygger og publisher projektet med .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# Kopierer hele Exhibition mappen, så shared projekterne kommer med
COPY . .
RUN dotnet publish src/QuizService/QuizService.Api/QuizService.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage, kun ASP.NET runtime, så imaget bliver mindre
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
# Kører som non-root bruger
USER $APP_UID
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "QuizService.Api.dll"]
