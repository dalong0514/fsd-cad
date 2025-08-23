using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using dataflow_cs.Utils.Helpers;
using System;

namespace dataflow_cs.Core.Services
{
    /// <summary>
    /// 抽象命令基类，提供标准执行流程
    /// </summary>
    public abstract class BaseCommand
    {
        /// <summary>
        /// 当前数据库
        /// </summary>
        protected Database DB { get; set; }

        /// <summary>
        /// 当前文档
        /// </summary>
        protected Document Doc { get; set; }

        /// <summary>
        /// 执行消息
        /// </summary>
        protected string m_message = "执行成功";

        /// <summary>
        /// 执行命令
        /// </summary>
        public virtual bool DoCmd()
        {
            try
            {
                Init();
            }
            catch (Exception ex)
            {
                Doc.Editor.WriteMessage("\n功能初始化失败");
                ErrorHandler.HandleException(ex, "命令初始化失败");
                return false;
            }

            if (!Analyse())
            {
                Doc.Editor.WriteMessage("\n功能预处理取消");
                return false;
            }

            return Execute();
        }

        /// <summary>
        /// 初始化命令
        /// </summary>
        public abstract void Init();

        /// <summary>
        /// 分析执行条件
        /// </summary>
        public abstract bool Analyse();

        /// <summary>
        /// 执行命令核心逻辑
        /// </summary>
        public abstract bool Execute();

        /// <summary>
        /// 获取当前文档和数据库
        /// </summary>
        protected void GetCurrentDocument()
        {
            Doc = Application.DocumentManager.MdiActiveDocument;
            if (Doc == null)
            {
                throw new InvalidOperationException("没有活动的AutoCAD文档");
            }
            DB = Doc.Database;
        }

        /// <summary>
        /// 显示执行结果消息
        /// </summary>
        protected void ShowResultMessage()
        {
            if (Doc != null && Doc.Editor != null)
            {
                Doc.Editor.WriteMessage($"\n{m_message}");
            }
        }

        /// <summary>
        /// 设置错误消息
        /// </summary>
        protected void SetErrorMessage(string message)
        {
            m_message = message;
            ErrorHandler.HandleError(message, false);
        }

        /// <summary>
        /// 设置成功消息
        /// </summary>
        protected void SetSuccessMessage(string message)
        {
            m_message = message;
            ErrorHandler.ShowInfo(message, false);
        }
    }
}