#!/bin/bash
set -e
dotnet ef database update \
  --project src/MyApp.Infrastructure/MyApp.Infrastructure.csproj \
  --startup-project src/MyApp.Api/MyApp.Api.csproj
