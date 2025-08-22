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
using dataflow_cs.Utils.CommonUtils;

namespace dataflow_cs.Business.Commands.GsLc
{
    /// <summary>
    /// 插入设备表格命令
    /// </summary>
    internal class GsLcInsertEquipTableCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcInsertEquipTable";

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
                    // 提示用户选择插入点
                    PromptPointOptions ppo = new PromptPointOptions("\n请选择设备表格插入点: ");
                    PromptPointResult ppr = editor.GetPoint(ppo);
                    
                    if (ppr.Status != PromptStatus.OK)
                    {
                        return false;
                    }

                    Point3d insertPoint = ppr.Value;
                    
                    // 检验图纸中是否有设备表格块，没有的话外部导入
                    ObjectId equipTableCoverBlockId = UtilsGeometry.UtilsImportBlockFromExternalDwg(ConstFileName.FSDGsLcBlocksPath, ConstBlockName.ZJEDGsLcEquipTableCover);
                    ObjectId equipTableBlockId = UtilsGeometry.UtilsImportBlockFromExternalDwg(ConstFileName.FSDGsLcBlocksPath, ConstBlockName.ZJEDGsLcEquipTable);
                    // 检验图纸中是否有文字样式，没有的话外部导入
                    ObjectId textStyleId = UtilsGeometry.UtilsImportTextStyleFromExternalDwg(ConstFileName.FSDGsLcBlocksPath, ConstTextStyleName.GsLcTextStyleNameEquipTable);

                    // 导入设备表格图层
                    // UtilsGeometry.UtilsImportLayerFromExternalDwg(ConstFileName.GsLcBlocksPath, ConstLayerName.GsLcLayerNameEquipTable);

                    GsLcGenerateEquipTable(insertPoint);

                    editor.WriteMessage("\n设备表格插入完成！");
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
        /// 生成设备一览表
        /// </summary>
        public static void GsLcGenerateEquipTable(Point3d insertPoint)
        {
            // 读取本地的项目信息
            JObject projectInfoData = UtilsCommon.UtilsReadLocalJsonData(ConstFileName.ProjectInfoPath);
            // 1. 读取本地 JSON 数据（@fsdGsEquipTableData.json）
            // string dataFilePath = System.IO.Path.Combine(ConstFileName.AssemblyParentParentDirectory, "Data", "fsdGsEquipTableData.json");
            string dataFilePath = ConstFileName.GsLcEquipTableDataImportPath;
            List<JObject> dataList = UtilsCommon.UtilsReadLocalJsonData<JObject>(dataFilePath);

            if (dataList == null || dataList.Count == 0)
                return;

            // 2. 每 29 条分为一组
            const int groupSize = 26;
            var groupedList = dataList
                .Select((item, index) => new { item, index })
                .GroupBy(x => x.index / groupSize)
                .Select(g => g.Select(x => x.item).ToList())
                .ToList();

            // 获得分组的个数
            int groupCount = dataList.Count / groupSize + 2;
            Dictionary<string, string> projectInfoDict = GsLcGetDrawProjectInfo(projectInfoData, groupCount);


            // 插入设备一览表封面
            ObjectId tableCoverBlockId = UtilsBlock.UtilsInsertBlock(ConstBlockName.ZJEDGsLcEquipTableCover, insertPoint, 1, 1, 1, 0, "0");
            projectInfoDict["PAGE"] = "1";
            UtilsBlock.UtilsSetPropertyValueByDictData(tableCoverBlockId, projectInfoDict);

            Point3d currentInsertPoint = UtilsGeometry.UtilsGetNewPointByOffset(insertPoint, 0, -297);
            // 3. 逐组插入设备表，插入点 Y 方向向下偏移 297
            int pageIndex = 2;
            foreach (var group in groupedList)
            {
                // 添加当前页码到项目信息字典
                var pageInfoDict = new Dictionary<string, string>(projectInfoDict);
                pageInfoDict["PAGE"] = pageIndex.ToString();
                
                GsLcGenerateSingleEquipTable(currentInsertPoint, group, pageInfoDict);
                currentInsertPoint = new Point3d(currentInsertPoint.X, currentInsertPoint.Y - 297, currentInsertPoint.Z);
                pageIndex++;
            }
        }

