using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using dataflow_cs.Core.Interfaces;
using dataflow_cs.Core.Services;
using dataflow_cs.Utils.Helpers;
using System.Collections.Generic;
using dataflow_cs.Business.Commands.GsPg;
using dataflow_cs.Business.Commands.Common;
using dataflow_cs.Business.Commands.GsLc;

[assembly: CommandClass(typeof(dataflow_cs.GsLcCommandManager))]

namespace dataflow_cs
{
    /// <summary>
    /// 推荐的命令管理器实现 - 分类管理 + 轻量配置
    /// 注册和CommandMethod定义按类别紧密组织，避免遗漏
    /// </summary>
    public class GsLcCommandManager
    {
        private static Dictionary<string, ICommandHandler> _commandHandlers = new Dictionary<string, ICommandHandler>();
        private static CategoryCommandManager _categoryManager;
        
        /// <summary>
        /// 静态构造函数，注册所有命令处理器
        /// </summary>
        static GsLcCommandManager()
        {
            try
            {
                _categoryManager = new CategoryCommandManager();
                
                // 按类别注册命令 - 每个方法内包含注册和CommandMethod定义
                RegisterCommonCommands();
                RegisterProcessPipeCommands();  
                RegisterProcessFlowCommands();
                RegisterInstrumentCommands();
                RegisterValveCommands();
                RegisterPipeAndLineCommands();
                RegisterEquipTagCommands();
                RegisterEquipTableCommands();
                RegisterPipeTableCommands();
                
                // 统计信息
                LogCommandStatistics();
                
                LoggingService.Instance.LogInfo($"命令注册完成，共注册 {_commandHandlers.Count} 个命令");
            }
            catch (System.Exception ex)
            {
                LoggingService.Instance.LogException(ex, "注册命令处理器时发生错误");
            }
        }
        
        #region 通用命令 - 注册 + CommandMethod定义
        
        /// <summary>
        /// 注册通用命令
        /// </summary>
        private static void RegisterCommonCommands()
        {
            var commands = new ICommandHandler[]
            {
                new LocateByHandleCommand(),
                new CommonModifyBlockBasePointCommand(),
                new CommonModifyBlockTextHeightCommand(),
                new AddCustomMenuCommand(),
                new TestTemplateWindowCommand(),
                new TestCommand(),
                new TestErrorHandlingCommand()
            };
            
            RegisterCategoryCommands("通用命令", commands);
        }
        
        // 通用命令的CommandMethod定义
        [CommandMethod("CsTest")]
        public void CsTest() => ExecuteCommand("CsTest");
        
        [CommandMethod("DLLocateByHandle")]
        public void DLLocateByHandle() => ExecuteCommand("DLLocateByHandle");
        
        [CommandMethod("DLAddCustomMenu")]
        public void DLAddCustomMenu() => ExecuteCommand("DLAddCustomMenu");
        
        [CommandMethod("DLTestTemplateWindow")]
        public void DLTestTemplateWindow() => ExecuteCommand("DLTestTemplateWindow");

        [CommandMethod("DLCommandModifyBlockBasePoint")]
        public void DLCommandModifyBlockBasePoint() => ExecuteCommand("DLCommandModifyBlockBasePoint");
        
        [CommandMethod("DLCommandModifyBlockTextHeight")]
        public void DLCommandModifyBlockTextHeight() => ExecuteCommand("CommonModifyBlockTextHeightCommand");
        
        #endregion
        
        #region 工艺二维配管命令 - 注册 + CommandMethod定义
        
        /// <summary>
        /// 注册工艺二维配管命令
        /// </summary>
        private static void RegisterProcessPipeCommands()
        {
            var commands = new ICommandHandler[]
            {
                new GsPgBatchSyncPipeDataCommand()
            };
            
            RegisterCategoryCommands("工艺二维配管", commands);
        }
        
        // 工艺二维配管命令的CommandMethod定义
        [CommandMethod("DPS")]
        public void DPS() => ExecuteCommand("DPS");
        
