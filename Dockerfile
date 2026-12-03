
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Demo.Api/Demo.Api.csproj src/Demo.Api/

RUN dotnet restore src/Demo.Api/Demo.Api.csproj

COPY src/Demo.Api/ src/Demo.Api/

RUN dotnet publish src/Demo.Api/Demo.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

USER app

ENTRYPOINT [ "dotnet" ,"Demo.Api.dll"]