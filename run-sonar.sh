#!/bin/bash

# Remove TestResults directory if it exists
if [ -d "./TestResults" ]; then
    rm -rf ./TestResults
fi

# Run tests with OpenCover format for SonarQube compatibility
dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults

# Begin SonarQube analysis with OpenCover format
dotnet sonarscanner begin /k:"kozy-api" \
    /d:sonar.host.url="http://localhost:9000" \
    /d:sonar.token="sqp_c7fd42b17716ff30ad1b0901913a671a8b2e12e5" \
    /d:sonar.scanner.scanAll=false \
    /d:sonar.cs.opencover.reportsPaths="TestResults/**/coverage.opencover.xml" \
    /d:sonar.exclusions="**/bin/**,**/obj/**,**/wwwroot/**,**/Migrations/**,**/Program.cs" \
    /d:sonar.test.exclusions="**/bin/**,**/obj/**"

# Build the project
dotnet build --no-restore

# End SonarQube analysis
dotnet sonarscanner end /d:sonar.token="sqp_c7fd42b17716ff30ad1b0901913a671a8b2e12e5"