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
    }
}
