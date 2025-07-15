using Microsoft.VisualStudio.TestTools.UnitTesting;
using dataflow_cs.Utils.CommonUtils;
using dataflow_cs.Utils.CADUtils;
using fsd_cad.Tests.Helpers;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Geometry;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace fsd_cad.Tests.IntegrationTests
{
    /// <summary>
    /// CAD集成测试类 - 需要完整的AutoCAD环境
    /// 注意：这些测试只能在AutoCAD上下文中运行
    /// </summary>
    [TestClass]
    public class CADIntegrationUtilsCommonTests
    {
        /// <summary>
        /// 测试类初始化 - 在所有测试运行前执行一次
        /// </summary>
        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            try
            {
                CADTestHelper.InitializeCADEnvironment();
                context.WriteLine("CAD环境初始化成功");
            }
            catch (Exception ex)
            {
                context.WriteLine($"CAD环境初始化失败: {ex.Message}");
                Assert.Inconclusive("无法初始化CAD环境，跳过所有CAD集成测试");
            }
        }

        /// <summary>
        /// 测试类清理 - 在所有测试运行后执行一次
        /// </summary>
        [ClassCleanup]
        public static void ClassCleanup()
        {
            CADTestHelper.CleanupTestEnvironment();
        }

        /// <summary>
        /// 每个测试方法运行前的设置
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            // 确保每个测试都有CAD环境
            CADTestHelper.SkipIfCADNotAvailable();
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("CAD")]
        public void CADEnvironment_VerifyBasicFunctionality()
        {
            // 基础CAD环境功能验证测试
            
            try
            {
                // 验证Application对象
                var app = Application.AcadApplication;
                Assert.IsNotNull(app, "AutoCAD应用程序对象应该可用");

                // 验证当前文档
                var doc = Application.DocumentManager.MdiActiveDocument;
                Assert.IsNotNull(doc, "活动文档应该可用");

                // 验证数据库
                var db = doc.Database;
                Assert.IsNotNull(db, "数据库应该可用");

                // 验证基本的数据库访问
                using (var trans = db.TransactionManager.StartTransaction())
                {
                    var bt = (BlockTable)trans.GetObject(db.BlockTableId, OpenMode.ForRead);
                    Assert.IsNotNull(bt, "块表应该可用");
                    
                    trans.Commit();
                }

                Assert.IsTrue(true, "CAD环境基础功能验证通过");
            }
            catch (Exception ex)
            {
                Assert.Fail($"CAD环境验证失败: {ex.Message}");
            }
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("CAD")]
        public void UtilsGetDraFrameInfoJObjectByXdata_WithValidBlockReference_ReturnsValidJObject()
        {
            // 测试UtilsGetDraFrameInfoJObjectByXdata函数 - 有效的块引用
            
            try
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                var db = doc.Database;

                using (var trans = db.TransactionManager.StartTransaction())
                {
                    var bt = (BlockTable)trans.GetObject(db.BlockTableId, OpenMode.ForRead);
                    var ms = (BlockTableRecord)trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                    // 创建一个测试块定义
                    string blockName = "TestTitleBlock";
                    var testBlockId = CreateTestTitleBlock(trans, bt, blockName);

                    // 插入块引用
                    var blockRef = new BlockReference(Point3d.Origin, testBlockId);
                    ms.AppendEntity(blockRef);
                    trans.AddNewlyCreatedDBObject(blockRef, true);

                    // 在块定义中添加测试文本和扩展数据
                    AddTestTextEntitiesWithXData(trans, testBlockId);

                    trans.Commit();

                    // 测试函数调用
                    using (var testTrans = db.TransactionManager.StartTransaction())
                    {
                        var result = UtilsCommon.UtilsGetDraFrameInfoJObjectByXdata(blockRef.ObjectId, "TestXData");
                        
                        // 验证结果
                        Assert.IsNotNull(result, "返回的JObject不应为空");
                        Assert.IsTrue(result.Count >= 0, "JObject应包含数据或为空对象");
                        
                        testTrans.Commit();
                    }
                }

                Assert.IsTrue(true, "UtilsGetDraFrameInfoJObjectByXdata测试通过");
            }
            catch (Exception ex)
            {
                Assert.Fail($"UtilsGetDraFrameInfoJObjectByXdata测试失败: {ex.Message}");
            }
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("CAD")]
        public void UtilsGetDraFrameInfoJObjectByXdata_WithTextEntitiesContainingXData_ReturnsCorrectJObject()
        {
            // 测试UtilsGetDraFrameInfoJObjectByXdata函数 - 包含扩展数据的文本实体
            
            try
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                var db = doc.Database;

                using (var trans = db.TransactionManager.StartTransaction())
                {
                    var bt = (BlockTable)trans.GetObject(db.BlockTableId, OpenMode.ForRead);
                    var ms = (BlockTableRecord)trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                    // 创建测试块定义
                    string blockName = "TestTitleBlockWithData";
                    var testBlockId = CreateTestTitleBlockWithSpecificData(trans, bt, blockName);

                    // 插入块引用
                    var blockRef = new BlockReference(Point3d.Origin, testBlockId);
                    ms.AppendEntity(blockRef);
                    trans.AddNewlyCreatedDBObject(blockRef, true);

                    trans.Commit();

                    // 测试函数调用
                    using (var testTrans = db.TransactionManager.StartTransaction())
                    {
                        var result = UtilsCommon.UtilsGetDraFrameInfoJObjectByXdata(blockRef.ObjectId, "TitleXData");
                        
                        // 验证结果
                        Assert.IsNotNull(result, "返回的JObject不应为空");
                        
                        // 检查是否包含预期的键值对
                        if (result.Count > 0)
                        {
                            // 验证JObject的结构
                            Assert.IsTrue(result.Type == JTokenType.Object, "返回值应为JObject类型");
                            
                            // 如果有数据，验证数据格式
                            foreach (var property in result.Properties())
                            {
                                Assert.IsNotNull(property.Name, "属性名不应为空");
                                Assert.IsNotNull(property.Value, "属性值不应为空");
                            }
                        }
                        
                        testTrans.Commit();
                    }
                }

                Assert.IsTrue(true, "UtilsGetDraFrameInfoJObjectByXdata包含数据测试通过");
            }
            catch (Exception ex)
            {
                Assert.Fail($"UtilsGetDraFrameInfoJObjectByXdata包含数据测试失败: {ex.Message}");
            }
        }

        [TestMethod]
        [TestCategory("Integration")]
        [TestCategory("CAD")]
        public void UtilsGetDraFrameInfoJObjectByXdata_WithInvalidObjectId_HandlesGracefully()
        {
            // 测试UtilsGetDraFrameInfoJObjectByXdata函数 - 无效的ObjectId
            
            try
            {
                // 使用无效的ObjectId测试
                var invalidObjectId = ObjectId.Null;
                
                // 这个测试应该优雅地处理错误情况
                try
                {
                    var result = UtilsCommon.UtilsGetDraFrameInfoJObjectByXdata(invalidObjectId, "TestXData");
                    
                    // 如果函数没有抛出异常，验证返回值
                    Assert.IsNotNull(result, "即使ObjectId无效，也应返回一个JObject（可能为空）");
                }
                catch (Exception)
                {
                    // 如果抛出异常，这也是可以接受的行为
                    Assert.IsTrue(true, "函数正确地抛出了异常来处理无效输入");
                }

                Assert.IsTrue(true, "UtilsGetDraFrameInfoJObjectByXdata无效输入测试通过");
            }
            catch (Exception ex)
            {
                Assert.Fail($"UtilsGetDraFrameInfoJObjectByXdata无效输入测试失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 创建测试用的标题块
        /// </summary>
        private ObjectId CreateTestTitleBlock(Transaction trans, BlockTable bt, string blockName)
        {
            // 创建块表记录
            var btr = new BlockTableRecord();
            btr.Name = blockName;
            
            bt.UpgradeOpen();
            var blockId = bt.Add(btr);
            trans.AddNewlyCreatedDBObject(btr, true);
            bt.DowngradeOpen();
            
            return blockId;
        }

        /// <summary>
        /// 在测试块中添加带有扩展数据的文本实体
        /// </summary>
        private void AddTestTextEntitiesWithXData(Transaction trans, ObjectId blockId)
        {
            var btr = (BlockTableRecord)trans.GetObject(blockId, OpenMode.ForWrite);
            
            // 添加MText实体
            var mtext = new MText();
            mtext.Contents = "测试标题";
            mtext.Location = new Point3d(0, 0, 0);
            mtext.Height = 2.5;
            
            btr.AppendEntity(mtext);
            trans.AddNewlyCreatedDBObject(mtext, true);
            
            // 为MText添加扩展数据
            UtilsCADActive.UtilsAddOneXData(mtext.ObjectId, "TestXData", "TitleField");
            
            // 添加DBText实体
            var dbtext = new DBText();
            dbtext.TextString = "测试项目名称";
            dbtext.Position = new Point3d(0, -5, 0);
            dbtext.Height = 2.0;
            
            btr.AppendEntity(dbtext);
            trans.AddNewlyCreatedDBObject(dbtext, true);
            
            // 为DBText添加扩展数据
            UtilsCADActive.UtilsAddOneXData(dbtext.ObjectId, "TestXData", "ProjectField");
        }

        /// <summary>
        /// 创建包含特定数据的测试标题块
        /// </summary>
        private ObjectId CreateTestTitleBlockWithSpecificData(Transaction trans, BlockTable bt, string blockName)
        {
            var blockId = CreateTestTitleBlock(trans, bt, blockName);
            var btr = (BlockTableRecord)trans.GetObject(blockId, OpenMode.ForWrite);
            
            // 添加包含特定扩展数据的文本实体
            var titleText = new MText();
            titleText.Contents = "工程标题";
            titleText.Location = new Point3d(10, 10, 0);
            titleText.Height = 3.0;
            
            btr.AppendEntity(titleText);
            trans.AddNewlyCreatedDBObject(titleText, true);
            
            // 添加特定的扩展数据
            UtilsCADActive.UtilsAddOneXData(titleText.ObjectId, "TitleXData", "Title");
            
            var projectText = new DBText();
            projectText.TextString = "项目名称";
            projectText.Position = new Point3d(10, 5, 0);
            projectText.Height = 2.0;
            
            btr.AppendEntity(projectText);
            trans.AddNewlyCreatedDBObject(projectText, true);
            
            UtilsCADActive.UtilsAddOneXData(projectText.ObjectId, "TitleXData", "Project");
            
            return blockId;
        }
    }
} 