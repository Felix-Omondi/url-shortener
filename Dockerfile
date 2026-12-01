FROM mcr.microsoft.com/dotnet/sdk:11.0-alpine AS build
WORKDIR /src
COPY . /src/
RUN dotnet publish "url-shortener.csproj" -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine
WORKDIR /app
COPY --from=build /publish /app/

ENTRYPOINT [ "dotnet", "url-shortener.dll" ]