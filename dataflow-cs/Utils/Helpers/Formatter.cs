using System;
using System.Reflection;
using System.Text;

namespace dataflow_cs.Utils.Helpers
{
    /// <summary>
    /// 格式化工具类，用于AOP异常处理中的上下文信息格式化
    /// </summary>
    public static class Formatter
    {
        /// <summary>
        /// 追加类型名称到StringBuilder
        /// </summary>
        public static void AppendTypeName(StringBuilder stringBuilder, Type type)
        {
            if (type == null)
            {
                stringBuilder.Append("null");
                return;
            }

            if (type.IsGenericType)
            {
                string name = type.Name;
                int index = name.IndexOf('`');
                if (index >= 0)
                {
                    stringBuilder.Append(name, 0, index);
                }
                else
                {
                    stringBuilder.Append(name);
                }
            }
            else
            {
                stringBuilder.Append(type.Name);
            }
        }

        /// <summary>
        /// 追加泛型参数到StringBuilder
        /// </summary>
        public static void AppendGenericArguments(StringBuilder stringBuilder, Type[] genericArguments)
        {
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
        public static void AppendArguments(StringBuilder stringBuilder, Arguments arguments)
        {
            stringBuilder.Append('(');
            for (int i = 0; i < arguments.Count; i++)
            {
                if (i > 0)
                {
                    stringBuilder.Append(", ");
                }
                AppendArgumentValue(stringBuilder, arguments[i]);
            }
            stringBuilder.Append(')');
        }

        /// <summary>
        /// 追加参数值到StringBuilder
        /// </summary>
        private static void AppendArgumentValue(StringBuilder stringBuilder, object argument)
        {
            if (argument == null)
            {
                stringBuilder.Append("null");
                return;
            }

            Type type = argument.GetType();
            if (type.IsPrimitive || type == typeof(string) || type == typeof(DateTime))
            {
                stringBuilder.Append('"');
                stringBuilder.Append(argument);
                stringBuilder.Append('"');
            }
            else
            {
                stringBuilder.Append("{");
                AppendTypeName(stringBuilder, type);
                stringBuilder.Append("}");
            }
        }
    }
}