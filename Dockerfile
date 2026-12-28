FROM mcr.microsoft.com/playwright/dotnet:v1.66.1-noble

WORKDIR /src

COPY AutomationLab.Tests/AutomationLab.Tests.csproj AutomationLab.Tests/
RUN dotnet restore AutomationLab.Tests/AutomationLab.Tests.csproj

COPY AutomationLab.Tests/ AutomationLab.Tests/
WORKDIR /src/AutomationLab.Tests

RUN dotnet build --no-restore --configuration Release \
    && mkdir -p bin/Release/net10.0/Screenshots bin/Release/net10.0/Traces

ENTRYPOINT ["dotnet", "test", "--no-build", "--configuration", "Release"]
