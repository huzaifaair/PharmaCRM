using Npgsql;
using System;
using System.Data;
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
        public static DataTable GetCityReport(string companyid, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (var cmd = new NpgsqlCommand("Sp_MileageCity", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@compcode", companyid);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet generalDataSet = new DataSet();
                        adapter.Fill(generalDataSet, "Cities List");

                        if (generalDataSet.Tables.Count > 0)
                        {
                            return generalDataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static bool SaveMileagePolicyData(DataTable dataTable, string Connectionstring, out string Message)
        {
            Message = string.Empty;

            string tblExpensePolicyDetailXML = GetXmlFromDataTable(dataTable);

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var cmd = new NpgsqlCommand("PharmaCRM_SaveMileagePolicySP", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Compcode", dataTable.Rows[0]["Compcode"]);
                            cmd.Parameters.AddWithValue("@FromCityID", dataTable.Rows[0]["FromCityID"]);
                            cmd.Parameters.AddWithValue("@ToCityID", dataTable.Rows[0]["ToCityID"]);
                            cmd.Parameters.AddWithValue("@Distance", dataTable.Rows[0]["Distance"]);
                            cmd.Parameters.AddWithValue("@StatusCode", dataTable.Rows[0]["StatusCode"]);
                            cmd.Parameters.AddWithValue("@LastSavedon", dataTable.Rows[0]["LastSavedon"]);
                            cmd.Parameters.AddWithValue("@LastSavedby", dataTable.Rows[0]["LastSavedby"]);
                            cmd.Parameters.AddWithValue("@EntUser", dataTable.Rows[0]["EntUser"]);
                            cmd.Parameters.AddWithValue("@EntUserCode", dataTable.Rows[0]["EntUserCode"]);
                            cmd.Parameters.AddWithValue("@EntTerm", dataTable.Rows[0]["EntTerm"]);
                            cmd.Parameters.AddWithValue("@EntTermIP", dataTable.Rows[0]["EntTermIP"]);
                            cmd.Parameters.AddWithValue("@EntUserEmpID", dataTable.Rows[0]["EntUserEmpID"]);
                            cmd.Parameters.AddWithValue("@EntUserEmpName", dataTable.Rows[0]["EntUserEmpName"]);
                            cmd.Parameters.AddWithValue("@UpdUser", dataTable.Rows[0]["EntUser"]);
                            cmd.Parameters.AddWithValue("@UpdTerminal", dataTable.Rows[0]["EntTerm"]);
                            cmd.Parameters.AddWithValue("@tblExpensePolicyDetailXML", tblExpensePolicyDetailXML);

                            var messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Text) { Direction = ParameterDirection.Output };
                            cmd.Parameters.Add(messageParam);

                            int recordsAffected = cmd.ExecuteNonQuery();
                            Message = messageParam.Value.ToString().Trim();

                            if (Message.Contains("Successful"))
                            {
                                transaction.Commit();
                                return true;
                            }
                            else
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message = "Error: " + ex.Message;
                return false;
            }
        }

        private static string GetXmlFromDataTable(DataTable dataTable)
        {
            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(dataTable);
            dsGeneral.Tables[0].TableName = "tblMileagePolicy";
            return dsGeneral.GetXml();
        }

        public class CityDataModel
        {
            public string CityID { get; set; }
            public string CityName { get; set; }
        }

        public class SaveMileagePolicyModel
        {
            public int? FromCityID { get; set; }
            public int? ToCityID { get; set; }
            public string Distance { get; set; }
            public bool? StatusCode { get; set; }
            public string LastSavedby { get; set; }
            public string LastSavedon { get; set; }
        }

        public class MileagePolicyData
        {
            public SaveMileagePolicyModel MasterEFI { get; set; }
        }
    }
}
