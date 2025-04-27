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

namespace dataflow_cs.Business.Commands.GsLc
{
    internal class GsLcGeneratePipeLineCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcGeneratePipeLine";

        /// <summary>
        /// 执行命令核心逻辑
        /// </summary>
        /// <param name="editor">编辑器</param>
        /// <param name="database">数据库</param>
        /// <returns>命令执行结果</returns>
        protected override bool ExecuteCore(Editor editor, Database database)
        {
            using (Transaction tr = database.TransactionManager.StartTransaction())
            {

                try
                {
                    // 确保目标图层存在
                    UtilsGeometry.UtilsImportLayerFromExternalDwg(ConstFileName.GsLcBlocksPath, ConstLayerName.GsLcLayerNamePipeLine);

                    // 等待用户完成绘制多段线
                    editor.WriteMessage("\n请绘制物料管道...");
                    UtilsCADActive.Document.SendStringToExecute("_PLINE ", true, false, false);
                    
                    // 获取最后创建的实体对象
                    ObjectId objectId = UtilsCADActive.UtilsGetLastCreatedEntity();

                    // 检查获取的ObjectId是否有效
                    if (objectId == ObjectId.Null)
                    {
                        editor.WriteMessage("\n未能获取到有效的多段线对象，请重试。");
                        tr.Abort();
                        return false;
                    }


                    UtilsGeometry.UtilsSetEntityLayer(objectId, ConstLayerName.GsLcLayerNamePipeLine);
                    tr.Commit();
                }
                catch (System.Exception ex)
                {
                    editor.WriteMessage($"\n绘制图形时发生错误: {ex.Message}");
                    tr.Abort();
                }
            }
            return true;
        }
    }

}
