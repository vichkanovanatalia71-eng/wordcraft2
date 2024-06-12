FROM mcr.microsoft.com/dotnet/sdk:8.0.301 as build-env
WORKDIR /App

# Copy everything
COPY . ./

# Restore dependencies
RUN dotnet clean
RUN dotnet restore

# Build
RUN dotnet build
RUN dotnet publish -c Release -o ./publish

# install dotnet-ef
RUN dotnet tool install --global dotnet-ef --version 9.0.0-preview.4.24267.1

# Update PATH to include dotnet tools
ENV PATH="$PATH:/root/.dotnet/tools"


#ENV ASPNETCORE_URLS="http://+:5003;https://+:5004"
ENV ASPNETCORE_URLS="http://+:5003"
ENV ASPNETCORE_ENVIRONMENT=Development

COPY entrypoint.sh .
RUN chmod +x ./entrypoint.sh
EXPOSE 5003
# 5004
ENTRYPOINT ["./entrypoint.sh"]
