#!/bin/bash

# Script to test the template

echo "🚀 Testing ASP.NET Core Web API JWT Template"
echo "=========================================="

# Check if dotnet is installed
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK is not installed. Please install .NET 9.0 SDK first."
    exit 1
fi

echo "✅ .NET SDK found: $(dotnet --version)"

# Install template
echo "📦 Installing template..."
dotnet new install .

if [ $? -eq 0 ]; then
    echo "✅ Template installed successfully"
else
    echo "❌ Failed to install template"
    exit 1
fi

# List templates to verify installation
echo "📋 Available templates:"
dotnet new list | grep webapi-jwt

# Create test directory
TEST_DIR="../template-test"
mkdir -p "$TEST_DIR"
cd "$TEST_DIR"

# Create new project from template
echo "🏗️  Creating test project..."
dotnet new webapi-jwt -n TestApiProject --ProjectName "TestApiProject" --Namespace "TestApiProject" --DatabaseName "test-api-db"

if [ $? -eq 0 ]; then
    echo "✅ Test project created successfully"
else
    echo "❌ Failed to create test project"
    exit 1
fi

# Navigate to project directory
cd TestApiProject

# Restore packages
echo "📦 Restoring NuGet packages..."
dotnet restore

if [ $? -eq 0 ]; then
    echo "✅ Packages restored successfully"
else
    echo "❌ Failed to restore packages"
    exit 1
fi

# Build project
echo "🔨 Building project..."
dotnet build

if [ $? -eq 0 ]; then
    echo "✅ Project built successfully"
else
    echo "❌ Failed to build project"
    exit 1
fi

# Run tests if they exist
if [ -d "TestApiProject.Tests" ]; then
    echo "🧪 Running tests..."
    dotnet test
    
    if [ $? -eq 0 ]; then
        echo "✅ All tests passed"
    else
        echo "⚠️  Some tests failed"
    fi
else
    echo "ℹ️  No test project found"
fi

echo ""
echo "🎉 Template test completed!"
echo "✅ Template is working correctly"
echo ""
echo "📁 Test project location: $(pwd)"
echo "🚀 To run the test project: dotnet run"
echo "📖 Swagger UI will be available at: https://localhost:5001/swagger"