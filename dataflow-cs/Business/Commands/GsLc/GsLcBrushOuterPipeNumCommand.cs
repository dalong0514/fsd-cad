using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using dataflow_cs.Core.Services;
using dataflow_cs.Presentation.Views.Windows;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using dataflow_cs.Utils.CADUtils;
using dataflow_cs.Utils.JigUtils;
using dataflow_cs.Utils.ConstUtils;
using Newtonsoft.Json.Linq;
using dataflow_cs.Business.Utils;

namespace dataflow_cs.Business.Commands.GsLc
{
    internal class GsLcBrushOuterPipeNumCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcBrushOuterPipeNum";

        /// <summary>
        /// 执行命令核心逻辑
        /// </summary>
        /// <param name="editor">编辑器</param>
        /// <param name="database">数据库</param>
        /// <returns>命令执行结果</returns>
        protected override bool ExecuteCore(Editor editor, Database database)
        {
            // 使用拖拽插入方法并获取插入的块ID
            using (Transaction tr = database.TransactionManager.StartTransaction())
            {
                try
                {
                    // 提示用户选择对象
                    editor.WriteMessage("\n选择管道块刷外管块管道编号（选择后空格继续下一步）：");
                    List<ObjectId> pipeObjectIds = GsUtils.GetPipeObjectIdsBySelection();
                    if (pipeObjectIds.Count != 1)
                    {
                        UtilsCADActive.ShowPalletMessage("只能选中一个管道块");
                        tr.Abort();
                        return false;
                    }

                    editor.WriteMessage("\n选择要刷的外管块：");
                    List<ObjectId> outerPipeObjectIds = GsUtils.GetOuterPipeObjectIdsBySelection();

                    string pipeNum = UtilsBlock.UtilsGetPropertyValueByPropertyName(pipeObjectIds[0], "pipenum");

                    // 处理每个管道对象
                    foreach (ObjectId entityId in outerPipeObjectIds)
                    {
                        // 设置位置描述属性
                        Dictionary<string, string> propertyDict = new Dictionary<string, string>
                        {
                            { "pipeNum", pipeNum }
                        };
                        UtilsBlock.UtilsSetPropertyValueByDictData(entityId, propertyDict);
                    }

                    editor.WriteMessage("\n刷外管块管道编号成功！");
                    tr.Commit();
                    return true;
                }
                catch (System.Exception ex)
                {
                    editor.WriteMessage($"\n刷外管块管道编号时发生错误: {ex.Message}");
                    tr.Abort();
                    return false;
                }
            }
        }

    }
}
