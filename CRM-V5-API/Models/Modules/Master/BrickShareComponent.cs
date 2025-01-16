using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Softronic.ERP.DbCommon;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;

namespace CRM_V5_API.Models.Modules.Master
{
    public class BrickShareComponent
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
                using (NpgsqlConnection conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand("SP_CRM_TeamTerritorySPOs_Insert", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                        cmd.Parameters.AddWithValue("@Operation", Operation);
                        cmd.Parameters.AddWithValue("@DetailXML", DetailXML);

                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable savedData = new DataTable();
                            da.Fill(savedData);
                            return savedData;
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
                using (NpgsqlConnection conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand("SP_CRM_TeamTerritortBricks_Insert", conn)) // Check correct procedure name
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                        cmd.Parameters.AddWithValue("@Operation", Operation);
                        cmd.Parameters.AddWithValue("@DetailXML", DetailXML);

                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable savedData = new DataTable();
                            da.Fill(savedData);
                            return savedData;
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

        public static DataTable GetDistributor(string companyid, string teamId, string TerritoryID, string DistributorID, string ConnectionString)
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
                {
                    conn.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetDistributor", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@companyid", companyid);
                        cmd.Parameters.AddWithValue("@teamId", teamId);
                        cmd.Parameters.AddWithValue("@TerritoryID", TerritoryID);
                        cmd.Parameters.AddWithValue("@DistributorID", DistributorID);

                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable distributorData = new DataTable();
                            da.Fill(distributorData);
                            return distributorData;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return null;
            }
        }

