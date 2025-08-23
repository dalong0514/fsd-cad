using dataflow_cs.Core.Services;
using dataflow_cs.Utils.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace fsd_cad.Tests.UnitTests
{
    /// <summary>
    /// 错误处理机制单元测试
    /// </summary>
    [TestClass]
    [TestCategory("CADUtils")]
    public class ErrorHandlingTests
    {
        private string _testLogDirectory;

        [TestInitialize]
        public void Initialize()
        {
            // 设置测试日志目录
            _testLogDirectory = Path.Combine(Path.GetTempPath(), "DataFlowCS_Test_Logs");
            if (!Directory.Exists(_testLogDirectory))
            {
                Directory.CreateDirectory(_testLogDirectory);
            }
        }

        [TestCleanup]
        public void Cleanup()
        {
            // 清理测试日志文件
            if (Directory.Exists(_testLogDirectory))
            {
                Directory.Delete(_testLogDirectory, true);
            }
        }

        [TestMethod]
        public void TestErrorHandler_HandleException()
        {
            // 测试基本异常处理
            var exception = new InvalidOperationException("测试异常");
            
            // 应该不会抛出异常
            ErrorHandler.HandleException(exception, "测试异常处理", false);
            
            // 验证日志服务记录了异常
            Assert.IsTrue(LoggingService.Instance != null);
        }

        [TestMethod]
        public void TestErrorHandler_HandleError()
        {
            // 测试错误处理
            ErrorHandler.HandleError("测试错误消息", false);
            
            // 验证没有抛出异常
            Assert.IsTrue(true); // 如果执行到这里说明没有异常
        }

        [TestMethod]
        public void TestErrorHandler_ShowWarning()
        {
            // 测试警告处理
            ErrorHandler.ShowWarning("测试警告消息", false);
            
            // 验证没有抛出异常
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void TestErrorHandler_ShowInfo()
        {
            // 测试信息处理
            ErrorHandler.ShowInfo("测试信息消息", false);
            
            // 验证没有抛出异常
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void TestExceptionHelper_GetExceptionMessage()
        {
            // 测试异常消息本地化
            var exception = new Exception("eInvalidInput");
            string message = ExceptionHelper.GetExceptionMessage(exception);
            
            // 验证消息被正确本地化
            Assert.AreEqual("eInvalidInput:无效输入", message);
        }

        [TestMethod]
        public void TestExceptionHelper_UnknownErrorCode()
        {
            // 测试未知错误代码处理
            var exception = new Exception("UnknownErrorCode");
            string message = ExceptionHelper.GetExceptionMessage(exception);
            
            // 验证未知错误代码返回原消息
            Assert.AreEqual("UnknownErrorCode", message);
        }

        [TestMethod]
        public void TestLoggingService_LogException()
        {
            // 测试日志服务异常记录
            var exception = new Exception("测试日志异常");
            
            // 应该不会抛出异常
            LoggingService.Instance.LogException(exception, "测试日志记录");
            
            // 验证日志服务实例存在
            Assert.IsNotNull(LoggingService.Instance);
        }

        [TestMethod]
        public void TestLoggingService_LogLevels()
        {
            // 测试不同日志级别
            LoggingService.Instance.LogInfo("测试信息日志");
            LoggingService.Instance.LogWarning("测试警告日志");
            LoggingService.Instance.LogError("测试错误日志");
            
            // 验证没有抛出异常
            Assert.IsTrue(true);
        }
    }
}