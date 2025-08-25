using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using dataflow_cs.Core.Services;
using dataflow_cs.Utils.CADUtils;
using dataflow_cs.Utils.Helpers;
using System;
using System.Windows;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Geometry;
using System.Collections.Generic;
using System.Linq;
using dataflow_cs.Utils.AOP;

namespace dataflow_cs.Business.Commands.Common
{
    /// <summary>
    /// 修改块属性文字高度命令
    /// </summary>
    public class CommonModifyBlockTextHeightCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "CommonModifyBlockTextHeightCommand";

        /// <summary>
        /// 执行命令核心逻辑
        /// </summary>
        /// <param name="editor">编辑器</param>
        /// <param name="database">数据库</param>
        /// <returns>命令执行结果</returns>
        [ReportAndSwallowException]
        [AddContextOnException]
        protected override bool ExecuteCore(Editor editor, Database database)
        {
            try
            {
                // 提示用户选择一个块参照
                PromptSelectionOptions pso = new PromptSelectionOptions();
                pso.MessageForAdding = "\n请选择一个块参照: ";
                pso.SingleOnly = true;
                pso.AllowSubSelections = false;
                
                PromptSelectionResult selResult = editor.GetSelection(pso);
                if (selResult.Status != PromptStatus.OK)
                {
                    editor.WriteMessage("\n未选择块参照");
                    return false;
                }
                
                ObjectId blockId = selResult.Value.GetObjectIds().FirstOrDefault();
                if (blockId == ObjectId.Null)
                {
                    editor.WriteMessage("\n无效的块参照选择");
                    return false;
                }

                // 提示用户输入新的文字高度
                PromptDoubleOptions pdo = new PromptDoubleOptions("\n请输入新的块属性文字高度: ");
                pdo.AllowNegative = false;
                pdo.AllowZero = false;
                pdo.DefaultValue = 2.5;
                pdo.UseDefaultValue = true;
                
                PromptDoubleResult pdr = editor.GetDouble(pdo);
                if (pdr.Status != PromptStatus.OK)
                {
                    editor.WriteMessage("\n未输入文字高度");
                    return false;
                }
                
                double newTextHeight = pdr.Value;
                
                // 调用工具函数修改块属性文字高度
                int modifiedCount = UtilsBlock.UtilsModifyBlockAttributeTextHeight(blockId, newTextHeight);
                
                if (modifiedCount > 0)
                {
                    editor.WriteMessage($"\n成功修改了 {modifiedCount} 个块属性的文字高度为 {newTextHeight}。");
                }
                else
                {
                    editor.WriteMessage("\n未找到可修改的块属性或修改失败。");
                }
                
                return true;
            }
            catch (Exception ex)
            {
                editor.WriteMessage($"\n执行命令时发生错误: {ex.Message}");
                return false;
            }
        }
    }
}