using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using dataflow_cs.Utils.ConstUtils;
using Newtonsoft.Json.Linq;
using System.IO;

namespace dataflow_cs.config
{
    public class BaseConfig
    {
        public static string ConfigFilePath = ConstFileName.ConfigFilePath;

        /// <summary>
        /// 从配置文件读取客户名称
        /// </summary>
        private static string _customerName = null;
        public static string CustomerName 
        { 
            get 
            {
                if (_customerName == null)
                {
                    _customerName = GetCustomerNameFromConfig();
                }
                return _customerName;
            }
        }

        /// <summary>
        /// 从配置文件中读取客户名称
        /// </summary>
        /// <returns>配置文件中的customer_name字段值，如果读取失败则返回默认值</returns>
        private static string GetCustomerNameFromConfig()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    string jsonContent = File.ReadAllText(ConfigFilePath);
                    JObject config = JObject.Parse(jsonContent);
                    string customerName = config["customer_name"].ToString();
                    return customerName;
                }
            }
            catch (Exception ex)
            {
                // 如果读取配置文件失败，记录错误但不抛出异常
                System.Diagnostics.Debug.WriteLine($"读取配置文件失败: {ex.Message}");
            }
            
            // 如果配置文件不存在或读取失败，返回默认值
            return "TITAN";
        }
    }
}
