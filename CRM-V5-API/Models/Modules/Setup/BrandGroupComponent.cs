using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc;
using Softronic.ERP.DbCommon;
using static CRM_V5_API.Controllers.Security.SecurityController;

namespace CRM_V5_API.Models.Modules.Setup
{
    public class BrandGroupComponent
    {
        string result = "";

        private static bool IsHexadecimal(string input)
        {
            // Define a regular expression pattern for hexadecimal
            string pattern = @"^0x[0-9A-Fa-f]+$";

            // Use Regex.IsMatch to check if the input matches the pattern
            return Regex.IsMatch(input, pattern);
        }

        public static DataTable GetBrandGroup(string companyid,  string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorsDataSet = new DataSet();
                billsStoredProc.ProcedureName = "Sp_GetBrandGroup";
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid)
                    });
                billsStoredProc.Execute(DistributorsDataSet, "BrandGroups");
                if (DistributorsDataSet.Tables.Count > 0)
                {
                    return DistributorsDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }



        public static bool InsertBrandGroup(string Compcode, string ID, string Name,  bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode,string EntTerminal,string EntTerminalIP,string MaxBrandGroupId,string Operation, string Connectionstring, out string Message)
        {

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_BrandGroupDML";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@companyid", Compcode),
                            new SqlParameter("@Id", ID),
                            new SqlParameter("@Name", Name),
                            new SqlParameter("@Active", Active),
                            new SqlParameter("@userid", userid),
                            new SqlParameter("@userEmpId", userEmpId),
                            new SqlParameter("@UserEmpName", UserEmpName),
                            new SqlParameter("@UserEmpCode", UserEmpCode),
                            new SqlParameter("@EntTerminal", EntTerminal),
                            new SqlParameter("@EntTerminalIP", EntTerminalIP),
                            new SqlParameter("@MaxBrandGroupId", MaxBrandGroupId),
                            new SqlParameter("@Operation", Operation),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();

                    if (Message.Contains("Successful"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else if (Message.Contains("Validation"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else
                    {
                        oTransaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }

        public static bool UpdateBrandGroup(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandGroupId, string Operation, string Connectionstring, out string Message)
        {

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_BrandGroupDML";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@companyid", Compcode),
                            new SqlParameter("@Id", ID),
                            new SqlParameter("@Name", Name),
                            new SqlParameter("@Active", Active),
                            new SqlParameter("@userid", userid),
                            new SqlParameter("@userEmpId", userEmpId),
                            new SqlParameter("@UserEmpName", UserEmpName),
                            new SqlParameter("@UserEmpCode", UserEmpCode),
                            new SqlParameter("@EntTerminal", EntTerminal),
                            new SqlParameter("@EntTerminalIP", EntTerminalIP),
                            new SqlParameter("@MaxBrandGroupId", MaxBrandGroupId),
                            new SqlParameter("@Operation", Operation),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();

                    if (Message.Contains("Successful"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else if (Message.Contains("Validation"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else
                    {
                        oTransaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }

        public static bool DeleteBrandGroup(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandGroupId, string Operation, string Connectionstring, out string Message)
        {

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_BrandGroupDML";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@companyid", Compcode),
                            new SqlParameter("@Id", ID),
                            new SqlParameter("@Name", Name),
                            new SqlParameter("@Active", Active),
                            new SqlParameter("@userid", userid),
                            new SqlParameter("@userEmpId", userEmpId),
                            new SqlParameter("@UserEmpName", UserEmpName),
                            new SqlParameter("@UserEmpCode", UserEmpCode),
                            new SqlParameter("@EntTerminal", EntTerminal),
                            new SqlParameter("@EntTerminalIP", EntTerminalIP),
                            new SqlParameter("@MaxBrandGroupId", MaxBrandGroupId),
                            new SqlParameter("@Operation", Operation),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();

                    if (Message.Contains("Successful"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else if (Message.Contains("Validation"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else
                    {
                        oTransaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }



        public class BrandGroupModel
        {
            public string? Compcode { get; set; }
            public string? id { get; set; }
            public string? Name { get; set; }
            public bool? Active { get; set; }
            public string? EntUser { get; set; }
            public string? EntUserCode { get; set; }
            public string? EntUserEmpID { get; set; }
            public string? EntUserEmpName { get; set; }
            public string? EntTerm { get; set; }
            public string? EntTermIP { get; set; }
            public string? EntDate { get; set; }
            public string? Maxid { get; set; }
        }



    }
}
