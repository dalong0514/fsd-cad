using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace dataflow_cs.Utils.ConstUtils
{
    internal class ConstLayerName
    {
        #region 工艺流程图层
        /// <summary>
        /// 工艺流程阀门块所在图层
        /// </summary>
        public const string GsLcLayerNameValve = "0DataFlow-GsLcValve";

        /// <summary>
        /// 工艺流程仪表块所在图层
        /// </summary>
        public const string GsLcLayerNameInstrument = "0DataFlow-GsLcInstrument";

        /// <summary>
        /// 管道编号所在图层
        /// </summary>
        public const string GsLcLayerNamePipeNum = "0DataFlow-GsLcPipe";

        /// <summary>
        /// 物料管道所在图层
        /// </summary>
        public const string GsLcLayerNamePipeLine = "0DataFlow-GsLcPipeLine";
        /// <summary>
        /// 辅助管道所在图层
        /// </summary>
        public const string GsLcLayerNamePublicPipeLine = "0DataFlow-GsLcPublicPipeLine";
        /// <summary>
        /// 仪表联锁线所在图层
        /// </summary>
        public const string GsLcLayerNameInstrumentInterLockLine = "0DataFlow-GsLcInstrumentLine";

        /// <summary>
        /// 设备位号所在图层
        /// </summary>
        public const string GsLcLayerNameEquipTag = "0DataFlow-GsLcEquipTag";

        /// <summary>
        /// 设备表格所在图层
        /// </summary>
        public const string GsLcLayerNameEquipTable = "0DataFlow-GsLcEquipTable";
        #endregion


        #region 二维配管图图层
        /// <summary>
        /// 管道箭头辅助块所在图层
        /// </summary>
        public const string GsLcLayerNamePipeArrowAssist = "0DataFlow-GsPgPipeNumComment";

        /// <summary>
        /// 管道箭头辅助块所在图层
        /// </summary>  
        #endregion

    }
}