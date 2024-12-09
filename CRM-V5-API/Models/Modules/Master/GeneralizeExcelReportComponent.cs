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


        public static void AddDetailDataWithHeaderWithoutSharingAllocation(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Unallocated Bricks";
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

            using (ExcelRange rng = worksheet.Cells[4 + 1, 1, dataStartRow + TerritoryDT.Rows.Count - 1, TerritoryDT.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;

            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;

                if (columnName == "CountBrickID")
                {
                    continue;
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                colPos++;
            }
            for (int i = 1; i <= TerritoryDT.Columns.Count; i++)
            {
                worksheet.Column(i).Width = 20;
            }
            worksheet.Cells[dtheaderRowCount + 3, 1].LoadFromDataTable(TerritoryDT, false); // Bulk load data

            //worksheet.View.ShowGridLines = false;

            using (ExcelRange rng = worksheet.Cells[dtheaderRowCount + 3, 1, dtheaderRowCount + TerritoryDT.Rows.Count, TerritoryDT.Columns.Count])
            {
                rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            }

            // worksheet.Cells[rowPos, 1, rowPos + 1000, TerritoryDT.Columns.Count].Style.Border.Top.Style = ExcelBorderStyle.None;
        }


        public static void AddDetailDataWithHeaderDistributorSale(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Distributor Sales";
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
            int dataEndRow = dataStartRow + TerritoryDT.Rows.Count - 1;

            
            if (TerritoryDT.Columns.Contains("TeamID"))
            {
                int teamIdColumn = TerritoryDT.Columns["TeamID"].Ordinal + 1;
                using (ExcelRange teamIdCells = worksheet.Cells[dataStartRow, teamIdColumn, dataEndRow, teamIdColumn])
                {
                    teamIdCells.Style.Numberformat.Format = "#";
                }
            }

            
            for (int col = 1; col <= TerritoryDT.Columns.Count; col++)
            {
                if (TerritoryDT.Columns[col - 1].ColumnName != "TeamID")  
                {
                    using (ExcelRange rng = worksheet.Cells[dataStartRow, col, dataEndRow, col])
                    {
                        rng.Style.Numberformat.Format = "#,##0.00";
                    }
                }
            }


            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;

            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;

                if (columnName == "CountBrickID")
                {
                    continue;
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                colPos++;
            }
            for (int i = 1; i <= TerritoryDT.Columns.Count; i++)
            {
                worksheet.Column(i).Width = 20;
            }
            worksheet.Cells[dtheaderRowCount + 3, 1].LoadFromDataTable(TerritoryDT, false); // Bulk load data

            //worksheet.View.ShowGridLines = false;

            //using (ExcelRange rng = worksheet.Cells[dtheaderRowCount + 3, 1, dtheaderRowCount + TerritoryDT.Rows.Count, TerritoryDT.Columns.Count])
            //{
            //    rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            //    rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            //    rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            //    rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            //}

            // worksheet.Cells[rowPos, 1, rowPos + 1000, TerritoryDT.Columns.Count].Style.Border.Top.Style = ExcelBorderStyle.None;
        }

        public static void AddDetailDataWithHeaderDistributorSaleTabl1(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Distributor Sales";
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
            int dataEndRow = dataStartRow + TerritoryDT.Rows.Count - 1;


            if (TerritoryDT.Columns.Contains("TeamID"))
            {
                int teamIdColumn = TerritoryDT.Columns["TeamID"].Ordinal + 1;
                using (ExcelRange teamIdCells = worksheet.Cells[dataStartRow, teamIdColumn, dataEndRow, teamIdColumn])
                {
                    teamIdCells.Style.Numberformat.Format = "#";
                }
            }


            for (int col = 1; col <= TerritoryDT.Columns.Count; col++)
            {
                if (TerritoryDT.Columns[col - 1].ColumnName != "TeamID")
                {
                    using (ExcelRange rng = worksheet.Cells[dataStartRow, col, dataEndRow, col])
                    {
                        rng.Style.Numberformat.Format = "#,##0.00";
                    }
                }
            }


            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;

            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;

                if (columnName == "CountBrickID")
                {
                    continue;
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                colPos++;
            }
            for (int i = 1; i <= TerritoryDT.Columns.Count; i++)
            {
                worksheet.Column(i).Width = 20;
            }
            worksheet.Cells[dtheaderRowCount + 3, 1].LoadFromDataTable(TerritoryDT, false); // Bulk load data

            //worksheet.View.ShowGridLines = false;

            //using (ExcelRange rng = worksheet.Cells[dtheaderRowCount + 3, 1, dtheaderRowCount + TerritoryDT.Rows.Count, TerritoryDT.Columns.Count])
            //{
            //    rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            //    rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            //    rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            //    rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            //}

            // worksheet.Cells[rowPos, 1, rowPos + 1000, TerritoryDT.Columns.Count].Style.Border.Top.Style = ExcelBorderStyle.None;
        }

        public static void AddDetailDataWithHeaderDistributorSaleTabl12(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Unallocated Brick Sale";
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
            int dataEndRow = dataStartRow + TerritoryDT.Rows.Count - 1;


            if (TerritoryDT.Columns.Contains("TeamID"))
            {
                int teamIdColumn = TerritoryDT.Columns["TeamID"].Ordinal + 1;
                using (ExcelRange teamIdCells = worksheet.Cells[dataStartRow, teamIdColumn, dataEndRow, teamIdColumn])
                {
                    teamIdCells.Style.Numberformat.Format = "#";
                }
            }


            for (int col = 1; col <= TerritoryDT.Columns.Count; col++)
            {
                if (TerritoryDT.Columns[col - 1].ColumnName != "TeamID")
                {
                    using (ExcelRange rng = worksheet.Cells[dataStartRow, col, dataEndRow, col])
                    {
                        rng.Style.Numberformat.Format = "#,##0.00";
                    }
                }
            }


            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;

            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;

                if (columnName == "CountBrickID")
                {
                    continue;
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                colPos++;
            }
            for (int i = 1; i <= TerritoryDT.Columns.Count; i++)
            {
                worksheet.Column(i).Width = 20;
            }
            worksheet.Cells[dtheaderRowCount + 3, 1].LoadFromDataTable(TerritoryDT, false); 

            //worksheet.View.ShowGridLines = false;

            using (ExcelRange rng = worksheet.Cells[dtheaderRowCount + 3, 1, dtheaderRowCount + TerritoryDT.Rows.Count, TerritoryDT.Columns.Count])
            {
                rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            }

            // worksheet.Cells[rowPos, 1, rowPos + 1000, TerritoryDT.Columns.Count].Style.Border.Top.Style = ExcelBorderStyle.None;
        }

        public static void AddDetailDataWithHeaderDistributorSaleTabl13(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Unallocated Brick Sale";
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
            int dataEndRow = dataStartRow + TerritoryDT.Rows.Count - 1;


            if (TerritoryDT.Columns.Contains("TeamID"))
            {
                int teamIdColumn = TerritoryDT.Columns["TeamID"].Ordinal + 1;
                using (ExcelRange teamIdCells = worksheet.Cells[dataStartRow, teamIdColumn, dataEndRow, teamIdColumn])
                {
                    teamIdCells.Style.Numberformat.Format = "#";
                }
            }


            for (int col = 1; col <= TerritoryDT.Columns.Count; col++)
            {
                if (TerritoryDT.Columns[col - 1].ColumnName != "TeamID")
                {
                    using (ExcelRange rng = worksheet.Cells[dataStartRow, col, dataEndRow, col])
                    {
                        rng.Style.Numberformat.Format = "#,##0.00";
                    }
                }
            }


            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;

            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;

                if (columnName == "CountBrickID")
                {
                    continue;
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                colPos++;
            }
            for (int i = 1; i <= TerritoryDT.Columns.Count; i++)
            {
                worksheet.Column(i).Width = 20;
            }
            worksheet.Cells[dtheaderRowCount + 3, 1].LoadFromDataTable(TerritoryDT, false);

            //worksheet.View.ShowGridLines = false;

            using (ExcelRange rng = worksheet.Cells[dtheaderRowCount + 3, 1, dtheaderRowCount + TerritoryDT.Rows.Count, TerritoryDT.Columns.Count])
            {
                rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            }

            // worksheet.Cells[rowPos, 1, rowPos + 1000, TerritoryDT.Columns.Count].Style.Border.Top.Style = ExcelBorderStyle.None;
        }
        public static void AddDetailDataWithHeaderDistributorSaleTabl14(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Unallocated Brick Sale";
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
            int dataEndRow = dataStartRow + TerritoryDT.Rows.Count - 1;


            if (TerritoryDT.Columns.Contains("TeamID"))
            {
                int teamIdColumn = TerritoryDT.Columns["TeamID"].Ordinal + 1;
                using (ExcelRange teamIdCells = worksheet.Cells[dataStartRow, teamIdColumn, dataEndRow, teamIdColumn])
                {
                    teamIdCells.Style.Numberformat.Format = "#";
                }
            }


            for (int col = 1; col <= TerritoryDT.Columns.Count; col++)
            {
                if (TerritoryDT.Columns[col - 1].ColumnName != "TeamID")
                {
                    using (ExcelRange rng = worksheet.Cells[dataStartRow, col, dataEndRow, col])
                    {
                        rng.Style.Numberformat.Format = "#,##0.00";
                    }
                }
            }


            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;

            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;

                if (columnName == "CountBrickID")
                {
                    continue;
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                colPos++;
            }
            for (int i = 1; i <= TerritoryDT.Columns.Count; i++)
            {
                worksheet.Column(i).Width = 20;
            }
            worksheet.Cells[dtheaderRowCount + 3, 1].LoadFromDataTable(TerritoryDT, false);

            //worksheet.View.ShowGridLines = false;

            using (ExcelRange rng = worksheet.Cells[dtheaderRowCount + 3, 1, dtheaderRowCount + TerritoryDT.Rows.Count, TerritoryDT.Columns.Count])
            {
                rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            }

            // worksheet.Cells[rowPos, 1, rowPos + 1000, TerritoryDT.Columns.Count].Style.Border.Top.Style = ExcelBorderStyle.None;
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