        #endregion
        
        #region 工艺流程图命令 - 注册 + CommandMethod定义
        
        /// <summary>
        /// 注册工艺流程图命令
        /// </summary>
        private static void RegisterProcessFlowCommands()
        {
            var commands = new ICommandHandler[]
            {
                new GsAddMenuCommand(),
                new GsLcSysDataFromClientCommand(),
                new GsLcInsertAllElementBlockCommand(),
                new GsLcBrushInstrumentLocationCommand(),
                new GsLcBrushPipeFromToCommand(),
                new GsLcBrushPublicPipeFromToCommand(),
                new GsLcBrushOuterPipeNumCommand()
            };
            
            RegisterCategoryCommands("工艺流程图", commands);
        }
        
        // 工艺流程图命令的CommandMethod定义
        [CommandMethod("DLGsLcSysDataFromClient")]
        public void DLGsLcSysDataFromClient() => ExecuteCommand("DLGsLcSysDataFromClient");
        
        [CommandMethod("DLGsAddMenu")]
        public void DLGsAddMenu() => ExecuteCommand("DLGsAddMenu");
        
        [CommandMethod("DLGsLcInsertAllElementBlock")]
        public void DLGsLcInsertAllElementBlock() => ExecuteCommand("DLGsLcInsertAllElementBlock");
        
        [CommandMethod("DLGsLcBrushInstrumentLocation")]
        public void DLGsLcBrushInstrumentLocation() => ExecuteCommand("DLGsLcBrushInstrumentLocation");
        
        [CommandMethod("DLGsLcBrushPipeFromTo")]
        public void DLGsLcBrushPipeFromTo() => ExecuteCommand("DLGsLcBrushPipeFromTo");
        
        [CommandMethod("DLGsLcBrushPublicPipeFromTo")]
        public void DLGsLcBrushPublicPipeFromTo() => ExecuteCommand("DLGsLcBrushPublicPipeFromTo");
        
        [CommandMethod("DLGsLcBrushOuterPipeNum")]
        public void DLGsLcBrushOuterPipeNum() => ExecuteCommand("DLGsLcBrushOuterPipeNum");
        
        #endregion
        
        #region 仪表类命令 - 注册 + CommandMethod定义
        
        /// <summary>
        /// 注册仪表类命令
        /// </summary>
        private static void RegisterInstrumentCommands()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertInstrumentLBlockCommand(),
                new GsLcInsertInstrumentPBlockCommand(),
                new GsLcInsertInstrumentSISBlockCommand(),
                new GsLcInsertInstrumentElementinterLockLogicBlockCommand(),
                new GsLcInsertInstrumentElementinterLockLogicSISBlockCommand()
            };
            
