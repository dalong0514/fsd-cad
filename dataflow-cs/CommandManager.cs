using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using dataflow_cs.Core.Interfaces;
using dataflow_cs.Core.Services;
using dataflow_cs.Utils.Helpers;
using System.Collections.Generic;
using dataflow_cs.Business.Commands.GsPg;
using dataflow_cs.Business.Commands.Common;
using dataflow_cs.Business.Commands.GsLc;

[assembly: CommandClass(typeof(dataflow_cs.CommandManager))]

namespace dataflow_cs
{
    /// <summary>
    /// 推荐的命令管理器实现 - 分类管理 + 轻量配置
    /// </summary>
    public class CommandManager
    {
        private static Dictionary<string, ICommandHandler> _commandHandlers = new Dictionary<string, ICommandHandler>();
        private static CategoryCommandManager _categoryManager;
        
        /// <summary>
        /// 静态构造函数，注册所有命令处理器
        /// </summary>
        static CommandManager()
        {
            try
            {
                _categoryManager = new CategoryCommandManager();
                
                // 按类别注册命令 - 这是核心改进点
                RegisterCommonCommands();
                RegisterProcessPipeCommands();  
                RegisterProcessFlowCommands();
                RegisterInstrumentCommands();
                RegisterValveCommands();
                RegisterPipeAndLineCommands();
                
                // 统计信息
                LogCommandStatistics();
                
                LoggingService.Instance.LogInfo($"命令注册完成，共注册 {_commandHandlers.Count} 个命令");
            }
            catch (System.Exception ex)
            {
                LoggingService.Instance.LogException(ex, "注册命令处理器时发生错误");
            }
        }
        
        #region 分类注册方法 - 核心改进
        
        /// <summary>
        /// 注册通用命令
        /// </summary>
        private static void RegisterCommonCommands()
        {
            var commands = new ICommandHandler[]
            {
                new LocateByHandleCommand(),
                new AddCustomMenuCommand(),
                new TestTemplateWindowCommand(),
                new TestCommand()
            };
            
            RegisterCategoryCommands("通用命令", commands);
        }
        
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
        
        /// <summary>
        /// 注册阀门类命令 - 这里是重点优化区域
        /// </summary>
        private static void RegisterValveCommands()
        {
            // 基础阀门
            var basicValves = new ICommandHandler[]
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
            
            // 安全和特殊阀门
            var safetyValves = new ICommandHandler[]
            {
                new GsLcInsertValveSafetyBlockCommand(),
                new GsLcInsertValveBlastBlockCommand(),
                new GsLcInsertValveTrapBlockCommand(),
                new GsLcInsertValveBreathBlockCommand(),
                new GsLcInsertValveBreathFlameArrestBlockCommand(),
                new GsLcInsertValveFlameArrestBlockCommand()
            };
            
            // 管道附件
            var pipeAccessories = new ICommandHandler[]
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
            
            // 盲板系列
            var blindBoards = new ICommandHandler[]
            {
                new GsLcInsertValveBlindBoard8OffBlockCommand(),
                new GsLcInsertValveBlindBoard8OnBlockCommand(),
                new GsLcInsertValveBlindBoardOffBlockCommand(),
                new GsLcInsertValveBlindBoardOnBlockCommand()
            };
            
            // 控制阀门
            var controlValves = new ICommandHandler[]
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
            
            // 其他阀门
            var otherValves = new ICommandHandler[]
            {
                new GsLcInsertValvePipeClassChangeBlockCommand(),
                new GsLcInsertValveReducerBlockCommand(),
                new GsLcInsertValveFlexibleHoseBlockCommand(),
                new GsLcInsertValveGlobeRippleBlockCommand(),
                new GsLcInsertValveAutoBottomBlockCommand()
            };
            
            // 分子类别注册
            RegisterCategoryCommands("阀门-基础类型", basicValves);
            RegisterCategoryCommands("阀门-安全特殊", safetyValves);
            RegisterCategoryCommands("阀门-管道附件", pipeAccessories);
            RegisterCategoryCommands("阀门-盲板系列", blindBoards);
            RegisterCategoryCommands("阀门-控制类型", controlValves);
            RegisterCategoryCommands("阀门-其他类型", otherValves);
        }
        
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
        
        /// <summary>
        /// 注册一个类别的命令 - 核心辅助方法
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
        
        #endregion
        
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
        
        #region 所有原有CommandMethod定义保持不变
        
