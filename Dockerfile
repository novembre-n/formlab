FROM node:26-alpine AS client

WORKDIR /src/src/FormLab.Web

COPY src/FormLab.Web/package.json src/FormLab.Web/package-lock.json ./
RUN npm ci

COPY src/FormLab.Web/ ./
RUN mkdir -p ../FormLab.Api/wwwroot \
    && npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api

WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/FormLab.Api/ src/FormLab.Api/
COPY --from=client /src/src/FormLab.Api/wwwroot/ src/FormLab.Api/wwwroot/
RUN dotnet publish src/FormLab.Api/FormLab.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

RUN mkdir -p /data \
    && chown app:app /data

COPY --from=api /app/publish/ ./

USER app

EXPOSE 8080

ENTRYPOINT ["dotnet", "FormLab.Api.dll"]
