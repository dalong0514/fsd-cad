using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using dataflow_cs.Core.Services;
using dataflow_cs.Utils.AOP;
using dataflow_cs.Utils.Helpers;
using System;
using System.IO;

namespace dataflow_cs.Business.Commands.Common
{
    /// <summary>
    /// 测试错误处理机制的命令
    /// </summary>
    public class TestErrorHandlingCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "CsTestErrorHandling";

        /// <summary>
        /// 执行命令核心逻辑
        /// </summary>
        protected override bool ExecuteCore(Editor editor, Database database)
        {
            editor.WriteMessage("\n=== 测试错误处理机制 ===");
            editor.WriteMessage("\n1. 测试基本错误处理");
            editor.WriteMessage("\n2. 测试AOP异常处理");
            editor.WriteMessage("\n3. 测试服务器模式错误处理");

            // 显示测试选项
            PromptKeywordOptions options = new PromptKeywordOptions("\n请选择测试类型:");
            options.Keywords.Add("Basic", "基本错误处理");
            options.Keywords.Add("AOP", "AOP异常处理");
            options.Keywords.Add("Server", "服务器模式");
            options.Keywords.Add("Cancel", "取消");
            options.AllowNone = false;

            PromptResult result = editor.GetKeywords(options);
            if (result.Status != PromptStatus.OK)
            {
                return false;
            }

            switch (result.StringResult)
            {
                case "Basic":
                    TestBasicErrorHandling(editor, database);
                    break;
                case "AOP":
                    TestAOPErrorHandling(editor, database);
                    break;
                case "Server":
                    TestServerModeErrorHandling(editor, database);
                    break;
                case "Cancel":
                    return false;
            }

            return true;
        }

        /// <summary>
        /// 测试基本错误处理
        /// </summary>
        private void TestBasicErrorHandling(Editor editor, Database database)
        {
            editor.WriteMessage("\n=== 测试基本错误处理 ===");

            try
            {
                // 故意抛出异常
                throw new InvalidOperationException("这是测试的基本错误处理异常");
            }
            catch (System.Exception ex)
            {
                ErrorHandler.HandleException(ex, "基本错误处理测试");
            }
        }

        /// <summary>
        /// 测试AOP异常处理
        /// </summary>
        [ReportAndSwallowException]
        [AddContextOnException]
        private void TestAOPErrorHandling(Editor editor, Database database)
        {
            editor.WriteMessage("\n=== 测试AOP异常处理 ===");
            editor.WriteMessage("\n这个方法使用了AOP特性，异常会被自动处理");

            // 故意抛出异常，AOP特性会自动处理
            throw new ArgumentException("这是AOP错误处理测试异常");
        }

        /// <summary>
        /// 测试服务器模式错误处理
        /// </summary>
        private void TestServerModeErrorHandling(Editor editor, Database database)
        {
            editor.WriteMessage("\n=== 测试服务器模式错误处理 ===");
            editor.WriteMessage("\n这个测试会模拟服务器模式下的错误处理");

            // 模拟服务器模式（创建服务器模式检测文件）
            string serverModeFile = @"D:\服务器成图不显示弹窗.txt";
            bool wasServerMode = File.Exists(serverModeFile);

            try
            {
                if (!wasServerMode)
                {
                    File.WriteAllText(serverModeFile, "服务器模式");
                }

                // 使用AOP特性测试服务器模式
                TestServerErrorMethod(editor, database);
            }
            finally
            {
                // 清理服务器模式文件
                if (!wasServerMode && File.Exists(serverModeFile))
                {
                    File.Delete(serverModeFile);
                }
            }
        }

        /// <summary>
        /// 测试服务器错误处理方法
        /// </summary>
        [ReportAndSwallowException]
        [AddContextOnException]
        private void TestServerErrorMethod(Editor editor, Database database)
        {
            // 在服务器模式下，这个异常会被写入JSON文件而不是显示对话框
            throw new ApplicationException("这是服务器模式下的测试异常");
        }

        /// <summary>
        /// 命令注册方法
        /// </summary>
        [CommandMethod("CsTestErrorHandling")]
        public static void CommandMethod()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;

            var command = new TestErrorHandlingCommand();
            command.Execute(doc.Editor, doc.Database);
        }
    }
}