# Builds either API: PROJECT says which one. The context is the examples folder.
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG PROJECT
WORKDIR /examples
COPY Directory.Build.props .
COPY 03-logs/src 03-logs/src
RUN dotnet publish 03-logs/src/$PROJECT -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
ARG PROJECT
ENV DLL=$PROJECT.dll
WORKDIR /app
COPY --from=build /app .
CMD ["sh", "-c", "exec dotnet $DLL"]
