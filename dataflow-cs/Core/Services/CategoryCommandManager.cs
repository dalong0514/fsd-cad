using System;
using System.Collections.Generic;
using System.Linq;
using dataflow_cs.Core.Interfaces;
using dataflow_cs.Utils.Helpers;

namespace dataflow_cs.Core.Services
{
    /// <summary>
    /// 分类命令管理器，按类别管理命令
    /// </summary>
    public class CategoryCommandManager
    {
        private readonly Dictionary<string, Dictionary<string, ICommandHandler>> _commandCategories;
        
        public CategoryCommandManager()
        {
            _commandCategories = new Dictionary<string, Dictionary<string, ICommandHandler>>();
        }
        
        /// <summary>
        /// 注册命令到指定类别
        /// </summary>
        /// <param name="category">类别名称</param>
        /// <param name="handler">命令处理器</param>
        public void RegisterCommand(string category, ICommandHandler handler)
        {
            if (string.IsNullOrEmpty(category) || handler == null)
                return;
                
            if (!_commandCategories.ContainsKey(category))
            {
                _commandCategories[category] = new Dictionary<string, ICommandHandler>();
            }
            
            _commandCategories[category][handler.CommandName] = handler;
            LoggingService.Instance.LogInfo($"已注册命令 [{category}] {handler.CommandName}");
        }
        
        /// <summary>
        /// 批量注册命令到指定类别
        /// </summary>
        /// <param name="category">类别名称</param>
        /// <param name="handlers">命令处理器列表</param>
        public void RegisterCommands(string category, params ICommandHandler[] handlers)
        {
            foreach (var handler in handlers)
            {
                RegisterCommand(category, handler);
            }
        }
        
        /// <summary>
        /// 获取指定类别的命令处理器
        /// </summary>
        /// <param name="commandName">命令名称</param>
        /// <returns>命令处理器</returns>
        public ICommandHandler GetCommandHandler(string commandName)
        {
            foreach (var category in _commandCategories.Values)
            {
                if (category.ContainsKey(commandName))
                {
                    return category[commandName];
                }
            }
            return null;
        }
        
        /// <summary>
        /// 获取指定类别的所有命令
        /// </summary>
        /// <param name="category">类别名称</param>
        /// <returns>命令字典</returns>
        public Dictionary<string, ICommandHandler> GetCategoryCommands(string category)
        {
            return _commandCategories.ContainsKey(category) 
                ? _commandCategories[category] 
                : new Dictionary<string, ICommandHandler>();
        }
        
        /// <summary>
        /// 获取所有类别
        /// </summary>
        /// <returns>类别列表</returns>
        public List<string> GetCategories()
        {
            return _commandCategories.Keys.ToList();
        }
        
        /// <summary>
        /// 获取所有命令的统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        public Dictionary<string, int> GetCommandStatistics()
        {
            var statistics = new Dictionary<string, int>();
            
            foreach (var category in _commandCategories)
            {
                statistics[category.Key] = category.Value.Count;
            }
            
            return statistics;
        }
        
        /// <summary>
        /// 清空指定类别的命令
        /// </summary>
        /// <param name="category">类别名称</param>
        public void ClearCategory(string category)
        {
            if (_commandCategories.ContainsKey(category))
            {
                _commandCategories[category].Clear();
                LoggingService.Instance.LogInfo($"已清空类别 [{category}] 的所有命令");
            }
        }
        
        /// <summary>
        /// 清空所有命令
        /// </summary>
        public void ClearAll()
        {
            _commandCategories.Clear();
            LoggingService.Instance.LogInfo("已清空所有命令");
        }
        
        /// <summary>
        /// 获取总命令数量
        /// </summary>
        /// <returns>命令数量</returns>
        public int GetTotalCommandCount()
        {
            return _commandCategories.Values.Sum(category => category.Count);
        }
    }
} 