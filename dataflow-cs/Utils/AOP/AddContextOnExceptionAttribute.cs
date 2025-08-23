using System;

namespace dataflow_cs.Utils.AOP
{
    /// <summary>
    /// AOP异常处理特性 - 标记方法需要在异常发生时添加上下文信息
    /// 注意：这个特性需要配合错误处理框架使用，本身不包含逻辑
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public sealed class AddContextOnExceptionAttribute : Attribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public AddContextOnExceptionAttribute()
        {
        }
    }
}