            RegisterCategoryCommands("仪表类命令", commands);
        }
        
        // 仪表类命令的CommandMethod定义
        [CommandMethod("DLGsLcInsertInstrumentPBlock")]
        public void DLGsLcInsertInstrumentPBlock() => ExecuteCommand("DLGsLcInsertInstrumentPBlock");
        
        [CommandMethod("DLGsLcInsertInstrumentLBlock")]
        public void DLGsLcInsertInstrumentLBlock() => ExecuteCommand("DLGsLcInsertInstrumentLBlock");
        
        [CommandMethod("DLGsLcInsertInstrumentSISBlock")]
        public void DLGsLcInsertInstrumentSISBlock() => ExecuteCommand("DLGsLcInsertInstrumentSISBlock");
        
        [CommandMethod("DLGsLcInsertInstrumentElementinterLockLogicBlock")]
        public void DLGsLcInsertInstrumentElementinterLockLogicBlock() => ExecuteCommand("DLGsLcInsertInstrumentElementinterLockLogicBlock");
        
        [CommandMethod("DLGsLcInsertInstrumentElementinterLockLogicSISBlock")]
        public void DLGsLcInsertInstrumentElementinterLockLogicSISBlock() => ExecuteCommand("DLGsLcInsertInstrumentElementinterLockLogicSISBlock");
        
        #endregion
        
        #region 管道和线路命令 - 注册 + CommandMethod定义
        
        /// <summary>
        /// 注册管道和线路命令
        /// </summary>
        private static void RegisterPipeAndLineCommands()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertPipeNumBlockCommand(),
                new GsLcGeneratePipeLineCommand(),
                new GsLcGeneratePublicPipeLineCommand(),
                new GsLcGenerateInstrumentLineCommand()
            };
            
            RegisterCategoryCommands("管道和线路", commands);
        }
        
        // 管道和线路命令的CommandMethod定义
        [CommandMethod("DLGsLcInsertPipeNumBlock")]
        public void DLGsLcInsertPipeNumBlock() => ExecuteCommand("DLGsLcInsertPipeNumBlock");
        
        [CommandMethod("DLGsLcGeneratePipeLine")]
        public void DLGsLcGeneratePipeLine() => ExecuteCommand("DLGsLcGeneratePipeLine");
        
        [CommandMethod("DLGsLcGeneratePublicPipeLine")]
        public void DLGsLcGeneratePublicPipeLine() => ExecuteCommand("DLGsLcGeneratePublicPipeLine");
        
        [CommandMethod("DLGsLcGenerateInstrumentLine")]
        public void DLGsLcGenerateInstrumentLine() => ExecuteCommand("DLGsLcGenerateInstrumentLine");
        
        #endregion
        
        #region 阀门类命令 - 注册 + CommandMethod定义
        
        /// <summary>
        /// 注册阀门类命令 - 按子类别组织
        /// </summary>
        private static void RegisterValveCommands()
        {
            // 基础阀门
            RegisterBasicValves();
            // 安全和特殊阀门
            RegisterSafetyValves();
            // 管道附件
            RegisterPipeAccessories();
            // 盲板系列
            RegisterBlindBoards();
            // 控制阀门
            RegisterControlValves();
            // 其他阀门
            RegisterOtherValves();
        }
        
        // 基础阀门 - 注册
        private static void RegisterBasicValves()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertValveBallTeeBlockCommand(),
                new GsLcInsertValveGlobeBlockCommand(),
                new GsLcInsertValvePressureReduceBlockCommand(),
                new GsLcInsertValveCheckBlockCommand(),
                new GsLcInsertValveCheckSwingBlockCommand(),
                new GsLcInsertValveCockBlockCommand(),
                new GsLcInsertValvePlungerBlockCommand(),
                new GsLcInsertValveNeedleBlockCommand(),
                new GsLcInsertValveGateBlockCommand(),
                new GsLcInsertValveFlapperBlockCommand(),
                new GsLcInsertValveDiaphragmBlockCommand(),
                new GsLcInsertValveButterflyBlockCommand()
            };
            RegisterCategoryCommands("阀门-基础类型", commands);
        }
        
        // 基础阀门 - CommandMethod定义
        [CommandMethod("DLGsLcInsertValveBallTeeBlock")]
        public void DLGsLcInsertValveBallTeeBlock() => ExecuteCommand("DLGsLcInsertValveBallTeeBlock");
        
        [CommandMethod("DLGsLcInsertValveGlobeBlock")]
        public void DLGsLcInsertValveGlobeBlock() => ExecuteCommand("DLGsLcInsertValveGlobeBlock");
        
        [CommandMethod("DLGsLcInsertValvePressureReduceBlock")]
        public void DLGsLcInsertValvePressureReduceBlock() => ExecuteCommand("DLGsLcInsertValvePressureReduceBlock");
        
        [CommandMethod("DLGsLcInsertValveCheckBlock")]
        public void DLGsLcInsertValveCheckBlock() => ExecuteCommand("DLGsLcInsertValveCheckBlock");
        
        [CommandMethod("DLGsLcInsertValveCheckSwingBlock")]
        public void DLGsLcInsertValveCheckSwingBlock() => ExecuteCommand("DLGsLcInsertValveCheckSwingBlock");
        
        [CommandMethod("DLGsLcInsertValveCockBlock")]
        public void DLGsLcInsertValveCockBlock() => ExecuteCommand("DLGsLcInsertValveCockBlock");
        
        [CommandMethod("DLGsLcInsertValvePlungerBlock")]
        public void DLGsLcInsertValvePlungerBlock() => ExecuteCommand("DLGsLcInsertValvePlungerBlock");
        
        [CommandMethod("DLGsLcInsertValveNeedleBlock")]
        public void DLGsLcInsertValveNeedleBlock() => ExecuteCommand("DLGsLcInsertValveNeedleBlock");
        
        [CommandMethod("DLGsLcInsertValveGateBlock")]
        public void DLGsLcInsertValveGateBlock() => ExecuteCommand("DLGsLcInsertValveGateBlock");
        
        [CommandMethod("DLGsLcInsertValveFlapperBlock")]
        public void DLGsLcInsertValveFlapperBlock() => ExecuteCommand("DLGsLcInsertValveFlapperBlock");
        
        [CommandMethod("DLGsLcInsertValveDiaphragmBlock")]
        public void DLGsLcInsertValveDiaphragmBlock() => ExecuteCommand("DLGsLcInsertValveDiaphragmBlock");
        
        [CommandMethod("DLGsLcInsertValveButterflyBlock")]
        public void DLGsLcInsertValveButterflyBlock() => ExecuteCommand("DLGsLcInsertValveButterflyBlock");
        
        // 安全特殊阀门 - 注册
        private static void RegisterSafetyValves()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertValveSafetyBlockCommand(),
                new GsLcInsertValveBlastBlockCommand(),
                new GsLcInsertValveTrapBlockCommand(),
                new GsLcInsertValveBreathBlockCommand(),
                new GsLcInsertValveBreathFlameArrestBlockCommand(),
                new GsLcInsertValveFlameArrestBlockCommand()
            };
            RegisterCategoryCommands("阀门-安全特殊", commands);
        }
        
        // 安全特殊阀门 - CommandMethod定义
        [CommandMethod("DLGsLcInsertValveSafetyBlock")]
        public void DLGsLcInsertValveSafetyBlock() => ExecuteCommand("DLGsLcInsertValveSafetyBlock");
        
        [CommandMethod("DLGsLcInsertValveBlastBlock")]
        public void DLGsLcInsertValveBlastBlock() => ExecuteCommand("DLGsLcInsertValveBlastBlock");
        
        [CommandMethod("DLGsLcInsertValveTrapBlock")]
        public void DLGsLcInsertValveTrapBlock() => ExecuteCommand("DLGsLcInsertValveTrapBlock");
        
        [CommandMethod("DLGsLcInsertValveBreathBlock")]
        public void DLGsLcInsertValveBreathBlock() => ExecuteCommand("DLGsLcInsertValveBreathBlock");
        
        [CommandMethod("DLGsLcInsertValveBreathFlameArrestBlock")]
        public void DLGsLcInsertValveBreathFlameArrestBlock() => ExecuteCommand("DLGsLcInsertValveBreathFlameArrestBlock");
        
        [CommandMethod("DLGsLcInsertValveFlameArrestBlock")]
        public void DLGsLcInsertValveFlameArrestBlock() => ExecuteCommand("DLGsLcInsertValveFlameArrestBlock");
        
        // 管道附件 - 注册
        private static void RegisterPipeAccessories()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertValveMetalHoseBlockCommand(),
                new GsLcInsertValveFilterYBlockCommand(),
                new GsLcInsertValveFilterTBlockCommand(),
                new GsLcInsertValveFilterConeBlockCommand(),
                new GsLcInsertValveFilterBasketBlockCommand(),
                new GsLcInsertValveFlangeCoverBlockCommand(),
                new GsLcInsertValveRestrictOrificeSingleBlockCommand(),
                new GsLcInsertValveGlassBlockCommand()
            };
            RegisterCategoryCommands("阀门-管道附件", commands);
        }
        
        // 管道附件 - CommandMethod定义
        [CommandMethod("DLGsLcInsertValveMetalHoseBlock")]
        public void DLGsLcInsertValveMetalHoseBlock() => ExecuteCommand("DLGsLcInsertValveMetalHoseBlock");
        
        [CommandMethod("DLGsLcInsertValveFilterYBlock")]
        public void DLGsLcInsertValveFilterYBlock() => ExecuteCommand("DLGsLcInsertValveFilterYBlock");
        
        [CommandMethod("DLGsLcInsertValveFilterTBlock")]
        public void DLGsLcInsertValveFilterTBlock() => ExecuteCommand("DLGsLcInsertValveFilterTBlock");
        
        [CommandMethod("DLGsLcInsertValveFilterConeBlock")]
        public void DLGsLcInsertValveFilterConeBlock() => ExecuteCommand("DLGsLcInsertValveFilterConeBlock");
        
        [CommandMethod("DLGsLcInsertValveFilterBasketBlock")]
        public void DLGsLcInsertValveFilterBasketBlock() => ExecuteCommand("DLGsLcInsertValveFilterBasketBlock");
        
        [CommandMethod("DLGsLcInsertValveFlangeCoverBlock")]
        public void DLGsLcInsertValveFlangeCoverBlock() => ExecuteCommand("DLGsLcInsertValveFlangeCoverBlock");
        
        [CommandMethod("DLGsLcInsertValveRestrictOrificeSingleBlock")]
        public void DLGsLcInsertValveRestrictOrificeSingleBlock() => ExecuteCommand("DLGsLcInsertValveRestrictOrificeSingleBlock");
        
        [CommandMethod("DLGsLcInsertValveGlassBlock")]
        public void DLGsLcInsertValveGlassBlock() => ExecuteCommand("DLGsLcInsertValveGlassBlock");
        
        // 盲板系列 - 注册
        private static void RegisterBlindBoards()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertValveBlindBoard8OffBlockCommand(),
                new GsLcInsertValveBlindBoard8OnBlockCommand(),
                new GsLcInsertValveBlindBoardOffBlockCommand(),
                new GsLcInsertValveBlindBoardOnBlockCommand()
            };
            RegisterCategoryCommands("阀门-盲板系列", commands);
        }
        
        // 盲板系列 - CommandMethod定义
        [CommandMethod("DLGsLcInsertValveBlindBoard8OffBlock")]
        public void DLGsLcInsertValveBlindBoard8OffBlock() => ExecuteCommand("DLGsLcInsertValveBlindBoard8OffBlock");
        
        [CommandMethod("DLGsLcInsertValveBlindBoard8OnBlock")]
        public void DLGsLcInsertValveBlindBoard8OnBlock() => ExecuteCommand("DLGsLcInsertValveBlindBoard8OnBlock");
        
        [CommandMethod("DLGsLcInsertValveBlindBoardOffBlock")]
        public void DLGsLcInsertValveBlindBoardOffBlock() => ExecuteCommand("DLGsLcInsertValveBlindBoardOffBlock");
        
        [CommandMethod("DLGsLcInsertValveBlindBoardOnBlock")]
        public void DLGsLcInsertValveBlindBoardOnBlock() => ExecuteCommand("DLGsLcInsertValveBlindBoardOnBlock");
        
        // 控制阀门 - 注册
        private static void RegisterControlValves()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertValveControlBlockCommand(),
                new GsLcInsertValveControlSelfOperateBlockCommand(),
                new GsLcInsertValveControlTeeBlockCommand(),
                new GsLcInsertValveControlDiaphragmBlockCommand(),
                new GsLcInsertValveOnOffBlockCommand(),
                new GsLcInsertValveOnOffFlapperBlockCommand(),
                new GsLcInsertValveOnOffDiaphragmBlockCommand(),
                new GsLcInsertValveOnOffButterflyBlockCommand(),
                new GsLcInsertValveOnOffTeeBlockCommand(),
                new GsLcInsertValveOnOffTeeDiaphragmBlockCommand()
            };
            RegisterCategoryCommands("阀门-控制类型", commands);
        }
        
        // 控制阀门 - CommandMethod定义
        [CommandMethod("DLGsLcInsertValveControlBlock")]
        public void DLGsLcInsertValveControlBlock() => ExecuteCommand("DLGsLcInsertValveControlBlock");
        
        [CommandMethod("DLGsLcInsertValveControlSelfOperateBlock")]
        public void DLGsLcInsertValveControlSelfOperateBlock() => ExecuteCommand("DLGsLcInsertValveControlSelfOperateBlock");
        
        [CommandMethod("DLGsLcInsertValveControlTeeBlock")]
        public void DLGsLcInsertValveControlTeeBlock() => ExecuteCommand("DLGsLcInsertValveControlTeeBlock");
        
        [CommandMethod("DLGsLcInsertValveControlDiaphragmBlock")]
        public void DLGsLcInsertValveControlDiaphragmBlock() => ExecuteCommand("DLGsLcInsertValveControlDiaphragmBlock");
        
        [CommandMethod("DLGsLcInsertValveOnOffBlock")]
        public void DLGsLcInsertValveOnOffBlock() => ExecuteCommand("DLGsLcInsertValveOnOffBlock");
        
        [CommandMethod("DLGsLcInsertValveOnOffFlapperBlock")]
        public void DLGsLcInsertValveOnOffFlapperBlock() => ExecuteCommand("DLGsLcInsertValveOnOffFlapperBlock");
        
        [CommandMethod("DLGsLcInsertValveOnOffDiaphragmBlock")]
        public void DLGsLcInsertValveOnOffDiaphragmBlock() => ExecuteCommand("DLGsLcInsertValveOnOffDiaphragmBlock");
        
        [CommandMethod("DLGsLcInsertValveOnOffButterflyBlock")]
        public void DLGsLcInsertValveOnOffButterflyBlock() => ExecuteCommand("DLGsLcInsertValveOnOffButterflyBlock");
        
        [CommandMethod("DLGsLcInsertValveOnOffTeeBlock")]
        public void DLGsLcInsertValveOnOffTeeBlock() => ExecuteCommand("DLGsLcInsertValveOnOffTeeBlock");
        
        [CommandMethod("DLGsLcInsertValveOnOffTeeDiaphragmBlock")]
        public void DLGsLcInsertValveOnOffTeeDiaphragmBlock() => ExecuteCommand("DLGsLcInsertValveOnOffTeeDiaphragmBlock");
        
        // 其他阀门 - 注册
        private static void RegisterOtherValves()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertValvePipeClassChangeBlockCommand(),
                new GsLcInsertValveReducerBlockCommand(),
                new GsLcInsertValveFlexibleHoseBlockCommand(),
                new GsLcInsertValveGlobeRippleBlockCommand(),
                new GsLcInsertValveAutoBottomBlockCommand()
            };
            RegisterCategoryCommands("阀门-其他类型", commands);
        }
        
        // 其他阀门 - CommandMethod定义
        [CommandMethod("DLGsLcInsertValvePipeClassChangeBlock")]
        public void DLGsLcInsertValvePipeClassChangeBlock() => ExecuteCommand("DLGsLcInsertValvePipeClassChangeBlock");
        
        [CommandMethod("DLGsLcInsertValveReducerBlock")]
        public void DLGsLcInsertValveReducerBlock() => ExecuteCommand("DLGsLcInsertValveReducerBlock");
        
        [CommandMethod("DLGsLcInsertValveFlexibleHoseBlock")]
        public void DLGsLcInsertValveFlexibleHoseBlock() => ExecuteCommand("DLGsLcInsertValveFlexibleHoseBlock");
        
        [CommandMethod("DLGsLcInsertValveGlobeRippleBlock")]
        public void DLGsLcInsertValveGlobeRippleBlock() => ExecuteCommand("DLGsLcInsertValveGlobeRippleBlock");
        
        [CommandMethod("DLGsLcInsertValveAutoBottomBlock")]
        public void DLGsLcInsertValveAutoBottomBlock() => ExecuteCommand("DLGsLcInsertValveAutoBottomBlock");
        
        #endregion

        #region 设备位号命令 - 注册 + CommandMethod定义
        
        /// <summary>
        /// 注册设备位号命令
        /// </summary>
        private static void RegisterEquipTagCommands()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertEquipTagReactorCommand(),
                new GsLcInsertEquipTagTankCommand(),
                new GsLcInsertEquipTagHeaterCommand(),
                new GsLcInsertEquipTagPumpCommand(),
                new GsLcInsertEquipTagCentrifugeCommand(),
                new GsLcInsertEquipTagVacuumCommand(),
                new GsLcInsertEquipTagCustomEquipCommand(),
                new GsLcInsertAllBottomEquipTagCommand(),
                new GsLcInsertBottomEquipTagCommand(),
            };
            
            RegisterCategoryCommands("设备位号", commands);
        }
        
        // 管道和线路命令的CommandMethod定义
        [CommandMethod("DLGsLcInsertEquipTagReactor")]
        public void DLGsLcInsertEquipTagReactor() => ExecuteCommand("DLGsLcInsertEquipTagReactor");

        [CommandMethod("DLGsLcInsertEquipTagTank")]
        public void DLGsLcInsertEquipTagTank() => ExecuteCommand("DLGsLcInsertEquipTagTank");

        [CommandMethod("DLGsLcInsertEquipTagHeater")]
        public void DLGsLcInsertEquipTagHeater() => ExecuteCommand("DLGsLcInsertEquipTagHeater");

        [CommandMethod("DLGsLcInsertEquipTagPump")]
        public void DLGsLcInsertEquipTagPump() => ExecuteCommand("DLGsLcInsertEquipTagPump");

        [CommandMethod("DLGsLcInsertEquipTagCentrifuge")]
        public void DLGsLcInsertEquipTagCentrifuge() => ExecuteCommand("DLGsLcInsertEquipTagCentrifuge");

        [CommandMethod("DLGsLcInsertEquipTagVacuum")]
        public void DLGsLcInsertEquipTagVacuum() => ExecuteCommand("DLGsLcInsertEquipTagVacuum");

        [CommandMethod("DLGsLcInsertEquipTagCustomEquip")]
        public void DLGsLcInsertEquipTagCustomEquip() => ExecuteCommand("DLGsLcInsertEquipTagCustomEquip");

        [CommandMethod("DLGsLcInsertAllBottomEquipTag")]
        public void DLGsLcInsertAllBottomEquipTag() => ExecuteCommand("DLGsLcInsertAllBottomEquipTag");

        [CommandMethod("DLGsLcInsertBottomEquipTag")]
        public void DLGsLcInsertBottomEquipTag() => ExecuteCommand("DLGsLcInsertBottomEquipTag");
        
        #endregion

        #region 设备表格命令 - 注册 + CommandMethod定义
        
        /// <summary>
        /// 注册设备表格命令
        /// </summary>
        private static void RegisterEquipTableCommands()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertEquipTableCommand(),
                new GsLcUpdateEquipTableCommand()
            };
            
            RegisterCategoryCommands("设备表格", commands);
        }
        
        // 设备表格命令的CommandMethod定义
        [CommandMethod("DLGsLcInsertEquipTable")]
        public void DLGsLcInsertEquipTable() => ExecuteCommand("DLGsLcInsertEquipTable");

        [CommandMethod("DLGsLcUpdateEquipTable")]
        public void DLGsLcUpdateEquipTable() => ExecuteCommand("DLGsLcUpdateEquipTable");
        
        #endregion

        #region 管道表格命令 - 注册 + CommandMethod定义
        
        /// <summary>
        /// 注册管道表格命令
        /// </summary>
        private static void RegisterPipeTableCommands()
        {
            var commands = new ICommandHandler[]
            {
                new GsLcInsertPipeTableCommand(),
                new GsLcUpdatePipeTableCommand()
            };
            
            RegisterCategoryCommands("管道表格", commands);
        }
        
        // 管道表格命令的CommandMethod定义
        [CommandMethod("DLGsLcInsertPipeTable")]
        public void DLGsLcInsertPipeTable() => ExecuteCommand("DLGsLcInsertPipeTable");

        [CommandMethod("DLGsLcUpdatePipeTable")]
        public void DLGsLcUpdatePipeTable() => ExecuteCommand("DLGsLcUpdatePipeTable");
        
        #endregion
        
        #region 核心辅助方法
        
        /// <summary>
        /// 注册一个类别的命令
        /// </summary>
        private static void RegisterCategoryCommands(string category, ICommandHandler[] handlers)
        {
            foreach (var handler in handlers)
            {
                RegisterCommandHandler(handler);
                _categoryManager.RegisterCommand(category, handler);
            }
            
            LoggingService.Instance.LogInfo($"[{category}] 注册了 {handlers.Length} 个命令");
        }
        
        /// <summary>
        /// 注册命令处理器
        /// </summary>
        private static void RegisterCommandHandler(ICommandHandler handler)
        {
            if (handler != null && !string.IsNullOrEmpty(handler.CommandName))
            {
                _commandHandlers[handler.CommandName] = handler;
            }
        }
        
        /// <summary>
        /// 记录命令统计信息
        /// </summary>
        private static void LogCommandStatistics()
        {
            var statistics = _categoryManager.GetCommandStatistics();
            LoggingService.Instance.LogInfo("=== 命令注册统计 ===");
            
            foreach (var stat in statistics)
            {
                LoggingService.Instance.LogInfo($"  {stat.Key}: {stat.Value} 个命令");
            }
            
            LoggingService.Instance.LogInfo($"  总计: {_categoryManager.GetTotalCommandCount()} 个命令");
            LoggingService.Instance.LogInfo("==================");
        }
        
        /// <summary>
        /// 获取命令处理器
        /// </summary>
        private static ICommandHandler GetCommandHandler(string commandName)
        {
            if (_commandHandlers.ContainsKey(commandName))
            {
                return _commandHandlers[commandName];
            }
            return null;
        }
        
        /// <summary>
        /// 执行命令
        /// </summary>
        private static void ExecuteCommand(string commandName)
        {
            try
            {
                ICommandHandler handler = GetCommandHandler(commandName);
                if (handler == null)
                {
                    ErrorHandler.HandleError($"未找到命令 {commandName} 的处理器");
                    return;
                }
                
                Document doc = ActiveDocumentService.GetActiveDocument();
                if (doc == null)
                {
                    ErrorHandler.HandleError("无法获取活动文档");
                    return;
                }
                
                using (doc.LockDocument())
                {
                    handler.Execute(doc.Editor, doc.Database);
                }
            }
            catch (System.Exception ex)
            {
                ErrorHandler.HandleException(ex, $"执行命令 {commandName} 时发生错误");
            }
        }
        
        /// <summary>
        /// 显示命令统计信息
        /// </summary>
        [CommandMethod("DLShowStats")]
        public void DLShowStats()
        {
            try
            {
                Document doc = ActiveDocumentService.GetActiveDocument();
                if (doc == null) return;
                
                var editor = doc.Editor;
                var statistics = _categoryManager.GetCommandStatistics();
                
                editor.WriteMessage("\n=== 命令统计信息 ===");
                editor.WriteMessage($"\n总命令数量: {_categoryManager.GetTotalCommandCount()}");
                editor.WriteMessage("\n按类别统计:");
                
                foreach (var stat in statistics)
                {
                    editor.WriteMessage($"\n  {stat.Key}: {stat.Value} 个");
                }
                
                editor.WriteMessage("\n==================");
            }
            catch (System.Exception ex)
            {
                ErrorHandler.HandleException(ex, "显示命令统计信息时发生错误");
            }
        }
        
        #endregion
    }
} 