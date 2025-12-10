using OfficeOpenXml;
using System.Reflection;
using LicenseContext = OfficeOpenXml.LicenseContext;
namespace eNiwarn.Models
{
    public static class ExcelExportHelper
    {
        public static byte[] ExportToExcel<T>(IEnumerable<T> data,Dictionary<string, string> columnMappings = null,string reportTitle = null)
        {
            IEnumerable<PropertyInfo> properties;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Report");

            int startRow = 1;

            // Add status row if title is provided
            if (!string.IsNullOrEmpty(reportTitle))
            {
                worksheet.Cells[startRow, 1].Value = reportTitle+" Grievances";
                worksheet.Cells[startRow, 1, startRow, (columnMappings?.Count ?? typeof(T).GetProperties().Length)]
                    .Merge = true; // Merge all header columns
                worksheet.Cells[startRow, 1].Style.Font.Bold = true;
                worksheet.Cells[startRow, 1].Style.Font.Size = 14;
                startRow++;
            }

            if (columnMappings == null)
                properties = typeof(T).GetProperties();
            else
                properties = typeof(T).GetProperties().Where(p => columnMappings.ContainsKey(p.Name)).ToList();

            // Add headers
            int colIndex = 1;
            foreach (var prop in properties)
            {
                worksheet.Cells[startRow, colIndex].Value = columnMappings != null && columnMappings.TryGetValue(prop.Name, out string displayName)
                    ? displayName
                    : prop.Name;
                worksheet.Cells[startRow, colIndex].Style.Font.Bold = true;
                colIndex++;
            }

            // Add data
            int rowIndex = startRow + 1;
            foreach (var item in data)
            {
                colIndex = 1;
                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item, null);
                    worksheet.Cells[rowIndex, colIndex].Value = value;
                    colIndex++;
                }
                rowIndex++;
            }

            return package.GetAsByteArray();
        }

        //public static byte[] ExportToExcel<T>(IEnumerable<T> data, Dictionary<string, string> columnMappings = null)
        //{
        //    IEnumerable<PropertyInfo> properties;
        //    ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Required for EPPlus 5+
        //    using var package = new ExcelPackage();
        //    var worksheet = package.Workbook.Worksheets.Add("Report");
        //    if (columnMappings == null)
        //        properties = typeof(T).GetProperties();
        //    else
        //        properties = typeof(T).GetProperties().Where(p => columnMappings.ContainsKey(p.Name)).ToList();
        //    int colIndex = 1;
        //    // Add Headers
        //    foreach (var prop in properties)
        //    {
        //        if (columnMappings != null && columnMappings.TryGetValue(prop.Name, out string displayName))
        //        {
        //            worksheet.Cells[1, colIndex].Value = displayName;
        //        }
        //        else
        //        {
        //            worksheet.Cells[1, colIndex].Value = prop.Name;
        //        }
        //        colIndex++;
        //    }

        //    // Add Data Rows
        //    int rowIndex = 2;
        //    foreach (var item in data)
        //    {
        //        colIndex = 1;
        //        foreach (var prop in properties)
        //        {
        //            var value = prop.GetValue(item, null);
        //            worksheet.Cells[rowIndex, colIndex].Value = value;
        //            colIndex++;
        //        }
        //        rowIndex++;
        //    }

        //    return package.GetAsByteArray();
        //}
    }
}
