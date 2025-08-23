using PostSharp.Aspects;
using PostSharp.Extensibility;
using PostSharp.Reflection;
using System;
using System.Text;

namespace dataflow_cs.Utils.AOP
{
    /// <summary>
    /// AOP异常处理特性 - 在异常发生时添加上下文信息
    /// </summary>
    [PSerializable]
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Assembly, AllowMultiple = false)]
    public sealed class AddContextOnExceptionAttribute : OnExceptionAspect
    {
        /// <summary>
        /// 异常发生时调用，添加上下文信息
        /// </summary>
        public override void OnException(MethodExecutionArgs args)
        {
            var stringBuilder = (StringBuilder)args.Exception.Data["Context"];
            if (stringBuilder == null)
            {
                stringBuilder = new StringBuilder();
                args.Exception.Data["Context"] = stringBuilder;
            }

            AppendCallInformation(args, stringBuilder);
            stringBuilder.AppendLine();
        }

        /// <summary>
        /// 追加调用信息到StringBuilder
        /// </summary>
        private static void AppendCallInformation(MethodExecutionArgs args, StringBuilder stringBuilder)
        {
            var declaringType = args.Method.DeclaringType;
            Helpers.Formatter.AppendTypeName(stringBuilder, declaringType);
            stringBuilder.Append('.');
            stringBuilder.Append(args.Method.Name);

            if (args.Method.IsGenericMethod)
            {
                var genericArguments = args.Method.GetGenericArguments();
                Helpers.Formatter.AppendGenericArguments(stringBuilder, genericArguments);
            }

            var arguments = args.Arguments;
            Helpers.Formatter.AppendArguments(stringBuilder, arguments);
        }
    }
}