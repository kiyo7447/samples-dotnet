#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
#Add 証明書問題の対応
#USER ContainerAdministrator
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["WebApiApp/WebApiApp.csproj", "WebApiApp/"]
RUN dotnet restore "WebApiApp/WebApiApp.csproj"
COPY . .
WORKDIR "/src/WebApiApp"
RUN dotnet build "WebApiApp.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "WebApiApp.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WebApiApp.dll"]