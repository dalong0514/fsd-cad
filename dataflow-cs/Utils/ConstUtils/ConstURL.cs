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
    public static class ConstURL
    {
        /// <summary>
        /// 基本接口
        /// </summary>
        /// 
        public static string ConfigFilePath = ConstFileName.ConfigFilePath;

        /// <summary>
        /// 从配置文件读取基础URL
        /// </summary>
        private static string _basicURL = null;
        public static string BasicURL 
        { 
            get 
            {
                if (_basicURL == null)
                {
                    _basicURL = GetBasicUrlFromConfig();
                }
                return _basicURL;
            }
        }

        /// <summary>
        /// 从配置文件中读取基础URL
        /// </summary>
        /// <returns>配置文件中的ip字段值，如果读取失败则返回默认值</returns>
        private static string GetBasicUrlFromConfig()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    string jsonContent = File.ReadAllText(ConfigFilePath);
                    JObject config = JObject.Parse(jsonContent);
                    string ip = config.UtilsGetStrValue("baseurl");
                    
                    if (!string.IsNullOrEmpty(ip))
                    {
                        // 确保URL以斜杠结尾
                        return ip.EndsWith("/") ? ip : ip + "/";
                    }
                }
            }
            catch (Exception ex)
            {
                // 如果读取配置文件失败，记录错误但不抛出异常
                System.Diagnostics.Debug.WriteLine($"读取配置文件失败: {ex.Message}");
            }
            
            // 如果配置文件不存在或读取失败，返回默认值
            return "http://192.168.1.38:9092/";
        }

        /// <summary>
        /// 梁有关接口
        /// </summary>
        public static string BeamURL => BasicURL + @"cad/beam/";
        /// <summary>
        /// 获取梁编号有关接口
        /// </summary>
        public static string BeamGetNumURL => BeamURL + @"getBeam";
        /// <summary>
        /// 管架有关接口
        /// </summary>
        public static string PipeRackURL => BasicURL + @"cad/ws/pipe/rack/";
        /// <summary>
        /// 管架数据存储接口
        /// </summary>
        public static string PipeRackSaveDataURL => PipeRackURL + @"saveCadData";
        /// <summary>
        /// 管架数据存储接口
        /// </summary>
        public static string PipeRackDeleteByProfileNumURL => PipeRackURL + @"deleteByProfileNum";
        /// <summary>
        /// 管架数据获取接口
        /// </summary>
        public static string PipeRackGetDataURL => PipeRackURL + @"getCadData?monomerNum={0}&projectNum={1}";
        /// <summary>
        /// 管架一览表数据获取接口
        /// </summary>
        public static string PipeRackTableGetDataURL => PipeRackURL + @"getHandleData?monomerNum={0}&projectNum={1}";
        /// <summary>
        /// 电气有关接口
        /// </summary>
        public static string ElectricUrl => BasicURL + @"cad/gs/electric/";
        /// <summary>
        /// 电气有关接口
        /// </summary>
        public static string ElectricGetListByProjectUrl => ElectricUrl + @"getListByProject?monomerNum={0}&projectNum={1}";
        /// <summary>
        /// 总管有关接口
        /// </summary>
        public static string TotalPipeUrl => BasicURL + @"cad/gs/pipe/line/";
        /// <summary>
        /// 根据来去向或管道号获取管道数据
        /// </summary>
        public static string PipelineGetDataWithFromToURL => TotalPipeUrl + @"getDataWithFromTo";
        /// <summary>
        /// 根据设备位号获取管道数据
        /// </summary>
        public static string TotalPipeGetDataWithTagURL => TotalPipeUrl + @"getDataWithTag";

        public static string TotalPipeGetPipeNumDataWithTagURL => TotalPipeUrl + @"getPipeNumDataWithTag";


        public static string PipelineTemplateURL => TotalPipeUrl + @"getPipelineTemplate";


        /// <summary>
        /// 污水池有关接口
        /// </summary>
        public static string SewageUrl => BasicURL + @"cad/ss/sewage/";

        public static string SewageGetSewagesByProjectUrl => SewageUrl + @"getSewagesByProject?monomerNum={0}&projectNum={1}";

        /// <summary>
        /// 获取设备是否是用电设备，成套设备
        /// </summary>
        public static string DsGetElectricEquiptUrl => BasicURL + @"cad/ds/low/vol/getElectricEquip";
        /// <summary>
        /// 获取电缆位号
        /// </summary>
        public static string DsGetCableTagUrl => BasicURL + @"cad/ds/low/vol/labelCable";
        /// <summary>
        /// 获取桥架规格
        /// </summary>
        public static string DsGetCrossBridgeSpecUrl => BasicURL + @"cad/ds/low/vol/getCrossBridgeSize";

        /// <summary>
        /// 建筑楼梯信息保存
        /// </summary>
        public static string JsStairSaveUrl => BasicURL + @"cad/jsStair/save";

        public static string JsGetByProjectNumMonomerNumUrl => BasicURL + @"cad/jsStair/getByProjectNumMonomerNum?monomerNum={0}&projectNum={1}";

        public static string TsNodeDetailUrl => BasicURL + @"cad/imageStorage/get?name";


        public static string NsGetCompositeMaterialListUrl => BasicURL + @"cad/ns/freeze/getCompositeMaterialList?monomerNum={0}&projectNum={1}";


        public static string NsGetEquipLoadListUrl => BasicURL + @"cad/ns/freeze/getEquipLoadList?monomerNum={0}&projectNum={1}";

        public static string GetAbsoluteURL(string subURL)
        {
            string url = BasicURL;
            if (url.EndsWith("/") && subURL.StartsWith("/"))
            {
                return url + subURL.Substring(1);
            }
            else if (url.EndsWith("/") && (!subURL.StartsWith("/")))
            {
                return url + subURL;
            }
            else if ((!url.EndsWith("/")) && (subURL.StartsWith("/")))
            {
                return url + subURL;
            }
            else
            {
                return url + "/" + subURL;
            }
        }
    }
}
