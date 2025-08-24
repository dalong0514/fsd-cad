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

# Run specific test method
dotnet test --filter "FullyQualifiedName~UtilsCommonTests.TestMethodName"

# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"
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
- **dataflow-cs/**: Main AutoCAD extension library (.NET Framework 4.0)
  - **Business/Commands/**: AutoCAD command implementations (ICommandHandler pattern)
    - **Common/**: General utility commands
    - **GsLc/**: Process flow diagram commands
    - **GsPg/**: Process piping commands
  - **Core/**: Interfaces and base services
    - **Interfaces/**: ICommandHandler, IConfigurationService, etc.
    - **Services/**: CommandHandlerBase, ActiveDocumentService, LoggingService
    - **Models/**: Domain models like PipeModel
    - **ValueObjects/**: MenuConfig and other value objects
  - **Presentation/**: WPF UI components
    - **ViewModels/**: MVVM view models
    - **Views/**: WPF windows and palettes
    - **Controls/**: Custom WPF controls
  - **Utils/**: Utility classes for CAD operations
    - **CADUtils/**: AutoCAD-specific utilities
    - **CommonUtils/**: General utilities
    - **ConstUtils/**: Constants and configuration
    - **JigUtils/**: Interactive drawing jigs

- **fsd-cad.Tests/**: Test project with MSTest framework (.NET Framework 4.6.2)
  - **UnitTests/**: Tests that don't require AutoCAD (CADUtils category)
  - **IntegrationTests/**: Tests requiring AutoCAD environment (Integration category)
  - **Helpers/**: CADTestHelper for test environment setup

### Key Dependencies
- **AutoCAD API**: accoremgd.dll, acdbmgd.dll, acmgd.dll, AcCui.dll (from ../CADDLL/)
- **UI Framework**: MahApps.Metro, ControlzEx, System.Windows.Interactivity
- **Serialization**: Newtonsoft.Json
- **MVVM**: CommunityToolkit.Mvvm
- **Testing**: MSTest, Moq, Microsoft.NET.Test.Sdk

### AutoCAD Integration
- Commands are implemented as `ICommandHandler` implementations
- Uses AutoCAD's `CommandMethod` attribute for command registration
- Centralized command management in `GsLcCommandManager.cs`
- WPF palettes for interactive UI within AutoCAD
- Jig implementations for interactive drawing operations
- Supports multiple AutoCAD versions (2006-2021) via DLL references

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
- Fast execution, suitable for CI/CD

### Integration Tests (`Integration` category)
- Located in `fsd-cad.Tests/IntegrationTests/`
- Require AutoCAD runtime environment
- Test AutoCAD API interactions and drawing operations
- Use `TestRunSettings.runsettings` for configuration
- Configured to launch AutoCAD automatically in debug mode

### Test Execution
```bash
# Run only unit tests
dotnet test --filter "TestCategory=CADUtils"

# Run only integration tests (requires AutoCAD)
dotnet test --filter "TestCategory=Integration" --settings TestRunSettings.runsettings

# Run specific test class
dotnet test --filter "FullyQualifiedName~UtilsCommonTests"

# Run specific test method
dotnet test --filter "FullyQualifiedName~UtilsCommonTests.TestMethodName"

# Run tests with specific AutoCAD version
dotnet test --filter "TestCategory=Integration" --settings TestRunSettings.runsettings /p:CADPath="C:\\Program Files\\Autodesk\\AutoCAD 2021\\acad.exe"
```

## AutoCAD Version Support

The project supports multiple AutoCAD versions through DLL references in `../CADDLL/`:
- AutoCAD 2006, 2008, 2010, 2013, 2015, 2021
- Default build uses AutoCAD 2013 API
- Change HintPath in project files to target different versions
- Test project configured for AutoCAD 2013 by default

## Important Files

- `dataflow-cs.sln`: Visual Studio solution file
- `dataflow-cs/dataflow-cs.csproj`: Main project file (.NET 4.0)
- `fsd-cad.Tests/fsd-cad.Tests.csproj`: Test project file (.NET 4.6.2)
- `TestRunSettings.runsettings`: Test configuration for CAD environment
- `README_CAD_Testing.md`: Detailed testing guide with AutoCAD setup instructions
- `GsLcCommandManager.cs`: Central command registration and management

## Common Tasks

### Adding New AutoCAD Commands
1. Create class in `Business/Commands/` folder
2. Implement `ICommandHandler` interface
3. Add `[CommandMethod]` attribute with command name
4. Register in `GsLcCommandManager.cs` within appropriate category method
5. Follow naming convention: DL[Category][CommandName]

### Creating UI Components
1. Add WPF windows in `Presentation/Views/Windows/`
2. Create view models in `Presentation/ViewModels/`
3. Use MahApps.Metro for Metro-style UI
4. Follow MVVM pattern with CommunityToolkit.Mvvm

### Testing CAD Operations
1. Use `CADTestHelper` class for environment setup
2. Mark integration tests with `[TestCategory("Integration")]`
3. Handle AutoCAD context properly in tests
4. Use transactions for database operations
5. Clean up test artifacts after execution

### Debugging Integration Tests
1. Set test project as startup project
2. Debug configuration automatically launches AutoCAD
3. Use `TestContext.WriteLine()` for debug output
4. Check AutoCAD command line for test execution messages

## Command Categories

The project organizes commands into logical categories:
- **通用命令**: General utility commands
- **工艺二维配管**: Process piping commands  
- **工艺流程图**: Process flow diagram commands
- **仪表类命令**: Instrumentation commands
- **阀门类命令**: Valve commands (organized by subtype)
- **设备位号**: Equipment tag commands
- **设备表格**: Equipment table commands

Each category has dedicated registration methods in `GsLcCommandManager.cs` with corresponding `[CommandMethod]` attributes.

- 新增文件、删除文件、修改文件名，需要更新这些文件所属项目的`.csproj`文件。