# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ./OrderSummary.sln ./
COPY ./src/OrderSummary.Api/OrderSummary.Api.csproj ./src/OrderSummary.Api/
COPY ./src/OrderSummary.Application/OrderSummary.Application.csproj ./src/OrderSummary.Application/
COPY ./src/OrderSummary.Domain/OrderSummary.Domain.csproj ./src/OrderSummary.Domain/
COPY ./src/OrderSummary.Infrastructure/OrderSummary.Infrastructure.csproj ./src/OrderSummary.Infrastructure/
COPY ./tests/OrderSummary.UnitTests/OrderSummary.UnitTests.csproj ./tests/OrderSummary.UnitTests/
COPY ./tests/OrderSummary.IntegrationTests/OrderSummary.IntegrationTests.csproj ./tests/OrderSummary.IntegrationTests/

RUN dotnet restore

COPY . .
RUN dotnet build -c Release --no-restore
RUN dotnet publish src/OrderSummary.Api/OrderSummary.Api.csproj -c Release -o /app/publish --no-build

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "OrderSummary.Api.dll"]