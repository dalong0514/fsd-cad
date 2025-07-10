using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using dataflow_cs.Core.Services;
using dataflow_cs.Utils.CADUtils;
using dataflow_cs.Utils.Helpers;
using System;
using System.Windows;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Geometry;
using System.Collections.Generic;
using System.Linq;


namespace dataflow_cs.Business.Commands.Common
{
    /// <summary>
    /// 测试命令
    /// </summary>
    public class CommonModifyBlockBasePointCommand : CommandHandlerBase
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public override string CommandName => "DLCommandModifyBlockBasePoint";

        /// <summary>
        /// 执行命令核心逻辑
        /// </summary>
        /// <param name="editor">编辑器</param>
        /// <param name="database">数据库</param>
        /// <returns>命令执行结果</returns>
        protected override bool ExecuteCore(Editor editor, Database database)
        {
            using (var tr = UtilsCADActive.Database.TransactionManager.StartTransaction())
            {
                try
                {
                    // 提示用户选择一个块参照
                    PromptSelectionResult selResult = editor.GetSelection();
                    if (selResult.Status != PromptStatus.OK)
                    {
                        editor.WriteMessage("\n未选择块参照");
                        return false;
                    }
                    ObjectId blockId = selResult.Value.GetObjectIds().FirstOrDefault();
                    // 提示用户选择新的基点
                    PromptPointOptions ppo = new PromptPointOptions("\n请选择新的基点: ");
                    ppo.AllowNone = false;
                    PromptPointResult ppr = editor.GetPoint(ppo);
                    if (ppr.Status != PromptStatus.OK)
                    {
                        editor.WriteMessage("\n未选择新的基点");
                        return false;
                    }
                    Point3d newBasePoint = ppr.Value;
                    ModifyBlockBasePoint(blockId, newBasePoint, tr);

                    tr.Commit();
                    return true;

                }
                catch (Exception ex)
                {
                    editor.WriteMessage($"\n执行命令时发生错误: {ex.Message}");
                    return false;
                }
            }

        }

