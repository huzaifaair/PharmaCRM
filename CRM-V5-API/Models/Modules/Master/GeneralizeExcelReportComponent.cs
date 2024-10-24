using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using OfficeOpenXml;
using Softronic.ERP.DbCommon;
using OfficeOpenXml.Style;
using System.IO;
using System.Drawing;
using System;
using System.IO;
using System.Net.Mime;
using System.Net.Http.Headers;
using static StackExchange.Redis.Role;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using Azure.Storage.Blobs.Models;

namespace CRM_V5_API.Models.Modules.Master
{
    public class GeneralizeExcelReportComponent
    {

        
        public static void AddDetailDataWithHeaderWithoutSharingAllocation(ExcelWorksheet worksheet, DataTable GeneralDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Share Bircks without Share Allocation";
            worksheet.Cells["C1"].Value = "UserID";
            worksheet.Cells["D1"].Value = EntUser;
            worksheet.Cells["C2"].Value = "Terminal";
            worksheet.Cells["D2"].Value = EntTerm;
            worksheet.Cells["C3"].Value = "Print Date:";
            worksheet.Cells["D3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev3.ReportLabel(worksheet, 1, 1, 1, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 2, 1, 2, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 3, 1, 3, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 4, 1, 4, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 1, 6, 1, 6);
            ExcelReportStylev3.ReportLabel(worksheet, 2, 6, 2, 6);
            ExcelReportStylev3.ReportLabel(worksheet, 3, 6, 3, 6);


            ExcelReportStylev3.ReportValue(worksheet, 1, 2, 1, 2);
            ExcelReportStylev3.ReportValue(worksheet, 2, 2, 2, 2);
            ExcelReportStylev3.ReportValue(worksheet, 3, 2, 3, 2);
            ExcelReportStylev3.ReportValue(worksheet, 4, 2, 4, 2);
            ExcelReportStylev3.ReportValue(worksheet, 1, 7, 1, 7);
            ExcelReportStylev3.ReportValue(worksheet, 2, 7, 2, 7);
            ExcelReportStylev3.ReportValue(worksheet, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;

            using (ExcelRange rng = worksheet.Cells[4 + 1, 1, dataStartRow + GeneralDT.Rows.Count - 1, GeneralDT.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = GeneralDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, GeneralDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, GeneralDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, GeneralDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, GeneralDT.Columns.Count].AutoFilter = true;
            for (int i = 0; i < GeneralDT.Columns.Count; i++)
            {
                string columnName = GeneralDT.Columns[i].ColumnName;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                colPos++;
            }



            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < GeneralDT.Rows.Count; i++)
            {

                for (int j = 0; j < GeneralDT.Columns.Count; j++)
                {

                    worksheet.Cells[rowPos, j + 1].Value = GeneralDT.Rows[i][j];
                    worksheet.Cells[rowPos, j + 1].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, j + 1].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, j + 1].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, j + 1].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                }
                rowPos++;
            }


            worksheet.Cells.AutoFitColumns();


            using (ExcelRange rng = worksheet.Cells[rowPos, 1, rowPos + 1000, GeneralDT.Columns.Count])
            {
                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }
        public static class ExcelReportStylev3
        {


            public static void ReportHeaderPanelBackground(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
                    rng.Style.Font.Size = 8;
                }
            }

            public static void ReportLabel(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportValue(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportDataHeader(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.WrapText = true;
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    rng.Style.Font.Color.SetColor(Color.White);
                }

            }


            public static void ReportData(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                }


            }

        }


    }
}
