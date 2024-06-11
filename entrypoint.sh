#!/bin/sh
set -e

# Run the migration
cd /App/WordCraft.Web
# dotnet ef database update

# Start the application
cd /App/publish
# dotnet WordCraft.Web.dll
