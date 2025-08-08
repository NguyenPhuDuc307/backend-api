#!/bin/bash

# Run tests with OpenCover format for SonarQube compatibility
dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults

# Begin SonarQube analysis with OpenCover format
dotnet sonarscanner begin /k:"kozy" \
    /d:sonar.host.url="http://localhost:9000" \
    /d:sonar.token="sqp_570d163600cfca5b0f864b28ce7422ee2aafb17b" \
    /d:sonar.scanner.scanAll=false \
    /d:sonar.cs.opencover.reportsPaths="TestResults/**/coverage.opencover.xml" \
    /d:sonar.exclusions="**/bin/**,**/obj/**,**/wwwroot/**,**/Migrations/**,**/Program.cs" \
    /d:sonar.test.exclusions="**/bin/**,**/obj/**"

# Build the project
dotnet build --no-restore

# End SonarQube analysis
dotnet sonarscanner end /d:sonar.token="sqp_570d163600cfca5b0f864b28ce7422ee2aafb17b"