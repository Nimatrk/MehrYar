# Portable single-operator release. All migration classes and snapshots are in source control.
ARG SDK_IMAGE=mcr.microsoft.com/dotnet/sdk:11.0.100
ARG RUNTIME_IMAGE=mcr.microsoft.com/dotnet/aspnet:11.0

FROM ${SDK_IMAGE} AS publish
RUN --mount=type=bind,target=/context \
    mkdir /src && cd /src && cp /context/*.props /context/global.json . && \
    cp -R /context/.config /context/src/backend . && mkdir src && mv backend src/ && \
    dotnet restore src/backend/MehrYar.Api/MehrYar.Api.csproj --locked-mode && \
    dotnet publish src/backend/MehrYar.Api/MehrYar.Api.csproj -c Release --no-restore -o /image/app/backend/MehrYar.Api && \
    ConnectionStrings__Organization='Host=127.0.0.1;Port=55437;Database=mehryar_rc5;Username=mehryar;Password=design-time-only' \
    dotnet /image/app/backend/MehrYar.Api/MehrYar.Api.dll --check-model && \
    mkdir -p /image/app/frontend/mehr-yar-web/dist && \
    cp -R /context/deployment/frontend/. /image/app/frontend/mehr-yar-web/dist && \
    (cd /image/app/frontend/mehr-yar-web/dist && sha256sum -c /context/deployment/frontend.sha256) && \
    cp /context/deployment/liara/start.sh /image/app/start.sh && \
    cp /context/deployment/liara/verify-schema.sql /image/app/backend/MehrYar.Api/verify-cloud-schema.sql && \
    chmod -R a+rX /image

FROM publish AS migration-build
RUN --mount=type=bind,target=/context sh /context/deployment/liara/prepare-migrations.sh
FROM scratch AS migration-export
COPY --from=migration-build /migration-export/ /

FROM ${RUNTIME_IMAGE} AS runtime
COPY --from=publish /image/ /
WORKDIR /app/backend/MehrYar.Api
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080 \
    PORT=8080 \
    Deployment__Profile=PortableCrud
EXPOSE 8080
USER 1654:1654
ENTRYPOINT ["sh", "/app/start.sh"]
