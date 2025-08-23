using System;

namespace dataflow_cs.Utils.Helpers
{
    /// <summary>
    /// 异常处理工具类，提供AutoCAD错误代码的本地化处理
    /// </summary>
    public static class ExceptionHelper
    {
        /// <summary>
        /// 获取本地化的异常消息
        /// </summary>
        public static string GetExceptionMessage(Exception exception)
        {
            string message = exception.Message;
            
            // AutoCAD特定错误代码的本地化处理
            switch (message)
            {
                case "eOk": return "正确";
                case "eNotImplementedYet": return "功能尚未实现";
                case "eNotApplicable": return "操作不适用";
                case "eInvalidInput": return "无效输入";
                case "eOutOfMemory": return "内存不足";
                case "eOutOfDiskSpace": return "磁盘空间不足";
                case "eInvalidObjectId": return "无效的对象ID";
                case "eInvalidHandle": return "无效的句柄";
                case "eWrongObjectType": return "错误的对象类型";
                case "eObjectAlreadyInDb": return "对象已存在于数据库中";
                case "eObjectNotInDb": return "对象不存在于数据库中";
                case "eAtMaxViewports": return "已达到最大视口数量";
                case "eInvalidViewportId": return "无效的视口ID";
                case "eCantChangeActiveViewport": return "无法更改活动视口";
                case "eViewportNotActive": return "视口未激活";
                case "eCantDeleteActiveViewport": return "无法删除活动视口";
                case "eCantOpenFile": return "无法打开文件";
                case "eCantCreateFile": return "无法创建文件";
                case "eCantReadFile": return "无法读取文件";
                case "eCantWriteFile": return "无法写入文件";
                case "eFileAlreadyOpen": return "文件已打开";
                case "eFileNotOpen": return "文件未打开";
                case "eFileLocked": return "文件被锁定";
                case "eFileNotFound": return "文件未找到";
                case "eFileAccessDenied": return "文件访问被拒绝";
                case "eFileSharingViolation": return "文件共享冲突";
                case "eFileTooManyOpen": return "打开文件过多";
                case "eFileInvalidName": return "无效的文件名";
                case "eFileInvalidPath": return "无效的文件路径";
                case "eFileInvalidDrive": return "无效的驱动器";
                case "eFileInvalidExtension": return "无效的文件扩展名";
                case "eFileReadOnly": return "文件只读";
                case "eFileWriteProtected": return "文件写保护";
                case "eFileDiskFull": return "磁盘已满";
                case "eFileSeekError": return "文件寻址错误";
                case "eFileGeneralFailure": return "文件操作一般性失败";
                case "eBadDxfSequence": return "错误的DXF序列";
                case "eDxfInvalidBlockName": return "无效的块名称";
                case "eDxfInvalidEntityType": return "无效的实体类型";
                case "eDxfInvalidGroupCode": return "无效的组码";
                case "eDxfInvalidValue": return "无效的值";
                case "eDxfUnexpectedEnd": return "意外的DXF结束";
                case "eDxfBadString": return "错误的DXF字符串";
                case "eDxfBadBinary": return "错误的DXF二进制数据";
                case "eDxfBadReal": return "错误的DXF实数";
                case "eDxfBadInt": return "错误的DXF整数";
                case "eDxfBadLong": return "错误的DXF长整数";
                case "eDxfBadHandle": return "错误的DXF句柄";
                case "eDxfBadObjectId": return "错误的DXF对象ID";
                case "eDxfBadPoint": return "错误的DXF点";
                case "eDxfBadVector": return "错误的DXF向量";
                case "eDxfBadMatrix": return "错误的DXF矩阵";
                case "eDxfBadTransform": return "错误的DXF变换";
                case "eDxfBadExtents": return "错误的DXF范围";
                case "eDxfBadViewport": return "错误的DXF视口";
                case "eDxfBadView": return "错误的DXF视图";
                case "eDxfBadUcs": return "错误的DXF用户坐标系";
                case "eDxfBadDimension": return "错误的DXF标注";
                case "eDxfBadMText": return "错误的DXF多行文字";
                case "eDxfBadHatch": return "错误的DXF填充";
                case "eDxfBadXRecord": return "错误的DXF扩展记录";
                case "eDxfBadDictionary": return "错误的DXF字典";
                case "eDxfBadXData": return "错误的DXF扩展数据";
                case "eDxfBadReactors": return "错误的DXF反应器";
                case "eDxfBadAcDbObject": return "错误的AcDbObject";
                case "eDxfBadAcDbEntity": return "错误的AcDbEntity";
                case "eDxfBadAcDbCurve": return "错误的AcDbCurve";
                case "eDxfBadAcDbSurface": return "错误的AcDbSurface";
                case "eDxfBadAcDbRegion": return "错误的AcDbRegion";
                case "eDxfBadAcDbBody": return "错误的AcDbBody";
                case "eDxfBadAcDb3dSolid": return "错误的AcDb3dSolid";
                case "eDxfBadAcDb2dSolid": return "错误的AcDb2dSolid";
                case "eDxfBadAcDbTrace": return "错误的AcDbTrace";
                case "eDxfBadAcDbShape": return "错误的AcDbShape";
                case "eDxfBadAcDbText": return "错误的AcDbText";
                case "eDxfBadAcDbMText": return "错误的AcDbMText";
                case "eDxfBadAcDbAttribute": return "错误的AcDbAttribute";
                case "eDxfBadAcDbAttributeDefinition": return "错误的AcDbAttributeDefinition";
                case "eDxfBadAcDbBlockReference": return "错误的AcDbBlockReference";
                case "eDxfBadAcDbBlockTableRecord": return "错误的AcDbBlockTableRecord";
                case "eDxfBadAcDbDimension": return "错误的AcDbDimension";
                case "eDxfBadAcDbLeader": return "错误的AcDbLeader";
                case "eDxfBadAcDbHatch": return "错误的AcDbHatch";
                case "eDxfBadAcDbViewport": return "错误的AcDbViewport";
                case "eDxfBadAcDbViewportTableRecord": return "错误的AcDbViewportTableRecord";
                case "eDxfBadAcDbViewTableRecord": return "错误的AcDbViewTableRecord";
                case "eDxfBadAcDbUcsTableRecord": return "错误的AcDbUcsTableRecord";
                case "eDxfBadAcDbLinetypeTableRecord": return "错误的AcDbLinetypeTableRecord";
                case "eDxfBadAcDbLayerTableRecord": return "错误的AcDbLayerTableRecord";
                case "eDxfBadAcDbTextStyleTableRecord": return "错误的AcDbTextStyleTableRecord";
                case "eDxfBadAcDbDimStyleTableRecord": return "错误的AcDbDimStyleTableRecord";
                case "eDxfBadAcDbRegAppTableRecord": return "错误的AcDbRegAppTableRecord";
                case "eDxfBadAcDbViewportEntity": return "错误的AcDbViewportEntity";
                case "eDxfBadAcDbRasterImage": return "错误的AcDbRasterImage";
                case "eDxfBadAcDbUnderlay": return "错误的AcDbUnderlay";
                case "eDxfBadAcDbUnderlayDefinition": return "错误的AcDbUnderlayDefinition";
                case "eDxfBadAcDbUnderlayReference": return "错误的AcDbUnderlayReference";
                case "eDxfBadAcDbTable": return "错误的AcDbTable";
                case "eDxfBadAcDbTableStyle": return "错误的AcDbTableStyle";
                case "eDxfBadAcDbTableContent": return "错误的AcDbTableContent";
                case "eDxfBadAcDbCell": return "错误的AcDbCell";
                case "eDxfBadAcDbCellRange": return "错误的AcDbCellRange";
                case "eDxfBadAcDbCellStyle": return "错误的AcDbCellStyle";
                case "eDxfBadAcDbDataTable": return "错误的AcDbDataTable";
                case "eDxfBadAcDbDataCell": return "错误的AcDbDataCell";
                case "eDxfBadAcDbDataCellRange": return "错误的AcDbDataCellRange";
                case "eDxfBadAcDbDataCellStyle": return "错误的AcDbDataCellStyle";
                case "eDxfBadAcDbDataTableStyle": return "错误的AcDbDataTableStyle";
                case "eDxfBadAcDbDataTableContent": return "错误的AcDbDataTableContent";
                case "eDxfBadAcDbDataTable": return "错误的AcDbDataTable";
                case "eDxfBadAcDbDataCell": return "错误的AcDbDataCell";
                case "eDxfBadAcDbDataCellRange": return "错误的AcDbDataCellRange";
                case "eDxfBadAcDbDataCellStyle": return "错误的AcDbDataCellStyle";
                case "eDxfBadAcDbDataTableStyle": return "错误的AcDbDataTableStyle";
                case "eDxfBadAcDbDataTableContent": return "错误的AcDbDataTableContent";
                
                // 添加更多AutoCAD错误代码的本地化处理...
                default:
                    return $"{message}";
            }
        }
    }
}