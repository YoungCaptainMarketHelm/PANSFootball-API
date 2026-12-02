FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY PANSFootball.API.csproj ./
RUN dotnet restore
COPY . .
RUN dotnet publish PANSFootball.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "PANSFootball.API.dll"]