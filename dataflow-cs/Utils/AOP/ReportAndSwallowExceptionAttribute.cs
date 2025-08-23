using Newtonsoft.Json.Linq;
using PostSharp.Aspects;
using PostSharp.Extensibility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace dataflow_cs.Utils.AOP
{
    /// <summary>
    /// AOP异常处理特性 - 报告异常并继续执行
    /// </summary>
    [PSerializable]
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Assembly, AllowMultiple = false)]
    public sealed class ReportAndSwallowExceptionAttribute : OnExceptionAspect
    {
        /// <summary>
        /// 异常发生时调用，报告异常并继续执行
        /// </summary>
        public override void OnException(MethodExecutionArgs args)
        {
            List<string> exceptionInfos = new List<string>();

            exceptionInfos.Add("异常信息");
            exceptionInfos.Add("--------------------------------------------------------------");
            exceptionInfos.Add(args.Exception.ToString());
            exceptionInfos.Add("--------------------------------------------------------------");

            var additionalContext = (StringBuilder)args.Exception.Data["Context"];

            if (additionalContext != null)
            {
                exceptionInfos.Add("附加上下文信息（带参数值的调用堆栈）");
                exceptionInfos.Add("--------------------------------------------------------------");
                exceptionInfos.Add(additionalContext.ToString());
                exceptionInfos.Add("--------------------------------------------------------------");
            }

            exceptionInfos.Add("*** 忽略异常并继续执行 ***");
            string message = string.Join(Environment.NewLine, exceptionInfos.ToArray());

            string serverModeFile = @"D:\服务器成图不显示弹窗.txt";
            if (!File.Exists(serverModeFile))
            {
                // 客户端模式 - 显示错误对话框
                ShowDialog(ExceptionHelper.GetExceptionMessage(args.Exception), message);
            }
            else
            {
                // 服务器模式 - 写入JSON日志文件
                HandleServerError(message);
            }

            args.FlowBehavior = FlowBehavior.Continue;
        }

        /// <summary>
        /// 处理服务器模式下的错误
        /// </summary>
        private void HandleServerError(string message)
        {
            try
            {
                JObject errorReport = new JObject();
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                string errorReportFile = timestamp + "_create_draw.json";
                string errorReportDir = @"D:\dataflowcad\tempdata\CreateDrawErrorLog";

                if (!Directory.Exists(errorReportDir))
                {
                    Directory.CreateDirectory(errorReportDir);
                }

                string errorReportPath = Path.Combine(errorReportDir, errorReportFile);
                errorReport["errorMessage"] = message;
                errorReport["timestamp"] = timestamp;
                errorReport["environment"] = "Server";

                File.WriteAllText(errorReportPath, errorReport.ToString());
            }
            catch (Exception ex)
            {
                // 如果服务器错误处理失败，记录到调试输出
                System.Diagnostics.Debug.WriteLine($"服务器错误处理失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 显示错误对话框
        /// </summary>
        [STAThread]
        private void ShowDialog(string message, string detail)
        {
            try
            {
                System.Windows.Forms.Application.EnableVisualStyles();
                var errorForm = new ErrorForm(message, detail);
                errorForm.ShowDialog();
            }
            catch (Exception ex)
            {
                // 如果对话框显示失败，使用简单的消息框
                MessageBox.Show(
                    $"发生错误: {message}\n\n详细信息: {detail.Substring(0, Math.Min(500, detail.Length))}...",
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}