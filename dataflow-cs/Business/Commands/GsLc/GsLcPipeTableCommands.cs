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
using dataflow_cs.Utils.AOP;

namespace dataflow_cs.Business.Commands.GsLc
{
    /// <summary>
    /// 插入管道表格命令
    /// </summary>
    internal class GsLcInsertPipeTableCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcInsertPipeTable";

        /// <summary>
        /// 执行命令核心逻辑
        /// </summary>
        /// <param name="editor">编辑器</param>
        /// <param name="database">数据库</param>
        /// <returns>命令执行结果</returns>
        [ReportAndSwallowException]
        [AddContextOnException]
        protected override bool ExecuteCore(Editor editor, Database database)
        {
            using (Transaction tr = database.TransactionManager.StartTransaction())
            {
                try
                {
                    // 提示用户选择插入点
                    PromptPointOptions ppo = new PromptPointOptions("\n请选择管道表格插入点: ");
                    PromptPointResult ppr = editor.GetPoint(ppo);
                    
                    if (ppr.Status != PromptStatus.OK)
                    {
                        return false;
                    }

                    Point3d insertPoint = ppr.Value;
                    
                    // 检验图纸中是否有管道表格块，没有的话外部导入
                    ObjectId pipeTableCoverBlockId = UtilsGeometry.UtilsImportBlockFromExternalDwg(ConstFileName.FSDGsLcBlocksPath, ConstBlockName.ZJEDGsLcPipeTableCover);
                    ObjectId pipeTableBlockId = UtilsGeometry.UtilsImportBlockFromExternalDwg(ConstFileName.FSDGsLcBlocksPath, ConstBlockName.ZJEDGsLcPipeTable);
                    // 检验图纸中是否有文字样式，没有的话外部导入
                    ObjectId textStyleId = UtilsGeometry.UtilsImportTextStyleFromExternalDwg(ConstFileName.FSDGsLcBlocksPath, ConstTextStyleName.GsLcTextStyleNamePipeTable);

                    // 导入管道表格图层
                    // UtilsGeometry.UtilsImportLayerFromExternalDwg(ConstFileName.GsLcBlocksPath, ConstLayerName.GsLcLayerNamePipeTable);

                    GsLcGeneratePipeTable(insertPoint);

                    editor.WriteMessage("\n管道表格插入完成！");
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
        /// 生成管道一览表
        /// </summary>
        public static void GsLcGeneratePipeTable(Point3d insertPoint)
        {
            // 读取本地的项目信息
            JObject projectInfoData = UtilsCommon.UtilsReadLocalJsonData(ConstFileName.ProjectInfoPath);
            // 1. 读取本地 JSON 数据（@fsdGsPipeTableData.json）
            string dataFilePath = ConstFileName.GsLcPipeTableDataImportPath;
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


            // 插入管道一览表封面
            ObjectId tableCoverBlockId = UtilsBlock.UtilsInsertBlock(ConstBlockName.ZJEDGsLcPipeTableCover, insertPoint, 1, 1, 1, 0, "0");
            projectInfoDict["PAGE"] = "1";
            UtilsBlock.UtilsSetPropertyValueByDictData(tableCoverBlockId, projectInfoDict);

            Point3d currentInsertPoint = UtilsGeometry.UtilsGetNewPointByOffset(insertPoint, 0, -297);
            // 3. 逐组插入管道表，插入点 Y 方向向下偏移 297
            int pageIndex = 2;
            foreach (var group in groupedList)
            {
                // 添加当前页码到项目信息字典
                var pageInfoDict = new Dictionary<string, string>(projectInfoDict);
                pageInfoDict["PAGE"] = pageIndex.ToString();
                
                GsLcGenerateSinglePipeTable(currentInsertPoint, group, pageInfoDict);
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
        /// 生成单张管道一览表
        /// </summary>
        public static void GsLcGenerateSinglePipeTable(Point3d insertPoint, List<JObject> dataList, Dictionary<string, string> projectInfoDict)
        {
            // 插入管道表格块
            ObjectId tableBlockId = UtilsBlock.UtilsInsertBlock(ConstBlockName.ZJEDGsLcPipeTable, insertPoint, 1, 1, 1, 0, "0");
            UtilsBlock.UtilsSetPropertyValueByDictData(tableBlockId, projectInfoDict);
            Point3d textInsertPoint = UtilsGeometry.UtilsGetNewPointByOffset(insertPoint, 25, 255.5);

            // 按行渲染 dataList：每行四列（tag、name、assemblySpecies、species）
            if (dataList == null || dataList.Count == 0)
                return;

            Point3d currentRowBasePoint = textInsertPoint;
            double textHeight = 5;
            string textStyleName = ConstTextStyleName.GsLcTextStyleNamePipeTable;
            string textLayerName = "0";
            foreach (JObject row in dataList)
            {
                string pipeNum = row.Value<string>("pipeNum") ?? string.Empty;
                string assemblyPipeDiameter = row.Value<string>("assemblyPipeDiameter") ?? string.Empty;
                string assemblyPipeClass = row.Value<string>("assemblyPipeClass") ?? string.Empty;
                string assemblyPipeSort = row.Value<string>("assemblyPipeSort") ?? string.Empty;
                string assemblyFrom = row.Value<string>("unit") ?? string.Empty;
                string assemblyTo = row.Value<string>("assemblyTo") ?? string.Empty;
                string assemblyDrawnum = row.Value<string>("assemblyDrawnum") ?? string.Empty;
                string assemblyTemp = row.Value<string>("assemblyTemp") ?? string.Empty;
                string assemblyPressure = row.Value<string>("assemblyPressure") ?? string.Empty;

                // 计算各列坐标：相对行基点在 X 方向依次右移 200、400、600、800
                Point3d pipeNumPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 22, 1);
                Point3d assemblyPipeDiameterPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 53, 1);
                Point3d assemblyPipeClassPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 75, 1); // 额外往右偏移2mm
                Point3d assemblyPipeSortPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 169, 1);
                Point3d assemblyFromPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 255.5, 1);
                Point3d assemblyToPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 268.5, 1);
                Point3d assemblyDrawnumPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 290, 1);
                Point3d assemblyTempPt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 313.5, 1);
                Point3d assemblyPressurePt = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 330.5, 1);

                // 创建文字实体
                if (!string.IsNullOrWhiteSpace(pipeNum))
                    UtilsText.UtilsCreateDBText(pipeNum, pipeNumPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblyPipeDiameter))
                    UtilsText.UtilsCreateDBText(assemblyPipeDiameter, assemblyPipeDiameterPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblyPipeClass))
                    UtilsText.UtilsCreateDBText(assemblyPipeClass, assemblyPipeClassPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextLeft, null);
                if (!string.IsNullOrWhiteSpace(assemblyPipeSort))
                    UtilsText.UtilsCreateDBText(assemblyPipeSort, assemblyPipeSortPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblyFrom))
                    UtilsText.UtilsCreateDBText(assemblyFrom, assemblyFromPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblyTo))
                    UtilsText.UtilsCreateDBText(assemblyTo, assemblyToPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblyDrawnum))
                    UtilsText.UtilsCreateDBText(assemblyDrawnum, assemblyDrawnumPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblyTemp))
                    UtilsText.UtilsCreateDBText(assemblyTemp, assemblyTempPt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);
                if (!string.IsNullOrWhiteSpace(assemblyPressure))
                    UtilsText.UtilsCreateDBText(assemblyPressure, assemblyPressurePt, textHeight, 0, textLayerName, textStyleName, 1, 0.7, TextHorizontalMode.TextCenter, null);

                // 下一行：Y 方向下移 100
                currentRowBasePoint = UtilsGeometry.UtilsGetNewPointByOffset(currentRowBasePoint, 0, -9);
            }
        }
    }


    /// <summary>
    /// 更新管道表格命令
    /// </summary>
    internal class GsLcUpdatePipeTableCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLGsLcUpdatePipeTable";

        /// <summary>
        /// 执行命令核心逻辑
        /// </summary>
        /// <param name="editor">编辑器</param>
        /// <param name="database">数据库</param>
        /// <returns>命令执行结果</returns>
        [ReportAndSwallowException]
        [AddContextOnException]
        protected override bool ExecuteCore(Editor editor, Database database)
        {
            using (Transaction tr = database.TransactionManager.StartTransaction())
            {
                try
                {
                    // 获取所有管道表格块
                    List<ObjectId> tableObjectIds = UtilsBlock.UtilsGetAllObjectIdsByBlockName(ConstBlockName.ZJEDGsLcPipeTable, false);
                    
                    if (tableObjectIds.Count == 0)
                    {
                        editor.WriteMessage("\n未找到管道表格，请先插入管道表格！");
                        return false;
                    }

                    // 获取所有管道块
                    List<ObjectId> pipeObjectIds = UtilsBlock.UtilsGetAllObjectIdsByBlockNameList(ConstBlockName.GsLcPipeClassList, false);
                    
                    // 更新每个管道表格
                    foreach (ObjectId tableId in tableObjectIds)
                    {
                        UpdatePipeTableData(tableId, pipeObjectIds);
                    }
                    
                    editor.WriteMessage($"\n管道表格更新完成！共更新了 {tableObjectIds.Count} 个表格");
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
        /// 更新管道表格数据
        /// </summary>
        /// <param name="tableId">表格块ID</param>
        /// <param name="pipeObjectIds">管道块ID列表</param>
        private void UpdatePipeTableData(ObjectId tableId, List<ObjectId> pipeObjectIds)
        {
            // 收集管道信息
            var pipeData = pipeObjectIds.Select(pipeId => new
            {
                Tag = UtilsBlock.UtilsGetPropertyValueByPropertyName(pipeId, "TAG"),
                Name = UtilsBlock.UtilsGetPropertyValueByPropertyName(pipeId, "NAME"),
                Model = UtilsBlock.UtilsGetPropertyValueByPropertyName(pipeId, "MODEL"),
                Spec = UtilsBlock.UtilsGetPropertyValueByPropertyName(pipeId, "SPEC")
            }).OrderBy(x => x.Tag).ToList();

            // 更新表格属性
            var propertyDict = new Dictionary<string, string>
            {
                ["PIPE_COUNT"] = pipeData.Count.ToString(),
                ["UPDATE_TIME"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            // 设置表格属性
            UtilsBlock.UtilsSetPropertyValueByDictData(tableId, propertyDict);
        }
    }
}