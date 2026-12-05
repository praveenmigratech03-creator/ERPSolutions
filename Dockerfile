FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Project file restore
COPY *.csproj ./
RUN dotnet restore

# Source code publish
COPY . ./
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ERPSolutions.dll"]