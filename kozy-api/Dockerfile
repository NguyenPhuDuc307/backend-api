FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Create a non-root user
RUN addgroup --system --gid 1001 dotnet && \
    adduser --system --uid 1001 --ingroup dotnet dotnet

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy only the project file first for better layer caching
COPY ["kozy-api.csproj", "./"]
RUN dotnet restore "kozy-api.csproj"

# Copy only necessary source files (exclude sensitive data)
COPY ["Controllers/", "./Controllers/"]
COPY ["Data/", "./Data/"]
COPY ["Dtos/", "./Dtos/"]
COPY ["Models/", "./Models/"]
COPY ["Services/", "./Services/"]
COPY ["Properties/", "./Properties/"]
COPY ["Program.cs", "./"]
COPY ["appsettings.json", "./"]

WORKDIR "/src"
RUN dotnet build "kozy-api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "kozy-api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app

# Change ownership to non-root user
COPY --from=publish --chown=dotnet:dotnet /app/publish .

# Switch to non-root user
USER dotnet

ENTRYPOINT ["dotnet", "kozy-api.dll"]
