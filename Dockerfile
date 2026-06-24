FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["WebAPI/WebAPI.csproj", "WebAPI/"]
COPY ["NuGet.Config", "./"]
RUN dotnet restore "WebAPI/WebAPI.csproj"

COPY ["WebAPI/", "WebAPI/"]
WORKDIR /src/WebAPI
RUN dotnet publish "WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

CMD ["sh", "-c", "dotnet WebAPI.dll --urls http://0.0.0.0:${PORT:-10000}"]
