#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
# 自分自身を呼び出すときの接続先。コンテナーの中では、HTTPの8080番で待ち受ける。
ENV SelfAddress=http://localhost:8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["GrpcServiceRecursive/GrpcServiceRecursive.csproj", "GrpcServiceRecursive/"]
RUN dotnet restore "GrpcServiceRecursive/GrpcServiceRecursive.csproj"
COPY . .
WORKDIR "/src/GrpcServiceRecursive"
RUN dotnet build "GrpcServiceRecursive.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GrpcServiceRecursive.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GrpcServiceRecursive.dll"]
