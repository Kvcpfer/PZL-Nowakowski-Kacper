FROM mcr.microsoft.com/dotnet/sdk:10.0.404 AS build
WORKDIR /src

COPY global.json Directory.Build.props .editorconfig ./
COPY TaskFlow.Api/TaskFlow.Api.csproj TaskFlow.Api/
RUN dotnet restore TaskFlow.Api/TaskFlow.Api.csproj

COPY TaskFlow.Api/ TaskFlow.Api/
RUN dotnet build TaskFlow.Api/TaskFlow.Api.csproj -c Release --no-restore --warnaserror
RUN dotnet publish TaskFlow.Api/TaskFlow.Api.csproj -c Release --no-build --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0.15 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
RUN mkdir /data && chown "$APP_UID" /data
COPY --from=build /out/ ./
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "TaskFlow.Api.dll"]
