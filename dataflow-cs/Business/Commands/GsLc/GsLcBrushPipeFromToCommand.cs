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

    /// <summary>
    /// 管道来去向相关辅助方法
    /// </summary>
    internal static class PipeFromToHelper
    {
        /// <summary>
        /// 获取管道来去向
        /// </summary>
        /// <param name="id">对象ID</param>
        /// <returns>管道来去向</returns>
        public static string GetPipeFromTo(ObjectId id)
        {
            string pipeFromTo = string.Empty;
            
            if (GsUtils.IsEquipment(id)) 
            {
                pipeFromTo = UtilsBlock.UtilsGetPropertyValueByPropertyName(id, "tag");
            }
            else if (GsUtils.IsPipe(id)) 
            {
                pipeFromTo = UtilsBlock.UtilsGetPropertyValueByPropertyName(id, "pipenum");
            }
            
            if (!string.IsNullOrEmpty(pipeFromTo))
            {
                return pipeFromTo;
            }
            
            return string.Empty;
        }
    }
    internal class GsLcBrushPipeFromToCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcBrushPipeFromTo";

        // 冻结图层名称常量
        private const string PipeFromToFreezeLayer = "0DataFlow-GsLcPipeFreeze";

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
                    // 确保目标图层存在
                    UtilsGeometry.UtilsImportLayerFromExternalDwg(ConstFileName.GsLcBlocksPath, PipeFromToFreezeLayer);

                    // 提示用户选择对象
                    editor.WriteMessage("\n选择物料管道的来向和去向（选择后空格）：");
                    List<ObjectId> pipeAndEquipObjectIds = GsUtils.GetPipeOrEquipmentObjectIdsBySelection();
                    if (pipeAndEquipObjectIds.Count != 2)
                    {
                        UtilsCADActive.ShowPalletMessage("只能选中两个设备或管道块");
                        tr.Abort();
                        return false;
                    }

                    editor.WriteMessage("\n选择要刷来去向的管道块：");
                    List<ObjectId> pipeObjectIds = GsUtils.GetPipeObjectIdsBySelection();

                    string pipeFromInfo = string.Empty;
                    string pipeToInfo = string.Empty;
                    Point3d fromPosition = new Point3d();
                    Point3d toPosition = new Point3d();

                    ObjectId fromId = pipeAndEquipObjectIds[0];
                    ObjectId toId = pipeAndEquipObjectIds[1];

                    // 获取位置标识信息（设备标签）
                    pipeFromInfo = PipeFromToHelper.GetPipeFromTo(fromId);
                    pipeToInfo = PipeFromToHelper.GetPipeFromTo(toId);
                    editor.WriteMessage($"\n来向设备位号：{pipeFromInfo}，去向设备位号：{pipeToInfo}");

                    // 获取管道或设备的位置坐标
                    fromPosition = UtilsBlock.UtilsGetBlockBasePoint(fromId);
                    toPosition = UtilsBlock.UtilsGetBlockBasePoint(toId);

                    // 处理每个管道对象
                    foreach (ObjectId entityId in pipeObjectIds)
                    {
                        // 设置位置描述属性
                        Dictionary<string, string> propertyDict = new Dictionary<string, string>
                        {
                            { "from", pipeFromInfo },
                            { "to", pipeToInfo }
                        };
                        UtilsBlock.UtilsSetPropertyValueByDictData(entityId, propertyDict);

                        // 获取当前对象位置
                        Point3d entityPosition = UtilsBlock.UtilsGetBlockBasePoint(entityId);

                        // 计算相对位置
                        double fxDistance = entityPosition.X - fromPosition.X;
                        double fyDistance = entityPosition.Y - fromPosition.Y;
                        double sxDistance = entityPosition.X - toPosition.X;
                        double syDistance = entityPosition.Y - toPosition.Y;

                        JObject relativePosition = new JObject();
                        relativePosition["fxdistance"] = fxDistance.ToString();
                        relativePosition["fydistance"] = fyDistance.ToString();
                        relativePosition["sxdistance"] = sxDistance.ToString();
                        relativePosition["sydistance"] = syDistance.ToString();
                        UtilsCADActive.UtilsAddXDictionary(entityId, "GsLcTwoPointReCoordinate", relativePosition.ToString());

                        // 设置到冻结图层
                        UtilsBlock.UtilsChangeBlockLayerName(entityId, PipeFromToFreezeLayer);
                    }

                    editor.WriteMessage("\n刷管道来去向并绑定位置成功！");
                    tr.Commit();
                    return true;
                }
                catch (System.Exception ex)
                {
                    editor.WriteMessage($"\n刷管道来去向时发生错误: {ex.Message}");
                    tr.Abort();
                    return false;
                }
            }
        }

    }

    internal class GsLcBrushPublicPipeFromToCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcBrushPublicPipeFromTo";

        // 冻结图层名称常量
        private const string PipeFromToFreezeLayer = "0DataFlow-GsLcPipeFreeze";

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
                    // 确保目标图层存在
                    UtilsGeometry.UtilsImportLayerFromExternalDwg(ConstFileName.GsLcBlocksPath, PipeFromToFreezeLayer);

                    // 提示用户选择对象
                    editor.WriteMessage("\n选择管道块以及其去向的设备块（选择后空格）：");
                    List<ObjectId> pipeAndEquipObjectIds = GsUtils.GetPipeOrEquipmentObjectIdsBySelection();
                    List<ObjectId> equipObjectIds = pipeAndEquipObjectIds.Where(x => GsUtils.IsEquipment(tr, x)).ToList();
                    List<ObjectId> pipeObjectIds = pipeAndEquipObjectIds.Where(x => GsUtils.IsPipe(tr, x)).ToList();

                    if (equipObjectIds.Count != 1)
                    {
                        UtilsCADActive.ShowPalletMessage("只能选中一个设备块");
                        tr.Abort();
                        return false;
                    }


                    string pipeFromInfo = string.Empty;
                    string pipeToInfo = string.Empty;
                    Point3d fromPosition = new Point3d();
                    Point3d toPosition = new Point3d();

                    ObjectId fromId = equipObjectIds[0];

                    // 获取位置标识信息（设备标签）
                    pipeFromInfo = PipeFromToHelper.GetPipeFromTo(fromId);
                    pipeToInfo = PipeFromToHelper.GetPipeFromTo(fromId);
                    editor.WriteMessage($"\n来向去向设备位号：{pipeFromInfo}");

                    // 获取管道或设备的位置坐标
                    fromPosition = UtilsBlock.UtilsGetBlockBasePoint(fromId);
                    toPosition = UtilsBlock.UtilsGetBlockBasePoint(fromId);

                    // 处理每个管道对象
                    foreach (ObjectId entityId in pipeObjectIds)
                    {
                        // 设置位置描述属性
                        Dictionary<string, string> propertyDict = new Dictionary<string, string>
                        {
                            { "from", pipeFromInfo },
                            { "to", pipeToInfo }
                        };
                        UtilsBlock.UtilsSetPropertyValueByDictData(entityId, propertyDict);

                        // 获取当前对象位置
                        Point3d entityPosition = UtilsBlock.UtilsGetBlockBasePoint(entityId);

                        // 计算相对位置
                        double fxDistance = entityPosition.X - fromPosition.X;
                        double fyDistance = entityPosition.Y - fromPosition.Y;
                        double sxDistance = entityPosition.X - toPosition.X;
                        double syDistance = entityPosition.Y - toPosition.Y;

                        JObject relativePosition = new JObject();
                        relativePosition["fxdistance"] = fxDistance.ToString();
                        relativePosition["fydistance"] = fyDistance.ToString();
                        relativePosition["sxdistance"] = sxDistance.ToString();
                        relativePosition["sydistance"] = syDistance.ToString();
                        UtilsCADActive.UtilsAddXDictionary(entityId, "GsLcTwoPointReCoordinate", relativePosition.ToString());

                        // 设置到冻结图层
                        UtilsBlock.UtilsChangeBlockLayerName(entityId, PipeFromToFreezeLayer);
                    }

                    editor.WriteMessage("\n刷管道来去向并绑定位置成功！");
                    tr.Commit();
                    return true;
                }
                catch (System.Exception ex)
                {
                    editor.WriteMessage($"\n刷管道来去向时发生错误: {ex.Message}");
                    tr.Abort();
                    return false;
                }
            }
        }
    }


}
