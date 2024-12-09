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
using System.Runtime.CompilerServices;
using static CRM_V5_API.Models.Modules.Master.GeneralizeExcelReportComponent;


namespace CRM_V5_API.Models.Modules.Master
{
    public class SapProductMappingComponent
    {
        string result = "";



        public static DataTable GetSapProduct(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure SPOAllowancesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOAllowancesStoredProc.Connection == null)
                    SPOAllowancesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet AllowancesDataSet = new DataSet();
                SPOAllowancesStoredProc.ProcedureName = "Sp_PharmaCRM_GetSAPProducts";
                SPOAllowancesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@Compcode", companyid),
                    });
                SPOAllowancesStoredProc.Execute(AllowancesDataSet, "Allowances");
                if (AllowancesDataSet.Tables.Count > 0)
                {
                    return AllowancesDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }




    }
    public class SAPProductModel
    {
        public int? SAPProductID { get; set; }
        public string? SAPProductName { get; set; }
    }
}