        /// <summary>
        /// 修改块引用的基点，并更新图纸中所有该块的块参照的基点
        /// </summary>
        /// <param name="blockId">块参照的ObjectId</param>
        /// <param name="newBasePoint">新的基点（世界坐标）</param>
        /// <param name="tr">事务</param>
        private void ModifyBlockBasePoint(ObjectId blockId, Point3d newBasePoint, Transaction tr)
        {
            try
            {
                // 获取块参照对象
                BlockReference blockRef = tr.GetObject(blockId, OpenMode.ForRead) as BlockReference;
                if (blockRef == null)
                {
                    UtilsCADActive.WriteMessage("\n错误：无法获取块参照对象");
                    return;
                }

                // 获取块定义的ObjectId（考虑动态块）
                ObjectId blockDefId = blockRef.IsDynamicBlock ? blockRef.DynamicBlockTableRecord : blockRef.BlockTableRecord;
                if (!blockDefId.IsValid || blockDefId.IsErased)
                {
                    UtilsCADActive.WriteMessage("\n错误：块定义无效");
                    return;
                }

                // 获取块定义
                BlockTableRecord blockDef = tr.GetObject(blockDefId, OpenMode.ForWrite) as BlockTableRecord;
                if (blockDef == null)
                {
                    UtilsCADActive.WriteMessage("\n错误：无法获取块定义");
                    return;
                }

                // 将世界坐标的newBasePoint转换为相对于选中块参照的局部坐标
                Matrix3d blockTransform = blockRef.BlockTransform;
                Matrix3d inverseTransform = blockTransform.Inverse();
                Point3d localNewBasePoint = newBasePoint.TransformBy(inverseTransform);
                
                // 获取块定义当前的原点（应该是(0,0,0)）
                Point3d currentOrigin = blockDef.Origin;
                
                // 计算需要移动的偏移量：从localNewBasePoint到原点(0,0,0)的向量
                Vector3d offset = currentOrigin - localNewBasePoint;
                
                // 如果偏移量为零，则无需修改
                if (offset.IsZeroLength())
                {
                    UtilsCADActive.WriteMessage("\n选择的点已经是当前的块基点，无需修改");
                    return;
                }

                // 收集所有需要偏移的实体
                List<ObjectId> entitiesToTransform = new List<ObjectId>();
                foreach (ObjectId entId in blockDef)
                {
                    if (entId.IsValid && !entId.IsErased)
                    {
                        entitiesToTransform.Add(entId);
                    }
                }

                // 创建变换矩阵：将所有实体移动offset距离，使得localNewBasePoint成为新的(0,0,0)
                Matrix3d transformMatrix = Matrix3d.Displacement(offset);

                // 变换块定义中的所有实体
                foreach (ObjectId entId in entitiesToTransform)
                {
                    try
                    {
                        Entity entity = tr.GetObject(entId, OpenMode.ForWrite) as Entity;
                        if (entity != null)
                        {
                            entity.TransformBy(transformMatrix);
                        }
                    }
                    catch (Exception ex)
                    {
                        UtilsCADActive.WriteMessage($"\n警告：变换实体时出错: {ex.Message}");
                    }
                }

                // 确保块定义的原点为(0,0,0)
                blockDef.Origin = Point3d.Origin;

                // 获取所有使用该块定义的块参照
                List<ObjectId> allBlockRefs = GetAllBlockReferences(blockDefId, tr);

                // 更新所有块参照的位置，使其在图纸中的位置保持不变
                // 由于我们移动了块定义中的内容，需要相应调整块参照的位置
                foreach (ObjectId refId in allBlockRefs)
                {
                    try
                    {
                        BlockReference bRef = tr.GetObject(refId, OpenMode.ForWrite) as BlockReference;
                        if (bRef != null)
                        {
                            // 计算该块参照的变换矩阵（包括缩放、旋转等）
                            Matrix3d bRefTransform = bRef.BlockTransform;
                            
                            // 将块定义坐标系中的偏移量转换为世界坐标系中的偏移量
                            // 通过将offset作为点进行变换，然后减去变换后的原点
                            Point3d offsetAsPoint = new Point3d(offset.X, offset.Y, offset.Z);
                            Point3d transformedOffsetPoint = offsetAsPoint.TransformBy(bRefTransform);
                            Point3d transformedOrigin = Point3d.Origin.TransformBy(bRefTransform);
                            Vector3d worldOffset = transformedOffsetPoint - transformedOrigin;
                            
                            // 调整块参照的位置：向相反方向移动worldOffset
                            Point3d newPosition = bRef.Position - worldOffset;
                            bRef.Position = newPosition;
                        }
                    }
                    catch (Exception ex)
                    {
                        UtilsCADActive.WriteMessage($"\n警告：更新块参照位置时出错: {ex.Message}");
                    }
                }

                UtilsCADActive.WriteMessage($"\n成功修改块基点，已更新 {allBlockRefs.Count} 个块参照的位置");
                UtilsCADActive.WriteMessage($"\n新基点已设置为块定义的原点(0,0,0)");
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n修改块基点时发生错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取指定块定义的所有块参照
        /// </summary>
        /// <param name="blockDefId">块定义的ObjectId</param>
        /// <param name="tr">事务</param>
        /// <returns>块参照的ObjectId列表</returns>
        private List<ObjectId> GetAllBlockReferences(ObjectId blockDefId, Transaction tr)
        {
            List<ObjectId> blockRefs = new List<ObjectId>();
            
            try
            {
                Database db = UtilsCADActive.Database;
                
                // 获取模型空间
                BlockTable blockTable = tr.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord modelSpace = tr.GetObject(blockTable[BlockTableRecord.ModelSpace], OpenMode.ForRead) as BlockTableRecord;
                
                // 遍历模型空间中的所有实体
                foreach (ObjectId entId in modelSpace)
                {
                    if (entId.IsValid && !entId.IsErased)
                    {
                        Entity entity = tr.GetObject(entId, OpenMode.ForRead) as Entity;
                        if (entity is BlockReference)
                        {
                            BlockReference bRef = entity as BlockReference;
                            ObjectId bRefDefId = bRef.IsDynamicBlock ? bRef.DynamicBlockTableRecord : bRef.BlockTableRecord;
                            
                            if (bRefDefId == blockDefId)
                            {
                                blockRefs.Add(entId);
                            }
                        }
                    }
                }

                // 检查图纸空间（如果有布局）
                foreach (ObjectId layoutId in blockTable)
                {
                    BlockTableRecord layout = tr.GetObject(layoutId, OpenMode.ForRead) as BlockTableRecord;
                    if (layout != null && layout.IsLayout && !layout.Name.Equals(BlockTableRecord.ModelSpace, StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (ObjectId entId in layout)
                        {
                            if (entId.IsValid && !entId.IsErased)
                            {
                                Entity entity = tr.GetObject(entId, OpenMode.ForRead) as Entity;
                                if (entity is BlockReference)
                                {
                                    BlockReference bRef = entity as BlockReference;
                                    ObjectId bRefDefId = bRef.IsDynamicBlock ? bRef.DynamicBlockTableRecord : bRef.BlockTableRecord;
                                    
                                    if (bRefDefId == blockDefId)
                                    {
                                        blockRefs.Add(entId);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n获取块参照时发生错误: {ex.Message}");
            }
            
            return blockRefs;
        }
        
    }
} 