using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Newtonsoft.Json.Linq;
using dataflow_cs.Utils.CADUtils;
using dataflow_cs.Utils.CommonUtils;

namespace dataflow_cs.Utils.ConstUtils
{
    internal class ConstBlockName
    {
        public static string ConfigFilePath = ConstFileName.ConfigFilePath;

        /// <summary>
        /// 从配置文件读取图框名称
        /// </summary>
        private static string _frameName = null;
        public static string FrameName 
        { 
            get 
            {
                if (_frameName == null)
                {
                    _frameName = GetFrameNameFromConfig();
                }
                return _frameName;
            }
        }

        /// <summary>
        /// 从配置文件中读取图框名称
        /// </summary>
        /// <returns>配置文件中的frame_name字段值，如果读取失败则返回默认值</returns>
        private static string GetFrameNameFromConfig()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    string jsonContent = File.ReadAllText(ConfigFilePath);
                    JObject config = JObject.Parse(jsonContent);
                    string frameName = config.UtilsGetStrValue("frame_name");
                }
            }
            catch (Exception ex)
            {
                // 如果读取配置文件失败，记录错误但不抛出异常
                System.Diagnostics.Debug.WriteLine($"读取配置文件失败: {ex.Message}");
            }
            
            // 如果配置文件不存在或读取失败，返回默认值
            return "图框";
        }

        /// 工艺流程阀门管架块名汇总
        
        /// <summary>
        /// 流程图所有组件块
        /// </summary>
        public const string GsLcAllBlocks = "GsLcAllBlocks";        
        /// <summary>
        /// 球阀
        /// </summary>
        public const string GsLcValveBall = "GsLcValveBall";
        /// <summary>
        /// 三通球阀
        /// </summary>
        public const string GsLcValveBallTee = "GsLcValveBallTee";
        /// <summary>
        /// 截止阀
        /// </summary>
        public const string GsLcValveGlobe = "GsLcValveGlobe";
        /// <summary>
        /// 减压阀
        /// </summary>
        public const string GsLcValvePressureReduce = "GsLcValvePressureReduce";
        /// <summary>
        /// 止回阀
        /// </summary>
        public const string GsLcValveCheck = "GsLcValveCheck";
        /// <summary>
        /// 旋启式止回阀
        /// </summary>
        public const string GsLcValveCheckSwing = "GsLcValveCheckSwing";
        /// <summary>
        /// 旋塞阀
        /// </summary>
        public const string GsLcValveCock = "GsLcValveCock";
        /// <summary>
        /// 柱塞阀
        /// </summary>
        public const string GsLcValvePlunger = "GsLcValvePlunger";
        /// <summary>
        /// 针型阀
        /// </summary>
        public const string GsLcValveNeedle = "GsLcValveNeedle";
        /// <summary>
        /// 闸阀
        /// </summary>
        public const string GsLcValveGate = "GsLcValveGate";
        /// <summary>
        /// 插板阀
        /// </summary>
        public const string GsLcValveFlapper = "GsLcValveFlapper";
        /// <summary>
        /// 隔膜阀
        /// </summary>
        public const string GsLcValveDiaphragm = "GsLcValveDiaphragm";
        /// <summary>
        /// 蝶阀
        /// </summary>
        public const string GsLcValveButterfly = "GsLcValveButterfly";
        /// <summary>
        /// 安全阀
        /// </summary>
        public const string GsLcValveSafety = "GsLcValveSafety";
        /// <summary>
        /// 爆破片
        /// </summary>
        public const string GsLcValveBlast = "GsLcValveBlast";
        /// <summary>
        /// 疏水阀
        /// </summary>
        public const string GsLcValveTrap = "GsLcValveTrap";
        /// <summary>
        /// 呼吸阀
        /// </summary>
        public const string GsLcValveBreath = "GsLcValveBreath";
        /// <summary>
        /// 带阻火器呼吸阀
        /// </summary>
        public const string GsLcValveBreathFlameArrest = "GsLcValveBreathFlameArrest";
        /// <summary>
        /// 阻火器
        /// </summary>
        public const string GsLcValveFlameArrest = "GsLcValveFlameArrest";
        /// <summary>
        /// 金属软件
        /// </summary>
        public const string GsLcValveMetalHose = "GsLcValveMetalHose";
        /// <summary>
        /// Y型过滤器
        /// </summary>
        public const string GsLcValveFilterY = "GsLcValveFilterY";
        /// <summary>
        /// T型过滤器
        /// </summary>
        public const string GsLcValveFilterT = "GsLcValveFilterT";
        /// <summary>
        /// 锥型过滤器
        /// </summary>
        public const string GsLcValveFilterCone = "GsLcValveFilterCone";
        /// <summary>
        /// 罐式（篮式）型过滤器
        /// </summary>
        public const string GsLcValveFilterBasket = "GsLcValveFilterBasket";
        /// <summary>
        /// 法兰盖
        /// </summary>
        public const string GsLcValveFlangeCover = "GsLcValveFlangeCover";
        /// <summary>
        /// 单板限流孔板
        /// </summary>
        public const string GsLcValveRestrictOrificeSingle = "GsLcValveRestrictOrificeSingle";
        /// <summary>
        /// 视镜
        /// </summary>
        public const string GsLcValveGlass = "GsLcValveGlass";
        /// <summary>
        /// 8字盲板（正常关闭）
        /// </summary>
        public const string GsLcValveBlindBoard8Off = "GsLcValveBlindBoard8Off";
        /// <summary>
        /// 8字盲板（正常开启）
        /// </summary>
        public const string GsLcValveBlindBoard8On = "GsLcValveBlindBoard8On";
        /// <summary>
        /// 圆形盲板（正常关闭）
        /// </summary>
        public const string GsLcValveBlindBoardOff = "GsLcValveBlindBoardOff";
        /// <summary>
        /// 圆形盲板（正常开启）
        /// </summary>
        public const string GsLcValveBlindBoardOn = "GsLcValveBlindBoardOn";
        /// <summary>
        /// 变管道等级
        /// </summary>
        public const string GsLcValvePipeClassChange = "GsLcValvePipeClassChange";
        /// <summary>
        /// 同心异径管
        /// </summary>
        public const string GsLcValveReducer = "GsLcValveReducer";
        /// <summary>
        /// 挠性软管
        /// </summary>
        public const string GsLcValveFlexibleHose = "GsLcValveFlexibleHose";
        /// <summary>
        /// 波纹管截止阀
        /// </summary>
        public const string GsLcValveGlobeRipple = "GsLcValveGlobeRipple";

        /// <summary>
        /// 就地仪表
        /// </summary>
        public const string GsLcInstrumentL = "InstrumentL";
        /// <summary>
        /// 集中仪表
        /// </summary>
        public const string GsLcInstrumentP = "InstrumentP";
        /// <summary>
        /// SIS仪表
        /// </summary>
        public const string GsLcInstrumentSIS = "InstrumentSIS";
        /// <summary>
        /// 调节阀
        /// </summary>
        public const string GsLcValveControl = "GsLcValveControl";
        /// <summary>
        /// 开关阀
        /// </summary>
        public const string GsLcValveOnOff = "GsLcValveOnOff";
        /// <summary>
        /// DCS回路号
        /// </summary>
        public const string GsLcinstrumentElementinterLockLogic = "GsLcinstrumentElementinterLockLogic";
        /// <summary>
        /// SIS回路号
        /// </summary>
        public const string GsLcinstrumentElementinterLockLogicSIS = "GsLcinstrumentElementinterLockLogicSIS";
        /// <summary>
        /// 插板开关阀
        /// </summary>
        public const string GsLcValveOnOffFlapper = "GsLcValveOnOffFlapper";
        /// <summary>
        /// 隔膜开关阀
        /// </summary>
        public const string GsLcValveOnOffDiaphragm = "GsLcValveOnOffDiaphragm";
        /// <summary>
        /// 蝶阀开关阀
        /// </summary>
        public const string GsLcValveOnOffButterfly = "GsLcValveOnOffButterfly";
        /// <summary>
        /// 三通隔膜开关阀
        /// </summary>
        public const string GsLcValveOnOffTeeDiaphragm = "GsLcValveOnOffTeeDiaphragm";
        /// <summary>
        /// 三通开关阀
        /// </summary>
        public const string GsLcValveOnOffTee = "GsLcValveOnOffTee";
        /// <summary>
        /// 三通调节阀
        /// </summary>
        public const string GsLcValveControlTee = "GsLcValveControlTee";
        /// <summary>
        /// 隔膜调节阀
        /// </summary>
        public const string GsLcValveControlDiaphragm = "GsLcValveControlDiaphragm";
        /// <summary>
        /// 底阀
        /// </summary>
        public const string GsLcValveAutoBottom = "GsLcValveAutoBottom";
        /// <summary>
        /// 自力式调节阀
        /// </summary>
        public const string GsLcValveControlSelfOperate = "GsLcValveControlSelfOperate";

        ///<summary>
        ///阀门
        ///</summary>summary>
        public static List<string> GsLcValveClassList = new List<string>
        {
            GsLcValveBall, // 球阀
            GsLcValveBallTee, // 三通球阀
            GsLcValveGlobe, // 截止阀
            GsLcValvePressureReduce, // 减压阀
            GsLcValveCheck, // 止回阀
            GsLcValveCheckSwing, // 旋启式止回阀
            GsLcValveCock, // 旋塞阀
            GsLcValvePlunger, // 柱塞阀
            GsLcValveNeedle, // 针型阀
            GsLcValveGate, // 闸阀
            GsLcValveFlapper, // 插板阀
            GsLcValveDiaphragm, // 隔膜阀
            GsLcValveButterfly, // 蝶阀
            GsLcValveSafety, // 安全阀
            GsLcValveBlast, // 爆破片
            GsLcValveTrap, // 疏水阀
            GsLcValveBreath, // 呼吸阀
            GsLcValveBreathFlameArrest, // 带阻火器呼吸阀
            GsLcValveFlameArrest, // 阻火器
            GsLcValveMetalHose, // 金属软件
            GsLcValveFlexibleHose, // 挠性软管
            GsLcValveGlobeRipple, // 波纹管截止阀
            GsLcValveFilterY, // Y型过滤器
            GsLcValveFilterT, // T型过滤器
            GsLcValveFilterCone, // 锥型过滤器
            GsLcValveFilterBasket, // 罐式（篮式）型过滤器
            GsLcValveFlangeCover, // 法兰盖
            GsLcValveRestrictOrificeSingle, // 单板限流孔板
            GsLcValveGlass, // 视镜
            GsLcValveBlindBoard8Off, // 8字盲板（正常关闭）
            GsLcValveBlindBoard8On, // 8字盲板（正常开启）
            GsLcValveBlindBoardOff, // 圆形盲板（正常关闭）
            GsLcValveBlindBoardOn, // 圆形盲板（正常开启）
            GsLcValveReducer, // 同心异径管
        };

        /// <summary>
        /// Item1 块名,Item2 块中文名
        /// </summary>
        public static List<Tuple<string, string>> GsLcValveTuples = new List<Tuple<string, string>>
        {
            new Tuple<string, string>(GsLcValveBall,"球阀"),
            new Tuple<string, string>(GsLcValveBallTee,"三通球阀"),
            new Tuple<string, string>(GsLcValveGlobe,"截止阀"),
            new Tuple<string, string>(GsLcValvePressureReduce,"减压阀"),
            new Tuple<string, string>(GsLcValveCheck,"止回阀"),
            new Tuple<string, string>(GsLcValveCheckSwing,"旋启式止回阀"),
            new Tuple<string, string>(GsLcValveCock,"旋塞阀"),
            new Tuple<string, string>(GsLcValvePlunger,"柱塞阀"),
            new Tuple<string, string>(GsLcValveNeedle,"针型阀"),
            new Tuple<string, string>(GsLcValveGate,"闸阀"),
            new Tuple<string, string>(GsLcValveFlapper,"插板阀"),
            new Tuple<string, string>(GsLcValveDiaphragm,"隔膜阀"),
            new Tuple<string, string>(GsLcValveButterfly,"蝶阀"),
            new Tuple<string, string>(GsLcValveSafety,"安全阀"),
            new Tuple<string, string>(GsLcValveBlast,"爆破片"),
            new Tuple<string, string>(GsLcValveTrap,"疏水阀"),
            new Tuple<string, string>(GsLcValveBreath,"呼吸阀"),
            new Tuple<string, string>(GsLcValveBreathFlameArrest,"带阻火器呼吸阀"),
            new Tuple<string, string>(GsLcValveFlameArrest,"阻火器"),
            new Tuple<string, string>(GsLcValveMetalHose,"金属软件"),
            new Tuple<string, string>(GsLcValveFilterY,"Y型过滤器"),
            new Tuple<string, string>(GsLcValveFilterT,"T型过滤器"),
            new Tuple<string, string>(GsLcValveFilterCone,"锥型过滤器"),
            new Tuple<string, string>(GsLcValveFilterBasket,"罐式（篮式）型过滤器"),
            new Tuple<string, string>(GsLcValveFlangeCover,"法兰盖"),
            new Tuple<string, string>(GsLcValveRestrictOrificeSingle,"单板限流孔板"),
            new Tuple<string, string>(GsLcValveGlass,"视镜"),
            new Tuple<string, string>(GsLcValveBlindBoard8Off,"8字盲板（正常关闭）"),
            new Tuple<string, string>(GsLcValveBlindBoard8On,"8字盲板（正常开启）"),
            new Tuple<string, string>(GsLcValveBlindBoardOff,"圆形盲板（正常关闭）"),
            new Tuple<string, string>(GsLcValveBlindBoardOn,"圆形盲板（正常开启）"),
            new Tuple<string, string>(GsLcValvePipeClassChange,"变管道等级"),
            new Tuple<string, string>(GsLcValveReducer,"同心异径管"),
        };


        /// <summary>
        /// 管道箭头
        /// </summary>
        public const string GsLcPipeElementArrow = "GsLcPipeElementArrow";
        /// <summary>
        /// 保温符号
        /// </summary>
        public const string GsLcPipeElementInsulation = "GsLcPipeElementInsulation";
        /// <summary>
        /// 公用工程代号
        /// </summary>
        public const string GsLcPipeElementPublicCode = "GsLcPipeElementPublicCode";
        /// <summary>
        /// 快接头
        /// </summary>
        public const string GsLcPipeElementQuickConnector = "GsLcPipeElementQuickConnector";
        /// <summary>
        /// 断线符号
        /// </summary>
        public const string GsLcPipeElementSection = "GsLcPipeElementSection";
        /// <summary>
        /// 对外放空管
        /// </summary>
        public const string GsLcPipeElementVent = "GsLcPipeElementVent";

        /// <summary>
        /// Item1 块名,Item2 块中文名
        /// </summary>
        public static List<Tuple<string, string>> GsLcPipeElementTuples = new List<Tuple<string, string>>
        {
            new Tuple<string, string>(GsLcPipeElementArrow,"管道箭头"),
            new Tuple<string, string>(GsLcPipeElementInsulation,"保温符号"),
            new Tuple<string, string>(GsLcPipeElementPublicCode,"公用工程代号"),
            new Tuple<string, string>(GsLcPipeElementQuickConnector,"快接头"),
            new Tuple<string, string>(GsLcPipeElementSection,"断线符号"),
            new Tuple<string, string>(GsLcPipeElementVent,"对外放空管"),
        };

        ///<summary>
        ///设备大类
        ///</summary>summary>
        public const string Reactor = "Reactor";
        public const string Tank = "Tank";
        public const string Heater = "Heater";
        public const string Pump = "Pump";
        public const string Centrifuge = "Centrifuge";
        public const string Vacuum = "Vacuum";
        public const string CustomEquip = "CustomEquip";

        ///<summary>
        ///设备
        ///</summary>summary>
        public static List<string> GsLcEquipmentClassList = new List<string>
        {
            Reactor,
            Tank,
            Heater,
            Pump,
            Centrifuge,
            CustomEquip,
            Vacuum,
        };

        ///<summary>
        ///设备位号
        ///</summary>summary>
        public const string GsLcEquipTag = "EquipTag";


        ///<summary>
        ///设备一览表封面
        ///</summary>summary>
        public const string ZJEDGsLcEquipTableCover = "设备一览表封面_LZ_2";

        ///<summary>
        ///设备一览表
        ///</summary>summary>
        public const string ZJEDGsLcEquipTable = "设备一览表_LZ_2";

        ///<summary>
        ///管道一览表封面
        ///</summary>summary>
        public const string ZJEDGsLcPipeTableCover = "管道特性一览表封面_LZ_2";

        ///<summary>
        ///管道一览表
        ///</summary>summary>
        public const string ZJEDGsLcPipeTable = "管道特性一览表_LZ_2";

        ///<summary>
        ///管道
        ///</summary>summary>
        public const string PipeArrowLeft = "PipeArrowLeft";
        public const string PipeArrowRight = "PipeArrowRight";
        public const string PipeArrowUp = "PipeArrowUp";
        public const string PipeArrowDown = "PipeArrowDown";
        public static List<string> GsLcPipeClassList = new List<string>
        {
            PipeArrowLeft,
            PipeArrowRight,
            PipeArrowUp,
            PipeArrowDown,
        };



        public const string JoinDrawArrowFrom = "JoinDrawArrowFrom";
        public const string JoinDrawArrowTo = "JoinDrawArrowTo";
        public const string GsLcPipeElementJoinDraw = "GsLcPipeElementJoinDraw";

        ///<summary>
        ///外管
        ///</summary>summary>
        public static List<string> GsLcOuterPipeClassList = new List<string>
        {
            "OuterPipeLeft",
            "OuterPipeRight",
            "OuterPipeDoubleArrow",
        };

        ///<summary>
        ///设备和管道的合集
        ///</summary>summary>
        public static List<string> GsLcEquipmentPipeClassList = new List<string>(GsLcEquipmentClassList.Concat(GsLcPipeClassList));

        ///<summary>
        ///仪表大类
        ///</summary>summary>
        public static List<string> GsLcInstrumentClassList = new List<string>
        {
            GsLcInstrumentL,
            GsLcInstrumentP,
            GsLcInstrumentSIS,
            GsLcValveOnOff,
            GsLcValveControl,
            GsLcValveAutoBottom,
            GsLcValveControlSelfOperate,
            GsLcValveControlDiaphragm,
            GsLcValveControlTee,
            GsLcValveOnOffTee,
            GsLcValveOnOffDiaphragm,
            GsLcValveOnOffTeeDiaphragm,
            GsLcValveOnOffFlapper,
            GsLcValveOnOffButterfly,
        };

        ///<summary>
        ///设备、管道和仪表的合集
        ///</summary>summary>
        public static List<string> GsLcEquipmentPipeInstrumentClassList = new List<string>(GsLcEquipmentPipeClassList.Concat(GsLcInstrumentClassList));

        ///<summary>
        ///设备、管道、仪表、阀门的合集
        ///</summary>summary>
        public static List<string> GsLcEquipmentPipeInstrumentValveClassList = new List<string>(GsLcEquipmentPipeInstrumentClassList.Concat(GsLcValveClassList));


    }
}
