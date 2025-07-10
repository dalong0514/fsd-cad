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
            using (var tr = UtilsCADActive.Database.TransactionManager.StartTransaction())
            {
                try
                {
                    // 提示用户选择一个块参照
                    PromptSelectionResult selResult = editor.GetSelection();
                    if (selResult.Status != PromptStatus.OK)
                    {
                        editor.WriteMessage("\n未选择块参照");
                        return false;
                    }
                    ObjectId blockId = selResult.Value.GetObjectIds().FirstOrDefault();
                    // 提示用户选择新的基点
                    PromptPointOptions ppo = new PromptPointOptions("\n请选择新的基点: ");
                    ppo.AllowNone = false;
                    PromptPointResult ppr = editor.GetPoint(ppo);
                    if (ppr.Status != PromptStatus.OK)
                    {
                        editor.WriteMessage("\n未选择新的基点");
                        return false;
                    }
                    Point3d newBasePoint = ppr.Value;
                    ModifyBlockBasePoint(blockId, newBasePoint, tr);

                    tr.Commit();
                    return true;

                }
                catch (Exception ex)
                {
                    editor.WriteMessage($"\n执行命令时发生错误: {ex.Message}");
                    return false;
                }
            }

        }

        /// <summary>
        /// 修改块引用的基点，并更新图纸中所有该块的块参照的基点
        /// </summary>
        /// <param name="blockId">块参照的ObjectId</param>
        /// <param name="newBasePoint">新的基点</param>
        /// <param name="tr">事务</param>
        private void ModifyBlockBasePoint(ObjectId blockId, Point3d newBasePoint, Transaction tr)
        {
        }
        
    }
} 