        // 保持所有现有的 [CommandMethod] 定义，确保向后兼容
        [CommandMethod("CsTest")]
        public void CsTest() => ExecuteCommand("CsTest");
        
        [CommandMethod("DLLocateByHandle")]
        public void DLLocateByHandle() => ExecuteCommand("DLLocateByHandle");
        
        [CommandMethod("DLAddCustomMenu")]
        public void DLAddCustomMenu() => ExecuteCommand("DLAddCustomMenu");
        
        [CommandMethod("DLTestTemplateWindow")]
        public void DLTestTemplateWindow() => ExecuteCommand("DLTestTemplateWindow");
        
        [CommandMethod("DPS")]
        public void DPS() => ExecuteCommand("DPS");
        
        [CommandMethod("DLGsLcSysDataFromClient")]
        public void DLGsLcSysDataFromClient() => ExecuteCommand("DLGsLcSysDataFromClient");
        
        [CommandMethod("DLGsAddMenu")]
        public void DLGsAddMenu() => ExecuteCommand("DLGsAddMenu");
        
        [CommandMethod("DLGsLcInsertAllElementBlock")]
        public void DLGsLcInsertElementBlock() => ExecuteCommand("DLGsLcInsertAllElementBlock");
        
        // 仪表类命令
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
        
        #region 管道和仪表线命令
        
        [CommandMethod("DLGsLcBrushInstrumentLocation")]
        public void DLGsLcBrushInstrumentLocation() => ExecuteCommand("DLGsLcBrushInstrumentLocation");
        
        [CommandMethod("DLGsLcBrushPipeFromTo")]
        public void DLGsLcBrushPipeFromTo() => ExecuteCommand("DLGsLcBrushPipeFromTo");
        
        [CommandMethod("DLGsLcBrushPublicPipeFromTo")]
        public void DLGsLcBrushPublicPipeFromTo() => ExecuteCommand("DLGsLcBrushPublicPipeFromTo");
        
        [CommandMethod("DLGsLcBrushOuterPipeNum")]
        public void DLGsLcBrushOuterPipeNum() => ExecuteCommand("DLGsLcBrushOuterPipeNum");
        
        [CommandMethod("DLGsLcInsertPipeNumBlock")]
        public void DLGsLcInsertPipeNumBlock() => ExecuteCommand("DLGsLcInsertPipeNumBlock");
        
        [CommandMethod("DLGsLcGeneratePipeLine")]
        public void DLGsLcGeneratePipeLine() => ExecuteCommand("DLGsLcGeneratePipeLine");
        
        [CommandMethod("DLGsLcGeneratePublicPipeLine")]
        public void DLGsLcGeneratePublicPipeLine() => ExecuteCommand("DLGsLcGeneratePublicPipeLine");
        
        [CommandMethod("DLGsLcGenerateInstrumentLine")]
        public void DLGsLcGenerateInstrumentLine() => ExecuteCommand("DLGsLcGenerateInstrumentLine");
        
        #endregion
        
        #region 阀门类命令 - 基础类型
        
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
        
        #endregion
        
        #region 阀门类命令 - 安全特殊
        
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
        
        #endregion
        
        #region 阀门类命令 - 管道附件
        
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
        
        #endregion
        
        #region 阀门类命令 - 盲板系列
        
        [CommandMethod("DLGsLcInsertValveBlindBoard8OffBlock")]
        public void DLGsLcInsertValveBlindBoard8OffBlock() => ExecuteCommand("DLGsLcInsertValveBlindBoard8OffBlock");
        
        [CommandMethod("DLGsLcInsertValveBlindBoard8OnBlock")]
        public void DLGsLcInsertValveBlindBoard8OnBlock() => ExecuteCommand("DLGsLcInsertValveBlindBoard8OnBlock");
        
        [CommandMethod("DLGsLcInsertValveBlindBoardOffBlock")]
        public void DLGsLcInsertValveBlindBoardOffBlock() => ExecuteCommand("DLGsLcInsertValveBlindBoardOffBlock");
        
        [CommandMethod("DLGsLcInsertValveBlindBoardOnBlock")]
        public void DLGsLcInsertValveBlindBoardOnBlock() => ExecuteCommand("DLGsLcInsertValveBlindBoardOnBlock");
        
        #endregion
        
        #region 阀门类命令 - 控制类型
        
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
        
        #endregion
        
        #region 阀门类命令 - 其他类型
        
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
    }
} 