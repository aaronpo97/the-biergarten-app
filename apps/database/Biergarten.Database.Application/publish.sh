#!/bin/sh
set -eu

TRUST_SERVER_CERTIFICATE="${DB_TRUST_SERVER_CERTIFICATE:-true}"
CREATE_NEW_DATABASE="${CLEAR_DATABASE:-false}"

CONNECTION_STRING="Server=${DB_SERVER};Database=${DB_NAME};User Id=${DB_USER};Password=${DB_PASSWORD};Encrypt=true;TrustServerCertificate=${TRUST_SERVER_CERTIFICATE}"

exec /app/tools/sqlpackage \
    /Action:Publish \
    /SourceFile:/app/Biergarten.Database.Application.dacpac \
    /TargetConnectionString:"${CONNECTION_STRING}" \
    /p:CreateNewDatabase="${CREATE_NEW_DATABASE}" \
    /p:BlockOnPossibleDataLoss=true
