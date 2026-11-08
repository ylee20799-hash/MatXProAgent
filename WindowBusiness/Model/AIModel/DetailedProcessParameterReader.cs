using System;
using System.Linq;
using System.Text;
using OfficeOpenXml;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    DetailedProcessParameterReader
    ///功能描述:  封装详细处理流程参数读取器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装详细处理流程参数读取器的数据及相关操作
    /// </summary>
    public partial class DetailedProcessParameterReader
    {
        /*****************************************************************************
        ///类名称:    StepData
        ///功能描述:  封装步骤数据的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装步骤数据的数据及相关操作
        /// </summary>
        public class StepData
        {
            /// <summary>
            /// 获取或设置步骤名称
            /// </summary>
            public string StepName { get; set; }
            /// <summary>
            /// 获取或设置参数
            /// </summary>
            public Dictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();
        }

        /*****************************************************************************
        ///类名称:    SampleProcessData
        ///功能描述:  封装样本处理流程数据的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装样本处理流程数据的数据及相关操作
        /// </summary>
        public class SampleProcessData
        {
            /// <summary>
            /// 获取或设置样本编号
            /// </summary>
            public int SampleNumber { get; set; }
            /// <summary>
            /// 获取或设置步骤
            /// </summary>
            public List<StepData> Steps { get; set; } = new List<StepData>();
        }

        /*****************************************************************************
        ///类名称:    SampleRecipe
        ///功能描述:  封装样本配方的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装样本配方的数据及相关操作
        /// </summary>
        public class SampleRecipe
        {
            /// <summary>
            /// 获取或设置列名称
            /// </summary>
            public string ColumnName { get; set; }
            /// <summary>
            /// 获取或设置实验器皿
            /// </summary>
            public List<string> Labware { get; set; } = new List<string>();
            /// <summary>
            /// 获取或设置列元素
            /// </summary>
            public List<string> ColumnElemnt { get; set; } = new List<string>();
        }
        /// <summary>
        /// 读取详细处理流程参数
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="ReadSheetName">读取工作表名称</param>
        public List<SampleProcessData> ReadDetailedProcessParameters(string filePath, string ReadSheetName)
        {
            var results = new List<SampleProcessData>();
            var headerResults = ReadHeaderTemplate(filePath, ReadSheetName);
            if (headerResults != null) return headerResults;

            ExcelPackage.License.SetNonCommercialPersonal("yly");

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {


                if (ReadSheetName == "Process_Parameters")
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    ExcelRange processParamsCell = FindCell(worksheet, "Process_Parameters");
                    if (processParamsCell == null) return results;
                    int processParamsRow = processParamsCell.Start.Row;
                    int processParamsCol = processParamsCell.Start.Column;
                    var stepHeaders = FindStepHeaders(worksheet, processParamsRow, processParamsCol, ReadSheetName);
                    var stepParameters = MapStepParameters(worksheet, stepHeaders, ReadSheetName);
                    ReadSampleData(worksheet, stepParameters, results);
                }
                else if (ReadSheetName == "Process_Config")
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                    ExcelRange processParamsCell = FindCell(worksheet, "Process_Config");
                    if (processParamsCell == null) return results;
                    int processParamsRow = processParamsCell.Start.Row;
                    int processParamsCol = processParamsCell.Start.Column;
                    var stepHeaders = FindStepHeaders(worksheet, processParamsRow, processParamsCol, ReadSheetName);
                    var stepParameters = MapStepParameters(worksheet, stepHeaders, ReadSheetName);
                    ReadSampleData(worksheet, stepParameters, results);
                }
            }
            return results;
        }
        /// <summary>
        /// 读取详细配方配置
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="ReadSheetName">读取工作表名称</param>
        public List<SampleRecipe> ReadDetailedRecipeConfig(string filePath, string ReadSheetName)
        {
            var results = new List<SampleRecipe>();

            ExcelPackage.License.SetNonCommercialPersonal("yly");
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {

                ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                ExcelRange processParamsCell = FindCell(worksheet, "Recipe_Config");
                if (processParamsCell == null) return results;
                int processParamsRow = processParamsCell.Start.Row;
                int processParamsCol = processParamsCell.Start.Column;
                var stepHeaders = FindRecipeHeaders(worksheet, processParamsRow, processParamsCol, ReadSheetName);
                var stepParameters = MapStepParameters(worksheet, stepHeaders, ReadSheetName);
                ReadRecipeData(worksheet, stepParameters, results);
            }
            return results;
        }
        /// <summary>
        /// 查找单元格
        /// </summary>
        /// <param name="worksheet">工作表</param>
        /// <param name="searchText">搜索文本</param>
        private ExcelRange FindCell(ExcelWorksheet worksheet, string searchText)
        {
            for (int row = 1; row <= worksheet.Dimension.End.Row; row++)
            {
                for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                {
                    if (worksheet.Cells[row, col].Text.Trim() == searchText)
                        return worksheet.Cells[row, col];
                }
            }
            return null;
        }

        /// <summary>
        /// 查找步骤标题头
        /// </summary>
        /// <param name="worksheet">工作表</param>
        /// <param name="startRow">启动行</param>
        /// <param name="startCol">启动列</param>
        /// <param name="ReadSheetName">读取工作表名称</param>
        private Dictionary<string, (int Col, int EndCol)> FindStepHeaders(ExcelWorksheet worksheet, int startRow, int startCol, string ReadSheetName)
        {
            var stepHeaders = new Dictionary<string, (int, int)>();

            // 在Process_Parameters下方查找Step标题
            for (int row = startRow + 1; row <= startRow + 3; row++)
            {
                for (int col = startCol; col <= worksheet.Dimension.End.Column; col++)
                {
                    var cellValue = worksheet.Cells[row, col].Text.Trim();
                    if (IsStepHeader(cellValue))
                    {
                        // 确定这个Step的列范围
                        int endCol = FindStepEndColumn(worksheet, row, col, ReadSheetName);
                        stepHeaders[cellValue] = (col, endCol);
                        col = endCol; // 跳到下一个Step
                    }
                }
            }

            return stepHeaders;
        }
        /// <summary>
        /// 查找配方标题头
        /// </summary>
        /// <param name="worksheet">工作表</param>
        /// <param name="startRow">启动行</param>
        /// <param name="startCol">启动列</param>
        /// <param name="ReadSheetName">读取工作表名称</param>
        private Dictionary<string, (int Col, int EndCol)> FindRecipeHeaders(ExcelWorksheet worksheet, int startRow, int startCol, string ReadSheetName)
        {
            var stepHeaders = new Dictionary<string, (int, int)>();

            // 在Process_Parameters下方查找Step标题
            for (int row = startRow + 1; row <= startRow + 3; row++)
            {
                for (int col = startCol; col <= worksheet.Dimension.End.Column; col++)
                {
                    var cellValue = worksheet.Cells[row, col].Text.Trim();
                    if (IsRecipeHeader(cellValue))
                    {
                        if (cellValue == "Destination")
                        {
                            stepHeaders[cellValue] = (col, col + 1);
                            break;
                        }
                        // 确定这个Step的列范围
                        int endCol = FindStepEndColumn(worksheet, row, col, ReadSheetName);
                        stepHeaders[cellValue] = (col, endCol);
                        col = endCol; // 跳到下一个Step
                    }
                }
            }

            return stepHeaders;
        }
        /// <summary>
        /// 判断是否配方标题头
        /// </summary>
        /// <param name="cellValue">单元格值</param>
        private bool IsRecipeHeader(string cellValue)
        {
            return string.Equals(cellValue, "Source", StringComparison.OrdinalIgnoreCase)
                || string.Equals(cellValue, "Destination", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 判断是否步骤标题头
        /// </summary>
        /// <param name="cellValue">单元格值</param>
        private bool IsStepHeader(string cellValue)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(cellValue,
                @"^Step\s*[\.\s]*\d+", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 查找步骤结束列
        /// </summary>
        /// <param name="worksheet">工作表</param>
        /// <param name="row">行</param>
        /// <param name="startCol">启动列</param>
        /// <param name="ReadSheetName">读取工作表名称</param>
        private int FindStepEndColumn(ExcelWorksheet worksheet, int row, int startCol, string ReadSheetName)
        {
            // 查找下一个Step标题或空单元格
            for (int col = startCol; col <= worksheet.Dimension.End.Column; col++)
            {
                var cellValue = worksheet.Cells[row, col].Text.Trim();
                var cellValue1 = worksheet.Cells[row, col + 1].Text.Trim();
                var cellValueNext2Col = worksheet.Cells[row, col + 2].Text.Trim();
                var cellValueNextRow = worksheet.Cells[row + 1, col].Text.Trim();
                if (IsStepHeader(cellValue) && IsStepHeader(cellValue1) || IsRecipeHeader(cellValue) && IsRecipeHeader(cellValue1))
                {
                    return col;
                }
                if (ReadSheetName == "Process_Parameters")
                {
                    switch (cellValueNextRow)
                    {
                        case "SpinCoat":
                            return col + 3;
                        case "Second_Annealing":
                        case "Frist_Annealing":
                            return col + 1;
                    }
                }
                else if (ReadSheetName == "Process_Config")
                {
                    switch (cellValueNextRow)
                    {
                        case "Aspirate":
                            return col + 1;
                        case "Antisolvent_Aspirate":
                            return col + 1;
                    }
                }
                else if (ReadSheetName == "Recipe_Config")
                {
                    if (cellValue == "Destination")
                    {
                        return col - 1;
                    }
                }
            }
            return worksheet.Dimension.End.Column;
        }

        /// <summary>
        /// 映射步骤参数
        /// </summary>
        /// <param name="worksheet">工作表</param>
        /// <param name="stepHeaders">步骤标题头</param>
        /// <param name="ReadSheetName">读取工作表名称</param>
        private Dictionary<string, Dictionary<string, int>> MapStepParameters(ExcelWorksheet worksheet,
            Dictionary<string, (int Col, int EndCol)> stepHeaders, string ReadSheetName)
        {
            var stepParameters = new Dictionary<string, Dictionary<string, int>>();


            foreach (var step in stepHeaders)
            {
                var stepName = step.Key;
                int startCol = step.Value.Col;
                int endCol = step.Value.EndCol;
                var ParamName = string.Empty;
                var parameters = new Dictionary<string, int>();
                int i = 0;

                for (int rowOffset = 1; rowOffset <= 3; rowOffset++)
                {
                    int currentRow = FindStepHeaderRow(worksheet, stepName) + rowOffset;

                    for (int col = startCol; col <= endCol; col++)
                    {
                        var paramName = worksheet.Cells[currentRow, col].Text.Trim();
                        if (!string.IsNullOrEmpty(paramName))
                        {
                            ParamName = paramName;
                        }
                        if (!parameters.ContainsValue(col))
                        {
                            if (ReadSheetName == "Process_Parameters")
                            {
                                if (ParamName == "SpinCoat" || ParamName == "Frist_Annealing" || ParamName == "Second_Annealing")
                                {
                                    parameters[ParamName + i.ToString()] = col; i++;
                                }
                                else
                                {
                                    parameters[ParamName] = col;
                                }
                            }
                            else if (ReadSheetName == "Process_Config")
                            {
                                if (ParamName == "Aspirate" || ParamName == "Antisolvent_Aspirate")
                                {
                                    parameters[ParamName + i.ToString()] = col; i++;
                                }
                                else
                                {
                                    parameters[ParamName] = col;
                                }
                            }
                            else if (ReadSheetName == "Recipe_Config")
                            {
                                if (ParamName != null && paramName == null || ParamName != null && paramName != null)
                                {
                                    parameters[ParamName + i.ToString()] = col; i++;
                                }
                            }
                        }
                    }
                }

                stepParameters[stepName] = parameters;
            }

            return stepParameters;
        }

        /// <summary>
        /// 查找步骤标题头行
        /// </summary>
        /// <param name="worksheet">工作表</param>
        /// <param name="stepName">步骤名称</param>
        private int FindStepHeaderRow(ExcelWorksheet worksheet, string stepName)
        {
            for (int row = 1; row <= worksheet.Dimension.End.Row; row++)
            {
                for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                {
                    if (worksheet.Cells[row, col].Text.Trim() == stepName)
                        return row;
                }
            }
            return -1;
        }

        /// <summary>
        /// 读取样本数据
        /// </summary>
        /// <param name="worksheet">工作表</param>
        /// <param name="stepParameters">步骤参数</param>
        /// <param name="results">结果</param>
        private void ReadSampleData(ExcelWorksheet worksheet,
            Dictionary<string, Dictionary<string, int>> stepParameters,
            List<SampleProcessData> results)
        {
            // 查找数据开始行（Sample_Number列有数据的行）
            int dataStartRow = FindDataStartRow(worksheet);

            for (int row = dataStartRow; row <= worksheet.Dimension.End.Row; row++)
            {
                var sampleNumberCell = worksheet.Cells[row, 1].Text;
                if (string.IsNullOrEmpty(sampleNumberCell) || !int.TryParse(sampleNumberCell, out int sampleNumber))
                    continue;

                var sampleData = new SampleProcessData { SampleNumber = sampleNumber };

                foreach (var step in stepParameters)
                {
                    var stepData = new StepData { StepName = step.Key };

                    foreach (var parameter in step.Value)
                    {
                        var paramValue = worksheet.Cells[row, parameter.Value].Text;
                        stepData.Parameters[parameter.Key] = paramValue;
                    }

                    sampleData.Steps.Add(stepData);
                }

                results.Add(sampleData);
            }
        }
        /// <summary>
        /// 读取配方数据
        /// </summary>
        /// <param name="worksheet">工作表</param>
        /// <param name="stepParameters">步骤参数</param>
        /// <param name="results">结果</param>
        private void ReadRecipeData(ExcelWorksheet worksheet,
            Dictionary<string, Dictionary<string, int>> stepParameters,
            List<SampleRecipe> results)
        {
            // 查找数据开始行（Sample_Number列有数据的行）
            int dataStartRow = FindDataStartRow(worksheet);

            //for (int row = dataStartRow; row <= worksheet.Dimension.End.Row; row++)
            //{
            //    var sampleNumberCell = worksheet.Cells[row, 1].Text;
            //    if (string.IsNullOrEmpty(sampleNumberCell) || !int.TryParse(sampleNumberCell, out int sampleNumber))
            //        continue;

            //    var sampleData = new SampleProcessData { SampleNumber = sampleNumber };

            foreach (var step in stepParameters)
            {
                foreach (var parameter in step.Value)
                {
                    SampleRecipe sampleRecipe = new SampleRecipe();
                    sampleRecipe.ColumnName = parameter.Key;
                    for (int row1 = dataStartRow; row1 <= worksheet.Dimension.End.Row; row1++)
                    {
                        if (worksheet.Cells[row1, parameter.Value].Text != "")
                        { sampleRecipe.ColumnElemnt.Add(worksheet.Cells[row1, parameter.Value].Text); }
                    }
                    results.Add(sampleRecipe);
                }
            }

            //  results.Add(sampleData);
            //          }
        }
        /// <summary>
        /// 读取配方样本数据
        /// </summary>
        /// <param name="worksheet">工作表</param>
        /// <param name="stepParameters">步骤参数</param>
        /// <param name="results">结果</param>
        private void ReadRecipeSampleData(ExcelWorksheet worksheet,
            Dictionary<string, Dictionary<string, int>> stepParameters,
            List<SampleProcessData> results)
        {
            // 查找数据开始行（Sample_Number列有数据的行）
            int dataStartRow = FindDataStartRow(worksheet);

            for (int row = dataStartRow; row <= worksheet.Dimension.End.Row; row++)
            {
                var sampleNumberCell = worksheet.Cells[row, 1].Text;
                if (string.IsNullOrEmpty(sampleNumberCell) || !int.TryParse(sampleNumberCell, out int sampleNumber))
                    continue;

                var sampleData = new SampleProcessData { SampleNumber = sampleNumber };

                foreach (var step in stepParameters)
                {
                    var stepData = new StepData { StepName = step.Key };

                    foreach (var parameter in step.Value)
                    {
                        var paramValue = worksheet.Cells[row, parameter.Value].Text;
                        stepData.Parameters[parameter.Key] = paramValue;
                    }

                    sampleData.Steps.Add(stepData);
                }

                results.Add(sampleData);
            }
        }
        /// <summary>
        /// 查找数据启动行
        /// </summary>
        /// <param name="worksheet">工作表</param>
        private int FindDataStartRow(ExcelWorksheet worksheet)
        {
            for (int row = 1; row <= worksheet.Dimension.End.Row; row++)
            {
                if (int.TryParse(worksheet.Cells[row, 1].Text, out _))
                    return row;
            }
            return 1;
        }
    }
}
