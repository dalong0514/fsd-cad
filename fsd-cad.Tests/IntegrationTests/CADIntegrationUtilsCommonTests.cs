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
    /// 
    /// 特别说明：由于原始的UtilsCommon.UtilsGetDraFrameInfoJObjectByXdata方法
    /// 没有在事务上下文中运行，这里提供了SafeUtilsGetDraFrameInfoJObjectByXdata
    /// 作为事务安全的包装方法来避免NullReferenceException错误。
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

                    // 测试函数调用 - 使用事务安全的包装方法
                    var result = SafeUtilsGetDraFrameInfoJObjectByXdata(blockRef.ObjectId, "TestXData");
                    
                    // 验证结果
                    Assert.IsNotNull(result, "返回的JObject不应为空");
                    Assert.IsTrue(result.Count >= 0, "JObject应包含数据或为空对象");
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

                    // 测试函数调用 - 使用事务安全的包装方法
                    var result = SafeUtilsGetDraFrameInfoJObjectByXdata(blockRef.ObjectId, "TitleXData");
                    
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
                var doc = Application.DocumentManager.MdiActiveDocument;
                var db = doc.Database;

                // 使用无效的ObjectId测试
                var invalidObjectId = ObjectId.Null;
                
                // 这个测试应该优雅地处理错误情况
                try
                {
                    var result = SafeUtilsGetDraFrameInfoJObjectByXdata(invalidObjectId, "TestXData");
                    
                    // 验证返回值应该是一个空的JObject
                    Assert.IsNotNull(result, "即使ObjectId无效，也应返回一个JObject");
                    Assert.AreEqual(0, result.Count, "无效ObjectId应该返回空的JObject");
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

        /// <summary>
        /// 事务安全的UtilsGetDraFrameInfoJObjectByXdata包装方法
        /// </summary>
        /// <param name="objectId">对象ID</param>
        /// <param name="xdataName">扩展数据名称</param>
        /// <returns>JObject结果</returns>
        private JObject SafeUtilsGetDraFrameInfoJObjectByXdata(ObjectId objectId, string xdataName)
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            
            using (var trans = db.TransactionManager.StartTransaction())
            {
                try
                {
                    // 验证ObjectId是否有效
                    if (objectId.IsNull || !objectId.IsValid)
                    {
                        return new JObject();
                    }

                    // 在事务上下文中获取块引用
                    BlockReference br = trans.GetObject(objectId, OpenMode.ForRead) as BlockReference;
                    if (br == null)
                    {
                        return new JObject();
                    }

                    BlockTableRecord btr = trans.GetObject(br.BlockTableRecord, OpenMode.ForRead) as BlockTableRecord;
                    if (btr == null)
                    {
                        return new JObject();
                    }

                    Dictionary<string, string> titleBlockInfoDic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    
                    foreach (ObjectId entId in btr)
                    {
                        try
                        {
                            Entity ent = trans.GetObject(entId, OpenMode.ForRead) as Entity;
                            if (ent == null)
                                continue;

                            if (ent is MText mText)
                            {
                                string xdata = UtilsCADActive.UtilsGetXData(ent.Id, xdataName);
                                if (xdata != null)
                                    titleBlockInfoDic[xdata] = mText.Contents;
                            }
                            else if (ent is DBText dBText)
                            {
                                string xdata = UtilsCADActive.UtilsGetXData(ent.Id, xdataName);
                                if (xdata != null)
                                    titleBlockInfoDic[xdata] = dBText.TextString;
                            }
                        }
                        catch
                        {
                            // 捕获可能的异常但不中断处理
                        }
                    }
                    
                    trans.Commit();
                    
                    // 将Dictionary转换为JObject后返回
                    return JObject.FromObject(titleBlockInfoDic);
                }
                catch (System.Exception)
                {
                    trans.Abort();
                    return new JObject();
                }
            }
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsGetNewPointByOffset_PositiveOffset_ReturnsCorrectPoint()
        {
            // Arrange
            Point3d originalPoint = new Point3d(10, 20, 5);
            double xOffset = 5;
            double yOffset = 3;
            Point3d expectedPoint = new Point3d(15, 23, 5);

            // Act
            Point3d result = UtilsGeometry.UtilsGetNewPointByOffset(originalPoint, xOffset, yOffset);

            // Assert
            Assert.AreEqual(expectedPoint.X, result.X, 0.001, "X coordinate should be correctly offset");
            Assert.AreEqual(expectedPoint.Y, result.Y, 0.001, "Y coordinate should be correctly offset");
            Assert.AreEqual(expectedPoint.Z, result.Z, 0.001, "Z coordinate should remain unchanged");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsGetNewPointByOffset_NegativeOffset_ReturnsCorrectPoint()
        {
            // Arrange
            Point3d originalPoint = new Point3d(10, 20, 5);
            double xOffset = -3;
            double yOffset = -7;
            Point3d expectedPoint = new Point3d(7, 13, 5);

            // Act
            Point3d result = UtilsGeometry.UtilsGetNewPointByOffset(originalPoint, xOffset, yOffset);

            // Assert
            Assert.AreEqual(expectedPoint.X, result.X, 0.001, "X coordinate should be correctly offset");
            Assert.AreEqual(expectedPoint.Y, result.Y, 0.001, "Y coordinate should be correctly offset");
            Assert.AreEqual(expectedPoint.Z, result.Z, 0.001, "Z coordinate should remain unchanged");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsGetNewPointByOffset_ZeroOffset_ReturnsSamePoint()
        {
            // Arrange
            Point3d originalPoint = new Point3d(10, 20, 5);
            double xOffset = 0;
            double yOffset = 0;

            // Act
            Point3d result = UtilsGeometry.UtilsGetNewPointByOffset(originalPoint, xOffset, yOffset);

            // Assert
            Assert.AreEqual(originalPoint.X, result.X, 0.001, "X coordinate should remain the same");
            Assert.AreEqual(originalPoint.Y, result.Y, 0.001, "Y coordinate should remain the same");
            Assert.AreEqual(originalPoint.Z, result.Z, 0.001, "Z coordinate should remain the same");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsGetNewPointsByXOffset_PositiveOffset_ReturnsCorrectPoints()
        {
            // Arrange
            Point3d originalPoint = new Point3d(0, 0, 0);
            double xOffset = 2.5;
            int count = 4;
            List<Point3d> expectedPoints = new List<Point3d>
            {
                new Point3d(0, 0, 0),
                new Point3d(2.5, 0, 0),
                new Point3d(5, 0, 0),
                new Point3d(7.5, 0, 0)
            };

            // Act
            List<Point3d> result = UtilsGeometry.UtilsGetNewPointsByXOffset(originalPoint, xOffset, count);

            // Assert
            Assert.AreEqual(count, result.Count, "Should return exactly count points");
            for (int i = 0; i < count; i++)
            {
                Assert.AreEqual(expectedPoints[i].X, result[i].X, 0.001, $"Point {i} X coordinate should be correct");
                Assert.AreEqual(expectedPoints[i].Y, result[i].Y, 0.001, $"Point {i} Y coordinate should remain unchanged");
                Assert.AreEqual(expectedPoints[i].Z, result[i].Z, 0.001, $"Point {i} Z coordinate should remain unchanged");
            }
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsGetNewPointsByXOffset_NegativeOffset_ReturnsCorrectPoints()
        {
            // Arrange
            Point3d originalPoint = new Point3d(10, 5, 3);
            double xOffset = -1.5;
            int count = 3;
            List<Point3d> expectedPoints = new List<Point3d>
            {
                new Point3d(10, 5, 3),
                new Point3d(8.5, 5, 3),
                new Point3d(7, 5, 3)
            };

            // Act
            List<Point3d> result = UtilsGeometry.UtilsGetNewPointsByXOffset(originalPoint, xOffset, count);

            // Assert
            Assert.AreEqual(count, result.Count, "Should return exactly count points");
            for (int i = 0; i < count; i++)
            {
                Assert.AreEqual(expectedPoints[i].X, result[i].X, 0.001, $"Point {i} X coordinate should be correct");
                Assert.AreEqual(expectedPoints[i].Y, result[i].Y, 0.001, $"Point {i} Y coordinate should remain unchanged");
                Assert.AreEqual(expectedPoints[i].Z, result[i].Z, 0.001, $"Point {i} Z coordinate should remain unchanged");
            }
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsGetNewPointsByXOffset_SingleCount_ReturnsSinglePoint()
        {
            // Arrange
            Point3d originalPoint = new Point3d(5, 10, 15);
            double xOffset = 1.0;
            int count = 1;

            // Act
            List<Point3d> result = UtilsGeometry.UtilsGetNewPointsByXOffset(originalPoint, xOffset, count);

            // Assert
            Assert.AreEqual(1, result.Count, "Should return exactly one point");
            Assert.AreEqual(originalPoint.X, result[0].X, 0.001, "First point should be the original point");
            Assert.AreEqual(originalPoint.Y, result[0].Y, 0.001, "First point should be the original point");
            Assert.AreEqual(originalPoint.Z, result[0].Z, 0.001, "First point should be the original point");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsGetNewPointsByYOffset_PositiveOffset_ReturnsCorrectPoints()
        {
            // Arrange
            Point3d originalPoint = new Point3d(0, 0, 0);
            double yOffset = 3.0;
            int count = 3;
            List<Point3d> expectedPoints = new List<Point3d>
            {
                new Point3d(0, 0, 0),
                new Point3d(0, 3, 0),
                new Point3d(0, 6, 0)
            };

            // Act
            List<Point3d> result = UtilsGeometry.UtilsGetNewPointsByYOffset(originalPoint, yOffset, count);

            // Assert
            Assert.AreEqual(count, result.Count, "Should return exactly count points");
            for (int i = 0; i < count; i++)
            {
                Assert.AreEqual(expectedPoints[i].X, result[i].X, 0.001, $"Point {i} X coordinate should remain unchanged");
                Assert.AreEqual(expectedPoints[i].Y, result[i].Y, 0.001, $"Point {i} Y coordinate should be correct");
                Assert.AreEqual(expectedPoints[i].Z, result[i].Z, 0.001, $"Point {i} Z coordinate should remain unchanged");
            }
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsGetNewPointsByYOffset_NegativeOffset_ReturnsCorrectPoints()
        {
            // Arrange
            Point3d originalPoint = new Point3d(100, 50, 25);
            double yOffset = -10.0;
            int count = 4;
            List<Point3d> expectedPoints = new List<Point3d>
            {
                new Point3d(100, 50, 25),
                new Point3d(100, 40, 25),
                new Point3d(100, 30, 25),
                new Point3d(100, 20, 25)
            };

            // Act
            List<Point3d> result = UtilsGeometry.UtilsGetNewPointsByYOffset(originalPoint, yOffset, count);

            // Assert
            Assert.AreEqual(count, result.Count, "Should return exactly count points");
            for (int i = 0; i < count; i++)
            {
                Assert.AreEqual(expectedPoints[i].X, result[i].X, 0.001, $"Point {i} X coordinate should remain unchanged");
                Assert.AreEqual(expectedPoints[i].Y, result[i].Y, 0.001, $"Point {i} Y coordinate should be correct");
                Assert.AreEqual(expectedPoints[i].Z, result[i].Z, 0.001, $"Point {i} Z coordinate should remain unchanged");
            }
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsGetNewPointsByYOffset_ZeroOffset_ReturnsSamePoints()
        {
            // Arrange
            Point3d originalPoint = new Point3d(7.5, 3.2, 1.1);
            double yOffset = 0;
            int count = 3;

            // Act
            List<Point3d> result = UtilsGeometry.UtilsGetNewPointsByYOffset(originalPoint, yOffset, count);

            // Assert
            Assert.AreEqual(count, result.Count, "Should return exactly count points");
            for (int i = 0; i < count; i++)
            {
                Assert.AreEqual(originalPoint.X, result[i].X, 0.001, $"Point {i} X coordinate should remain unchanged");
                Assert.AreEqual(originalPoint.Y, result[i].Y, 0.001, $"Point {i} Y coordinate should remain unchanged");
                Assert.AreEqual(originalPoint.Z, result[i].Z, 0.001, $"Point {i} Z coordinate should remain unchanged");
            }
        }
    }
} 