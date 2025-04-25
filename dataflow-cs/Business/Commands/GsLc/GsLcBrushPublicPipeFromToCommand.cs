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
                    editor.WriteMessage("\n选择设备或管道块刷管道来去向（选择一个的话来去向相同适用于辅助管道，选择2个的话适用于物料管道，选择后空格）：");
                    List<ObjectId> pipeAndEquipObjectIds = GsUtils.GetPipeOrEquipmentObjectIdsBySelection();
                    if (!(pipeAndEquipObjectIds.Count == 1 || pipeAndEquipObjectIds.Count == 2))
                    {
                        UtilsCADActive.ShowPalletMessage("只能选中一个或两个设备管道块");
                        tr.Abort();
                        return false;
                    }

                    editor.WriteMessage("\n选择要刷来去向的管道块：");
                    List<ObjectId> pipeObjectIds = GsUtils.GetPipeObjectIdsBySelection();

                    string pipeFromInfo = string.Empty;
                    string pipeToInfo = string.Empty;
                    Point3d fromPosition = new Point3d();
                    Point3d toPosition = new Point3d();

                    if (pipeAndEquipObjectIds.Count == 1)
                    {
                        ObjectId fromId = pipeAndEquipObjectIds[0];

                        // 获取位置标识信息（设备标签）
                        pipeFromInfo = GetPipeFromTo(fromId);
                        pipeToInfo = GetPipeFromTo(fromId);
                        editor.WriteMessage($"\n来向去向设备位号：{pipeFromInfo}");

                        // 获取管道或设备的位置坐标
                        fromPosition = UtilsBlock.UtilsGetBlockBasePoint(fromId);
                        toPosition = UtilsBlock.UtilsGetBlockBasePoint(fromId);
                    }
                    else
                    {
                        ObjectId fromId = pipeAndEquipObjectIds[0];
                        ObjectId toId = pipeAndEquipObjectIds[1];

                        // 获取位置标识信息（设备标签）
                        pipeFromInfo = GetPipeFromTo(fromId);
                        pipeToInfo = GetPipeFromTo(toId);
                        editor.WriteMessage($"\n来向设备位号：{pipeFromInfo}，去向设备位号：{pipeToInfo}");

                        // 获取管道或设备的位置坐标
                        fromPosition = UtilsBlock.UtilsGetBlockBasePoint(fromId);
                        toPosition = UtilsBlock.UtilsGetBlockBasePoint(toId);
                    }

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

        /// <summary>
        /// 获取管道来去向
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>管道来去向</returns>
        private string GetPipeFromTo(ObjectId id)
        {
            string pipeFromTo = UtilsBlock.UtilsGetPropertyValueByPropertyName(id, "tag");
            
            if (!string.IsNullOrEmpty(pipeFromTo))
            {
                return pipeFromTo;
            }
            
            return string.Empty;
        }
    }
}
