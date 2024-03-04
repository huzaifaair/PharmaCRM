using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Softronic.ERP.DbCommon;
namespace CRM_V5_API.Models.Modules.Setup
{
    public class TeamComponent
    {
        string result = "";
        public static bool Insert(TeamMasterModel obj, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            //DataSet dsEmployee = new DataSet("ds");
            //dsEmployee.Tables.Add(Dt); 
            //dsEmployee.Tables[0].TableName = "EmployeeProfile";
            //string DetailXML = dsEmployee.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SP_CRM_Team_Insert";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@companyid", "1"),
                            new SqlParameter("@Code", obj.Code),
                            new SqlParameter("@Name", obj.Name),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();
                    oTransaction.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }
        private static bool IsHexadecimal(string input)
        {
            // Define a regular expression pattern for hexadecimal
            string pattern = @"^0x[0-9A-Fa-f]+$";

            // Use Regex.IsMatch to check if the input matches the pattern
            return Regex.IsMatch(input, pattern);
        }

        public static bool ValidateKey(string apiKey, string SecurityConnectionstring, out string Message)
        {

            
            Message = "";

            if (string.IsNullOrEmpty(apiKey))
            {
                return false;
            }

            if (!IsHexadecimal(apiKey))
            {
                return false;
            }

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            //DataSet dsEmployee = new DataSet("ds");
            //dsEmployee.Tables.Add(Dt); 
            //dsEmployee.Tables[0].TableName = "EmployeeProfile";
            //string DetailXML = dsEmployee.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(SecurityConnectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(SecurityConnectionstring);

                    objStoredProc.ProcedureName = "Sp_Security_GetComapnyBasedonKey";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@KeyId", apiKey),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter param = objStoredProc.Parameters["@Message"];
                    param.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = param.Value.ToString().Trim();
                    oTransaction.Commit();
                    if (Message!=string.Empty)
                        return true;
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }



        public static bool Delete(int tmid, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            //DataSet dsEmployee = new DataSet("ds");
            //dsEmployee.Tables.Add(Dt);
            //dsEmployee.Tables[0].TableName = "EmployeeProfile";
            //string DetailXML = dsEmployee.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SP_HCMS_Employee_Delete";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@tmid", tmid),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();
                    oTransaction.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }


        public class TeamMasterModel
        {
            public int tmid { get; set; }
            public int companyid { get; set; }
            public string? Code { get; set; }
            public string? Name { get; set; }
            

        }
    }
}