        public static DataTable GetDistributorBricks(string companyId, string TeamId, string TerritoryID, string DistributorID, string BrickID, string ConnectionString)
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
                {
                    conn.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetBricks", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@companyid", companyId);
                        cmd.Parameters.AddWithValue("@TeamId", TeamId);
                        cmd.Parameters.AddWithValue("@TerritoryID", TerritoryID);
                        cmd.Parameters.AddWithValue("@DistributorID", DistributorID);
                        cmd.Parameters.AddWithValue("@BrickID", BrickID);

                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable bricksData = new DataTable();
                            da.Fill(bricksData);
                            return bricksData;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return null;
            }
        }

        public static DataTable GetTeamTerritoriesBricks(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoryBrick", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@TerritoryID", TerritoryID);
                    cmd.Parameters.AddWithValue("@Operation", Operation);
                    cmd.Parameters.AddWithValue("@ApprovalLevel", ApprovalLevel);

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable teamTerritoriesBricks = new DataTable();
                        da.Fill(teamTerritoriesBricks);
                        return teamTerritoriesBricks;
                    }
                }
            }
        }

        public static DataTable GetBrickShareParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_GetBrickShareParent", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable brickShareParent = new DataTable();
                        da.Fill(brickShareParent);
                        return brickShareParent;
                    }
                }
            }
        }

        public static DataTable GetBrickShareParentReplica(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_GetBrickShareParentReplica", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable brickShareParentReplica = new DataTable();
                        da.Fill(brickShareParentReplica);
                        return brickShareParentReplica;
                    }
                }
            }
        }

        public static DataTable GetTeamTerritoriesSPOs(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritorySPO", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@TerritoryID", TerritoryID);
                    cmd.Parameters.AddWithValue("@Operation", Operation);
                    cmd.Parameters.AddWithValue("@ApprovalLevel", ApprovalLevel);

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable teamTerritoriesSPOs = new DataTable();
                        da.Fill(teamTerritoriesSPOs);
                        return teamTerritoriesSPOs;
                    }
                }
            }
        }

        public static DataTable GetTeamTerritoryDSM(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamDSM", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@LoginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable teamTerritoryDSM = new DataTable();
                        da.Fill(teamTerritoryDSM);
                        return teamTerritoryDSM;
                    }
                }
            }
        }

        public static DataTable GetTeamTerritoryDSMReplica(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamDSMBrickReplica", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@LoginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable teamTerritoryDSMReplica = new DataTable();
                        da.Fill(teamTerritoryDSMReplica);
                        return teamTerritoryDSMReplica;
                    }
                }
            }
        }

        public static DataTable GetTeamBricks(string companyid, string TeamId, int LoginEmpid, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_GetTeamBrick", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", TeamId);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable teamBricks = new DataTable();
                        da.Fill(teamBricks);
                        return teamBricks;
                    }
                }
            }
        }


        public static DataTable GetTeamTerritoriesSPOsParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                using (var command = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamTerritoriesSPOsParent(@companyid, @TeamId, @LoginEmpid, @Approvallevel, @UserID, @LoginUserRole, @SelectedEmployee)", connection))
                {
                    command.Parameters.AddWithValue("@companyid", companyid);
                    command.Parameters.AddWithValue("@TeamId", teamId);
                    command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                    command.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                    var adapter = new NpgsqlDataAdapter(command);
                    var dataset = new DataSet();
                    adapter.Fill(dataset);

                    return dataset.Tables.Count > 0 ? dataset.Tables[0] : null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesBricksParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                using (var command = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamTerritoriesBricksParent(@companyid, @TeamId, @LoginEmpid, @Approvallevel, @UserID, @LoginUserRole, @SelectedEmployee)", connection))
                {
                    command.Parameters.AddWithValue("@companyid", companyid);
                    command.Parameters.AddWithValue("@TeamId", teamId);
                    command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                    command.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);

                    var adapter = new NpgsqlDataAdapter(command);
                    var dataset = new DataSet();
                    adapter.Fill(dataset);

                    return dataset.Tables.Count > 0 ? dataset.Tables[0] : null;
                }
            }
        }

        public static DataSet GetTeamTerritories(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                using (var command = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamTerritoryBricks(@companyid, @TeamId, @LoginEmpid, @Approvallevel, @UserID, @LoginUserRole)", connection))
                {
                    command.Parameters.AddWithValue("@companyid", companyid);
                    command.Parameters.AddWithValue("@TeamId", teamId);
                    command.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    command.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                    var adapter = new NpgsqlDataAdapter(command);
                    var dataset = new DataSet();
                    adapter.Fill(dataset);

                    return dataset.Tables.Count > 0 ? dataset : null;
                }
            }
        }

        public static bool UpdateApprovalStatusTerritorySPO(DataTable TerritoryBrick, string Text, string connectionString, out string Message)
        {
            Message = "";
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    var xmlData = new DataSet();
                    xmlData.Tables.Add(TerritoryBrick);
                    xmlData.Tables[0].TableName = "tblTerritorySPOmasterNew";
                    string detailXml = xmlData.GetXml();

                    using (var command = new NpgsqlCommand("CALL SP_CRM_TeamTerritorySPO_Update(@Text, @DetailXML, @Message)", connection))
                    {
                        command.Parameters.AddWithValue("@Text", Text);
                        command.Parameters.AddWithValue("@DetailXML", detailXml);
                        var messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar)
                        {
                            Size = 1000,
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(messageParam);

                        command.ExecuteNonQuery();
                        Message = messageParam.Value.ToString();
                    }

                    return Message.Contains("Successful");
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return false;
            }
        }

        public static bool UpdateApprovalStatusTerritoryBrick(DataTable TerritoryBrick, string Text, string connectionString, out string Message)
        {
            Message = "";
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    var xmlData = new DataSet();
                    xmlData.Tables.Add(TerritoryBrick);
                    xmlData.Tables[0].TableName = "SS_BrickShareAllocation";
                    string detailXml = xmlData.GetXml();

                    using (var command = new NpgsqlCommand("CALL SP_BrickShare_Insert(@Text, @DetailXML, @Message)", connection))
                    {
                        command.Parameters.AddWithValue("@Text", Text);
                        command.Parameters.AddWithValue("@DetailXML", detailXml);
                        var messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar)
                        {
                            Size = 1000,
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(messageParam);

                        command.ExecuteNonQuery();
                        Message = messageParam.Value.ToString();
                    }

                    return Message.Contains("Successful");
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return false;
            }
        }


        public static bool UpdateApprovalStatusTerritoryBrickReplica(DataTable TerritoryBrick, string Text, string connectionString, out string Message)
        {
            Message = "";
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    var xmlData = new DataSet();
                    xmlData.Tables.Add(TerritoryBrick);
                    xmlData.Tables[0].TableName = "SS_BrickShareAllocation";
                    string detailXml = xmlData.GetXml();

                    using (var command = new NpgsqlCommand("CALL SP_BrickShareReplica_Insert(@Text, @DetailXML, @Message)", connection))
                    {
                        command.Parameters.AddWithValue("@Text", Text);
                        command.Parameters.AddWithValue("@DetailXML", detailXml);
                        var messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar)
                        {
                            Size = 1000,
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(messageParam);

                        command.ExecuteNonQuery();
                        Message = messageParam.Value?.ToString()?.Trim();

                        if (string.IsNullOrEmpty(Message))
                            Message = "Successful";

                        return Message.Contains("Successful");
                    }
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return false;
            }
        }

        public static DataTable GetTeamTerritoriesSPO(string companyid, string teamId, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                using (var command = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamTerritoriesSPO(@companyid, @TeamId)", connection))
                {
                    command.Parameters.AddWithValue("@companyid", companyid);
                    command.Parameters.AddWithValue("@TeamId", teamId);

                    var adapter = new NpgsqlDataAdapter(command);
                    var dataset = new DataSet();
                    adapter.Fill(dataset);

                    return dataset.Tables.Count > 0 ? dataset.Tables[0] : null;
                }
            }
        }

        public static List<TerritoryList> GetTerritoryByUsingEmployeeId(string EmpId, string connectionString)
        {
            var territories = new List<TerritoryList>();

            using (var connection = new NpgsqlConnection(connectionString))
            {
                using (var command = new NpgsqlCommand("CALL DD_SP_GetTeamAndTerritoriesByEmployeeId(@EmployeeId)", connection))
                {
                    command.Parameters.AddWithValue("@EmployeeId", EmpId);
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            territories.Add(new TerritoryList
                            {
                                TerritoryID = reader["TerritoryID"].ToString(),
                                TerritoryName = reader["TerritoryName"].ToString()
                            });
                        }
                    }
                }
            }

            return territories;
        }

        public static GetSPOByTerritoryId GetSPODetailsByTerritoryId(string territoryId, string connectionString)
        {
            var spoData = new GetSPOByTerritoryId();

            using (var connection = new NpgsqlConnection(connectionString))
            {
                using (var command = new NpgsqlCommand("CALL DD_SP_GETSPODETAILS_USING_TERRITORYID(@TerritoryId)", connection))
                {
                    command.Parameters.AddWithValue("@TerritoryId", territoryId);
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            spoData.TerritoryId = reader["TerritoryID"].ToString();
                            spoData.SPOEmpCode = reader["SPOEmpCode"].ToString();
                            spoData.SPOId = reader["SPOId"].ToString();
                            spoData.SPOName = reader["SPOName"].ToString();
                        }
                    }
                }
            }

            return spoData;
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
        public class BTeamDSMModel
        {
            public string? CompCode { get; set; }
            public string? EmpCode { get; set; }
            public string? EmpName { get; set; }
            public string? EmpRole { get; set; }



        }

        public class TeamBrickModel
        {
            public string? BrickId { get; set; }
            public string? BrickName { get; set; }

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
        }

        public class BTeamTerritoriesModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? TerritoryID { get; set; }
            public string? TerritoryName { get; set; }
            public string? BrickId { get; set; }
            public string? BrickName { get; set; }

            public decimal? SharePercentage { get; set; }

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
            public int BSID { get; set; }
            public string? EntUser { get; set; }
            public string? EntTerm { get; set; }

            public string? EntUserEmpID { get; set; }
            public string? EntTermIP { get; set; }
            public string? EntUserCode { get; set; }
            public string? UserRole { get; set; }
            public string? EntUserEmpName { get; set; }

            public string? Active { get; set; }
            public string? Status { get; set; }

            public string? SelfTerritory { get; set; }


        }

        public class TeamTerritoriesBrickModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? DistrictName { get; set; }
            public string? TerritoryID { get; set; }
            public string? TerritoryName { get; set; }
            public string? BrickId { get; set; }
            public string? BrickName { get; set; }
            public decimal? SharePercentage { get; set; }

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
            public int BSID { get; set; }
            public string? EntUser { get; set; }
            public string? EntTerm { get; set; }

            public string? EntUserEmpID { get; set; }
            public string? EntTermIP { get; set; }
            public string? EntUserCode { get; set; }
            public string? UserRole { get; set; }
            public string? EntUserEmpName { get; set; }

            public string? Status { get; set; }

            public string? TotalShare { get; set; }
            public string? SelfTerritory { get; set; }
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
