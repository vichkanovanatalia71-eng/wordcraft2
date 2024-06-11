FROM mcr.microsoft.com/dotnet/sdk:8.0.100-preview.7-jammy-amd64 as build-env
WORKDIR /App

# Copy everything
COPY . ./

# Build
#RUN dotnet build
#RUN dotnet publish -c Release -o ./publish

# install dotnet-ef
RUN dotnet tool install --global dotnet-ef --version 8.0.0-preview.4.23259.3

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
