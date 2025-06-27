# CAD测试运行指南

## 概述

本文档描述如何在Microsoft Visual Studio中运行带有CAD运行环境的测试用例。由于AutoCAD API需要特定的运行时环境，这些测试需要特殊的配置。

## 测试分类

我们的测试分为两类：

### 1. 单元测试 (Unit Tests)
- **位置**: `fsd-cad.Tests/Utils/UtilsCommonTests.cs`
- **特点**: 不需要AutoCAD环境，可以独立运行
- **测试类别**: `[TestCategory("CADUtils")]`

### 2. 集成测试 (Integration Tests)
- **位置**: `fsd-cad.Tests/Integration/CADIntegrationTests.cs`
- **特点**: 需要完整的AutoCAD环境
- **测试类别**: `[TestCategory("Integration")]` 和 `[TestCategory("CAD")]`

## 运行方法

### 方法一：在Visual Studio中运行

#### 1. 准备工作
1. 确保已安装AutoCAD（推荐版本：2013或更高版本）
2. 确保项目已正确引用AutoCAD API DLL文件
3. 构建解决方案以确保没有编译错误

#### 2. 运行单元测试
```bash
# 在包管理器控制台中运行
dotnet test --filter "TestCategory=CADUtils"

# 或在测试资源管理器中选择CADUtils分类的测试
```

#### 3. 运行集成测试（需要AutoCAD环境）

**选项A：通过AutoCAD加载测试程序集**
1. 启动AutoCAD
2. 使用NETLOAD命令加载测试程序集：
   ```
   NETLOAD "路径\到\fsd-cad.Tests.dll"
   ```
3. 在AutoCAD命令行中运行测试

**选项B：配置Visual Studio启动AutoCAD**
1. 右键点击`fsd-cad.Tests`项目
2. 选择"属性" → "调试"
3. 设置：
   - 启动操作：启动外部程序
   - 外部程序：`C:\Program Files\Autodesk\AutoCAD 2013\acad.exe`
   - 命令行参数：`/ld "$(TargetPath)"`

### 方法二：使用测试运行设置文件

1. 在Visual Studio中：
   - 测试 → 配置运行设置 → 选择解决方案范围内的运行设置文件
   - 选择 `TestRunSettings.runsettings`

2. 运行测试：
   ```bash
   dotnet test --settings TestRunSettings.runsettings
   ```

### 方法三：命令行运行

```bash
# 运行所有测试
dotnet test

# 运行特定分类的测试
dotnet test --filter "TestCategory=CADUtils"
dotnet test --filter "TestCategory=Integration"

# 使用运行设置文件
dotnet test --settings TestRunSettings.runsettings --filter "TestCategory=CAD"
```

## 环境要求

### 必需组件
- **AutoCAD**: 2013或更高版本
- **.NET Framework**: 4.6.2或更高版本
- **Visual Studio**: 2019或更高版本（推荐2022）

### AutoCAD API DLL文件
确保以下DLL文件在项目中正确引用：
- `accoremgd.dll`
- `acdbmgd.dll` 
- `acmgd.dll`
- `AcCui.dll`

### 测试依赖包
- `Microsoft.NET.Test.Sdk`
- `MSTest`
- `Moq`
- `Newtonsoft.Json`

## 故障排除

### 常见问题

#### 1. "CAD环境不可用"错误
**原因**: AutoCAD未运行或测试不在AutoCAD上下文中执行
**解决方案**: 
- 确保AutoCAD正在运行
- 通过AutoCAD加载测试程序集
- 或使用配置的启动设置

#### 2. "找不到AutoCAD安装路径"错误
**原因**: AutoCAD安装在非标准路径
**解决方案**: 
- 修改`CADTestHelper.GetAutoCADPath()`方法中的路径列表
- 或设置环境变量指定AutoCAD路径

#### 3. DLL加载错误
**原因**: AutoCAD API DLL版本不匹配
**解决方案**: 
- 确保使用与已安装AutoCAD版本匹配的API DLL
- 检查平台目标（x86/x64）设置

#### 4. 测试超时
**原因**: CAD操作需要更多时间
**解决方案**: 
- 在`TestRunSettings.runsettings`中增加超时时间
- 优化测试代码以减少不必要的操作

### 调试技巧

1. **启用详细日志**:
   ```bash
   dotnet test --logger "console;verbosity=detailed"
   ```

2. **使用测试输出**:
   ```csharp
   [TestMethod]
   public void MyTest()
   {
       TestContext.WriteLine("调试信息");
       // 测试代码
   }
   ```

3. **检查CAD环境状态**:
   ```csharp
   var isAvailable = CADTestHelper.IsCADEnvironmentAvailable();
   TestContext.WriteLine($"CAD环境可用: {isAvailable}");
   ```

## 最佳实践

### 1. 测试组织
- 将需要CAD环境的测试放在单独的集成测试类中
- 使用`TestCategory`属性对测试进行分类
- 为CAD测试设置适当的超时时间

### 2. 环境管理
- 使用`CADTestHelper`类统一管理CAD环境
- 在测试开始前检查环境可用性
- 适当清理测试创建的临时对象

### 3. 测试数据
- 创建专门的测试数据生成方法
- 使用事务确保数据库状态一致性
- 在测试结束后清理创建的实体

### 4. 错误处理
- 对CAD API调用使用try-catch块
- 提供有意义的错误消息
- 使用`Assert.Inconclusive`标记环境依赖问题

## 示例工作流

```bash
# 1. 构建项目
dotnet build

# 2. 运行单元测试
dotnet test --filter "TestCategory=CADUtils&TestCategory!=Integration"

# 3. 启动AutoCAD并加载程序集
# (在AutoCAD中执行 NETLOAD 命令)

# 4. 运行集成测试
dotnet test --filter "TestCategory=Integration" --settings TestRunSettings.runsettings
```

## 联系方式

如果在运行CAD测试时遇到问题，请：
1. 检查本文档的故障排除部分
2. 确认环境配置是否正确
3. 查看测试输出日志获取详细错误信息

---

**注意**: CAD集成测试需要合法的AutoCAD许可证。请确保在运行测试时遵守相关的软件许可协议。 