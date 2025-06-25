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
    internal class GsLcBrushInstrumentLocationCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcBrushInstrumentLocation";

        // 冻结图层名称常量
        private const string InstrumentLocationFreezeLayer = "0DataFlow-GsLcInstrumentLocationFreeze";
        private const string ValveFreezeLayer = "0DataFlow-GsLcValveFreeze";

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
                    UtilsGeometry.UtilsImportLayerFromExternalDwg(ConstFileName.GsLcBlocksPath, InstrumentLocationFreezeLayer);
                    UtilsGeometry.UtilsImportLayerFromExternalDwg(ConstFileName.GsLcBlocksPath, ValveFreezeLayer);

                    // 提示用户选择对象
                    editor.WriteMessage("\n选择仪表阀门以及其所在的设备或管道块（选择后空格）：");
                    List<ObjectId> pipeEquipInstrumentValveObjectIds = GsUtils.GetEquipmentPipeInstrumentValveObjectIdsBySelection();

                    List<ObjectId> pipeAndEquipObjectIds = pipeEquipInstrumentValveObjectIds.Where(x => GsUtils.IsPipeOrEquipment(tr, x)).ToList();
                    if (pipeAndEquipObjectIds.Count != 1)
                    {
                        UtilsCADActive.ShowPalletMessage("必须且只能选中一个设备或管道块");
                        tr.Abort();
                        return false;
                    }

                    ObjectId pipeOrEquipId = pipeAndEquipObjectIds[0];

                    List<ObjectId> instrumentAndValveObjectIds = pipeEquipInstrumentValveObjectIds.Where(x => GsUtils.IsInstrumentOrValve(tr, x)).ToList();
                    
                    // 获取位置标识信息（管道编号或设备标签）
                    string locationInfo = GetLocationInfo(pipeOrEquipId);
                    editor.WriteMessage($"\n管道编号或设备位号：{locationInfo}");
                    if (string.IsNullOrEmpty(locationInfo))
                    {
                        UtilsCADActive.ShowPalletMessage("无法获取管道编号或设备位号");
                        tr.Abort();
                        return false;
                    }

                    // 获取管道或设备的位置坐标
                    Point3d pipeOrEquipPosition = UtilsBlock.UtilsGetBlockBasePoint(pipeOrEquipId);

                    if (instrumentAndValveObjectIds.Count == 0)
                    {
                        UtilsCADActive.ShowPalletMessage("未选择仪表或阀门块");
                        tr.Abort();
                        return false;
                    }

                    // 处理每个仪表和阀门对象
                    foreach (ObjectId entityId in instrumentAndValveObjectIds)
                    {
                        // 设置位置描述属性
                        Dictionary<string, string> propertyDict = new Dictionary<string, string>
                        {
                            { "location", locationInfo }
                        };
                        UtilsBlock.UtilsSetPropertyValueByDictData(entityId, propertyDict);

                        // 获取当前对象位置
                        Point3d entityPosition = UtilsBlock.UtilsGetBlockBasePoint(entityId);

                        // 计算相对位置
                        double xDistance = entityPosition.X - pipeOrEquipPosition.X;
                        double yDistance = entityPosition.Y - pipeOrEquipPosition.Y;

                        JObject relativePosition = new JObject();
                        relativePosition["xdistance"] = xDistance.ToString();
                        relativePosition["ydistance"] = yDistance.ToString();
                        UtilsCADActive.UtilsAddXDictionary(entityId, "GsLcOnePointReCoordinate", relativePosition.ToString());

                        // 根据对象类型设置图层
                        if (GsUtils.IsInstrument(tr, entityId))
                        {
                            UtilsBlock.UtilsChangeBlockLayerName(entityId, InstrumentLocationFreezeLayer);
                        }
                        else if (GsUtils.IsValve(tr, entityId))
                        {
                            UtilsBlock.UtilsChangeBlockLayerName(entityId, ValveFreezeLayer);
                        }
                    }

                    editor.WriteMessage("\n刷所在位置并绑定成功！");
                    tr.Commit();
                    return true;
                }
                catch (System.Exception ex)
                {
                    editor.WriteMessage($"\n刷仪表阀门所在位置时发生错误: {ex.Message}");
                    tr.Abort();
                    return false;
                }
            }
        }

        /// <summary>
        /// 获取位置标识信息
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>位置标识信息</returns>
        private string GetLocationInfo(ObjectId id)
        {
            string pipeNum = UtilsBlock.UtilsGetPropertyValueByPropertyName(id, "pipenum");
            string tag = UtilsBlock.UtilsGetPropertyValueByPropertyName(id, "tag");
            
            if (!string.IsNullOrEmpty(pipeNum))
            {
                return pipeNum;
            }
            else if (!string.IsNullOrEmpty(tag))
            {
                return tag;
            }
            
            return string.Empty;
        }
    }
}
