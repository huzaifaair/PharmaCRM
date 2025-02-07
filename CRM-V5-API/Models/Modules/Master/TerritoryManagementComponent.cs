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
using Npgsql;
using NpgsqlTypes;


namespace CRM_V5_API.Models.Modules.Master
{
    public class TerritoryManagementComponent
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

        public static DataTable SaveTerritorySPOs(DataTable TerritorySPOs, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            DataSet dsTerritorySPOs = new DataSet("ds");
            dsTerritorySPOs.Tables.Add(TerritorySPOs);
            dsTerritorySPOs.Tables[0].TableName = "tblTerritorySPODetailNew";
            string DetailXML = dsTerritorySPOs.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand("SP_CRM_TeamTerritorySPOs_Insert", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("Approvallevel", Approvallevel);
                        command.Parameters.AddWithValue("Operation", Operation);
                        command.Parameters.AddWithValue("DetailXML", DetailXML); // or consider using JSON

                        DataSet savedData = new DataSet();
                        using (var adapter = new NpgsqlDataAdapter(command))
                        {
                            adapter.Fill(savedData, "SavedData");
                        }

                        return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                    }
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return new DataTable();
            }
        }

        public static DataTable SaveTerritorySPOsReplica(DataTable TerritorySPOs, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            DataSet dsTerritorySPOs = new DataSet("ds");
            dsTerritorySPOs.Tables.Add(TerritorySPOs);
            dsTerritorySPOs.Tables[0].TableName = "tblTerritorySPODetailNew";
            string DetailXML = dsTerritorySPOs.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand("SP_CRM_TeamTerritorySPOs_InsertReplica", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("Approvallevel", Approvallevel);
                        command.Parameters.AddWithValue("Operation", Operation);
                        command.Parameters.AddWithValue("DetailXML", DetailXML); // or consider using JSON

                        DataSet savedData = new DataSet();
                        using (var adapter = new NpgsqlDataAdapter(command))
                        {
                            adapter.Fill(savedData, "SavedData");
                        }

                        return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                    }
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return new DataTable();
            }
        }

        public static DataTable SaveTerritoryBricks(DataTable TerritoryBricks, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            DataSet dsTerritoryBricks = new DataSet("ds");
            dsTerritoryBricks.Tables.Add(TerritoryBricks);
            dsTerritoryBricks.Tables[0].TableName = "tblTerritoryBricksDetailNew";
            string DetailXML = dsTerritoryBricks.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand("SP_CRM_TeamTerritortBricks_Insert", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("Approvallevel", Approvallevel);
                        command.Parameters.AddWithValue("Operation", Operation);
                        command.Parameters.AddWithValue("DetailXML", DetailXML); // or consider using JSON

                        DataSet savedData = new DataSet();
                        using (var adapter = new NpgsqlDataAdapter(command))
                        {
                            adapter.Fill(savedData, "SavedData");
                        }

                        return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                    }
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return new DataTable();
            }
        }

        public static DataTable SaveTerritoryBricksReplica(DataTable TerritoryBricks, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            DataSet dsTerritoryBricks = new DataSet("ds");
            dsTerritoryBricks.Tables.Add(TerritoryBricks);
            dsTerritoryBricks.Tables[0].TableName = "tblTerritoryBricksDetailNew";
            string DetailXML = dsTerritoryBricks.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand("SP_CRM_TeamTerritortBricks_InsertReplica", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("Approvallevel", Approvallevel);
                        command.Parameters.AddWithValue("Operation", Operation);
                        command.Parameters.AddWithValue("DetailXML", DetailXML); // or consider using JSON

                        DataSet savedData = new DataSet();
                        using (var adapter = new NpgsqlDataAdapter(command))
                        {
                            adapter.Fill(savedData, "SavedData");
                        }

                        return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                    }
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return new DataTable();
            }
        }

        public static DataTable GetTerritoryManagementStatus(string CompCode, string teamId, string ConnectionString)
        {
            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand("SP_CRM_TerritoryManagementPending", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("Compcode", CompCode);

                        DataTable resultTable = new DataTable();
                        using (var adapter = new NpgsqlDataAdapter(command))
                        {
                            adapter.Fill(resultTable);
                        }

                        return resultTable.Rows.Count > 0 ? resultTable : null;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }









        public static DataTable GetDistributor(string companyid, string teamId, string TerritoryID, string DistributorID, int SelectedEmpID, string DistributorTypeID, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetDistributor", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("teamId", teamId);
                    cmd.Parameters.AddWithValue("TerritoryID", TerritoryID);
                    cmd.Parameters.AddWithValue("DistributorID", DistributorID);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);
                    cmd.Parameters.AddWithValue("DistributorTypeID", DistributorTypeID);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }

        public static DataTable GetDistributorBricks(string companyId, string TeamId, string TerritoryID, string DistributorID, string BrickID, int SelectedEmpID, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetBricks", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyId);
                    cmd.Parameters.AddWithValue("TeamId", TeamId);
                    cmd.Parameters.AddWithValue("TerritoryID", TerritoryID);
                    cmd.Parameters.AddWithValue("DistributorID", DistributorID);
                    cmd.Parameters.AddWithValue("BrickID", BrickID);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesBricksReplica(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoryBrickReplica", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("TerritoryID", TerritoryID);
                    cmd.Parameters.AddWithValue("Operation", Operation);
                    cmd.Parameters.AddWithValue("ApprovalLevel", ApprovalLevel);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesBricks(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoryBrick", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("TerritoryID", TerritoryID);
                    cmd.Parameters.AddWithValue("Operation", Operation);
                    cmd.Parameters.AddWithValue("ApprovalLevel", ApprovalLevel);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesSPOsReplica(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritorySPOReplica", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("TerritoryID", TerritoryID);
                    cmd.Parameters.AddWithValue("Operation", Operation);
                    cmd.Parameters.AddWithValue("ApprovalLevel", ApprovalLevel);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesSPOs(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritorySPO", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("TerritoryID", TerritoryID);
                    cmd.Parameters.AddWithValue("Operation", Operation);
                    cmd.Parameters.AddWithValue("ApprovalLevel", ApprovalLevel);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }

        public static DataTable GetTeamBricksWithoutSharing(string companyid, int teamId, string TerritoryID, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetBrickWithMultipleTerritory", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("teamId", teamId);
                    cmd.Parameters.AddWithValue("TerritoryID", TerritoryID);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }
















        public static DataTable GetTeamTerritoryDSMReplica(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamDSMReplica", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("LoginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }

        public static DataTable GetTeamTerritoryDSM(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamDSM", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("LoginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesSPOsParentReplica(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesSPOsParentReplica", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("UserID", UserID);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("SelectedEmployee", SelectedEmployee);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesSPOsParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesSPOsParent", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("UserID", UserID);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("SelectedEmployee", SelectedEmployee);
                    var dataTable = new DataTable();
                    using (var dataAdapter = new NpgsqlDataAdapter(cmd))
                    {
                        dataAdapter.Fill(dataTable);
                    }
                    return dataTable.Rows.Count > 0 ? dataTable : null;
                }
            }
        }







        //public static DataSet GetTeamBricksBrickWithoutTerritory(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        //{
        //    using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
        //    {
        //        if (GeneralStoredProc.Connection == null)
        //            GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

        //        DataSet GeneralDS = new DataSet();
        //        GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamBricksBrickWithoutTerritory";
        //        GeneralStoredProc.CommandTimeout = 0;
        //        GeneralStoredProc.AddParameterRange(
        //            new SqlParameter[] {new SqlParameter("@companyid", companyid),
        //            new SqlParameter("@TeamId", teamId),
        //            new SqlParameter("@LoginEmpid", LoginEmpid),
        //            new SqlParameter("@Approvallevel", Approvallevel),
        //            new SqlParameter("@UserID", UserID),
        //            new SqlParameter("@LoginUserRole", LoginUserRole),
        //            new SqlParameter("@SelectedEmployee", SelectedEmployee)
        //            });
        //        GeneralStoredProc.Execute(GeneralDS, "TeamTerritories");
        //        if (GeneralDS.Tables.Count > 0)
        //        {
        //            return GeneralDS;
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //}
        public static DataSet GetTeamBricksWithoutSharingOnly(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamBricksWithoutSharingOnly", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("UserID", UserID);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("SelectedEmployee", SelectedEmployee);
                    var dataSet = new DataSet();
                    var dataAdapter = new NpgsqlDataAdapter(cmd);
                    dataAdapter.Fill(dataSet, "TeamTerritories");
                    return dataSet.Tables.Count > 0 ? dataSet : null;
                }
            }
        }

        public static DataSet GetTeamBricksWithoutSharing(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamBricksWithoutSharing", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("UserID", UserID);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("SelectedEmployee", SelectedEmployee);
                    var dataSet = new DataSet();
                    var dataAdapter = new NpgsqlDataAdapter(cmd);
                    dataAdapter.Fill(dataSet, "TeamTerritories");
                    return dataSet.Tables.Count > 0 ? dataSet : null;
                }
            }
        }


        public static DataTable GetTeamTerritoriesBricksParentReplica(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesBricksParentReplica", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@companyid", companyid);
                cmd.Parameters.AddWithValue("@TeamId", teamId);
                cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                cmd.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                var adapter = new NpgsqlDataAdapter(cmd);
                var dataSet = new DataSet();
                adapter.Fill(dataSet);

                return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
            }
        }

        public static DataTable GetTeamTerritoriesBricksParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesBricksParent", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("companyid", companyid);
                cmd.Parameters.AddWithValue("TeamId", teamId);
                cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                cmd.Parameters.AddWithValue("UserID", UserID);
                cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                cmd.Parameters.AddWithValue("SelectedEmployee", SelectedEmployee);

                var adapter = new NpgsqlDataAdapter(cmd);
                var dataSet = new DataSet();
                adapter.Fill(dataSet);

                return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
            }
        }

        public static DataSet GetTeamTerritories(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoryBricks", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("companyid", companyid);
                cmd.Parameters.AddWithValue("TeamId", teamId);
                cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                cmd.Parameters.AddWithValue("UserID", UserID);
                cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);

                var adapter = new NpgsqlDataAdapter(cmd);
                var dataSet = new DataSet();
                adapter.Fill(dataSet);

                return dataSet.Tables.Count > 0 ? dataSet : null;
            }
        }

        public static bool UpdateApprovalStatusTerritorySPO(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;

            using (var conn = new NpgsqlConnection(Connectionstring))
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    var cmd = new NpgsqlCommand("SP_CRM_TeamTerritorySPO_Update", conn, transaction)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("Text", Text);
                    cmd.Parameters.AddWithValue("DetailXML", ConvertDataTableToXml(TerritoryBrick));
                    cmd.Parameters.Add("@Message", NpgsqlDbType.Text).Direction = ParameterDirection.Output;

                    try
                    {
                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = cmd.Parameters["@Message"].Value.ToString().Trim();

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
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        public static bool UpdateApprovalStatusTerritorySPOReplica(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;

            using (var conn = new NpgsqlConnection(Connectionstring))
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    var cmd = new NpgsqlCommand("SP_CRM_TeamTerritorySPO_UpdateReplica", conn, transaction)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("Text", Text);
                    cmd.Parameters.AddWithValue("DetailXML", ConvertDataTableToXml(TerritoryBrick));
                    cmd.Parameters.Add("@Message", NpgsqlDbType.Text).Direction = ParameterDirection.Output;

                    try
                    {
                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = cmd.Parameters["@Message"].Value.ToString().Trim();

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
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        public static bool UpdateApprovalStatusTerritoryBrick(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;

            using (var conn = new NpgsqlConnection(Connectionstring))
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    var cmd = new NpgsqlCommand("SP_CRM_TeamTerritoryBrick_Update", conn, transaction)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("Text", Text);
                    cmd.Parameters.AddWithValue("DetailXML", ConvertDataTableToXml(TerritoryBrick));
                    cmd.Parameters.Add("@Message", NpgsqlDbType.Text).Direction = ParameterDirection.Output;

                    try
                    {
                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = cmd.Parameters["@Message"].Value.ToString().Trim();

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
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }
        private static string ConvertDataTableToXml(DataTable dt)
        {
            using (var sw = new System.IO.StringWriter())
            {
                dt.WriteXml(sw);
                return sw.ToString();
            }
        }








        public static bool UpdateApprovalStatusTerritoryBrickReplica(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction oTransaction = null;

            DataSet dsTerritoryBrick = new DataSet("ds");
            dsTerritoryBrick.Tables.Add(TerritoryBrick);
            dsTerritoryBrick.Tables[0].TableName = "tblTerritoryBrickmasterNew";
            string DetailXML = dsTerritoryBrick.GetXml();

            try
            {
                using (var conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_TeamTerritoryBrick_UpdateReplica", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Text", Text);
                        cmd.Parameters.AddWithValue("@DetailXML", DetailXML);
                        cmd.Parameters.Add("@Message", NpgsqlTypes.NpgsqlDbType.Text, 1000).Direction = ParameterDirection.Output;

                        oTransaction = conn.BeginTransaction();
                        cmd.Transaction = oTransaction;

                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = cmd.Parameters["@Message"].Value.ToString().Trim();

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
            }
            catch (Exception ex)
            {
                oTransaction.Rollback();
                return false;
            }
        }

        public static DataTable GetTeamTerritoriesSPO(string companyid, string teamId, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesSPO", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        return dt;
                    }
                }
            }
        }

        public static DataSet GetTeamBricksBrickWithoutTerritory(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamBricksBrickWithoutTerritory", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("UserID", UserID);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("SelectedEmployee", SelectedEmployee);

                    using (var reader = cmd.ExecuteReader())
                    {
                        DataSet ds = new DataSet();
                        ds.Tables.Add(reader.GetSchemaTable());
                        ds.Tables[0].Load(reader);
                        return ds;
                    }
                }
            }
        }

        public static DataTable GetTeamBricksBrickWithoutTerritoryCity(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamBricksBrickWithoutTerritoryCity", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("UserID", UserID);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("SelectedEmployee", SelectedEmployee);

                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        return dt;
                    }
                }
            }
        }

        public static DataTable GetTeamBricksBrickWithoutShareingAllocation(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamBricksWithoutSharingForExcel", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("UserID", UserID);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("SelectedEmployee", SelectedEmployee);

                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        return dt;
                    }
                }
            }
        }

        public static DataSet GetDistributorSaleReport(string Compcode, string SelectedFiscalYear, string MonthIDs, string TeamIDs, string ConnectionString)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetSalesData", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("Compcode", Compcode);
                    cmd.Parameters.AddWithValue("SelectedFiscalYear", SelectedFiscalYear);
                    cmd.Parameters.AddWithValue("MonthIDs", MonthIDs);
                    cmd.Parameters.AddWithValue("TeamIDs", TeamIDs);

                    using (var reader = cmd.ExecuteReader())
                    {
                        DataSet ds = new DataSet();
                        ds.Tables.Add(reader.GetSchemaTable());
                        ds.Tables[0].Load(reader);
                        return ds;
                    }
                }
            }
        }


        public List<TerritoryList> GetTerritoryByUsingEmployeeId(string EmpId, string connectionString, string TerritoryId)
        {
            List<TerritoryList> TL = new List<TerritoryList>();

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DD_SP_GetTeamAndTerritoriesByEmployeeId", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeId", EmpId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TL.Add(new TerritoryList()
                            {
                                TerritoryID = reader["TerritoryID"] != DBNull.Value ? reader["TerritoryID"].ToString() : null,
                                TerritoryName = reader["TerritoryName"] != DBNull.Value ? reader["TerritoryName"].ToString() : null
                            });
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(TerritoryId))
            {
                MoveTerritoryToFirst(TL, TerritoryId);
            }

            return TL.OrderBy(x => x.TerritoryName).ToList();
        }


        private void MoveTerritoryToFirst(List<TerritoryList> territories, string id)
        {
            var territory = territories.FirstOrDefault(t => t.TerritoryID == id);
            if (territory != null)
            {
                territories.Remove(territory);
                territories.Insert(0, territory);
            }
        }

        public List<GetSPOByTerritoryId> GetSPODetailsByTerritoryId(string territoryId, string connectionString)
        {
            List<GetSPOByTerritoryId> spoData = new List<GetSPOByTerritoryId>();

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DD_SP_GETSPODETAILS_USING_TERRITORYID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TerritoryId", territoryId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            spoData.Add(new GetSPOByTerritoryId
                            {
                                TerritoryId = reader["TerritoryID"] != DBNull.Value ? reader["TerritoryID"].ToString() : null,
                                SPOEmpCode = reader["SPOEmpCode"] != DBNull.Value ? reader["SPOEmpCode"].ToString() : null,
                                SPOId = reader["AllSPOID"] != DBNull.Value ? reader["AllSPOID"].ToString() : null,
                                SPOName = reader["AllSPO"] != DBNull.Value ? reader["AllSPO"].ToString() : null
                            });
                        }
                    }
                }
            }

            // Temporary data for testing (to be removed after testing)
            if (spoData.Count == 0)
            {
                spoData.Add(new GetSPOByTerritoryId { TerritoryId = "301", SPOEmpCode = "DummyEmpCode1", SPOId = "DummySPOID1", SPOName = "DummySPOName1" });
                spoData.Add(new GetSPOByTerritoryId { TerritoryId = "302", SPOEmpCode = "DummyEmpCode2", SPOId = "DummySPOID2", SPOName = "DummySPOName2" });
                spoData.Add(new GetSPOByTerritoryId { TerritoryId = "303", SPOEmpCode = "DummyEmpCode3", SPOId = "DummySPOID3", SPOName = "DummySPOName3" });
            }

            return spoData;
        }




        public class ExcelReportServices
        {
            public static byte[] GenerateExcelReports(DataTable TerritoryDT, string companyName, string EntUser, string EntTerm)
            {
                System.Data.DataTable table = TerritoryDT;

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");


                    GeneralizeExcelReportComponent.AddDetailDataWithHeaderWithoutSharingAllocation(ws, table, 5, companyName, EntUser, EntTerm);

                    return pck.GetAsByteArray();
                }
            }

        }

        public class ExcelReportServicesUnallocatedBrick
        {
            public static byte[] GenerateExcelBrickReports(DataTable TerritoryDT, string companyName, string EntUser, string EntTerm)
            {
                System.Data.DataTable table = TerritoryDT;

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");


                    GeneralizeExcelReportComponent.AddDetailDataWithHeaderWithoutSharingAllocation(ws, table, 5, companyName, EntUser, EntTerm);

                    return pck.GetAsByteArray();
                }
            }

        }

        public class ExcelReportServicesWithoutShareingAllocation
        {
            public static byte[] GenerateExcelWithoutSharingAllocation(DataTable TerritoryDT, string companyName, string EntUser, string EntTerm)
            {
                System.Data.DataTable table = TerritoryDT;

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");

                    GeneralizeExcelReportComponent.AddDetailDataWithHeaderWithoutSharingAllocation(ws, table, 5, companyName, EntUser, EntTerm);

                    return pck.GetAsByteArray();
                }
            }

        }

        public class ExcelReportServicesDistributorSale
        {
            public static byte[] GenerateDistributorSale(DataTable distrubtortab4, string companyName, string EntUser, string EntTerm)
            {
                //System.Data.DataTable table = DistributorDt;
                //System.Data.DataTable tabletba1 = distrubtortab1;
                //System.Data.DataTable tabletab2 = distrubtortab2;
                //System.Data.DataTable tabletab3 = distrubtortab3;
                System.Data.DataTable tabletab4 = distrubtortab4;



                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    //ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Detail");
                    //ExcelWorksheet w1 = pck.Workbook.Worksheets.Add("Summary ");
                    //ExcelWorksheet ws2 = pck.Workbook.Worksheets.Add("Distributor With Products");
                    //ExcelWorksheet ws3 = pck.Workbook.Worksheets.Add("Distributo with Teams");
                    ExcelWorksheet ws4 = pck.Workbook.Worksheets.Add("Unallocated Brick");



                    //GeneralizeExcelReportComponent.AddDetailDataWithHeaderDistributorSale(ws, table, 5, companyName, EntUser, EntTerm);
                    //GeneralizeExcelReportComponent.AddDetailDataWithHeaderDistributorSaleTabl1(w1, tabletba1, 5, companyName, EntUser, EntTerm);
                    //GeneralizeExcelReportComponent.AddDetailDataWithHeaderDistributorSaleTabl12(ws2, tabletab2, 5, companyName, EntUser, EntTerm);
                    //GeneralizeExcelReportComponent.AddDetailDataWithHeaderDistributorSaleTabl13(ws3, tabletab3, 5, companyName, EntUser, EntTerm);
                    GeneralizeExcelReportComponent.AddDetailDataWithHeaderDistributorSaleTabl14(ws4, tabletab4, 5, companyName, EntUser, EntTerm);





                    return pck.GetAsByteArray();
                }
            }

        }


        private static DataTable GetReportHeader(ExcelWorksheet ws)
        {
            DataTable dtHeader = new DataTable();
            DataTable dtHeaderData = new DataTable();

            string labelCol = "F";
            string ValueCol = "G";

            return dtHeader;
        }
        public class TerritoryManagementStatusModel
        {
            public string? TeamName { get; set; }
            public string? RegionName { get; set; }
            public string? DistrictName { get; set; }
            public string? TerritoryName { get; set; }
            public string? RecordCreated { get; set; }
            public string? SubmittedbyDSM { get; set; }
            public string? ApprovedByRSM { get; set; }
            public string? ApprovedByBUH { get; set; }
            public int TabOrder { get; set; }
            public string? Tab { get; set; }


        }
        public class DistributorModel
        {
            public string? DistributorID { get; set; }
            public string? Distributor { get; set; }

        }

        public class DistributorBricksModel
        {
            public string? BrickID { get; set; }
            public string? Brick { get; set; }

        }
        public class TerritoryList
        {
            public string TerritoryID { get; set; }
            public string TerritoryName { get; set; }
        }
        public class GetSPOByTerritoryId
        {
            public string TerritoryId { get; set; }
            public string SPOEmpCode { get; set; }
            public string SPOId { get; set; }
            public string SPOName { get; set; }
        }
        public class TeamBricksWithoutSharingModel
        {
            public string? BrickID { get; set; }
            public string? Territories { get; set; }
            public int CountBrickID { get; set; }
        }

        public class TeamBricksWithoutTerritoryModel
        {
            public string? BrickID { get; set; }
            public string? BrickName { get; set; }
            public string? DistributorName { get; set; }
            public string? CityName { get; set; }
            public int CountBrickID { get; set; }
        }

        public class TeamDSMModel
        {
            public string? CompCode { get; set; }
            public string? EmpCode { get; set; }
            public string? EmpName { get; set; }
            public string? EmpRole { get; set; }



        }

        public class TerritoryBricksModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? TerritoryID { get; set; }
            public string? DistributoriId { get; set; }


            public string? DistributorType { get; set; }


            public string? Distributor { get; set; }
            public int DID { get; set; }
            public string? BrickId { get; set; }
            public string? Brick { get; set; }
            public string? Allocatedwef { get; set; }
            public string? Deallocatedwef { get; set; }
            public bool UpCountryBrick { get; set; }

            public bool Active { get; set; }

            public string? EntUser { get; set; }
            public string? EntUserCode { get; set; }
            public string? EntUserEmpID { get; set; }
            public string? EntUserEmpName { get; set; }
            public string? EntTerm { get; set; }
            public string? EntTermIP { get; set; }
            public string? Operation { get; set; }
            public string? UserRole { get; set; }
            public string? AllStatus { get; set; }
            public string? AllDID { get; set; }
            public string? AllBrickID { get; set; }
            public string? AllBrick { get; set; }
            public string? LastSavedon { get; set; }
            public string? LastSavedby { get; set; }


            public string? ChangeDescriptionSystemGenerated { get; set; }

            public string? Status { get; set; }
            public string? DSMComments { get; set; }
            public string? RequestCreatedByEmpName { get; set; }
            public string? RequestCreatedOn { get; set; }
            public string? RequestCreatedByUser { get; set; }
            public string? RequestCreatedByUserCode { get; set; }
            public string? RequestCreatedByUserEmpID { get; set; }
            public string? RequestCreatedByTerm { get; set; }
            public string? RequestCreatedByTermIP { get; set; }
            public int ApprovedBySM { get; set; }
            public string? ApprovedDisapprovedOnSM { get; set; }
            public string? SMComments { get; set; }
            public string? SMName { get; set; }
            public string? ApprovedBySMTerm { get; set; }
            public string? ApprovedBySMTermIP { get; set; }

            public string? ApprovedBySMUser { get; set; }
            public string? ApprovedBySMUserCode { get; set; }

            public int ApprovedByBUH { get; set; }
            public string? ApprovedDisapprovedOnBUH { get; set; }

            public string? BUHComments { get; set; }
            public string? BUHName { get; set; }


            public string? ApprovedByBUHTerm { get; set; }
            public string? ApprovedByBUHTermIP { get; set; }

            public string? ApprovedByBUHUser { get; set; }
            public string? ApprovedByBUHUserCode { get; set; }
            public string? LastSavedDate { get; set; }
            public int Empid { get; set; }
        }


        public class TerritorySPOModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? TerritoryID { get; set; }
            public string? SPOEmpCode { get; set; }
            public string? SPOEmpName { get; set; }
            public int DID { get; set; }
            public string? Allocatedwef { get; set; }
            public string? Deallocatedwef { get; set; }
            public bool Active { get; set; }


            public string? DSMComments { get; set; }

            public string? EntUser { get; set; }
            public string? EntUserCode { get; set; }

            public string? EntUserEmpID { get; set; }
            public string? EntUserEmpName { get; set; }

            public string? EntdateTime { get; set; }
            public string? EntTerm { get; set; }
            public string? EntTermIP { get; set; }
            public string? Operation { get; set; }
            public string? UserRole { get; set; }
            public string? AllStatus { get; set; }

            public string? AllDID { get; set; }

            public string? AllSPOID { get; set; }
            public string? AllSPO { get; set; }
            public string? Allallocatedwef { get; set; }
            public string? Alldeallocatedwef { get; set; }

            public string? LastSavedon { get; set; }
            public string? LastSavedby { get; set; }

            public string? Status { get; set; }
            public string? Comments { get; set; }
            public string? RequestCreatedByEmpName { get; set; }
            public string? RequestCreatedOn { get; set; }
            public string? RequestCreatedByUser { get; set; }
            public string? RequestCreatedByUserCode { get; set; }
            public string? RequestCreatedByUserEmpID { get; set; }

            public string? RequestCreatedByTerm { get; set; }
            public string? RequestCreatedByTermIP { get; set; }
            public int? ApprovedBySM { get; set; }
            public string? ApprovedDisapprovedOnSM { get; set; }
            public string? SMComments { get; set; }
            public string? SMName { get; set; }
            public string? ApprovedBySMTerm { get; set; }
            public string? ApprovedBySMTermIP { get; set; }


            public string? ApprovedBySMUser { get; set; }
            public string? ApprovedBySMUserCode { get; set; }

            public int? ApprovedByBUH { get; set; }
            public string? ApprovedDisapprovedOnBUH { get; set; }

            public string? BUHComments { get; set; }
            public string? BUHName { get; set; }


            public string? ApprovedByBUHTerm { get; set; }
            public string? ApprovedByBUHTermIP { get; set; }

            public string? ApprovedByBUHUser { get; set; }
            public string? ApprovedByBUHUserCode { get; set; }
            public string? LastSavedDate { get; set; }
            public int Empid { get; set; }
        }


        public class TeamTerritoriesModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? TerritoryID { get; set; }
            public string? TerritoryName { get; set; }
            public string? BrickId { get; set; }
            public string? Brick { get; set; }

            public string? BrickAssignedto { get; set; }

            public string? ChangeDescriptionSystemGenerated { get; set; }

            public string? DSMComments { get; set; }

            public string? RequestCreatedByDSMName { get; set; }

            public string? RequestCreatedOn { get; set; }

            public int ApprovedBySM { get; set; }

            public string? ApprovedDisapprovedOnSM { get; set; }

            public string? SMComments { get; set; }

            public string? SMName { get; set; }


            public int ApprovedByBUH { get; set; }


            public string? ApprovedDisapprovedOnBUH { get; set; }

            public string? BUHComments { get; set; }

            public string? BUHName { get; set; }
            public int Approvallevel { get; set; }
            public int DID { get; set; }
            public string? EntUser { get; set; }
            public string? EntTerm { get; set; }

            public string? EntUserEmpID { get; set; }
            public string? EntTermIP { get; set; }
            public string? EntUserCode { get; set; }
            public string? UserRole { get; set; }
            public string? EntUserEmpName { get; set; }

            public string? Active { get; set; }
            public string? Status { get; set; }
            public int Empid { get; set; }

            public int Pending { get; set; }

        }




        public class TeamTerritoriesSPOsModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? TerritoryID { get; set; }
            public string? TerritoryName { get; set; }

            public string? SPOId { get; set; }
            public string? SPO { get; set; }

            public string? Allocatedwef { get; set; }

            public string? Deallocatedwef { get; set; }

            public string? DSMComments { get; set; }

            public string? RequestCreatedByDSMName { get; set; }

            public string? RequestCreatedOn { get; set; }

            public string? ChangeDescriptionSystemGenerated { get; set; }

            public int ApprovedBySM { get; set; }

            public string? ApprovedDisapprovedOnSM { get; set; }

            public string? SMComments { get; set; }

            public string? SMName { get; set; }


            public int ApprovedByBUH { get; set; }


            public string? ApprovedDisapprovedOnBUH { get; set; }

            public string? BUHComments { get; set; }

            public string? BUHName { get; set; }
            public int Approvallevel { get; set; }
            public int DID { get; set; }

            public string? EntUser { get; set; }
            public string? EntTerm { get; set; }

            public string? EntUserEmpID { get; set; }
            public string? EntTermIP { get; set; }
            public string? EntUserCode { get; set; }
            public string? UserRole { get; set; }
            public string? EntUserEmpName { get; set; }

            public string? Active { get; set; }
            public string? Status { get; set; }
            public int Empid { get; set; }
            public int Pending { get; set; }



        }
        public class DistributorSaleModel
        {
            public string? Compcode { get; set; }
            public string? SelectedFiscalYear { get; set; }
            public string? MonthIDs { get; set; }
            public string? TeamIDs { get; set; }

        }

        public class SaveTerritoryBricksResponse
        {
            public APIResponse Response { get; set; }
            public List<TerritoryBricksModel> TeamTerritoryBrickList { get; set; }
        }
        public class SaveTerritorySPOResponse
        {
            public APIResponse Response { get; set; }
            public List<TerritorySPOModel> TeamTerritorySPOsList { get; set; }
        }
    }
}