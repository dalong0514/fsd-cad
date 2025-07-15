using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.EditorInput;

namespace fsd_cad.Tests.Helpers
{
    /// <summary>
    /// CAD测试辅助类，用于管理CAD环境和测试设置
    /// </summary>
    public static class CADTestHelper
    {
        private static bool _isCADEnvironmentInitialized = false;
        private static readonly object _lockObject = new object();

        /// <summary>
        /// 检查CAD环境是否可用
        /// </summary>
        /// <returns>如果CAD环境可用返回true，否则返回false</returns>
        public static bool IsCADEnvironmentAvailable()
        {
            try
            {
                // 尝试访问AutoCAD应用程序对象
                var app = Application.AcadApplication;
                return app != null;
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 初始化CAD测试环境
        /// </summary>
        public static void InitializeCADEnvironment()
        {
            lock (_lockObject)
            {
                if (_isCADEnvironmentInitialized)
                    return;

                try
                {
                    // 检查AutoCAD是否正在运行
                    if (!IsCADEnvironmentAvailable())
                    {
                        throw new InvalidOperationException("CAD环境不可用。请确保AutoCAD正在运行或测试在AutoCAD上下文中执行。");
                    }

                    // 这里可以添加其他初始化代码
                    // 例如：加载必要的ARX/DLL文件，设置测试数据库等

                    _isCADEnvironmentInitialized = true;
                }
                catch (System.Exception ex)
                {
                    throw new InvalidOperationException($"无法初始化CAD环境: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// 创建测试用的数据库和文档
        /// </summary>
        /// <returns>测试数据库</returns>
        public static Database CreateTestDatabase()
        {
            var db = new Database(true, true);
            return db;
        }

        /// <summary>
        /// 清理测试环境
        /// </summary>
        public static void CleanupTestEnvironment()
        {
            // 这里可以添加清理代码
            // 例如：删除临时文件，清理测试数据等
        }

        /// <summary>
        /// 跳过非CAD环境的测试
        /// </summary>
        /// <param name="testContext">测试上下文</param>
        public static void SkipIfCADNotAvailable(TestContext testContext = null)
        {
            if (!IsCADEnvironmentAvailable())
            {
                Assert.Inconclusive("此测试需要CAD环境支持。请在AutoCAD上下文中运行测试。");
            }
        }

        /// <summary>
        /// 获取AutoCAD安装路径
        /// </summary>
        /// <returns>AutoCAD安装路径</returns>
        public static string GetAutoCADPath()
        {
            // 常见的AutoCAD安装路径
            string[] possiblePaths = {
                @"C:\Program Files\Autodesk\AutoCAD 2024\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2023\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2022\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2021\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2020\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2019\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2018\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2017\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2016\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2015\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2014\acad.exe",
                @"C:\Program Files\Autodesk\AutoCAD 2013\acad.exe"
            };

            foreach (string path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            return null;
        }

        /// <summary>
        /// 启动AutoCAD进程用于测试
        /// </summary>
        /// <returns>AutoCAD进程</returns>
        public static Process StartAutoCADForTesting()
        {
            string cadPath = GetAutoCADPath();
            if (string.IsNullOrEmpty(cadPath))
            {
                throw new InvalidOperationException("找不到AutoCAD安装路径");
            }

            var processStartInfo = new ProcessStartInfo
            {
                FileName = cadPath,
                Arguments = "/nologo /nossm",
                UseShellExecute = false,
                CreateNoWindow = false
            };

            var process = Process.Start(processStartInfo);
            
            // 等待AutoCAD启动
            Thread.Sleep(5000);
            
            return process;
        }

        /// <summary>
        /// 在AutoCAD命令行中运行所有集成测试
        /// </summary>
        [CommandMethod("RUNINTEGRATIONTESTS")]
        public static void RunIntegrationTests()
        {
            try
            {
                // 初始化CAD环境
                InitializeCADEnvironment();
                
                // 获取当前文档
                var doc = Application.DocumentManager.MdiActiveDocument;
                var ed = doc.Editor;
                
                ed.WriteMessage("\n开始运行CAD集成测试...\n");
                
                // 运行所有集成测试方法
                var testClass = new fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests();
                
                // 基础环境测试
                ed.WriteMessage("\n--- 基础环境测试 ---\n");
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.CADEnvironment_VerifyBasicFunctionality), ed);
                
                // UtilsGetDraFrameInfoJObjectByXdata相关测试
                ed.WriteMessage("\n--- UtilsGetDraFrameInfoJObjectByXdata相关测试 ---\n");
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetDraFrameInfoJObjectByXdata_WithValidBlockReference_ReturnsValidJObject), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetDraFrameInfoJObjectByXdata_WithTextEntitiesContainingXData_ReturnsCorrectJObject), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetDraFrameInfoJObjectByXdata_WithInvalidObjectId_HandlesGracefully), ed);
                
                // 几何工具测试 - UtilsGetNewPointByOffset
                ed.WriteMessage("\n--- UtilsGetNewPointByOffset 测试 ---\n");
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointByOffset_PositiveOffset_ReturnsCorrectPoint), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointByOffset_NegativeOffset_ReturnsCorrectPoint), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointByOffset_ZeroOffset_ReturnsSamePoint), ed);
                
