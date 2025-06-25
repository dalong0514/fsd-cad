using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using dataflow_cs.Core.Services;
using dataflow_cs.Presentation.Views.Windows;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using dataflow_cs.Utils.CADUtils;
using dataflow_cs.Utils.JigUtils;
using dataflow_cs.Utils.ConstUtils;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace dataflow_cs.config
{
    public class DrawFrameZJEDConfig
    {

        /// <summary>
        /// 获取图签块信息并转换为JSON对象
        /// </summary>
        /// <param name="objectId">图签块的ObjectId</param>
        /// <returns>包含图签信息的JSON对象，如果获取失败则返回null</returns>
        public static JObject GetDrawFrameProjectInfo(ObjectId objectId)
        {
            Dictionary<string, string> drawFrameBlockInfoDic = UtilsBlock.UtilsGetAllPropertyDictList(objectId);
            JObject root = new JObject();
            if (!drawFrameBlockInfoDic.ContainsKey("图纸编号"))
                return null;
            root["data_class"] = "projectinfo";
            root["drawname"] = drawFrameBlockInfoDic["图名"] + drawFrameBlockInfoDic["图名2"];
            root["projectname"] = drawFrameBlockInfoDic["项目名称"] + drawFrameBlockInfoDic["项目名称2"];
            root["monomername"] = drawFrameBlockInfoDic["设计子项"];
            root["projectmanager"] = "";
            root["professionalmanager"] = "";
            root["designer"] = "";
            root["checker"] = "";
            root["verifier"] = "";
            root["approver"] = "";
            root["scale"] = drawFrameBlockInfoDic["比例"];
            root["pt"] = "";
            root["ct"] = "";
            root["designStage"] = drawFrameBlockInfoDic["设计阶段"];
            root["professionname"] = drawFrameBlockInfoDic["专业"];
            root["dwgno"] = drawFrameBlockInfoDic["图纸编号"];
            root["revision"] = drawFrameBlockInfoDic["版次"];
            // root = JObject.FromObject(drawFrameBlockInfoDic);
            return root;
        }

        /// <summary>
        /// 根据图纸编号向JSON对象中添加项目信息
        /// </summary>
        /// <param name="root">要添加信息的JSON对象</param>
        /// <param name="dwgno">图纸编号</param>
        /// <returns>添加成功返回true，失败返回false</returns>
        public static bool AddInfoToDrawFrameProjectInfo(JObject root, string dwgno)
        {
            root["dwgno"] = dwgno;
            string[] dwgNoInfo = dwgno.Split('-');
            if (dwgNoInfo.Length < 2)
                return false;

            string projectnum = string.Empty;
            if (Regex.IsMatch(dwgNoInfo[0], ".*[a-zA-Z]{2}$"))
                projectnum = dwgNoInfo[0].Substring(0, dwgNoInfo[0].Length - 2);
            else
                projectnum = dwgNoInfo[0];
            root["projectnum"] = projectnum;
            root["monomernum"] = dwgNoInfo[1];
            return true;
        }


    }
}
