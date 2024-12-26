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
    public class BrandComponent
    {
        string result = "";

        private static bool IsHexadecimal(string input)
        {
            // Define a regular expression pattern for hexadecimal
            string pattern = @"^0x[0-9A-Fa-f]+$";

            // Use Regex.IsMatch to check if the input matches the pattern
            return Regex.IsMatch(input, pattern);
        }

        public static DataTable GetBrand(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorsDataSet = new DataSet();
                billsStoredProc.ProcedureName = "Sp_GetBrand";
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid)
                    });
                billsStoredProc.Execute(DistributorsDataSet, "Brand");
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



        public static bool InsertBrand(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandId, string Operation, string Connectionstring, out string Message)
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

                    objStoredProc.ProcedureName = "Sp_BrandDML";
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
                            new SqlParameter("@MaxBrandId", MaxBrandId),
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

        public static bool UpdateBrand(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandId, string Operation, string Connectionstring, out string Message)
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

                    objStoredProc.ProcedureName = "Sp_BrandDML";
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
                            new SqlParameter("@MaxBrandId", MaxBrandId),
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

        public static bool DeleteBrand(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandId, string Operation, string Connectionstring, out string Message)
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

                    objStoredProc.ProcedureName = "Sp_BrandDML";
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
                            new SqlParameter("@MaxBrandId", MaxBrandId),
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



        public class BrandModel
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
