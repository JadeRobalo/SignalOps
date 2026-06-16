FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY SignalOps.sln ./
COPY Directory.Build.props ./
COPY src/SignalOps.Domain/SignalOps.Domain.csproj src/SignalOps.Domain/
COPY src/SignalOps.Application/SignalOps.Application.csproj src/SignalOps.Application/
COPY src/SignalOps.Infrastructure/SignalOps.Infrastructure.csproj src/SignalOps.Infrastructure/
COPY src/SignalOps.Api/SignalOps.Api.csproj src/SignalOps.Api/

RUN dotnet restore src/SignalOps.Api/SignalOps.Api.csproj

COPY . .
RUN dotnet publish src/SignalOps.Api/SignalOps.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SignalOps.Api.dll"]
