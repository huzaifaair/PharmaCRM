using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Controllers.Moduels.Master;
using Microsoft.AspNetCore.Mvc;
using Softronic.ERP.DbCommon;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CRM_V5_API.Models.Modules.Master
{
    public class ChainPharmacyComponent
    {
        string result = "";
        // commentsddgsdgsdsdfsdfsdgsd

        private static bool IsHexadecimal(string input)
        {
            // Define a regular expression pattern for hexadecimal
            string pattern = @"^0x[0-9A-Fa-f]+$";

            // Use Regex.IsMatch to check if the input matches the pattern
            return Regex.IsMatch(input, pattern);
        }

        public static bool InsertChainPharmacy(DataTable TerritoryBricks, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsTerritoryBricks = new DataSet("ds");
            dsTerritoryBricks.Tables.Add(TerritoryBricks);
            dsTerritoryBricks.Tables[0].TableName = "SS_ChainPharmacies";
            string DetailXML = dsTerritoryBricks.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SP_ChainPharmacies_Insert";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@DetailXML", DetailXML),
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

        public static bool DeleteChainPharmacy(int CPDetailID,  string Connectionstring, out string Message)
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

                    objStoredProc.ProcedureName = "SP_ChainPharmacies_Delete";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@CPDetailID", CPDetailID),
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

        public static DataSet GetChainPharmacies(string companyid, string DistributorId, string RetailerId, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamTerritories = new DataSet();
                billsStoredProc.ProcedureName = "Sp_GetSS_ChainPharmacy_Pharmacies";
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid),
                    new SqlParameter("@DistributorId", DistributorId ),
                    new SqlParameter("@RetailerId", RetailerId )
                    });
                billsStoredProc.Execute(TeamTerritories, "ChainPharmacies");
                if (TeamTerritories.Tables.Count > 0)
                {
                    return TeamTerritories;
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataSet GetChainPharmaciesProducts(string companyid, string DistributorId, string RetailerId, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamTerritories = new DataSet();
                billsStoredProc.ProcedureName = "Sp_GetReatilerProduct";
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid),
                    new SqlParameter("@DistributorId", DistributorId ),
                    new SqlParameter("@RetailerId", RetailerId )
                    });
                billsStoredProc.Execute(TeamTerritories, "GetReatilerProduct");
                if (TeamTerritories.Tables.Count > 0)
                {
                    return TeamTerritories;
                }
                else
                {
                    return null;
                }
            }
        }

        //public static DataSet GetChainPharmaciesProductsDynamic(string companyid, string DistributorId, string RetailerId, string ConnectionString)
        //{
        //    List<DynamicRow> dynamicData = new List<DynamicRow>();

        //    using (SqlConnection connection = new SqlConnection(ConnectionString))
        //    {
        //        connection.Open();
        //        using (SqlCommand command = new SqlCommand("Sp_GetReatilerProduct", connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            // Add parameters if needed
        //            command.Parameters.AddWithValue("@compCode", companyid);
        //            command.Parameters.AddWithValue("@DistributorId", DistributorId);
        //            command.Parameters.AddWithValue("@RetailerId", RetailerId);

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    DynamicRow row = new DynamicRow
        //                    {
        //                        DynamicColumns = new Dictionary<string, object>()
        //                    };

        //                    // Read each column dynamically
        //                    for (int i = 0; i < reader.FieldCount; i++)
        //                    {
        //                        string columnName = reader.GetName(i);
        //                        object columnValue = reader.GetValue(i);
        //                        row.DynamicColumns[columnName] = columnValue;
        //                    }

        //                    dynamicData.Add(row);
        //                }
        //            }
        //        }
        //    }


        //    return dynamicData;
        //}

        public static DataSet GetChainPharmaciesDealerss(string companyid, string DistributorId, string RetailerId, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamTerritories = new DataSet();
                billsStoredProc.ProcedureName = "Sp_GetReatilerChainPharmacies";
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid),
                    new SqlParameter("@DistributorId", DistributorId ),
                    new SqlParameter("@RetailerId", RetailerId )
                    });
                billsStoredProc.Execute(TeamTerritories, "GetReatilerChainPharmacies");
                if (TeamTerritories.Tables.Count > 0)
                {
                    return TeamTerritories;
                }
                else
                {
                    return null;
                }
            }
        }

    }


    public class ChainPharmacyModel
    {
        public string? Compcode { get; set; }
        public string? DistributorID { get; set; }
        public string? RetailerID { get; set; }
        public string? Userid { get; set; }
        public string? ApplicationId { get; set; }
        public string? FormId { get; set; }
        public int UserEmpId { get; set; }
        public string? UserEmpName { get; set; }
        public string? UserEmpCode { get; set; }
        public string? EntTerminal { get; set; }
        public string? EntTerminalIP { get; set; }
        public string? EntOperation { get; set; }
        public string? EntDate { get; set; }
        public string? SRetailerID { get; set; }
        public string? SRetailerName { get; set; }
        public string? CityID { get; set; }
        public string? BrickID { get; set; }
    }

    public class ChainPharmacyGetModel
    {
        public string? CPDetailID { get; set; }
        public string? Compcode { get; set; }
        public string? RetailerID { get; set; }
        public string? RetailerName { get; set; }
        public string? CityID { get; set; }
        public string? City { get; set; }
        public string? BrickID { get; set; }
        public string? Brick { get; set; }
        public string? UserEmpName { get; set; }
        public string? EntDate { get; set; }

    }

    public class ChainPharmacyProductsGetModel
    {
        public string? CPID { get; set; }
        public string? DistributorID { get; set; }
        public string? RetailerID { get; set; }
        public string? ProductID { get; set; }
        public string? Product { get; set; }
    }

    public class ChainPharmacyDealersGetModel
    {
        public string? CPDetailID { get; set; }
        public string? RetailerID { get; set; }
        public string? RetailerName { get; set; }
    }
}
