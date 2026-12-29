#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["EntityFrameworkCoreWebApplication/EntityFrameworkCoreWebApplication.csproj", "EntityFrameworkCoreWebApplication/"]
RUN dotnet restore "EntityFrameworkCoreWebApplication/EntityFrameworkCoreWebApplication.csproj"
COPY . .
WORKDIR "/src/EntityFrameworkCoreWebApplication"
RUN dotnet build "EntityFrameworkCoreWebApplication.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EntityFrameworkCoreWebApplication.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EntityFrameworkCoreWebApplication.dll"]
