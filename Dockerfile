# Build stage: restore and publish with the full SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj first so restore is cached unless dependencies change
COPY BookstoreWebApplication1/BookstoreWebApplication1.csproj BookstoreWebApplication1/
RUN dotnet restore BookstoreWebApplication1/BookstoreWebApplication1.csproj

COPY BookstoreWebApplication1/ BookstoreWebApplication1/
RUN dotnet publish BookstoreWebApplication1/BookstoreWebApplication1.csproj -c Release -o /app/publish --no-restore

# Runtime stage: smaller image with only the ASP.NET runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# non-root user built into the .NET images, listens on 8080 by default
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "BookstoreWebApplication1.dll"]
