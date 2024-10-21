using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models.Modules.Setup;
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
using static CRM_V5_API.Models.General.GeneralComponent;


namespace CRM_V5_API.Models.Modules.Master
{
    public class DirectSalestoPatientManagement
    {

        public static DataTable GetTeams(string companyid, string selectedEmployee, int Type, int LoginEmpID, string LoginUserRole, string ConnectionString)
        {
            using (SqlStoredProcedure ObjStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (ObjStoredProc.Connection == null)
                    ObjStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamsDataSet = new DataSet();
                ObjStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeams_TargetForm";
                ObjStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@selectedEmployee", selectedEmployee),
                    new SqlParameter("@Type", Type),
                    new SqlParameter("@LoginEmpID", LoginEmpID),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                ObjStoredProc.Execute(TeamsDataSet, "Teams");
                if (TeamsDataSet.Tables.Count > 0)
                {
                    return TeamsDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

    }
}
