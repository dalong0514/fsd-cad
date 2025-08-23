using System;
using System.Reflection;
using System.Text;

namespace dataflow_cs.Utils.Helpers
{
    /// <summary>
    /// 格式化工具类，用于异常处理中的上下文信息格式化
    /// </summary>
    public static class Formatter
    {
        /// <summary>
        /// 追加类型名称到StringBuilder
        /// </summary>
        public static void AppendTypeName(StringBuilder stringBuilder, Type type)
        {
            if (type == null) return;
            
            if (!string.IsNullOrEmpty(type.Namespace))
            {
                stringBuilder.Append(type.Namespace);
                stringBuilder.Append('.');
            }
            
            stringBuilder.Append(type.Name);
        }

        /// <summary>
        /// 追加泛型参数到StringBuilder
        /// </summary>
        public static void AppendGenericArguments(StringBuilder stringBuilder, Type[] genericArguments)
        {
            if (genericArguments == null || genericArguments.Length == 0) return;
            
            stringBuilder.Append('<');
            for (int i = 0; i < genericArguments.Length; i++)
            {
                if (i > 0)
                {
                    stringBuilder.Append(", ");
                }
                AppendTypeName(stringBuilder, genericArguments[i]);
            }
            stringBuilder.Append('>');
        }

        /// <summary>
        /// 追加方法参数到StringBuilder
        /// </summary>
        public static void AppendArguments(StringBuilder stringBuilder, object[] arguments)
        {
            if (arguments == null) return;
            
            stringBuilder.Append('(');
            for (int i = 0; i < arguments.Length; i++)
            {
                if (i > 0)
                {
                    stringBuilder.Append(", ");
                }
                
                if (arguments[i] == null)
                {
                    stringBuilder.Append("null");
                }
                else
                {
                    stringBuilder.Append(arguments[i].ToString());
                }
            }
            stringBuilder.Append(')');
        }
    }
}