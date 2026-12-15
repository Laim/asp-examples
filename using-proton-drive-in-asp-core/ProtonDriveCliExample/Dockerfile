# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base # 10:0 also supported, but this project is .net 8 because i couldnt be bothered upgrading it

# Installing the CLI and its dependencies requires root.
USER 0

# Proton Drive CLI. This is the official Proton binary.
ARG TARGETARCH=amd64
ARG PROTON_DRIVE_CLI_VERSION=0.8.0

RUN apt-get update \
    && apt-get install -y --no-install-recommends ca-certificates curl gnupg pass pinentry-curses util-linux \
    && case "$TARGETARCH" in \
        amd64) PROTON_ARCH="linux-x64"; PROTON_SHA512="cf61c2688c45e1055d8add6221d9471a5a5b64bf3bcdb86460f5cb18414596cc4df3cdb6627c9097c94bec32a3c9915ada3211ef2ae5be33c46ebbc996ccaa28" ;; \
        arm64) PROTON_ARCH="linux-arm64"; PROTON_SHA512="27a1aec1d2095fd4a1a81e1d47cd1f9fd4901bd579ffe50342d15e2e52078d6e8b2dddcf58a4a386438dc7562017778be26c1ba62399f901ae82c7430e2140a3" ;; \
        *) echo "Unsupported Docker architecture: $TARGETARCH" && exit 1 ;; \
    esac \
    && curl -fsSL "https://proton.me/download/drive/cli/${PROTON_DRIVE_CLI_VERSION}/${PROTON_ARCH}/proton-drive" -o /usr/local/bin/proton-drive \
    && echo "${PROTON_SHA512}  /usr/local/bin/proton-drive" | sha512sum -c - \
    && chmod +x /usr/local/bin/proton-drive \
    && proton-drive version \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ProtonDriveCliExample.csproj", "."]
RUN dotnet restore "./ProtonDriveCliExample.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "./ProtonDriveCliExample.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProtonDriveCliExample.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app

## ProtonDrive CLI Configuration below

COPY --from=publish /app/publish .

# copy our proton drive initialisation script
COPY ["ProtonDriveCliExample/docker-entrypoint.sh", "/app/docker-entrypoint.sh"]

# Strip Windows CRLF line endings if Git has checked the file out that way,
# otherwise Linux can complain that the interpreter doesn't exist.
RUN sed -i 's/\r$//' /app/docker-entrypoint.sh && chmod +x /app/docker-entrypoint.sh

ENTRYPOINT ["/app/docker-entrypoint.sh"]

# run the app
CMD ["dotnet", "ProtonDriveCliExample.dll"]