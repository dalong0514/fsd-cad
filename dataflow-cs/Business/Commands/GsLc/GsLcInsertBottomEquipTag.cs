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
    internal class GsLcInsertAllBottomEquipTagCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcInsertAllBottomEquipTag";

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
                    // 检验图纸中是否有设备位号块，没有的话外部导入
                    ObjectId blockId = UtilsGeometry.UtilsImportBlockFromExternalDwg(ConstFileName.GsLcBlocksPath, ConstBlockName.GsLcEquipTag);
                    // 导入设备位号块图层
                    UtilsGeometry.UtilsImportLayerFromExternalDwg(ConstFileName.GsLcBlocksPath, ConstLayerName.GsLcLayerNameEquipTag);

                    // 获得所有图签的objectId
                    List<ObjectId> allDrawFramObjectIds = UtilsBlock.UtilsGetAllObjectIdsByBlockName(ConstBlockName.FrameName, false);
                    allDrawFramObjectIds.ForEach(x => InsertBottomEquipTag(x));
                    editor.WriteMessage("\n插入设备位号块成功！");
                    tr.Commit();
                    return true;
                }
                catch (System.Exception ex)
                {
                    editor.WriteMessage($"\n发生错误: {ex.Message}");
                    tr.Abort();
                    return false;
                }
            }
        }

        /// <summary>
        /// 单张图纸底部插入设备位号块
        /// </summary>
        /// <param name="drawFrameObjectId">图签的objectId</param>
        public static void InsertBottomEquipTag(ObjectId drawFrameObjectId)
        {

            // 获得图签块的外包矩形
            Extents3d extents = UtilsBlock.UtilsGetBlockExtents(drawFrameObjectId);
            UtilsCADActive.WriteMessage($"\n图签块的外包矩形为: {extents}");
            // 通过外包矩形获得图签块内的所有设备位号块的objectId
            List<ObjectId> allEquipTagObjectIds = UtilsBlock.UtilsGetAllObjectIdsByCrossingWindow(extents).Where(x => ConstBlockName.GsLcEquipmentClassList.Contains(UtilsBlock.UtilsGetBlockName(x))).ToList();
            UtilsCADActive.WriteMessage($"\n图签块内的所有设备位号块的objectId为: {allEquipTagObjectIds.Count}");

            // 获得图签块的块基点
            Point3d basePoint = UtilsBlock.UtilsGetBlockBasePoint(drawFrameObjectId);
            // 通过偏移量x500,y500获得设备位号块的插入点
            Point3d insertPoint = UtilsGeometry.UtilsGetNewPointByOffset(basePoint, 80, 30);
            List<Point3d> insertPoints = UtilsGeometry.UtilsGetNewPointsByXOffset(insertPoint, 30, allEquipTagObjectIds.Count);
            // 插入设备位号块
            insertPoints.ForEach(x => UtilsBlock.UtilsInsertBlock(ConstBlockName.GsLcEquipTag, x));

        }  

    }
}
