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
                    editor.WriteMessage("\n选择数据集（只能包含一个设备或管道块）：");
                    SelectionSet selSet = UtilsSelectionSet.UtilsGetBlockSelectionSet();
                    if (selSet == null)
                    {
                        editor.WriteMessage("\n未选择任何对象。");
                        tr.Abort();
                        return false;
                    }

                    // 获取选择集中的所有对象
                    ObjectId[] objectIds = selSet.GetObjectIds();

                    // 分类选择的对象
                    List<ObjectId> instrumentAndValveList = new List<ObjectId>();
                    List<ObjectId> pipeAndEquipList = new List<ObjectId>();

                    foreach (ObjectId id in objectIds)
                    {
                        if (IsInstrumentOrValve(tr, id))
                        {
                            instrumentAndValveList.Add(id);
                        }
                        else if (IsPipeOrEquipment(tr, id))
                        {
                            pipeAndEquipList.Add(id);
                        }
                    }

                    // 验证必须有且只能有一个管道或设备对象
                    if (pipeAndEquipList.Count != 1)
                    {
                        editor.WriteMessage("\n必须且只能选中一个设备或管道块！");
                        tr.Abort();
                        return false;
                    }

                    // 获取管道或设备对象
                    ObjectId pipeOrEquipId = pipeAndEquipList[0];
                    
                    // 获取位置标识信息（管道编号或设备标签）
                    string locationInfo = GetLocationInfo(tr, pipeOrEquipId);
                    if (string.IsNullOrEmpty(locationInfo))
                    {
                        editor.WriteMessage("\n无法获取管道编号或设备标签。");
                        tr.Abort();
                        return false;
                    }

                    // 获取管道或设备的位置坐标
                    Point3d pipeOrEquipPosition = UtilsBlock.UtilsGetBlockBasePoint(pipeOrEquipId);

                    // 处理每个仪表和阀门对象
                    foreach (ObjectId entityId in instrumentAndValveList)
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

                        // 创建相对位置字典数据
                        Dictionary<string, string> relativePosition = new Dictionary<string, string>
                        {
                            { "xDistance", xDistance.ToString() },
                            { "yDistance", yDistance.ToString() }
                        };

                        // 更新对象的相对位置字典数据 - 使用扩展数据
                        UtilsCADActive.AddRegAppTableRecord("GsLcOnePointReCoordinate");
                        string jsonData = $"{{\"xDistance\":\"{xDistance}\",\"yDistance\":\"{yDistance}\"}}";
                        UtilsCADActive.UtilsAddOneXData(entityId, "GsLcOnePointReCoordinate", jsonData);

                        // 根据对象类型设置图层
                        if (IsInstrument(tr, entityId))
                        {
                            UtilsBlock.UtilsChangeBlockLayerName(entityId, InstrumentLocationFreezeLayer);
                        }
                        else if (IsValve(tr, entityId))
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
        /// 判断对象是否为仪表或阀门
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>是否为仪表或阀门</returns>
        private bool IsInstrumentOrValve(Transaction tr, ObjectId id)
        {
            return IsInstrument(tr, id) || IsValve(tr, id);
        }

        /// <summary>
        /// 判断对象是否为仪表
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>是否为仪表</returns>
        private bool IsInstrument(Transaction tr, ObjectId id)
        {
            BlockReference blockRef = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
            if (blockRef == null) return false;

            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 判断是否是仪表类型
            if (blockName.StartsWith("Instrument", StringComparison.OrdinalIgnoreCase) || 
                ConstBlockName.GsLcInstrumentClassList.Contains(blockName))
            {
                return true;
            }
            
            return false;
        }

        /// <summary>
        /// 判断对象是否为阀门
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>是否为阀门</returns>
        private bool IsValve(Transaction tr, ObjectId id)
        {
            BlockReference blockRef = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
            if (blockRef == null) return false;

            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 判断是否是阀门类型
            if (blockName.StartsWith("GsLcValve", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            
            return false;
        }

        /// <summary>
        /// 判断对象是否为管道或设备
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>是否为管道或设备</returns>
        private bool IsPipeOrEquipment(Transaction tr, ObjectId id)
        {
            BlockReference blockRef = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
            if (blockRef == null) return false;

            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 判断是否是管道
            if (blockName.StartsWith("PipeArrow", StringComparison.OrdinalIgnoreCase) || 
                blockName.StartsWith("WsLcPipe", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("GsLcPipeElementPipeNum", StringComparison.OrdinalIgnoreCase) ||
                blockName.StartsWith("JoinDrawArrow", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            
            // 判断是否是设备
            if (blockName.Equals("Reactor", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Tank", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Pump", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Heater", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Centrifuge", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Vacuum", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("CustomEquip", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("GsBzGraphEquipDefault", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            
            return false;
        }

        /// <summary>
        /// 获取位置标识信息
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>位置标识信息</returns>
        private string GetLocationInfo(Transaction tr, ObjectId id)
        {
            BlockReference blockRef = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
            if (blockRef == null) return string.Empty;
            
            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 如果是管道，获取pipenum属性
            if (blockName.StartsWith("PipeArrow", StringComparison.OrdinalIgnoreCase) || 
                blockName.StartsWith("WsLcPipe", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("GsLcPipeElementPipeNum", StringComparison.OrdinalIgnoreCase) ||
                blockName.StartsWith("JoinDrawArrow", StringComparison.OrdinalIgnoreCase))
            {
                return UtilsBlock.UtilsGetPropertyValueByPropertyName(id, "pipenum");
            }
            
            // 如果是设备，获取tag属性
            if (blockName.Equals("Reactor", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Tank", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Pump", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Heater", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Centrifuge", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("Vacuum", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("CustomEquip", StringComparison.OrdinalIgnoreCase) || 
                blockName.Equals("GsBzGraphEquipDefault", StringComparison.OrdinalIgnoreCase))
            {
                return UtilsBlock.UtilsGetPropertyValueByPropertyName(id, "tag");
            }
            
            return string.Empty;
        }
    }
}
