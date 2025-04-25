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
                    editor.WriteMessage("\n选择数据集（只能包含一个设备块）：");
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
                    List<ObjectId> pipeList = new List<ObjectId>();
                    List<ObjectId> equipList = new List<ObjectId>();

                    foreach (ObjectId id in objectIds)
                    {
                        if (GsUtils.IsPipe(tr, id))
                        {
                            pipeList.Add(id);
                        }
                        else if (GsUtils.IsEquipment(tr, id))
                        {
                            equipList.Add(id);
                        }
                    }

                    // 验证必须有且只能有一个设备对象
                    if (equipList.Count != 1)
                    {
                        UtilsCADActive.ShowPalletMessage("必须且只能选中一个设备块");
                        tr.Abort();
                        return false;
                    }

                    // 获取设备对象
                    ObjectId equipId = equipList[0];
                    
                    // 获取位置标识信息（设备标签）
                    string pipeFromToInfo = GetPipeFromTo(equipId);
                    editor.WriteMessage($"\n设备位号：{pipeFromToInfo}");
                    if (string.IsNullOrEmpty(pipeFromToInfo))
                    {
                        UtilsCADActive.ShowPalletMessage("无法获取设备位号");
                        tr.Abort();
                        return false;
                    }

                    // 获取管道或设备的位置坐标
                    Point3d pipeOrEquipPosition = UtilsBlock.UtilsGetBlockBasePoint(equipId);

                    // 处理每个管道对象
                    foreach (ObjectId entityId in pipeList)
                    {
                        // 设置位置描述属性
                        Dictionary<string, string> propertyDict = new Dictionary<string, string>
                        {
                            { "from", pipeFromToInfo },
                            { "to", pipeFromToInfo }
                        };
                        UtilsBlock.UtilsSetPropertyValueByDictData(entityId, propertyDict);

                        // 获取当前对象位置
                        Point3d entityPosition = UtilsBlock.UtilsGetBlockBasePoint(entityId);

                        // 计算相对位置
                        double xDistance = entityPosition.X - pipeOrEquipPosition.X;
                        double yDistance = entityPosition.Y - pipeOrEquipPosition.Y;

                        JObject relativePosition = new JObject();
                        relativePosition["fxdistance"] = xDistance.ToString();
                        relativePosition["fydistance"] = yDistance.ToString();
                        relativePosition["sxdistance"] = xDistance.ToString();
                        relativePosition["sydistance"] = yDistance.ToString();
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
