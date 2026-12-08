FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src
COPY ["ConsoleSdkType.csproj", ""]
RUN dotnet restore "ConsoleSdkType.csproj" -a $TARGETARCH
COPY . .
WORKDIR "/src/"
RUN dotnet build "ConsoleSdkType.csproj" -c Release -o /app/build -a $TARGETARCH

FROM build AS publish
ARG TARGETARCH
RUN dotnet publish "ConsoleSdkType.csproj" -c Release -o /app/publish -a $TARGETARCH

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConsoleSdkType.dll"]
