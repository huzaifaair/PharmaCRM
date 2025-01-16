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
                using (var conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_TeamTerritorySPOs_Insert", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                        cmd.Parameters.AddWithValue("@Operation", Operation);
                        cmd.Parameters.AddWithValue("@DetailXML", DetailXML);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            adapter.Fill(savedData);
                            return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                        }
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
                using (var conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_TeamTerritorySPOs_InsertReplica", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                        cmd.Parameters.AddWithValue("@Operation", Operation);
                        cmd.Parameters.AddWithValue("@DetailXML", DetailXML);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            adapter.Fill(savedData);
                            return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                        }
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
                using (var conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_TeamTerritortBricks_Insert", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                        cmd.Parameters.AddWithValue("@Operation", Operation);
                        cmd.Parameters.AddWithValue("@DetailXML", DetailXML);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            adapter.Fill(savedData);
                            return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                        }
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
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    objStoredProc.CommandTimeout = 0;
                    objStoredProc.ProcedureName = "SP_CRM_TeamTerritortBricks_InsertReplica";

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@DetailXML", DetailXML)
                        }
                    );

                    DataSet savedData = new DataSet();
                    objStoredProc.Execute(savedData, "SavedData");

                    return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                }
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }

        public static DataTable GetTerritoryManagementStatus(string CompCode, string teamId, string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                objStoredProc.CommandTimeout = 0;
                objStoredProc.ProcedureName = "SP_CRM_TerritoryManagementPending";

                objStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@Compcode", CompCode)
                    }
                );

                DataSet DistributorsDataSet = new DataSet();
                objStoredProc.Execute(DistributorsDataSet, "Teams");

                return DistributorsDataSet.Tables.Count > 0 ? DistributorsDataSet.Tables[0] : null;
            }
        }

        public static DataTable GetDistributor(string companyid, string teamId, string TerritoryID, string DistributorID, int SelectedEmpID, string DistributorTypeID, string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                objStoredProc.CommandTimeout = 0;
                objStoredProc.ProcedureName = "Sp_PharmaCRM_GetDistributor";

                objStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@teamId", teamId),
                new SqlParameter("@TerritoryID", TerritoryID),
                new SqlParameter("@DistributorID", DistributorID),
                new SqlParameter("@SelectedEmpID", SelectedEmpID),
                new SqlParameter("@DistributorTypeID", DistributorTypeID)
                    }
                );

                DataSet DistributorsDataSet = new DataSet();
                objStoredProc.Execute(DistributorsDataSet, "Teams");

                return DistributorsDataSet.Tables.Count > 0 ? DistributorsDataSet.Tables[0] : null;
            }
        }

        public static DataTable GetDistributorBricks(string companyId, string TeamId, string TerritoryID, string DistributorID, string BrickID, int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                objStoredProc.CommandTimeout = 0;
                objStoredProc.ProcedureName = "Sp_PharmaCRM_GetBricks";

                objStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyId),
                new SqlParameter("@TeamId", TeamId),
                new SqlParameter("@TerritoryID", TerritoryID),
                new SqlParameter("@DistributorID", DistributorID),
                new SqlParameter("@BrickID", BrickID),
                new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    }
                );

                DataSet DistributorBricks = new DataSet();
                objStoredProc.Execute(DistributorBricks, "DistributorBricks");

                return DistributorBricks.Tables.Count > 0 ? DistributorBricks.Tables[0] : null;
            }
        }

        public static DataTable GetTeamTerritoriesBricksReplica(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                objStoredProc.CommandTimeout = 0;
                objStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoryBrickReplica";

                objStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId),
                new SqlParameter("@TerritoryID", TerritoryID),
                new SqlParameter("@Operation", Operation),
                new SqlParameter("@ApprovalLevel", ApprovalLevel),
                new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    }
                );

                DataSet TeamTerritoriesBricks = new DataSet();
                objStoredProc.Execute(TeamTerritoriesBricks, "TeamTerritoriesBricks");

                return TeamTerritoriesBricks.Tables.Count > 0 ? TeamTerritoriesBricks.Tables[0] : null;
            }
        }

        public static DataTable GetTeamTerritoriesBricks(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                objStoredProc.CommandTimeout = 0;
                objStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoryBrick";

                objStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId),
                new SqlParameter("@TerritoryID", TerritoryID),
                new SqlParameter("@Operation", Operation),
                new SqlParameter("@ApprovalLevel", ApprovalLevel),
                new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    }
                );

                DataSet TeamTerritoriesBricks = new DataSet();
                objStoredProc.Execute(TeamTerritoriesBricks, "TeamTerritoriesBricks");

                return TeamTerritoriesBricks.Tables.Count > 0 ? TeamTerritoriesBricks.Tables[0] : null;
            }
        }

        public static DataTable GetTeamTerritoriesSPOsReplica(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                objStoredProc.CommandTimeout = 0;
                objStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritorySPOReplica";

                objStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId),
                new SqlParameter("@TerritoryID", TerritoryID),
                new SqlParameter("@Operation", Operation),
                new SqlParameter("@ApprovalLevel", ApprovalLevel),
                new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    }
                );

                DataSet TeamTerritoriesSPOs = new DataSet();
                objStoredProc.Execute(TeamTerritoriesSPOs, "TeamTerritoriesSPOs");

                return TeamTerritoriesSPOs.Tables.Count > 0 ? TeamTerritoriesSPOs.Tables[0] : null;
            }
        }

        public static DataTable GetTeamTerritoriesSPOs(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                objStoredProc.CommandTimeout = 0;
                objStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritorySPO";

                objStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId),
                new SqlParameter("@TerritoryID", TerritoryID),
                new SqlParameter("@Operation", Operation),
                new SqlParameter("@ApprovalLevel", ApprovalLevel),
                new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    }
                );

                DataSet TeamTerritoriesSPOs = new DataSet();
                objStoredProc.Execute(TeamTerritoriesSPOs, "TeamTerritoriesSPOs");

                return TeamTerritoriesSPOs.Tables.Count > 0 ? TeamTerritoriesSPOs.Tables[0] : null;
            }
        }

        public static DataTable GetTeamBricksWithoutSharing(string companyid, int teamId, string TerritoryID, string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                objStoredProc.CommandTimeout = 0;
                objStoredProc.ProcedureName = "Sp_PharmaCRM_GetBrickWithMultipleTerritory";

                objStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@teamId", teamId),
                new SqlParameter("@TerritoryID", TerritoryID)
                    }
                );

                DataSet DSGeneral = new DataSet();
                objStoredProc.Execute(DSGeneral, "GetTeamBricksWithoutSharing");

                return DSGeneral.Tables.Count > 0 ? DSGeneral.Tables[0] : null;
            }
        }






        public static DataTable GetTeamTerritoryDSMReplica(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_GetTeamDSMReplica", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@companyid", companyid);
                command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                command.Parameters.AddWithValue("@LoginUserid", LoginUserid);
                command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet ds = new DataSet();
                dataAdapter.Fill(ds, "GetTeamTerritoryDSM");

                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetTeamTerritoryDSM(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_GetTeamDSM", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@companyid", companyid);
                command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                command.Parameters.AddWithValue("@LoginUserid", LoginUserid);
                command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet ds = new DataSet();
                dataAdapter.Fill(ds, "GetTeamTerritoryDSM");

                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesSPOsParentReplica(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesSPOsParentReplica", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@companyid", companyid);
                command.Parameters.AddWithValue("@TeamId", teamId);
                command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                command.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet ds = new DataSet();
                dataAdapter.Fill(ds, "TeamTerritories");

                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesSPOsParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesSPOsParent", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@companyid", companyid);
                command.Parameters.AddWithValue("@TeamId", teamId);
                command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                command.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet ds = new DataSet();
                dataAdapter.Fill(ds, "TeamTerritories");

                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    return null;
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
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_GetTeamBricksWithoutSharingOnly", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@companyid", companyid);
                command.Parameters.AddWithValue("@TeamId", teamId);
                command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                command.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet ds = new DataSet();
                dataAdapter.Fill(ds, "TeamTerritories");

                if (ds.Tables.Count > 0)
                {
                    return ds;
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataSet GetTeamBricksWithoutSharing(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_GetTeamBricksWithoutSharing", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@companyid", companyid);
                command.Parameters.AddWithValue("@TeamId", teamId);
                command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                command.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet ds = new DataSet();
                dataAdapter.Fill(ds, "TeamTerritories");

                if (ds.Tables.Count > 0)
                {
                    return ds;
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesBricksParentReplica(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesBricksParentReplica", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@companyid", companyid);
                command.Parameters.AddWithValue("@TeamId", teamId);
                command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                command.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet ds = new DataSet();
                dataAdapter.Fill(ds, "TeamTerritories");

                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesBricksParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesBricksParent", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@companyid", companyid);
                command.Parameters.AddWithValue("@TeamId", teamId);
                command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                command.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet ds = new DataSet();
                dataAdapter.Fill(ds, "TeamTerritories");

                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        //public static DataSet GetTeamTerritoriesBricksParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        //{
        //    using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
        //    {
        //        if (GeneralStoredProc.Connection == null)
        //            GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

        //        DataSet GeneralDS = new DataSet();
        //        GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoriesBricksParent";
        //        //billsStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritories";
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




        public static DataSet GetTeamTerritories(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoryBricks", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@companyid", companyid);
                command.Parameters.AddWithValue("@TeamId", teamId);
                command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet ds = new DataSet();
                dataAdapter.Fill(ds, "TeamTerritories");

                if (ds.Tables.Count > 0)
                {
                    return ds;
                }
                else
                {
                    return null;
                }
            }
        }

        public static bool UpdateApprovalStatusTerritorySPO(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction oTransaction = null;

            DataSet dsTerritoryBrick = new DataSet("ds");
            dsTerritoryBrick.Tables.Add(TerritoryBrick);
            dsTerritoryBrick.Tables[0].TableName = "tblTerritorySPOmasterNew";
            string DetailXML = dsTerritoryBrick.GetXml();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    NpgsqlCommand command = new NpgsqlCommand("SP_CRM_TeamTerritorySPO_Update", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    oTransaction = connection.BeginTransaction();
                    command.Transaction = oTransaction;

                    command.Parameters.AddWithValue("@Text", Text);
                    command.Parameters.AddWithValue("@DetailXML", DetailXML);
                    NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(messageParam);

                    recordsAffected = command.ExecuteNonQuery();
                    Message = messageParam.Value.ToString().Trim();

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
                Message = ex.Message;
                return false;
            }
        }

        public static bool UpdateApprovalStatusTerritorySPOReplica(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction oTransaction = null;

            DataSet dsTerritoryBrick = new DataSet("ds");
            dsTerritoryBrick.Tables.Add(TerritoryBrick);
            dsTerritoryBrick.Tables[0].TableName = "tblTerritorySPOmasterNew";
            string DetailXML = dsTerritoryBrick.GetXml();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    NpgsqlCommand command = new NpgsqlCommand("SP_CRM_TeamTerritorySPO_UpdateReplica", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    oTransaction = connection.BeginTransaction();
                    command.Transaction = oTransaction;

                    command.Parameters.AddWithValue("@Text", Text);
                    command.Parameters.AddWithValue("@DetailXML", DetailXML);
                    NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(messageParam);

                    recordsAffected = command.ExecuteNonQuery();
                    Message = messageParam.Value.ToString().Trim();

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
                Message = ex.Message;
                return false;
            }
        }

        public static bool UpdateApprovalStatusTerritoryBrick(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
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
                using (NpgsqlConnection connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    NpgsqlCommand command = new NpgsqlCommand("SP_CRM_TeamTerritoryBrick_Update", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    oTransaction = connection.BeginTransaction();
                    command.Transaction = oTransaction;

                    command.Parameters.AddWithValue("@Text", Text);
                    command.Parameters.AddWithValue("@DetailXML", DetailXML);
                    NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(messageParam);

                    recordsAffected = command.ExecuteNonQuery();
                    Message = messageParam.Value.ToString().Trim();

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
                Message = ex.Message;
                return false;
            }
        }






        public static bool UpdateApprovalStatusTerritoryBrickReplica(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsTerritoryBrick = new DataSet("ds");
            dsTerritoryBrick.Tables.Add(TerritoryBrick);
            dsTerritoryBrick.Tables[0].TableName = "tblTerritoryBrickmasterNew";
            string DetailXML = dsTerritoryBrick.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                    objStoredProc.CommandTimeout = 0;

                    objStoredProc.ProcedureName = "SP_CRM_TeamTerritoryBrick_UpdateReplica";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {
                    new SqlParameter("@Text", Text),
                    new SqlParameter("@DetailXML", DetailXML),
                    new SqlParameter("@Message", SqlDbType.NVarChar, 1000)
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

        public static DataTable GetTeamTerritoriesSPO(string companyid, string teamId, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamTerritories = new DataSet();
                billsStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoriesSPO";
                billsStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId)
                    }
                );
                billsStoredProc.Execute(TeamTerritories, "TeamTerritories");
                if (TeamTerritories.Tables.Count > 0)
                {
                    return TeamTerritories.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataSet GetTeamBricksBrickWithoutTerritory(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamBricksBrickWithoutTerritory";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId),
                new SqlParameter("@LoginEmpid", LoginEmpid),
                new SqlParameter("@Approvallevel", Approvallevel),
                new SqlParameter("@UserID", UserID),
                new SqlParameter("@LoginUserRole", LoginUserRole),
                new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    }
                );
                GeneralStoredProc.Execute(GeneralDS, "TeamTerritories");
                if (GeneralDS.Tables.Count > 0)
                {
                    return GeneralDS;
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetTeamBricksBrickWithoutTerritoryCity(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamBricksBrickWithoutTerritoryCity";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId),
                new SqlParameter("@LoginEmpid", LoginEmpid),
                new SqlParameter("@Approvallevel", Approvallevel),
                new SqlParameter("@UserID", UserID),
                new SqlParameter("@LoginUserRole", LoginUserRole),
                new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    }
                );

                GeneralStoredProc.Execute(GeneralDS, "TeamTerritories");

                if (GeneralDS.Tables.Count > 0)
                {
                    return GeneralDS.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetTeamBricksBrickWithoutShareingAllocation(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamBricksWithoutSharingForExcel";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId),
                new SqlParameter("@LoginEmpid", LoginEmpid),
                new SqlParameter("@Approvallevel", Approvallevel),
                new SqlParameter("@UserID", UserID),
                new SqlParameter("@LoginUserRole", LoginUserRole),
                new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    }
                );

                GeneralStoredProc.Execute(GeneralDS, "TeamTerritories");

                if (GeneralDS.Tables.Count > 0)
                {
                    return GeneralDS.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataSet GetDistributorSaleReport(string Compcode, string SelectedFiscalYear, string MonthIDs, string TeamIDs, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetSalesData";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                new SqlParameter("@Compcode", Compcode),
                new SqlParameter("@SelectedFiscalYear", SelectedFiscalYear),
                new SqlParameter("@MonthIDs", MonthIDs),
                new SqlParameter("@TeamIDs", TeamIDs)
                    }
                );

                GeneralStoredProc.Execute(GeneralDS, "TeamTerritories");

                if (GeneralDS.Tables.Count > 0)
                {
                    return GeneralDS;
                }
                else
                {
                    return null;
                }
            }
        }

        public List<TerritoryList> GetTerritoryByUsingEmployeeId(string EmpId, string connectionString, string TerritoryId)
        {
            List<TerritoryList> TL = new List<TerritoryList>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("DD_SP_GetTeamAndTerritoriesByEmployeeId", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", EmpId);

                con.Open();
                SqlDataReader TeamAndTerritoryDataReader = cmd.ExecuteReader();

                while (TeamAndTerritoryDataReader.Read())
                {
                    TL.Add(new TerritoryList()
                    {
                        TerritoryID = TeamAndTerritoryDataReader.TryGetValue<string>("TerritoryID"),
                        TerritoryName = TeamAndTerritoryDataReader.TryGetValue<string>("TerritoryName")
                    });
                }

                TeamAndTerritoryDataReader.Close();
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

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string SP_GetSPODetails = "DD_SP_GETSPODETAILS_USING_TERRITORYID";
                NpgsqlCommand cmd = new NpgsqlCommand(SP_GetSPODetails, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TerritoryId", territoryId);

                con.Open();
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        GetSPOByTerritoryId spo = new GetSPOByTerritoryId
                        {
                            TerritoryId = reader.GetString(reader.GetOrdinal("TerritoryID")),
                            SPOEmpCode = reader.GetString(reader.GetOrdinal("SPOEmpCode")),
                            SPOId = reader.GetString(reader.GetOrdinal("AllSPOID")),
                            SPOName = reader.GetString(reader.GetOrdinal("AllSPO")),
                        };
                        spoData.Add(spo);
                    }
                }
            }

            // will be removed after testing
            if (spoData.Count == 0)
            {
                spoData.Add(new GetSPOByTerritoryId
                {
                    TerritoryId = "301",
                    SPOEmpCode = "DummyEmpCode1",
                    SPOId = "DummySPOID1",
                    SPOName = "DummySPOName1",
                });
                spoData.Add(new GetSPOByTerritoryId
                {
                    TerritoryId = "302",
                    SPOEmpCode = "DummyEmpCode2",
                    SPOId = "DummySPOID2",
                    SPOName = "DummySPOName2",
                });
                spoData.Add(new GetSPOByTerritoryId
                {
                    TerritoryId = "303",
                    SPOEmpCode = "DummyEmpCode3",
                    SPOId = "DummySPOID3",
                    SPOName = "DummySPOName3",
                });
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

        public class ExcelReportServicesWithoutSharingAllocation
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
                // No direct database interaction here, so the method remains similar.
                System.Data.DataTable tabletab4 = distrubtortab4;

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    // Adding worksheet to the Excel workbook
                    ExcelWorksheet ws4 = pck.Workbook.Worksheets.Add("Unallocated Brick");

                    // Assuming `GeneralizeExcelReportComponent` is a utility that deals with Excel data formatting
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

            // Populate dtHeader or dtHeaderData if you need specific data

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
