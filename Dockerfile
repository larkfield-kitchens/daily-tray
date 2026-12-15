# Step 1: a big image with all the tools builds the site.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /code
COPY . .
ARG VERSION=0.0.0
ARG COMMIT=unknown
RUN dotnet publish src/DailyTray.Web -o /site \
    -p:Version=$VERSION -p:SourceRevisionId=$COMMIT

# Step 2: a small image without those tools runs it.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /site
COPY --from=build /site .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "DailyTray.Web.dll"]
