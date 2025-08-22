# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a **dataflow-cs** AutoCAD .NET API extension project that provides custom commands and utilities for AutoCAD. The project targets .NET Framework 4.0 and integrates with AutoCAD through the AutoCAD Managed .NET API.

## Build Commands

### Main Project Build
```bash
# Build Debug configuration
msbuild dataflow-cs.sln /p:Configuration=Debug

# Build Release configuration (outputs to ../TargetDLL/)
msbuild dataflow-cs.sln /p:Configuration=Release

# Clean solution
msbuild dataflow-cs.sln /t:Clean
```

### Test Project
```bash
# Run unit tests (CADUtils category - no AutoCAD required)
dotnet test --filter "TestCategory=CADUtils"

# Run integration tests (requires AutoCAD environment)
dotnet test --filter "TestCategory=Integration" --settings TestRunSettings.runsettings

# Run all tests
dotnet test
```

### NuGet Package Management
```bash
# Restore NuGet packages
nuget restore dataflow-cs.sln

# Update specific package
nuget update dataflow-cs.sln -Id PackageName
```

## Architecture

### Project Structure
- **dataflow-cs/**: Main AutoCAD extension library
  - **Business/Commands/**: AutoCAD command implementations
  - **Core/**: Interfaces and base services
  - **Presentation/**: WPF UI components (palettes, windows)
  - **Utils/**: Utility classes for CAD operations
  - **Domain/**: Domain models and repositories

- **fsd-cad.Tests/**: Test project with MSTest framework
  - **UnitTests/**: Tests that don't require AutoCAD
  - **IntegrationTests/**: Tests requiring AutoCAD environment

### Key Dependencies
- **AutoCAD API**: accoremgd.dll, acdbmgd.dll, acmgd.dll, AcCui.dll
- **UI Framework**: MahApps.Metro, ControlzEx
- **Serialization**: Newtonsoft.Json
- **MVVM**: CommunityToolkit.Mvvm
- **Testing**: MSTest, Moq

### AutoCAD Integration
- Commands are implemented as `ICommandHandler` implementations
- Uses AutoCAD's `CommandMethod` attribute for command registration
- WPF palettes for interactive UI within AutoCAD
- Jig implementations for interactive drawing operations

## Development Workflow

1. **Build**: Use MSBuild to compile the solution
2. **Test**: Run unit tests first, then integration tests with AutoCAD
3. **Debug**: Configure test project to launch AutoCAD for debugging
4. **Deploy**: Release build outputs to `../TargetDLL/` for AutoCAD loading

## Testing Strategy

### Unit Tests (`CADUtils` category)
- Located in `fsd-cad.Tests/UnitTests/`
- No AutoCAD dependency
- Test utility classes and business logic

### Integration Tests (`Integration` category)
- Located in `fsd-cad.Tests/IntegrationTests/`
- Require AutoCAD runtime
- Test AutoCAD API interactions
- Use `TestRunSettings.runsettings` for configuration

### Test Execution
```bash
# Run only unit tests
dotnet test --filter "TestCategory=CADUtils"

# Run only integration tests (requires AutoCAD)
dotnet test --filter "TestCategory=Integration" --settings TestRunSettings.runsettings

# Run specific test class
dotnet test --filter "FullyQualifiedName~UtilsCommonTests"
```

## AutoCAD Version Support

The project supports multiple AutoCAD versions through DLL references in `../CADDLL/`:
- AutoCAD 2006, 2008, 2010, 2013, 2015, 2021
- Default build uses AutoCAD 2013 API
- Change HintPath in project files to target different versions

## Important Files

- `dataflow-cs.sln`: Visual Studio solution file
- `dataflow-cs/dataflow-cs.csproj`: Main project file
- `fsd-cad.Tests/fsd-cad.Tests.csproj`: Test project file
- `TestRunSettings.runsettings`: Test configuration for CAD environment
- `README_CAD_Testing.md`: Detailed testing guide

## Common Tasks

### Adding New AutoCAD Commands
1. Create class in `Business/Commands/` folder
2. Implement `ICommandHandler` interface
3. Add `[CommandMethod]` attribute with command name
4. Register in appropriate command manager

### Creating UI Components
1. Add WPF windows in `Presentation/Views/Windows/`
2. Create view models in `Presentation/ViewModels/`
3. Use MahApps.Metro for Metro-style UI

### Testing CAD Operations
1. Use `CADTestHelper` class for environment setup
2. Mark integration tests with `[TestCategory("Integration")]`
3. Handle AutoCAD context properly in tests