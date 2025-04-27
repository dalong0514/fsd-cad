using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace dataflow_cs.Utils.CADUtils
{
    /// <summary>
    /// AutoCAD活动会话工具类，提供获取当前活动文档、编辑器和数据库的方法
    /// </summary>
    public static class UtilsCADActive
    {
        /// <summary>
        /// 获取当前活动的编辑器对象
        /// </summary>
        public static Editor Editor
        {
            get { return Document.Editor; }
        }
        
        /// <summary>
        /// 获取当前活动的文档对象
        /// </summary>
        public static Document Document
        {
            get { return Application.DocumentManager.MdiActiveDocument; }
        }
        
        /// <summary>
        /// 获取当前活动的数据库对象
        /// </summary>
        public static Database Database
        {
            get { return Document.Database; }
        }
        
        /// <summary>
        /// 向当前活动的命令行发送消息
        /// </summary>
        /// <param name="message">要发送的消息内容</param>
        public static void WriteMessage(string message)
        {
            Editor.WriteMessage(message);
        }
        
        /// <summary>
        /// 向当前活动的命令行发送格式化消息
        /// </summary>
        /// <param name="message">包含格式说明符的消息模板</param>
        /// <param name="parameter">要替换到格式字符串中的变量</param>
        public static void WriteMessage(string message, params object[] parameter)
        {
            Editor.WriteMessage(message, parameter);
        }

        /// <summary>
        /// 弹出系统消息面板提示信息
        /// </summary>
        /// <param name="message">要显示的提示信息</param>
        /// <param name="title">提示框标题，默认为"提示"</param>
        /// <param name="buttons">显示的按钮类型，默认为确定按钮</param>
        /// <param name="icon">显示的图标类型，默认为信息图标</param>
        /// <returns>用户点击的按钮对应的对话框结果</returns>
        public static System.Windows.Forms.DialogResult ShowPalletMessage(
            string message, 
            string title = "提示", 
            System.Windows.Forms.MessageBoxButtons buttons = System.Windows.Forms.MessageBoxButtons.OK,
            System.Windows.Forms.MessageBoxIcon icon = System.Windows.Forms.MessageBoxIcon.Information)
        {
            try
            {
                // 获取当前文档
                Document doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    return System.Windows.Forms.DialogResult.None;
                }

                // 使用AutoCAD应用程序的主窗口作为父窗口
                System.IntPtr mainWindow = Autodesk.AutoCAD.ApplicationServices.Application.MainWindow.Handle;
                
                // 创建一个临时的控件，以便可以使用其FindForm方法获取父窗体
                System.Windows.Forms.Control ctrl = System.Windows.Forms.Control.FromHandle(mainWindow);
                System.Windows.Forms.Form parentForm = ctrl?.FindForm();
                
                // 显示系统消息框
                return System.Windows.Forms.MessageBox.Show(
                    parentForm, // 父窗体
                    message,    // 消息内容
                    title,      // 标题
                    buttons,    // 按钮类型
                    icon        // 图标类型
                );
            }
            catch (System.Exception ex)
            {
                // 发生错误时记录到命令行
                Editor.WriteMessage($"\n弹出提示面板时出错: {ex.Message}");
                return System.Windows.Forms.DialogResult.None;
            }
        } 

        /// <summary>
        /// 执行AutoCAD命令
        /// </summary>
        /// <param name="commandName">命令名称</param>
        public static void RunCommand(string commandName)
        {
            if (string.IsNullOrEmpty(commandName))
                return;

            try
            {
                // 获取当前文档
                Document doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n无法执行命令 {commandName}: 没有活动文档");
                    return;
                }

                // 确保命令能被准确执行
                string commandString = commandName.Trim();
                
                // 对命令进行格式化，确保正确执行
                if (!commandString.StartsWith("_")) // 非国际化命令
                {
                    if (!commandString.EndsWith(" "))
                    {
                        commandString += " "; // 添加空格作为命令结束符
                    }
                }
                
                // 执行命令
                doc.SendStringToExecute(commandString, true, false, true);
                
                // 记录命令执行
                Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n成功执行命令: {commandName}");
            }
            catch (System.Exception ex)
            {
                // 记录错误但不中断操作
                Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n执行命令 {commandName} 时出错: {ex.Message}");
            }
        }

        /// <summary>
        /// 在注册应用程序表（RegAppTable）中添加一个新的记录
        /// 这是必要的，因为在给实体添加扩展数据之前，需要确保扩展数据的应用程序名已经在注册应用程序表中
        /// </summary>
        /// <param name="regAppName">要注册的应用程序名称</param>
        public static void AddRegAppTableRecord(string regAppName)
        {
            Database db = Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                RegAppTable rat = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead, false);
                if (!rat.Has(regAppName))
                {
                    rat.UpgradeOpen();
                    RegAppTableRecord ratr = new RegAppTableRecord();
                    ratr.Name = regAppName;
                    rat.Add(ratr);
                    tr.AddNewlyCreatedDBObject(ratr, true);
                }
                tr.Commit();
            }
        }

        /// <summary>
        /// 为对象添加多个扩展数据
        /// </summary>
        /// <param name="objectId">要添加扩展数据的对象ID</param>
        /// <param name="xdataDictList">包含应用程序名和数据内容的字典</param>
        public static void UtilsAddXData(ObjectId objectId, Dictionary<string, string> xdataDictList)
        {
            foreach (KeyValuePair<string, string> xdataDict in xdataDictList)
            {
                UtilsAddOneXData(objectId, xdataDict);
            }
        }

        /// <summary>
        /// 为对象添加单个扩展数据
        /// </summary>
        /// <param name="objectId">要添加扩展数据的对象ID</param>
        /// <param name="xdataDict">包含应用程序名和数据内容的键值对</param>
        public static void UtilsAddOneXData(ObjectId objectId, KeyValuePair<string, string> xdataDict)
        {
            string regAppName = xdataDict.Key;
            string xdataContent = xdataDict.Value;
            AddRegAppTableRecord(regAppName);

            ResultBuffer rb = new ResultBuffer(new TypedValue(1001, regAppName), new TypedValue(1000, xdataContent));
            Entity ent = objectId.GetObject(OpenMode.ForWrite) as Entity;
            ent.XData = rb;
            rb.Dispose();
        }

        /// <summary>
        /// 为对象添加单个扩展数据
        /// </summary>
        /// <param name="objectId">要添加扩展数据的对象ID</param>
        /// <param name="regAppName">注册应用程序名称</param>
        /// <param name="xdataContent">扩展数据内容</param>
        public static void UtilsAddOneXData(ObjectId objectId, string regAppName, string xdataContent)
        {
            AddRegAppTableRecord(regAppName);

            ResultBuffer rb = new ResultBuffer(new TypedValue(1001, regAppName), new TypedValue(1000, xdataContent));
            Entity ent = objectId.GetObject(OpenMode.ForWrite) as Entity;
            ent.XData = rb;
            rb.Dispose();
        }

        /// <summary>
        /// 获取对象的扩展数据
        /// </summary>
        /// <param name="objectId">要获取扩展数据的对象ID</param>
        /// <param name="regAppName">注册应用程序名称</param>
        /// <returns>扩展数据内容，如果不存在则返回空字符串</returns>
        public static string UtilsGetXData(ObjectId objectId, string regAppName)
        {
            string result = string.Empty;
            Entity ent = objectId.GetObject(OpenMode.ForRead) as Entity;
            ResultBuffer rb = ent.GetXDataForApplication(regAppName);
            if (rb == null)
            {
                //WriteMessage("\nNo XData found for the application {0}.", regAppName);
                return string.Empty;
            }

            foreach (TypedValue tv in rb)
            {
                if (tv.TypeCode == 1000)
                {
                    result = tv.Value.ToString();
                }
            }

            rb.Dispose();
            return result;
        }

        /// <summary>
        /// 获取实体的扩展数据
        /// </summary>
        /// <param name="ent">要获取扩展数据的实体</param>
        /// <param name="regAppName">注册应用程序名称</param>
        /// <returns>扩展数据内容，如果不存在则返回空字符串</returns>
        public static string UtilsGetXData(Entity ent, string regAppName)
        {
            string result = string.Empty;
            ResultBuffer rb = ent.GetXDataForApplication(regAppName);
            if (rb == null)
            {
                WriteMessage("\nNo XData found for the application {0}.", regAppName);
                return string.Empty;
            }

            foreach (TypedValue tv in rb)
            {
                if (tv.TypeCode == 1001)
                {
                    result = tv.Value.ToString();
                }
            }

            rb.Dispose();
            return result;
        }


        public static ObjectId UtilsAddXDictionary(ObjectId id, string searchKey, string value)
        {
            TypedValueList values = new TypedValueList();
            values.Add(DxfCode.Text, value);
            return UtilsAddXDictionary(id, searchKey, values);
        }

        public static ObjectId UtilsAddXDictionary(ObjectId id, string searchKey, TypedValueList values)
        {
            DBDictionary dict = UtilsGetXDictionary(id);

            Xrecord xrecord = new Xrecord();
            xrecord.Data = values;
            dict.UpgradeOpen();
            ObjectId xrecId = dict.SetAt(searchKey, xrecord);
            Database.TransactionManager.AddNewlyCreatedDBObject(xrecord, true);
            dict.DowngradeOpen();
            return xrecId;
        }

        public static DBDictionary UtilsGetXDictionary(ObjectId id)
        {
            DBObject obj = id.GetObject(OpenMode.ForRead);
            if (obj.ExtensionDictionary.IsNull)
            {
                obj.UpgradeOpen();
                obj.CreateExtensionDictionary();
                obj.DowngradeOpen();
            }

            return obj.ExtensionDictionary.GetObject(OpenMode.ForRead) as DBDictionary;
        }

        /// <summary>
        /// 删除实体
        /// </summary>
        /// <param name="objectId">要删除的实体的对象ID</param>
        public static void UtilsDeleteEntity(ObjectId objectId)
        {
            DBObject obj = objectId.GetObject(OpenMode.ForWrite);
            obj.Erase();
        }

        /// <summary>
        /// 从用户获取一个点坐标
        /// </summary>
        /// <returns>用户选择的点坐标，如果用户取消则返回原点(0,0,0)</returns>
        public static Point3d UtilsGetPointFromUser()
        {
            // Prompt the user to select a point
            PromptPointResult result = Editor.GetPoint("\nSelect a point: ");

            if (result.Status == PromptStatus.OK)
            {
                // If the user selected a point, return it
                return result.Value;
            }
            else
            {
                // Otherwise, return a default point
                return new Point3d();
            }
        }

        /// <summary>
        /// 获取最后创建的实体对象
        /// </summary>
        /// <returns>最后创建的实体对象</returns>
        public static ObjectId UtilsGetLastCreatedEntity()
        {
            ObjectId lastEntityId = ObjectId.Null;

            try
            {
                // 使用Autodesk.AutoCAD.Internal.Utils.EntLast()获取最后创建的实体
                lastEntityId = Autodesk.AutoCAD.Internal.Utils.EntLast();
                
                // 如果没有找到实体，返回空ObjectId
                if (lastEntityId == ObjectId.Null)
                {
                    WriteMessage("\n未找到最后创建的实体。");
                }
            }
            catch (System.Exception ex)
            {
                // 发生错误时记录到命令行
                WriteMessage("\n获取最后创建的实体时出错: {0}", ex.Message);
            }

            return lastEntityId;
        }

    }
}
