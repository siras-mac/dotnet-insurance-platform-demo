# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the whole source tree (project references span multiple projects).
COPY src/ ./src/

RUN dotnet restore "src/Insurance.Api/Insurance.Api.csproj"
RUN dotnet publish "src/Insurance.Api/Insurance.Api.csproj" \
    -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Insurance.Api.dll"]
