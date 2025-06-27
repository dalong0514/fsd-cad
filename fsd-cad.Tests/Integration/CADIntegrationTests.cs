using Microsoft.VisualStudio.TestTools.UnitTesting;
using dataflow_cs.Utils.CADUtils;
using fsd_cad.Tests.Helpers;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.ApplicationServices;
using Newtonsoft.Json.Linq;
using System;

namespace fsd_cad.Tests.Integration
{
    /// <summary>
    /// CAD集成测试类 - 需要完整的AutoCAD环境
    /// 注意：这些测试只能在AutoCAD上下文中运行
    /// </summary>
    [TestClass]
    public class CADIntegrationTests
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
    }
} 