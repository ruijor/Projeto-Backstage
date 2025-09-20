# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Copia apenas o arquivo .csproj e faz restore
COPY ["backend.csproj", "./"]
RUN dotnet restore

# Copia os arquivos restantes
COPY . ./
RUN dotnet publish -c Release -o /out

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime

WORKDIR /app
COPY --from=build /out ./
CMD ["mkdir", "/app/Uploads/"]

EXPOSE 8080
ENTRYPOINT ["dotnet", "backend.dll"]