#!/bin/sh
set -e

# Run the migration
cd /App/WordCraft.Web
 dotnet ef database update

# Start the application
cd /App/publish
#dotnet list package --project /App/WordCraft.Web/WordCraft.Web.csproj
# Clean the project
#dotnet clean /App/WordCraft.Web/WordCraft.Web.csproj

# Start the application
dotnet /App/publish/WordCraft.Web.dll
