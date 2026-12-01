FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["mayorista_bebidas/mayorista_bebidas.csproj", "mayorista_bebidas/"]
RUN dotnet restore "mayorista_bebidas/mayorista_bebidas.csproj"

COPY . .
RUN dotnet publish "mayorista_bebidas/mayorista_bebidas.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "mayorista_bebidas.dll"]