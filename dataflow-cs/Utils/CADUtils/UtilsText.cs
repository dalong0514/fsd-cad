using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace dataflow_cs.Utils.CADUtils
{
    /// <summary>
    /// AutoCAD 文本工具类：提供创建与修改 DBText/MText 的常用方法
    /// </summary>
    public static class UtilsText
    {
        /// <summary>
        /// 在当前空间创建一个 DBText 文本
        /// </summary>
        /// <param name="text">文本内容</param>
        /// <param name="position">插入点</param>
        /// <param name="height">文字高度，默认 2.5</param>
        /// <param name="rotationRadians">旋转角度（弧度），默认 0</param>
        /// <param name="layerName">图层名，可选</param>
        /// <param name="textStyleName">文字样式名，可选</param>
        /// <param name="colorIndex">颜色索引，可选</param>
        /// <param name="transaction">外部事务，可选；若为空将使用当前顶层事务</param>
        /// <param name="widthFactor">宽度因子（字宽缩放），默认 1.0</param>
        /// <param name="horizontalMode">水平对齐方式，默认左对齐（Left/Center/Right）</param>
        /// <returns>新建 DBText 的 ObjectId；失败返回 ObjectId.Null</returns>
        public static ObjectId UtilsCreateDBText(
            string text,
            Point3d position,
            double height = 2.5,
            double rotationRadians = 0.0,
            string layerName = null,
            string textStyleName = null,
            short? colorIndex = null,
            double widthFactor = 1.0,
            TextHorizontalMode horizontalMode = TextHorizontalMode.TextLeft,
            Transaction transaction = null)
        {
            try
            {
                Database db = UtilsCADActive.Database;
                bool externalTransaction = transaction != null;
                Transaction tr = externalTransaction ? transaction : db.TransactionManager.TopTransaction;
                if (tr == null)
                {
                    UtilsCADActive.WriteMessage("\n错误：未提供有效的事务对象，且当前没有活动的事务。");
                    return ObjectId.Null;
                }

                BlockTableRecord currentSpace = tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite) as BlockTableRecord;

                using (DBText dbText = new DBText())
                {
                    dbText.SetDatabaseDefaults();
                    dbText.Position = position;
                    dbText.TextString = text ?? string.Empty;
                    dbText.Height = height;
                    dbText.Rotation = rotationRadians;

                    // 设置宽度因子与对齐方式
                    dbText.WidthFactor = widthFactor;
                    dbText.HorizontalMode = horizontalMode;
                    if (horizontalMode != TextHorizontalMode.TextLeft)
                    {
                        // 非左对齐需要设置 AlignmentPoint 作为对齐基点
                        dbText.AlignmentPoint = position;
                    }

                    if (!string.IsNullOrEmpty(layerName))
                    {
                        dbText.Layer = layerName;
                    }

                    if (colorIndex.HasValue)
                    {
                        dbText.ColorIndex = colorIndex.Value;
                    }

                    if (!string.IsNullOrEmpty(textStyleName))
                    {
                        ObjectId styleId = GetTextStyleId(textStyleName, tr);
                        if (!styleId.IsNull)
                        {
                            dbText.TextStyleId = styleId;
                        }
                    }

                    ObjectId id = currentSpace.AppendEntity(dbText);
                    tr.AddNewlyCreatedDBObject(dbText, true);
                    return id;
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n创建 DBText 时发生错误: {ex.Message}");
                return ObjectId.Null;
            }
        }

        /// <summary>
        /// 在当前空间创建一个 MText 文本
        /// </summary>
        /// <param name="contents">文本内容（支持多行/格式）</param>
        /// <param name="position">插入点</param>
        /// <param name="textHeight">文字高度，默认 2.5</param>
        /// <param name="rotationRadians">旋转角度（弧度），默认 0</param>
        /// <param name="width">参照宽度（包络宽度），可选；为 null 不限制</param>
        /// <param name="layerName">图层名，可选</param>
        /// <param name="textStyleName">文字样式名，可选</param>
        /// <param name="colorIndex">颜色索引，可选</param>
        /// <param name="transaction">外部事务，可选；若为空将使用当前顶层事务</param>
        /// <returns>新建 MText 的 ObjectId；失败返回 ObjectId.Null</returns>
        public static ObjectId UtilsCreateMText(
            string contents,
            Point3d position,
            double textHeight = 2.5,
            double rotationRadians = 0.0,
            double? width = null,
            string layerName = null,
            string textStyleName = null,
            short? colorIndex = null,
            Transaction transaction = null)
        {
            try
            {
                Database db = UtilsCADActive.Database;
                bool externalTransaction = transaction != null;
                Transaction tr = externalTransaction ? transaction : db.TransactionManager.TopTransaction;
                if (tr == null)
                {
                    UtilsCADActive.WriteMessage("\n错误：未提供有效的事务对象，且当前没有活动的事务。");
                    return ObjectId.Null;
                }

                BlockTableRecord currentSpace = tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite) as BlockTableRecord;

                using (MText mText = new MText())
                {
                    mText.SetDatabaseDefaults();
                    mText.Location = position;
                    mText.Contents = contents ?? string.Empty;
                    mText.TextHeight = textHeight;
                    mText.Rotation = rotationRadians;

                    if (width.HasValue && width.Value > 0)
                    {
                        mText.Width = width.Value;
                    }

                    if (!string.IsNullOrEmpty(layerName))
                    {
                        mText.Layer = layerName;
                    }

                    if (colorIndex.HasValue)
                    {
                        mText.ColorIndex = colorIndex.Value;
                    }

                    if (!string.IsNullOrEmpty(textStyleName))
                    {
                        ObjectId styleId = GetTextStyleId(textStyleName, tr);
                        if (!styleId.IsNull)
                        {
                            mText.TextStyleId = styleId;
                        }
                    }

                    ObjectId id = currentSpace.AppendEntity(mText);
                    tr.AddNewlyCreatedDBObject(mText, true);
                    return id;
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n创建 MText 时发生错误: {ex.Message}");
                return ObjectId.Null;
            }
        }

        /// <summary>
        /// 修改 DBText 的文本内容
        /// </summary>
        public static void UtilsSetDBTextContent(ObjectId textId, string newText)
        {
            try
            {
                DBText txt = textId.GetObject(OpenMode.ForWrite) as DBText;
                if (txt == null) return;
                txt.TextString = newText ?? string.Empty;
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n修改 DBText 内容失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 修改 MText 的文本内容
        /// </summary>
        public static void UtilsSetMTextContent(ObjectId mtextId, string newContents)
        {
            try
            {
                MText mt = mtextId.GetObject(OpenMode.ForWrite) as MText;
                if (mt == null) return;
                mt.Contents = newContents ?? string.Empty;
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n修改 MText 内容失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 修改文本实体(DBText/MText)的位置
        /// </summary>
        public static void UtilsSetTextPosition(ObjectId textOrMTextId, Point3d newPosition)
        {
            try
            {
                Entity ent = textOrMTextId.GetObject(OpenMode.ForWrite) as Entity;
                if (ent is DBText dbText)
                {
                    dbText.Position = newPosition;
                }
                else if (ent is MText mt)
                {
                    mt.Location = newPosition;
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n修改文本位置失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 修改文本实体(DBText/MText)的高度
        /// </summary>
        public static void UtilsSetTextHeight(ObjectId textOrMTextId, double newHeight)
        {
            try
            {
                Entity ent = textOrMTextId.GetObject(OpenMode.ForWrite) as Entity;
                if (ent is DBText dbText)
                {
                    dbText.Height = newHeight;
                }
                else if (ent is MText mt)
                {
                    mt.TextHeight = newHeight;
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n修改文本高度失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 修改文本实体(DBText/MText)的旋转角度（弧度）
        /// </summary>
        public static void UtilsSetTextRotation(ObjectId textOrMTextId, double rotationRadians)
        {
            try
            {
                Entity ent = textOrMTextId.GetObject(OpenMode.ForWrite) as Entity;
                if (ent is DBText dbText)
                {
                    dbText.Rotation = rotationRadians;
                }
                else if (ent is MText mt)
                {
                    mt.Rotation = rotationRadians;
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n修改文本旋转失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 修改文本实体(DBText/MText)的图层
        /// </summary>
        public static void UtilsSetTextLayer(ObjectId textOrMTextId, string layerName)
        {
            if (string.IsNullOrEmpty(layerName)) return;
            try
            {
                Entity ent = textOrMTextId.GetObject(OpenMode.ForWrite) as Entity;
                if (ent != null)
                {
                    ent.Layer = layerName;
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n修改文本图层失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 修改文本实体(DBText/MText)的颜色索引
        /// </summary>
        public static void UtilsSetTextColor(ObjectId textOrMTextId, short colorIndex)
        {
            try
            {
                Entity ent = textOrMTextId.GetObject(OpenMode.ForWrite) as Entity;
                if (ent != null)
                {
                    ent.ColorIndex = colorIndex;
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n修改文本颜色失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 修改文本实体(DBText/MText)的文字样式
        /// </summary>
        public static void UtilsSetTextStyle(ObjectId textOrMTextId, string textStyleName)
        {
            if (string.IsNullOrEmpty(textStyleName)) return;
            try
            {
                Database db = UtilsCADActive.Database;
                Transaction tr = db.TransactionManager.TopTransaction;
                if (tr == null)
                {
                    UtilsCADActive.WriteMessage("\n错误：设置文字样式需要在事务中调用。");
                    return;
                }

                ObjectId styleId = GetTextStyleId(textStyleName, tr);
                if (styleId.IsNull) return;

                Entity ent = textOrMTextId.GetObject(OpenMode.ForWrite) as Entity;
                if (ent is DBText dbText)
                {
                    dbText.TextStyleId = styleId;
                }
                else if (ent is MText mt)
                {
                    mt.TextStyleId = styleId;
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n修改文字样式失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 查找当前图中所有包含指定内容的 DBText 实体
        /// </summary>
        public static List<ObjectId> UtilsFindAllDBTextObjectIdsByContent(string contentPattern, bool exactMatch = false, bool useWildcard = false, bool ignoreCase = true)
        {
            try
            {
                var sel = UtilsSelectionSet.UtilsGetAllTextSelectionSet();
                List<ObjectId> result = new List<ObjectId>();
                if (!sel.IsSuccessful || sel.SelectionSet == null || sel.SelectionSet.Count == 0)
                {
                    return result;
                }

                var comparer = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                foreach (var id in sel.SelectionSet.GetObjectIds())
                {
                    DBText txt = id.GetObject(OpenMode.ForRead) as DBText;
                    if (txt == null) continue;
                    string s = txt.TextString ?? string.Empty;
                    if (IsTextMatch(s, contentPattern, exactMatch, useWildcard, comparer))
                    {
                        result.Add(id);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n查找 DBText 时出错: {ex.Message}");
                return new List<ObjectId>();
            }
        }

        /// <summary>
        /// 查找当前图中所有包含指定内容的 MText 实体
        /// </summary>
        public static List<ObjectId> UtilsFindAllMTextObjectIdsByContent(string contentPattern, bool exactMatch = false, bool useWildcard = false, bool ignoreCase = true)
        {
            try
            {
                var sel = UtilsSelectionSet.UtilsGetAllMTextSelectionSet();
                List<ObjectId> result = new List<ObjectId>();
                if (!sel.IsSuccessful || sel.SelectionSet == null || sel.SelectionSet.Count == 0)
                {
                    return result;
                }

                var comparer = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                foreach (var id in sel.SelectionSet.GetObjectIds())
                {
                    MText mt = id.GetObject(OpenMode.ForRead) as MText;
                    if (mt == null) continue;
                    string s = mt.Contents ?? string.Empty;
                    if (IsTextMatch(s, contentPattern, exactMatch, useWildcard, comparer))
                    {
                        result.Add(id);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n查找 MText 时出错: {ex.Message}");
                return new List<ObjectId>();
            }
        }

        /// <summary>
        /// 查找当前图中所有包含指定内容的文本（DBText 与 MText）
        /// </summary>
        public static List<ObjectId> UtilsFindAllTextObjectIdsByContent(string contentPattern, bool exactMatch = false, bool useWildcard = false, bool ignoreCase = true)
        {
            List<ObjectId> all = new List<ObjectId>();
            all.AddRange(UtilsFindAllDBTextObjectIdsByContent(contentPattern, exactMatch, useWildcard, ignoreCase));
            all.AddRange(UtilsFindAllMTextObjectIdsByContent(contentPattern, exactMatch, useWildcard, ignoreCase));
            return all.Distinct().ToList();
        }

        // ============== 私有辅助 ==============

        private static ObjectId GetTextStyleId(string textStyleName, Transaction tr)
        {
            if (string.IsNullOrEmpty(textStyleName)) return ObjectId.Null;
            try
            {
                Database db = UtilsCADActive.Database;
                TextStyleTable tst = tr.GetObject(db.TextStyleTableId, OpenMode.ForRead) as TextStyleTable;
                if (tst != null && tst.Has(textStyleName))
                {
                    return tst[textStyleName];
                }
            }
            catch (Exception ex)
            {
                UtilsCADActive.WriteMessage($"\n获取文字样式失败: {ex.Message}");
            }
            return ObjectId.Null;
        }

        private static bool IsTextMatch(string source, string pattern, bool exactMatch, bool useWildcard, StringComparison comparer)
        {
            if (pattern == null) pattern = string.Empty;
            if (source == null) source = string.Empty;

            if (useWildcard)
            {
                return IsWildcardMatch(source, pattern, comparer);
            }
            if (exactMatch)
            {
                return string.Equals(source, pattern, comparer);
            }
            return source.IndexOf(pattern, comparer) >= 0;
        }

        private static bool IsWildcardMatch(string text, string pattern, StringComparison comparer)
        {
            if (string.IsNullOrEmpty(pattern)) return false;

            // 简单的通配符匹配：将 * 转为任意长度，将 ? 转为单字符
            // 这里不引入正则，避免 .NET 4.0 可用性差异
            return WildcardMatch(text ?? string.Empty, pattern ?? string.Empty, comparer);
        }

        private static bool WildcardMatch(string text, string pattern, StringComparison comparer)
        {
            int ti = 0, pi = 0, starIdx = -1, match = 0;
            while (ti < text.Length)
            {
                if (pi < pattern.Length && (pattern[pi] == '?' || EqualsChar(text[ti], pattern[pi], comparer)))
                {
                    ti++; pi++;
                }
                else if (pi < pattern.Length && pattern[pi] == '*')
                {
                    starIdx = pi++;
                    match = ti;
                }
                else if (starIdx != -1)
                {
                    pi = starIdx + 1;
                    ti = ++match;
                }
                else
                {
                    return false;
                }
            }
            while (pi < pattern.Length && pattern[pi] == '*') pi++;
            return pi == pattern.Length;
        }

        private static bool EqualsChar(char a, char b, StringComparison comparer)
        {
            if (comparer == StringComparison.OrdinalIgnoreCase || comparer == StringComparison.InvariantCultureIgnoreCase)
            {
                return char.ToUpperInvariant(a) == char.ToUpperInvariant(b);
            }
            return a == b;
        }
    }
}


