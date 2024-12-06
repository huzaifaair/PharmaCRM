using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
using Softronic.ERP.DbCommon;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;

namespace CRM_V5_API.Models.Modules.Master
{
    public class MileagePolicyComponent
    {
        public static DataTable? GetCityReport(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_MileageCity";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compcode", companyid)
                    }
                    );

                GeneralStoredProc.Execute(GeneralDataSet, "Cities List");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        } //GET FISCAL YEAR REPORT END

        public static bool SaveMileagePolicyData(DataTable dataTable, string Connectionstring, out string Message)
        {
            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables[0].TableName = "tblMileagePolicy";
            string tblExpensePolicyDetailXML = dsGeneral.GetXml();
            Message = string.Empty;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "PharmaCRM_SaveMileagePolicySP";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {
                    new SqlParameter("@Compcode", dataTable.Rows[0]["Compcode"]),
                    new SqlParameter("@FromCityID", dataTable.Rows[0]["FromCityID"]),
                    new SqlParameter("@ToCityID", dataTable.Rows[0]["ToCityID"]),
                    new SqlParameter("@Distance", dataTable.Rows[0]["Distance"]),
                    new SqlParameter("@StatusCode", dataTable.Rows[0]["StatusCode"]),
                    new SqlParameter("@LastSavedon", dataTable.Rows[0]["LastSavedon"]),
                    new SqlParameter("@LastSavedby", dataTable.Rows[0]["LastSavedby"]),
                    new SqlParameter("@EntUser", dataTable.Rows[0]["EntUser"]),
                    new SqlParameter("@EntUserCode", dataTable.Rows[0]["EntUserCode"]),
                    new SqlParameter("@EntTerm", dataTable.Rows[0]["EntTerm"]),
                    new SqlParameter("@EntTermIP", dataTable.Rows[0]["EntTermIP"]),
                    new SqlParameter("@EntUserEmpID", dataTable.Rows[0]["EntUserEmpID"]),
                    new SqlParameter("@EntUserEmpName", dataTable.Rows[0]["EntUserEmpName"]),
                    new SqlParameter("@UpdUser", dataTable.Rows[0]["EntUser"]),
                    new SqlParameter("@UpdTerminal", dataTable.Rows[0]["EntTerm"]),
                    new SqlParameter("@tblExpensePolicyDetailXML", tblExpensePolicyDetailXML),
                    new SqlParameter("@Message", SqlDbType.NVarChar, 1000) { Direction = ParameterDirection.Output }
                        }
                    );

                    objStoredProc.Parameters["@Message"].Direction = ParameterDirection.Output;
                    int recordsAffected = objStoredProc.Execute();
                    Message = objStoredProc.Parameters["@Message"].Value.ToString().Trim();

                    if (Message.Contains("Successful"))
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
                oTransaction?.Rollback();
                Message = "Error: " + ex.Message;
                return false;
            }
        }


        public class CityDataModel
        {
            public string? CityID { get; set; }
            public string? CityName { get; set; }

        }

        public class SaveMileagePolicyModel
        {
            public int? FromCityID { get; set; }
            public int? ToCityID { get; set; }
            public string? Distance { get; set; }
            public bool? StatusCode { get; set; }
            public string? LastSavedby { get; set; }
            public string? LastSavedon { get; set; }


        }

        public class MileagePolicyData
        {
            public SaveMileagePolicyModel? MasterEFI { get; set; }

        }

    }
}
