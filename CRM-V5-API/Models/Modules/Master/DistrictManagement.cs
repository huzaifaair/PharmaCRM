using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
using Npgsql;
using NpgsqlTypes;
using Softronic.ERP.DbCommon;
using static CRM_V5_API.Models.Modules.Master.RegionManagement;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;

namespace CRM_V5_API.Models.Modules.Master
{
    public class DistrictManagement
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
        public static DataTable SaveTeamDistrictDSMsReplica(DataTable RegionSMs, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;

            DataSet dsRegionSMs = new DataSet("ds");
            dsRegionSMs.Tables.Add(RegionSMs);
            dsRegionSMs.Tables[0].TableName = "tblDistrictDSMDetailNew";
            string DetailXML = dsRegionSMs.GetXml();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand("SP_CRM_TeamDistrictDSMs_InsertReplica", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("DetailXML", DetailXML);
                        cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                        cmd.Parameters.AddWithValue("Operation", Operation);

                        // Execute the stored procedure and retrieve data
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            da.Fill(savedData, "SavedData");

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

        public static DataTable SaveTeamDistrictDSMs(DataTable RegionSMs, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;

            DataSet dsRegionSMs = new DataSet("ds");
            dsRegionSMs.Tables.Add(RegionSMs);
            dsRegionSMs.Tables[0].TableName = "tblDistrictDSMDetailNew";
            string DetailXML = dsRegionSMs.GetXml();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand("SP_CRM_TeamDistrictDSMs_Insert", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("DetailXML", DetailXML);
                        cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                        cmd.Parameters.AddWithValue("Operation", Operation);

                        // Execute the stored procedure and retrieve data
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            da.Fill(savedData, "SavedData");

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

        public static DataTable SaveTeamDistrictTerritoriesReplica(DataTable DistrictTerritories, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";

            DataSet dsDistrictTerritories = new DataSet("ds");
            dsDistrictTerritories.Tables.Add(DistrictTerritories);
            dsDistrictTerritories.Tables[0].TableName = "tblDistrictTerritoriesDetailNew";
            string DetailXML = dsDistrictTerritories.GetXml();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand("SP_CRM_TeamDistrictTerritories_InsertReplica", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                        cmd.Parameters.AddWithValue("Operation", Operation);
                        cmd.Parameters.AddWithValue("DetailXML", DetailXML);

                        // Execute the stored procedure and retrieve data
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            da.Fill(savedData, "SavedData");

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

        public static DataTable SaveTeamDistrictTerritories(DataTable DistrictTerritories, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";

            DataSet dsDistrictTerritories = new DataSet("ds");
            dsDistrictTerritories.Tables.Add(DistrictTerritories);
            dsDistrictTerritories.Tables[0].TableName = "tblDistrictTerritoriesDetailNew";
            string DetailXML = dsDistrictTerritories.GetXml();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand("SP_CRM_TeamDistrictTerritories_Insert", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("Approvallevel", Approvallevel);
                        cmd.Parameters.AddWithValue("Operation", Operation);
                        cmd.Parameters.AddWithValue("DetailXML", DetailXML);

                        // Execute the stored procedure and retrieve data
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            da.Fill(savedData, "SavedData");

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



        public static DataTable GetSPOEmployees(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetSPOEmployees", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);

                    // Execute the stored procedure and retrieve data
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet SPOEmployeesDataSet = new DataSet();
                        da.Fill(SPOEmployeesDataSet, "SPOEmployees");

                        if (SPOEmployeesDataSet.Tables.Count > 0)
                        {
                            return SPOEmployeesDataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetTerritories(string companyid, string teamId, string DistrictID, string TerritoryID, int SelectedEmpID, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTerritories", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("DistrictID", DistrictID);
                    cmd.Parameters.AddWithValue("TerritoryID", TerritoryID);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);

                    // Execute the stored procedure and retrieve data
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet TerritoriesDataSet = new DataSet();
                        da.Fill(TerritoriesDataSet, "TerritoriesData");

                        if (TerritoriesDataSet.Tables.Count > 0)
                        {
                            return TerritoriesDataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetDistributorBricks(string companyid, string distributorid, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetDistributorBricks", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("distributorid", distributorid);

                    // Execute the stored procedure and retrieve data
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet DistributorBricks = new DataSet();
                        da.Fill(DistributorBricks, "DistributorBricks");

                        if (DistributorBricks.Tables.Count > 0)
                        {
                            return DistributorBricks.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetTeamDistrictTerritoriesReplica(string companyid, string teamId, string DistrictID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamDistrictTerritoryReplica", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("DistrictID", DistrictID);
                    cmd.Parameters.AddWithValue("Operation", Operation);
                    cmd.Parameters.AddWithValue("ApprovalLevel", ApprovalLevel);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);

                    // Execute the stored procedure and retrieve data
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GeneralDSD = new DataSet();
                        da.Fill(GeneralDSD, "TeamRegionDistricts");

                        if (GeneralDSD.Tables.Count > 0)
                        {
                            return GeneralDSD.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetTeamDistrictTerritories(string companyid, string teamId, string DistrictID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamDistrictTerritory", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("DistrictID", DistrictID);
                    cmd.Parameters.AddWithValue("Operation", Operation);
                    cmd.Parameters.AddWithValue("ApprovalLevel", ApprovalLevel);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);

                    // Execute the stored procedure and retrieve data
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GeneralDSD = new DataSet();
                        da.Fill(GeneralDSD, "TeamRegionDistricts");

                        if (GeneralDSD.Tables.Count > 0)
                        {
                            return GeneralDSD.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetTeamDistrictDSMReplica(string companyid, string teamId, string DistrictID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamDistrictDSMReplica", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", teamId);
                    cmd.Parameters.AddWithValue("DistrictID", DistrictID);
                    cmd.Parameters.AddWithValue("Operation", Operation);
                    cmd.Parameters.AddWithValue("ApprovalLevel", ApprovalLevel);
                    cmd.Parameters.AddWithValue("SelectedEmpID", SelectedEmpID);

                    // Execute the stored procedure and retrieve data
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GetTeamDistrictDSM = new DataSet();
                        da.Fill(GetTeamDistrictDSM, "GetTeamDistrictDSM");

                        if (GetTeamDistrictDSM.Tables.Count > 0)
                        {
                            return GetTeamDistrictDSM.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetTeamDistrictDSM(string companyid, string teamId, string DistrictID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamDistrictDSM(:companyid, :teamId, :districtID, :operation, :approvalLevel, :selectedEmpID)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("teamId", teamId);
                    cmd.Parameters.AddWithValue("districtID", DistrictID);
                    cmd.Parameters.AddWithValue("operation", Operation);
                    cmd.Parameters.AddWithValue("approvalLevel", ApprovalLevel);
                    cmd.Parameters.AddWithValue("selectedEmpID", SelectedEmpID);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet resultSet = new DataSet();
                        adapter.Fill(resultSet, "GetTeamDistrictDSM");
                        return resultSet.Tables.Count > 0 ? resultSet.Tables[0] : null;
                    }
                }
            }
        }

        public static DataSet GetTeamDistrictTerritoriesReplica(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmpID, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamDistrictTerritoriesReplica(:companyid, :teamId, :loginEmpid, :approvalLevel, :userID, :loginUserRole, :selectedEmpID)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("teamId", teamId);
                    cmd.Parameters.AddWithValue("loginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("approvalLevel", Approvallevel);
                    cmd.Parameters.AddWithValue("userID", UserID);
                    cmd.Parameters.AddWithValue("loginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("selectedEmpID", SelectedEmpID);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet resultSet = new DataSet();
                        adapter.Fill(resultSet, "GetTeamDistrictTerritories");
                        return resultSet.Tables.Count > 0 ? resultSet : null;
                    }
                }
            }
        }

        public static DataSet GetTeamDistrictTerritories(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmpID, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamDistrictTerritories(:companyid, :teamId, :loginEmpid, :approvalLevel, :userID, :loginUserRole, :selectedEmpID)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("teamId", teamId);
                    cmd.Parameters.AddWithValue("loginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("approvalLevel", Approvallevel);
                    cmd.Parameters.AddWithValue("userID", UserID);
                    cmd.Parameters.AddWithValue("loginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("selectedEmpID", SelectedEmpID);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet resultSet = new DataSet();
                        adapter.Fill(resultSet, "GetTeamDistrictTerritories");
                        return resultSet.Tables.Count > 0 ? resultSet : null;
                    }
                }
            }
        }

        public static DataTable GetTeamDistrictRequestCreation(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamDistrictRequestCreation(:companyid, :loginEmpid, :loginUserid, :loginUserRole)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("loginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("loginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("loginUserRole", LoginUserRole);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet resultSet = new DataSet();
                        adapter.Fill(resultSet, "GetTeamDistrictRequestCreation");
                        return resultSet.Tables.Count > 0 ? resultSet.Tables[0] : null;
                    }
                }
            }
        }

        public static DataTable GetTeamDistrictSM(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamDistrictSM(:companyid, :loginEmpid, :loginUserid, :loginUserRole)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("loginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("loginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("loginUserRole", LoginUserRole);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet resultSet = new DataSet();
                        adapter.Fill(resultSet, "GetTeamDistrictSM");
                        return resultSet.Tables.Count > 0 ? resultSet.Tables[0] : null;
                    }
                }
            }
        }


        public static bool UpdateApprovalStatusDistrictDSMReplica(DataTable DistrictTerritory, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;

            DataSet dsDistrictTerritory = new DataSet("ds");
            dsDistrictTerritory.Tables.Add(DistrictTerritory);
            dsDistrictTerritory.Tables[0].TableName = "tblDistrictDSMmasterNew";
            string DetailXML = dsDistrictTerritory.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var cmd = new NpgsqlCommand("CALL SP_CRM_TeamDistrictDSM_UpdateReplica(:text, :detailxml, :message)", connection))
                        {
                            cmd.Transaction = transaction;
                            cmd.Parameters.AddWithValue("text", Text);
                            cmd.Parameters.AddWithValue("detailxml", DetailXML);

                            var messageParam = new NpgsqlParameter("message", NpgsqlDbType.Varchar, 1000)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(messageParam);

                            recordsAffected = cmd.ExecuteNonQuery();
                            Message = messageParam.Value?.ToString()?.Trim();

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

        public static bool UpdateApprovalStatusDistrictDSM(DataTable DistrictTerritory, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;

            DataSet dsDistrictTerritory = new DataSet("ds");
            dsDistrictTerritory.Tables.Add(DistrictTerritory);
            dsDistrictTerritory.Tables[0].TableName = "tblDistrictDSMmasterNew";
            string DetailXML = dsDistrictTerritory.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var cmd = new NpgsqlCommand("CALL SP_CRM_TeamDistrictDSM_Update(:text, :detailxml, :message)", connection))
                        {
                            cmd.Transaction = transaction;
                            cmd.Parameters.AddWithValue("text", Text);
                            cmd.Parameters.AddWithValue("detailxml", DetailXML);

                            var messageParam = new NpgsqlParameter("message", NpgsqlDbType.Varchar, 1000)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(messageParam);

                            recordsAffected = cmd.ExecuteNonQuery();
                            Message = messageParam.Value?.ToString()?.Trim();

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

        public static bool UpdateApprovalStatusDistrictTerritoryReplica(DataTable DistrictTerritory, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;

            DataSet dsDistrictTerritory = new DataSet("ds");
            dsDistrictTerritory.Tables.Add(DistrictTerritory);
            dsDistrictTerritory.Tables[0].TableName = "tblDistrictTerritoriesmasterNew";
            string DetailXML = dsDistrictTerritory.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var cmd = new NpgsqlCommand("CALL SP_CRM_TeamDistrictTerritory_UpdateReplicaCopy(:text, :detailxml, :message)", connection))
                        {
                            cmd.Transaction = transaction;
                            cmd.Parameters.AddWithValue("text", Text);
                            cmd.Parameters.AddWithValue("detailxml", DetailXML);

                            var messageParam = new NpgsqlParameter("message", NpgsqlDbType.Varchar, 1000)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(messageParam);

                            recordsAffected = cmd.ExecuteNonQuery();
                            Message = messageParam.Value?.ToString()?.Trim();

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

        public static bool UpdateApprovalStatusDistrictTerritory(DataTable DistrictTerritory, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;

            DataSet dsDistrictTerritory = new DataSet("ds");
            dsDistrictTerritory.Tables.Add(DistrictTerritory);
            dsDistrictTerritory.Tables[0].TableName = "tblDistrictTerritoriesmasterNew";
            string DetailXML = dsDistrictTerritory.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var cmd = new NpgsqlCommand("CALL SP_CRM_TeamDistrictTerritory_Update(:text, :detailxml, :message)", connection))
                        {
                            cmd.Transaction = transaction;
                            cmd.Parameters.AddWithValue("text", Text);
                            cmd.Parameters.AddWithValue("detailxml", DetailXML);

                            var messageParam = new NpgsqlParameter("message", NpgsqlDbType.Varchar, 1000)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(messageParam);

                            recordsAffected = cmd.ExecuteNonQuery();
                            Message = messageParam.Value?.ToString()?.Trim();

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


        public static DataTable GetTeamTerritoriesSPO(string companyid, string teamId, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_GetTeamTerritoriesSPO(:companyid, :teamid)", connection))
                {
                    // Add parameters
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("teamid", teamId);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        // Fill DataSet
                        DataSet TeamTerritories = new DataSet();
                        adapter.Fill(TeamTerritories, "TeamTerritories");

                        // Return DataTable if it exists
                        return TeamTerritories.Tables.Count > 0 ? TeamTerritories.Tables[0] : null;
                    }
                }
            }
        }




        public class SPOEmployeeModel
        {
            public string? EmpCode { get; set; }
            public string? EmpName { get; set; }
        }
        public class TerritoryModel
        {

            public string? TeamId { get; set; }
            public string? DistrictId { get; set; }
            public string? TerritoryId { get; set; }
            public string? TerritoryName { get; set; }



        }


        public class DistrictTerritoriesModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? DistrictId { get; set; }
            public string? TerritoryID { get; set; }
            public string? Territory { get; set; }
            public int DID { get; set; }
            public bool Active { get; set; }
            public string? ChangeDescriptionSystemGenerated { get; set; }
            public string? Allocatedwef { get; set; }
            public string? Deallocatedwef { get; set; }
            public string? EntUser { get; set; }
            public string? EntUserCode { get; set; }
            public string? EntUserEmpID { get; set; }
            public string? EntUserEmpName { get; set; }
            public string? EntTerm { get; set; }
            public string? EntTermIP { get; set; }
            public string? Operation { get; set; }
            public string? UserRole { get; set; }
            public string? AllStatus { get; set; }
            public string? AllTerritoryID { get; set; }
            public string? AllTerritory { get; set; }
            public string? LastSavedon { get; set; }
            public string? LastSavedby { get; set; }

            public string? Status { get; set; }
            public string? Comments { get; set; }
            public string? RequestCreatedByEmpName { get; set; }
            public string? RequestCreatedOn { get; set; }
            public string? RequestCreatedByUser { get; set; }
            public string? RequestCreatedByUserCode { get; set; }
            public string? RequestCreatedByUserEmpID { get; set; }
            public string? ApprovedByEmpName { get; set; }
            public string? ApprovalComments { get; set; }
            public string? Approvedon { get; set; }
            public string? ApprovedByUser { get; set; }
            public string? ApprovedByUserCode { get; set; }
            public string? ApprovedByEmpID { get; set; }

            public string? ApprovedByTerm { get; set; }
            public string? ApprovedByTermIP { get; set; }

            public string? RequestCreatedByTerm { get; set; }
            public string? RequestCreatedByTermIP { get; set; }
            public string? LastSavedDate { get; set; }

            public string? AllDID { get; set; }
            public int? ApprovedByBUH { get; set; }
            public int Empid { get; set; }



        }


        public class DistrictTerritoriesDSMModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? DistrictId { get; set; }
            public string? DSMEmpCode { get; set; }
            public string? DSMEmpName { get; set; }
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

            public string? AllDSMID { get; set; }
            public string? AllDSM { get; set; }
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
            public string? ApprovedByEmpName { get; set; }
            public string? ApprovalComments { get; set; }
            public string? Approvedon { get; set; }
            public string? ApprovedByUser { get; set; }
            public string? ApprovedByUserCode { get; set; }
            public string? ApprovedByEmpID { get; set; }

            public string? ApprovedByTerm { get; set; }
            public string? ApprovedByTermIP { get; set; }

            public string? RequestCreatedByTerm { get; set; }
            public string? RequestCreatedByTermIP { get; set; }
            public string? LastSavedDate { get; set; }

            public string? AllDID { get; set; }
            public int? ApprovedByBUH { get; set; }
            public int Empid { get; set; }
        }


        public class TeamDistrictTerritoriesModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? DistrictId { get; set; }
            public string? DistrictName { get; set; }

            public string? Territory { get; set; }
            public string? TerritoryID { get; set; }

            public string? DistrictAssignedto { get; set; }

            public string? ChangeDescriptionSystemGenerated { get; set; }

            public string? SMComments { get; set; }
            public string? RequestCreatedBySMName { get; set; }
            public string? RequestCreatedOn { get; set; }

            public int ApprovedByBUH { get; set; }
            public string? ApprovedDisapprovedOn { get; set; }

            public string? BUHComments { get; set; }

            public string? BUHName { get; set; }

            public string? DID { get; set; }

            public int ApprovalLevel { get; set; }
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



        public class TeamDistrictDSMModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? DistrictId { get; set; }
            public string? DistrictName { get; set; }
            public string? DSMId { get; set; }
            public string? DSM { get; set; }
            public string? Allocatedwef { get; set; }
            public string? Deallocatedwef { get; set; }

            public string? SMComments { get; set; }
            public string? RequestCreatedBySMName { get; set; }
            public string? RequestCreatedOn { get; set; }

            public int ApprovedByBUH { get; set; }
            public string? ApprovedDisapprovedOn { get; set; }

            public string? BUHComments { get; set; }

            public string? BUHName { get; set; }

            public string? DID { get; set; }

            public int ApprovalLevel { get; set; }
            public string? EntUser { get; set; }
            public string? EntTerm { get; set; }

            public string? EntUserEmpID { get; set; }
            public string? EntTermIP { get; set; }
            public string? EntUserCode { get; set; }
            public string? UserRole { get; set; }
            public string? EntUserEmpName { get; set; }

            public string? Active { get; set; }
            public string? Status { get; set; }
            public int Pending { get; set; }

            public int Empid { get; set; }



        }
        public class TeamSMModel
        {
            public string? CompCode { get; set; }
            public string? EmpCode { get; set; }
            public string? EmpName { get; set; }
            public string? EmpRole { get; set; }



        }
        public class SaveDistrictTerritorysResponse
        {
            public APIResponse Response { get; set; }
            public List<DistrictTerritoriesModel> TeamDistrictTerritorysList { get; set; }
        }
        public class SaveDistrictDSMResponse
        {
            public APIResponse Response { get; set; }
            public List<DistrictTerritoriesDSMModel> TeamDistrictDSMsList { get; set; }
        }




    }
}
