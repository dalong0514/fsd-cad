using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using dataflow_cs.Core.Services;
using dataflow_cs.Utils.CADUtils;
using dataflow_cs.Utils.Helpers;
using System;
using System.Windows;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Geometry;

namespace dataflow_cs.Business.Commands.Common
{
    /// <summary>
    /// 测试命令
    /// </summary>
    public class CommonModifyBlockBasePointCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLCommandModifyBlockBasePoint";

        /// <summary>
        /// 执行命令核心逻辑
        /// </summary>
        /// <param name="editor">编辑器</param>
        /// <param name="database">数据库</param>
        /// <returns>命令执行结果</returns>
        protected override bool ExecuteCore(Editor editor, Database database)
        {
            try
            {
                // 显示测试信息
                editor.WriteMessage("\n开始执行命令...");
                
                // 提示用户选择一个块参照

                return false;
            }
            catch (Exception ex)
            {
                editor.WriteMessage($"\n执行命令时发生错误: {ex.Message}");
                return false;
            }
        }
        
    }
} 