                // 几何工具测试 - UtilsGetNewPointsByXOffset
                ed.WriteMessage("\n--- UtilsGetNewPointsByXOffset 测试 ---\n");
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByXOffset_PositiveOffset_ReturnsCorrectPoints), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByXOffset_NegativeOffset_ReturnsCorrectPoints), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByXOffset_SingleCount_ReturnsSinglePoint), ed);
                
                // 几何工具测试 - UtilsGetNewPointsByYOffset
                ed.WriteMessage("\n--- UtilsGetNewPointsByYOffset 测试 ---\n");
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByYOffset_PositiveOffset_ReturnsCorrectPoints), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByYOffset_NegativeOffset_ReturnsCorrectPoints), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByYOffset_ZeroOffset_ReturnsSamePoints), ed);
                
                ed.WriteMessage("\n集成测试执行完成。\n");
            }
            catch (System.Exception ex)
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                var ed = doc.Editor;
                ed.WriteMessage($"\n测试执行失败: {ex.Message}\n");
            }
        }

        /// <summary>
        /// 在AutoCAD命令行中运行UtilsGetDraFrameInfoJObjectByXdata相关测试
        /// </summary>
        [CommandMethod("RUNDRAFRAMETESTS")]
        public static void RunDraFrameTests()
        {
            try
            {
                // 初始化CAD环境
                InitializeCADEnvironment();
                
                // 获取当前文档
                var doc = Application.DocumentManager.MdiActiveDocument;
                var ed = doc.Editor;
                
                ed.WriteMessage("\n开始运行UtilsGetDraFrameInfoJObjectByXdata测试...\n");
                
                // 运行UtilsGetDraFrameInfoJObjectByXdata相关测试方法
                var testClass = new fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests();
                
                // 运行每个测试方法
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetDraFrameInfoJObjectByXdata_WithValidBlockReference_ReturnsValidJObject), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetDraFrameInfoJObjectByXdata_WithTextEntitiesContainingXData_ReturnsCorrectJObject), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetDraFrameInfoJObjectByXdata_WithInvalidObjectId_HandlesGracefully), ed);
                
                ed.WriteMessage("\nUtilsGetDraFrameInfoJObjectByXdata测试执行完成。\n");
            }
            catch (System.Exception ex)
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                var ed = doc.Editor;
                ed.WriteMessage($"\n测试执行失败: {ex.Message}\n");
            }
        }

        /// <summary>
        /// 在AutoCAD命令行中运行几何工具相关测试
        /// </summary>
        [CommandMethod("RUNGEOMETRYTESTS")]
        public static void RunGeometryTests()
        {
            try
            {
                // 初始化CAD环境
                InitializeCADEnvironment();
                
                // 获取当前文档
                var doc = Application.DocumentManager.MdiActiveDocument;
                var ed = doc.Editor;
                
                ed.WriteMessage("\n开始运行几何工具测试...\n");
                
                // 运行几何工具相关测试方法
                var testClass = new fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests();
                
                // UtilsGetNewPointByOffset 测试
                ed.WriteMessage("\n--- UtilsGetNewPointByOffset 测试 ---\n");
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointByOffset_PositiveOffset_ReturnsCorrectPoint), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointByOffset_NegativeOffset_ReturnsCorrectPoint), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointByOffset_ZeroOffset_ReturnsSamePoint), ed);
                
                // UtilsGetNewPointsByXOffset 测试
                ed.WriteMessage("\n--- UtilsGetNewPointsByXOffset 测试 ---\n");
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByXOffset_PositiveOffset_ReturnsCorrectPoints), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByXOffset_NegativeOffset_ReturnsCorrectPoints), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByXOffset_SingleCount_ReturnsSinglePoint), ed);
                
                // UtilsGetNewPointsByYOffset 测试
                ed.WriteMessage("\n--- UtilsGetNewPointsByYOffset 测试 ---\n");
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByYOffset_PositiveOffset_ReturnsCorrectPoints), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByYOffset_NegativeOffset_ReturnsCorrectPoints), ed);
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.UtilsGetNewPointsByYOffset_ZeroOffset_ReturnsSamePoints), ed);
                
                ed.WriteMessage("\n几何工具测试执行完成。\n");
            }
            catch (System.Exception ex)
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                var ed = doc.Editor;
                ed.WriteMessage($"\n测试执行失败: {ex.Message}\n");
            }
        }

        /// <summary>
        /// 在AutoCAD命令行中运行基础CAD环境验证测试
        /// </summary>
        [CommandMethod("RUNBASICTESTS")]
        public static void RunBasicTests()
        {
            try
            {
                // 初始化CAD环境
                InitializeCADEnvironment();
                
                // 获取当前文档
                var doc = Application.DocumentManager.MdiActiveDocument;
                var ed = doc.Editor;
                
                ed.WriteMessage("\n开始运行基础CAD环境测试...\n");
                
                // 运行基础测试方法
                var testClass = new fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests();
                
                RunTestMethod(testClass, nameof(fsd_cad.Tests.IntegrationTests.CADIntegrationUtilsCommonTests.CADEnvironment_VerifyBasicFunctionality), ed);
                
                ed.WriteMessage("\n基础CAD环境测试执行完成。\n");
            }
            catch (System.Exception ex)
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                var ed = doc.Editor;
                ed.WriteMessage($"\n测试执行失败: {ex.Message}\n");
            }
        }

        /// <summary>
        /// 运行单个测试方法
        /// </summary>
        private static void RunTestMethod(object testInstance, string methodName, Editor editor)
        {
            try
            {
                editor.WriteMessage($"\n正在运行测试: {methodName}");
                
                var method = testInstance.GetType().GetMethod(methodName);
                if (method != null)
                {
                    method.Invoke(testInstance, null);
                    editor.WriteMessage(" - 通过\n");
                }
                else
                {
                    editor.WriteMessage(" - 跳过（方法未找到）\n");
                }
            }
            catch (System.Exception ex)
            {
                editor.WriteMessage($" - 失败: {ex.Message}\n");
            }
        }
    }
} 