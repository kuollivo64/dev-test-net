
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ApiDeployDemo.Domain/ApiDeployDemo.Domain.csproj ApiDeployDemo.Domain/
COPY ApiDeployDemo.Application/ApiDeployDemo.Application.csproj ApiDeployDemo.Application/
COPY ApiDeployDemo.Infrastructure/ApiDeployDemo.Infrastructure.csproj ApiDeployDemo.Infrastructure/
COPY ApiDeployDemo.Api/ApiDeployDemo.Api.csproj ApiDeployDemo.Api/

RUN dotnet restore ApiDeployDemo.Api/ApiDeployDemo.Api.csproj

COPY . .

RUN dotnet publish ApiDeployDemo.Api/ApiDeployDemo.Api.csproj \
    -c Release \
    -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "ApiDeployDemo.Api.dll"]
