#!/bin/bash

# SonarQube Analysis Script
echo "🚀 Starting SonarQube Analysis..."

# Set Java 17 for SonarQube
export JAVA_HOME=/opt/homebrew/opt/openjdk@17
export PATH="$JAVA_HOME/bin:$PATH"

# Check Java version
echo "☕ Java version:"
java -version

# SonarQube Configuration
SONAR_HOST_URL="http://localhost:9000"
SONAR_TOKEN="sqp_f994fa8930f5b73cf04091cb40b57a8469a73db8"
PROJECT_KEY="kozy-api"

# Clean previous results
echo "🧹 Cleaning previous results..."
rm -rf TestResults/ .sonarqube/

# Restore and build
echo "🏗️ Building project..."
dotnet restore
dotnet build

# Run tests with coverage
echo "🧪 Running tests with coverage..."
dotnet test \
  --collect:"XPlat Code Coverage" \
  --results-directory "./TestResults" \
  --settings coverlet.runsettings

# Check if coverage file exists
COVERAGE_FILE=$(find ./TestResults -name "coverage.cobertura.xml" | head -1)
if [ -z "$COVERAGE_FILE" ]; then
    echo "❌ No coverage file found!"
    exit 1
else
    echo "✅ Coverage file found: $COVERAGE_FILE"
fi

# Begin SonarQube analysis
echo "🚀 Beginning SonarQube analysis..."
dotnet sonarscanner begin \
  /k:"$PROJECT_KEY" \
  /d:sonar.host.url="$SONAR_HOST_URL" \
  /d:sonar.token="$SONAR_TOKEN" \
  /d:sonar.cs.opencover.reportsPaths="$COVERAGE_FILE" \
  /d:sonar.coverage.exclusions="**/Program.cs,**/*Tests.cs,**/Migrations/**" \
  /d:sonar.exclusions="**/bin/**,**/obj/**,**/TestResults/**,**/CoverageReport/**" \
  /d:sonar.scm.provider="git" \
  /d:sonar.scm.disabled="false"

# Build for SonarQube
echo "🔄 Building for SonarQube analysis..."
dotnet build --no-restore

# End SonarQube analysis
echo "🏁 Ending SonarQube analysis..."
dotnet sonarscanner end /d:sonar.token="$SONAR_TOKEN"

if [ $? -eq 0 ]; then
    echo "✅ SonarQube analysis completed successfully!"
    echo "🌐 Check results at: $SONAR_HOST_URL/dashboard?id=$PROJECT_KEY"
else
    echo "❌ SonarQube analysis failed!"
    exit 1
fi