        /// <summary>
        /// 转换项目信息数据
        /// </summary>
        public static Dictionary<string, string> GsLcGetDrawProjectInfo(JObject projectInfoData, int groupCount)
        {
            string drawnNum = projectInfoData.Value<string>("projectNum") + "-" + projectInfoData.Value<string>("monomerNum");
            Dictionary<string, string> projectInfoDict = new Dictionary<string, string>();
            projectInfoDict.Add("设计子项", projectInfoData.Value<string>("monomerName"));
            projectInfoDict.Add("设计阶段", projectInfoData.Value<string>("designStage"));
            projectInfoDict.Add("项目名称", projectInfoData.Value<string>("projectName"));
            projectInfoDict.Add("SUBTOTAL", groupCount.ToString());
            projectInfoDict.Add("图纸编号", drawnNum);
            projectInfoDict.Add("版次", "1");
            return projectInfoDict;
        }

        /// <summary>
        /// 生成单张设备一览表
        /// </summary>
        public static void GsLcGenerateSingleEquipTable(Point3d insertPoint, List<JObject> dataList, Dictionary<string, string> projectInfoDict)
        {
            // 插入设备表格块
            ObjectId tableBlockId = UtilsBlock.UtilsInsertBlock(ConstBlockName.ZJEDGsLcEquipTable, insertPoint, 1, 1, 1, 0, "0");
            UtilsBlock.UtilsSetPropertyValueByDictData(tableBlockId, projectInfoDict);
            Point3d textInsertPoint = UtilsGeometry.UtilsGetNewPointByOffset(insertPoint, 25, 255.5);

            // 按行渲染 dataList：每行四列（tag、name、assemblySpecies、species）
            if (dataList == null || dataList.Count == 0)
                return;

            Point3d currentRowBasePoint = textInsertPoint;
            double textHeight = 5;
            string textStyleName = ConstTextStyleName.GsLcTextStyleNameEquipTable;
            string textLayerName = "0";
            foreach (JObject row in dataList)
            {
                string tag = row.Value<string>("tag") ?? string.Empty;
                string name = row.Value<string>("name") ?? string.Empty;
                string assemblySpecies = row.Value<string>("assemblySpecies") ?? string.Empty;
                string type = row.Value<string>("type") ?? string.Empty;
                string unit = row.Value<string>("unit") ?? string.Empty;
                string number = row.Value<string>("number") ?? string.Empty;
                string assemblyMaterial = row.Value<string>("assemblyMaterial") ?? string.Empty;
                string assemblyWeight = row.Value<string>("assemblyWeight") ?? string.Empty;
                string totalWeight = row.Value<string>("totalWeight") ?? string.Empty;

                // 计算各列坐标：相对行基点在 X 方向依次右移 200、400、600、800
                Point3d tagPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 22, 1);
                Point3d namePt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 53, 1);
                Point3d assemblySpeciesPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 75, 1); // 额外往右偏移2mm
                Point3d typePt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 169, 1);
                Point3d unitPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 255.5, 1);
                Point3d numberPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 268.5, 1);
                Point3d assemblyMaterialPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 290, 1);
                Point3d assemblyWeightPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 313.5, 1);
                Point3d totalWeightPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 330.5, 1);

                // 创建文字实体
                if (!string.IsNullOrWhiteSpace(tag))
                    UtilsText.UtilsCreateDBText(tag, tagPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(name))
                    UtilsText.UtilsCreateDBText(name, namePt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblySpecies))
                    UtilsText.UtilsCreateDBText(assemblySpecies, assemblySpeciesPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextLeft, null);
                if (!string.IsNullOrWhiteSpace(type))
                    UtilsText.UtilsCreateDBText(type, typePt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(unit))
                    UtilsText.UtilsCreateDBText(unit, unitPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(number))
                    UtilsText.UtilsCreateDBText(number, numberPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblyMaterial))
                    UtilsText.UtilsCreateDBText(assemblyMaterial, assemblyMaterialPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblyWeight))
                    UtilsText.UtilsCreateDBText(assemblyWeight, assemblyWeightPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(totalWeight))
                    UtilsText.UtilsCreateDBText(totalWeight, totalWeightPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);

                // 下一行：Y 方向下移 100
                currentRowBasePoint = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 0, -9);
            }
        }

    }


    /// <summary>
    /// 更新设备表格命令
    /// </summary>
    internal class GsLcUpdateEquipTableCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcUpdateEquipTable";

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
                    // 获取所有设备表格块
                    List<ObjectId> tableObjectIds = UtilsBlock.UtilsGetAllObjectIdsByBlockName(ConstBlockName.ZJEDGsLcEquipTable, false);
                    
                    if (tableObjectIds.Count == 0)
                    {
                        editor.WriteMessage("\n未找到设备表格，请先插入设备表格！");
                        return false;
                    }

                    // 获取所有设备块
                    List<ObjectId> equipObjectIds = UtilsBlock.UtilsGetAllObjectIdsByBlockNameList(ConstBlockName.GsLcEquipmentClassList, false);
                    
                    // 更新每个设备表格
                    foreach (ObjectId tableId in tableObjectIds)
                    {
                        UpdateEquipTableData(tableId, equipObjectIds);
                    }
                    
                    editor.WriteMessage($"\n设备表格更新完成！共更新了 {tableObjectIds.Count} 个表格");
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
        /// 更新设备表格数据
        /// </summary>
        /// <param name="tableId">表格块ID</param>
        /// <param name="equipObjectIds">设备块ID列表</param>
        private void UpdateEquipTableData(ObjectId tableId, List<ObjectId> equipObjectIds)
        {
            // 收集设备信息
            var equipData = equipObjectIds.Select(equipId => new
            {
                Tag = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "TAG"),
                Name = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "NAME"),
                Model = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "MODEL"),
                Spec = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "SPEC")
            }).OrderBy(x => x.Tag).ToList();

            // 更新表格属性
            var propertyDict = new Dictionary<string, string>
            {
                ["EQUIP_COUNT"] = equipData.Count.ToString(),
                ["UPDATE_TIME"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            // 设置表格属性
            UtilsBlock.UtilsSetPropertyValueByDictData(tableId, propertyDict);
        }
    }

    /// <summary>
    /// 导出设备表格命令
    /// </summary>
    internal class GsLcExportEquipTableCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcExportEquipTable";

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
                    // 获取所有设备块
                    List<ObjectId> equipObjectIds = UtilsBlock.UtilsGetAllObjectIdsByBlockNameList(ConstBlockName.GsLcEquipmentClassList, false);
                    
                    if (equipObjectIds.Count == 0)
                    {
                        editor.WriteMessage("\n未找到设备块，无法导出！");
                        return false;
                    }

                    // 收集设备数据
                    var equipDataList = equipObjectIds.Select(equipId => new
                    {
                        位号 = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "TAG"),
                        名称 = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "NAME"),
                        型号 = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "MODEL"),
                        规格 = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "SPEC"),
                        材质 = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "MATERIAL"),
                        备注 = UtilsBlock.UtilsGetPropertyValueByPropertyName(equipId, "REMARK")
                    }).OrderBy(x => x.位号).ToList();

                    // 导出到临时JSON文件
                    string exportPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"设备表格_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                    string jsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(equipDataList, Newtonsoft.Json.Formatting.Indented);
                    System.IO.File.WriteAllText(exportPath, jsonContent, Encoding.UTF8);

                    editor.WriteMessage($"\n设备表格导出完成！共导出 {equipDataList.Count} 条设备数据");
                    editor.WriteMessage($"\n导出文件路径: {exportPath}");
                    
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
    }

    /// <summary>
    /// 生成设备表格报表命令
    /// </summary>
    internal class GsLcGenerateEquipTableReportCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcGenerateEquipTableReport";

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
                    // 提示用户选择插入点
                    PromptPointOptions ppo = new PromptPointOptions("\n请选择设备表格报表插入点: ");
                    PromptPointResult ppr = editor.GetPoint(ppo);
                    
                    if (ppr.Status != PromptStatus.OK)
                    {
                        return false;
                    }

                    Point3d insertPoint = ppr.Value;

                    // 获取所有设备块
                    List<ObjectId> equipObjectIds = UtilsBlock.UtilsGetAllObjectIdsByBlockNameList(ConstBlockName.GsLcEquipmentClassList, false);
                    
                    if (equipObjectIds.Count == 0)
                    {
                        editor.WriteMessage("\n未找到设备块，无法生成报表！");
                        return false;
                    }

                    // 统计设备类型
                    var equipTypeStats = equipObjectIds.GroupBy(equipId => UtilsBlock.UtilsGetBlockName(equipId))
                                                      .Select(g => new { Type = g.Key, Count = g.Count() })
                                                      .OrderBy(x => x.Type)
                                                      .ToList();

                    // 创建报表文本
                    StringBuilder reportText = new StringBuilder();
                    reportText.AppendLine("设备统计报表");
                    reportText.AppendLine("=" + new string('=', 30));
                    reportText.AppendLine($"生成时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    reportText.AppendLine($"设备总数: {equipObjectIds.Count}");
                    reportText.AppendLine();
                    reportText.AppendLine("设备类型统计:");
                    
                    foreach (var stat in equipTypeStats)
                    {
                        reportText.AppendLine($"  {stat.Type}: {stat.Count} 台");
                    }

                    // 在图纸上插入文本
                    using (BlockTable bt = tr.GetObject(database.BlockTableId, OpenMode.ForRead) as BlockTable)
                    using (BlockTableRecord btr = tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord)
                    {
                        DBText text = new DBText();
                        text.TextString = reportText.ToString();
                        text.Position = insertPoint;
                        text.Height = 3.0;
                        text.WidthFactor = 0.8;
                        
                        btr.AppendEntity(text);
                        tr.AddNewlyCreatedDBObject(text, true);
                    }

                    editor.WriteMessage("\n设备表格报表生成完成！");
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
    }

    /// <summary>
    /// 设备表格属性编辑命令
    /// </summary>
    internal class GsLcEditEquipTablePropertiesCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcEditEquipTableProperties";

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
                    // 提示用户选择设备表格
                    editor.WriteMessage("\n请选择要编辑的设备表格：");
                    PromptEntityOptions peo = new PromptEntityOptions("\n选择设备表格: ");
                    peo.SetRejectMessage("\n请选择有效的设备表格块！");
                    peo.AddAllowedClass(typeof(BlockReference), true);
                    
                    PromptEntityResult per = editor.GetEntity(peo);
                    if (per.Status != PromptStatus.OK)
                    {
                        return false;
                    }

                    ObjectId tableId = per.ObjectId;
                    string blockName = UtilsBlock.UtilsGetBlockName(tableId);
                    
                    if (blockName != ConstBlockName.ZJEDGsLcEquipTable)
                    {
                        editor.WriteMessage("\n所选对象不是设备表格块！");
                        return false;
                    }

                    // 获取当前属性值
                    Dictionary<string, string> currentProperties = UtilsBlock.UtilsGetAllPropertyDictList(tableId);
                    
                    // 显示当前属性
                    editor.WriteMessage("\n当前设备表格属性:");
                    foreach (var prop in currentProperties)
                    {
                        editor.WriteMessage($"\n  {prop.Key}: {prop.Value}");
                    }

                    // 这里可以扩展为打开属性编辑对话框
                    editor.WriteMessage("\n设备表格属性显示完成！");
                    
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
    }
}
