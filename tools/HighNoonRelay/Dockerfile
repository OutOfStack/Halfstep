FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props ./
COPY tools/HighNoonRelay/*.csproj tools/HighNoonRelay/
RUN dotnet restore tools/HighNoonRelay
COPY Assets/HighNoonLink.cs Assets/
COPY tools/HighNoonRelay/*.cs tools/HighNoonRelay/
RUN dotnet publish tools/HighNoonRelay -c Release --no-restore -o /out -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled
WORKDIR /app
COPY --from=build /out/ .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "HighNoonRelay.dll"]
