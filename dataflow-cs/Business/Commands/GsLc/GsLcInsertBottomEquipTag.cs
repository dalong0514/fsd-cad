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
                    UtilsZoom.UtilsZoomAll(editor);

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

            // 通过外包矩形获得图签块内的所有底部设备位号块的objectId
            List<ObjectId> allBottomEquipTagObjectIds = UtilsBlock.UtilsGetAllObjectIdsByCrossingWindow(extents).Where(x => UtilsBlock.UtilsGetBlockName(x) == ConstBlockName.GsLcEquipTag).ToList();
            // 删除所有的底部设备位号块
            allBottomEquipTagObjectIds.ForEach(x => UtilsCADActive.UtilsDeleteEntity(x));

            // 通过外包矩形获得图签块内的所有设备位号块的objectId
            List<ObjectId> allEquipTagObjectIds = UtilsBlock.UtilsGetAllObjectIdsByCrossingWindow(extents).Where(x => ConstBlockName.GsLcEquipmentClassList.Contains(UtilsBlock.UtilsGetBlockName(x))).ToList();
            // 对allEquipTagObjectIds进行排序，排序逻辑：UtilsBlock.UtilsGetPropertyValueByPropertyName(a,"TAG")
            allEquipTagObjectIds.Sort((a, b) => UtilsBlock.UtilsGetPropertyValueByPropertyName(a,"TAG").CompareTo(UtilsBlock.UtilsGetPropertyValueByPropertyName(b,"TAG")));

            // 获得图签块的块基点
            Point3d basePoint = UtilsBlock.UtilsGetBlockBasePoint(drawFrameObjectId);
            // 通过偏移量x500,y500获得设备位号块的插入点
            Point3d insertPoint = UtilsGeometry.UtilsGetNewPointByOffset(basePoint, 80, 30);
            List<Point3d> insertPoints = UtilsGeometry.UtilsGetNewPointsByXOffset(insertPoint, 30, allEquipTagObjectIds.Count);
            
            // 结合allEquipTagObjectIds和insertPoints插入设备位号块
            // 使用Zip方法同时操作两个列表，类似于Autolisp中的mapcar函数
            allEquipTagObjectIds.Zip(insertPoints, (equipObjectId, insertPos) => 
            {
                // 获得设备块的属性值
                Dictionary<string, string> propertyDictList = UtilsBlock.UtilsGetAllPropertyDictList(equipObjectId);
                // 对每一对元素执行插入操作
                // 类似于Autolisp中的InsertOneGsLcEquipTag函数
                ObjectId lastInsertObjectId = UtilsBlock.UtilsInsertBlock(ConstBlockName.GsLcEquipTag, insertPos, 1, 1, 1, 0, ConstLayerName.GsLcLayerNameEquipTag);
                // 修改刚刚插入的设备位号块的属性值
                UtilsBlock.UtilsSetPropertyValueByDictData(lastInsertObjectId, propertyDictList);
                return lastInsertObjectId;
            }).ToList();
        }  

    }
}
