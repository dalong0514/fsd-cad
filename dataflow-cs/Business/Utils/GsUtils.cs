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


namespace dataflow_cs.Business.Utils
{
    public static class GsUtils
    {
        /// <summary>
        /// 判断对象是否为仪表或阀门
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>是否为仪表或阀门</returns>
        public static bool IsInstrumentOrValve(Transaction tr, ObjectId id)
        {
            return IsInstrument(tr, id) || IsValve(tr, id);
        }

        /// <summary>
        /// 判断对象是否为仪表
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>是否为仪表</returns>
        public static bool IsInstrument(Transaction tr, ObjectId id)
        {
            BlockReference blockRef = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
            if (blockRef == null) return false;

            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 判断是否是仪表类型
            if (ConstBlockName.GsLcInstrumentClassList.Contains(blockName))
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
        public static bool IsValve(Transaction tr, ObjectId id)
        {
            BlockReference blockRef = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
            if (blockRef == null) return false;

            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 判断是否是仪表类型
            if (blockName.StartsWith("GsLcValve", StringComparison.OrdinalIgnoreCase) && 
                !ConstBlockName.GsLcInstrumentClassList.Contains(blockName))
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
        public static bool IsPipeOrEquipment(Transaction tr, ObjectId id)
        {
            return IsPipe(tr, id) || IsEquipment(tr, id);   
        }

        /// <summary>
        /// 判断对象是否为管道
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>是否为管道</returns>
        public static bool IsPipe(Transaction tr, ObjectId id)
        {
            BlockReference blockRef = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
            if (blockRef == null) return false;

            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 判断是否是管道
            if (ConstBlockName.GsLcPipeClassList.Contains(blockName))
            {
                return true;
            }
            
            return false;
        }
        /// <summary>
        /// 重载函数无需传入tr
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool IsPipe(ObjectId id)
        {
            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 判断是否是管道
            if (ConstBlockName.GsLcPipeClassList.Contains(blockName))
            {
                return true;
            }
            
            return false;
        }
        
        /// <summary>
        /// 判断对象是否为设备
        /// </summary>
        /// <param name="tr">事务</param>
        /// <param name="id">对象ID</param>
        /// <returns>是否为设备</returns>
        public static bool IsEquipment(Transaction tr, ObjectId id)
        {
            BlockReference blockRef = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
            if (blockRef == null) return false;

            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 判断是否是设备   
            if (ConstBlockName.GsLcEquipmentClassList.Contains(blockName))
            {
                return true;
            }
            
            return false;
        }
        /// <summary>
        /// 重载函数无需传入tr
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool IsEquipment(ObjectId id)
        {

            string blockName = UtilsBlock.UtilsGetBlockName(id);
            
            // 判断是否是设备   
            if (ConstBlockName.GsLcEquipmentClassList.Contains(blockName))
            {
                return true;
            }
            
            return false;
        }

        /// <summary>
        /// 通过选择集获取阀门objectIds
        /// </summary>
        /// <param name="tr">事务</param>
        /// <returns>阀门objectIds</returns>
        public static List<ObjectId> GetValveObjectIdsBySelection(Transaction tr)
        {
            List<ObjectId> valveObjectIds = new List<ObjectId>();
            SelectionSet selSet = UtilsSelectionSet.UtilsGetBlockSelectionSet();

            if (selSet != null)
            {
                List<ObjectId> allObjectIds = selSet.GetObjectIds().ToList();
                valveObjectIds = allObjectIds.Where(x => IsValve(tr, x)).ToList();
            }
            return valveObjectIds;
        }

        /// <summary>
        /// 获得所有阀门objectIds
        /// </summary>
        /// <param name="tr">事务</param>
        /// <returns>阀门objectIds</returns>
        public static List<ObjectId> GetAllValveObjectIds(Transaction tr)
        {
            List<ObjectId> valveObjectIds = new List<ObjectId>();
            SelectionSet selSet = UtilsSelectionSet.UtilsGetBlockSelectionSet();

            if (selSet != null)
            {
                List<ObjectId> allObjectIds = selSet.GetObjectIds().ToList();
                valveObjectIds = allObjectIds.Where(x => IsValve(tr, x)).ToList();
            }
            return valveObjectIds;
        }


        /// <summary>
        /// 通过选择集获取仪表或阀门objectIds
        /// </summary>
        /// <param name="tr">事务</param>
        /// <returns>仪表或阀门objectIds</returns>
        public static List<ObjectId> GetInstrumentOrValveObjectIdsBySelection(Transaction tr)
        {
            List<ObjectId> instrumentOrValveObjectIds = new List<ObjectId>();
            SelectionSet selSet = UtilsSelectionSet.UtilsGetBlockSelectionSet();

            if (selSet != null)
            {
                List<ObjectId> allObjectIds = selSet.GetObjectIds().ToList();
                instrumentOrValveObjectIds = allObjectIds.Where(x => IsInstrumentOrValve(tr, x)).ToList();
            }
            return instrumentOrValveObjectIds;
        }

        /// <summary>
        /// 获得所有仪表或阀门objectIds 
        /// </summary>
        /// <param name="tr">事务</param>
        /// <returns>仪表或阀门objectIds</returns>
        public static List<ObjectId> GetAllInstrumentOrValveObjectIds(Transaction tr)
        {
            List<ObjectId> instrumentOrValveObjectIds = new List<ObjectId>();
            SelectionSet selSet = UtilsSelectionSet.UtilsGetBlockSelectionSet();

            if (selSet != null)
            {
                List<ObjectId> allObjectIds = selSet.GetObjectIds().ToList();
                instrumentOrValveObjectIds = allObjectIds.Where(x => IsInstrumentOrValve(tr, x)).ToList();
            }
            return instrumentOrValveObjectIds;
        }

        /// <summary>
        /// 通过选择集获取管道或设备的objectIds
        /// </summary>
        /// <returns>管道或设备的objectIds</returns>
        public static List<ObjectId> GetPipeOrEquipmentObjectIdsBySelection()
        {
            return UtilsBlock.UtilsGetObjectIdsBySelectByBlockName(ConstBlockName.GsLcEquipmentPipeClassList);
        }

        /// <summary>
        /// 获取所有管道或设备的objectIds
        /// </summary>
        /// <returns>管道或设备的objectIds</returns>
        public static List<ObjectId> GetAllPipeOrEquipmentObjectIds()
        {
            return UtilsBlock.UtilsGetAllObjectIdsByBlockNameList(ConstBlockName.GsLcEquipmentPipeClassList);
        }

        /// <summary>
        /// 通过选择集获取管道、设备、仪表、阀门的objectIds
        /// </summary>
        /// <returns>objectIds</returns>
        public static List<ObjectId> GetEquipmentPipeInstrumentValveObjectIdsBySelection()
        {
            return UtilsBlock.UtilsGetObjectIdsBySelectByBlockName(ConstBlockName.GsLcEquipmentPipeInstrumentValveClassList);
        }

        /// <summary>
        /// 获取所有管道、设备、仪表、阀门的objectIds
        /// </summary>
        /// <returns>objectIds</returns>
        public static List<ObjectId> GetAllEquipmentPipeInstrumentValveObjectIds()
        {
            return UtilsBlock.UtilsGetAllObjectIdsByBlockNameList(ConstBlockName.GsLcEquipmentPipeInstrumentValveClassList);
        }

        /// <summary>
        /// 通过选择集获取管道的objectIds
        /// </summary>
        /// <returns>管道或设备的objectIds</returns>
        public static List<ObjectId> GetPipeObjectIdsBySelection()
        {
            return UtilsBlock.UtilsGetObjectIdsBySelectByBlockName(ConstBlockName.GsLcPipeClassList);
        }

        /// <summary>
        /// 获取所有管道的objectIds
        /// </summary>
        /// <returns>管道或设备的objectIds</returns>
        public static List<ObjectId> GetAllPipeObjectIds()
        {
            return UtilsBlock.UtilsGetAllObjectIdsByBlockNameList(ConstBlockName.GsLcPipeClassList);
        }

        /// <summary>
        /// 通过选择集获取外管的objectIds
        /// </summary>
        /// <returns>外管的objectIds</returns>
        public static List<ObjectId> GetOuterPipeObjectIdsBySelection()
        {
            return UtilsBlock.UtilsGetObjectIdsBySelectByBlockName(ConstBlockName.GsLcOuterPipeClassList);
        }

        /// <summary>
        /// 获取所有外管的objectIds
        /// </summary>
        /// <returns>管道或设备的objectIds</returns>
        public static List<ObjectId> GetAllOuterPipeObjectIds()
        {
            return UtilsBlock.UtilsGetAllObjectIdsByBlockNameList(ConstBlockName.GsLcOuterPipeClassList);
        }


    }
}
