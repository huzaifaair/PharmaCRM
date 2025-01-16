using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models.Modules.Setup;
using Npgsql;
using Softronic.ERP.DbCommon;


namespace CRM_V5_API.Models.Modules.Master
{
    public class RegionManagement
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





        public static DataTable SaveRegionSMs(DataTable RegionSMs, string Operation, string ConnectionString, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction transaction = null;

            DataSet dsRegionSMs = new DataSet("ds");
            dsRegionSMs.Tables.Add(RegionSMs);
            dsRegionSMs.Tables[0].TableName = "tblRegionSMDetailNew";
            string DetailXML = dsRegionSMs.GetXml();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand("SP_CRM_TeamRegionSMs_Insert", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@DetailXML", DetailXML);
                        command.Parameters.AddWithValue("@Operation", Operation);

                        transaction = connection.BeginTransaction();
                        command.Transaction = transaction;

                        // Execute the stored procedure
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command);
                        DataSet savedData = new DataSet();
                        adapter.Fill(savedData, "SavedData");

                        if (savedData.Tables.Count > 0)
                        {
                            return savedData.Tables[0];
                        }
                        else
                        {
                            return new DataTable();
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

        public static bool UpdateApprovalStatusRegionSM(DataTable RegionSM, string ConnectionString, out string Message)
        {
            Message = "";
            NpgsqlTransaction transaction = null;
            DataSet dsRegionSM = new DataSet("ds");
            dsRegionSM.Tables.Add(RegionSM);
            dsRegionSM.Tables[0].TableName = "tblRegionSMmasterNew";
            string DetailXML = dsRegionSM.GetXml();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand("SP_CRM_TeamRegionSMs_InsertUpdate", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@DetailXML", DetailXML);
                        NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar, 1000) { Direction = ParameterDirection.Output };
                        command.Parameters.Add(messageParam);

                        transaction = connection.BeginTransaction();
                        command.Transaction = transaction;

                        int recordsAffected = command.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();
                        transaction.Commit();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return false;
            }
        }

        public static bool UpdateApprovalStatusRegionDistricts(DataTable RegionDistricts, string ConnectionString, out string Message)
        {
            Message = "";
            NpgsqlTransaction transaction = null;
            DataSet dsRegionDistricts = new DataSet("ds");
            dsRegionDistricts.Tables.Add(RegionDistricts);
            dsRegionDistricts.Tables[0].TableName = "tblRegionDistrictmasterNew";
            string DetailXML = dsRegionDistricts.GetXml();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand("SP_CRM_TeamRegionDistricts_InsertUpdate", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@DetailXML", DetailXML);
                        NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar, 1000) { Direction = ParameterDirection.Output };
                        command.Parameters.Add(messageParam);

                        transaction = connection.BeginTransaction();
                        command.Transaction = transaction;

                        int recordsAffected = command.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();
                        transaction.Commit();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return false;
            }
        }

        public static bool DeleteRegionSMs(int DID, string EntUser, string EntTerm, string ConnectionString, out string Message)
        {
            Message = "";
            NpgsqlTransaction transaction = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_DeleteRegionSMs", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@DID", DID);
                        command.Parameters.AddWithValue("@EntUser", EntUser);
                        command.Parameters.AddWithValue("@EntTerm", EntTerm);
                        NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar, 1000) { Direction = ParameterDirection.Output };
                        command.Parameters.Add(messageParam);

                        transaction = connection.BeginTransaction();
                        command.Transaction = transaction;

                        int recordsAffected = command.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();
                        transaction.Commit();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return false;
            }
        }

        public static bool DeleteRegionDistricts(int DID, string EntUser, string EntTerm, string ConnectionString, out string Message)
        {
            Message = "";
            NpgsqlTransaction transaction = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand("Sp_PharmaCRM_DeleteRegionDistricts", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@DID", DID);
                        command.Parameters.AddWithValue("@EntUser", EntUser);
                        command.Parameters.AddWithValue("@EntTerm", EntTerm);
                        NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar, 1000) { Direction = ParameterDirection.Output };
                        command.Parameters.Add(messageParam);

                        transaction = connection.BeginTransaction();
                        command.Transaction = transaction;

                        int recordsAffected = command.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();
                        transaction.Commit();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return false;
            }
        }


        public static DataTable SaveRegionDistricts(DataTable regionDistricts, string operation, string connectionString, out string message)
        {
            message = "";
            DataSet dsRegionDistricts = new DataSet("ds");
            dsRegionDistricts.Tables.Add(regionDistricts);
            dsRegionDistricts.Tables[0].TableName = "tblRegionDistrictDetailNew";
            string detailXml = dsRegionDistricts.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_TeamRegionDistricts_Insert", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Operation", operation);
                        cmd.Parameters.AddWithValue("@DetailXML", detailXml);

                        var resultTable = new DataTable();
                        using (var reader = cmd.ExecuteReader())
                        {
                            resultTable.Load(reader);
                        }
                        return resultTable;
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                message = ex.Message;
                return new DataTable();
            }
        }

        public static DataTable GetSPOEmployees(string companyid, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetSPOEmployees", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);

                    var dataSet = new DataSet();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataSet.Tables.Add(dataTable);
                    }
                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }

        public static DataTable GetDistricts(string companyid, string teamId, string RegionID, string DistrictID, int SelectedEmpID, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetDistricts", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@RegionID", RegionID);
                    cmd.Parameters.AddWithValue("@DistrictID", DistrictID);
                    cmd.Parameters.AddWithValue("@SelectedEmpID", SelectedEmpID);

                    var dataSet = new DataSet();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataSet.Tables.Add(dataTable);
                    }
                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }

        public static DataTable GetDistributorBricks(string companyid, string distributorid, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetDistributorBricks", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@distributorid", distributorid);

                    var dataSet = new DataSet();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataSet.Tables.Add(dataTable);
                    }
                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }

        public static DataTable GetTeamRegionDistricts(string companyid, string teamId, string RegionID, string Operation, int SelectedEmpID, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamRegionDistrict", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@RegionID", RegionID);
                    cmd.Parameters.AddWithValue("@Operation", Operation);
                    cmd.Parameters.AddWithValue("@SelectedEmpID", SelectedEmpID);

                    var dataSet = new DataSet();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataSet.Tables.Add(dataTable);
                    }
                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }

        public static DataTable GetTeamRegionSM(string companyid, string teamId, string RegionID, string Operation, int SelectedEmpID, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamRegionSM", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@RegionID", RegionID);
                    cmd.Parameters.AddWithValue("@Operation", Operation);
                    cmd.Parameters.AddWithValue("@SelectedEmpID", SelectedEmpID);

                    var dataSet = new DataSet();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataSet.Tables.Add(dataTable);
                    }
                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }

        public static DataTable GetTeamRegionDistricts(string companyid, string teamId, int Approvallevel, string UserID, string LoginUserRole, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamRegionDistrictData", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                    var dataSet = new DataSet();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataSet.Tables.Add(dataTable);
                    }
                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }

        public static int GetTeamRegionDistrictCount(string companyid, string teamId, int Approvallevel, string UserID, string LoginUserRole, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamRegionDistrictDataCount", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public static DataTable GetTeamRegionBUH(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamRegionBUH", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@LoginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                    var dataSet = new DataSet();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataSet.Tables.Add(dataTable);
                    }
                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }


        public static DataSet GetTeamRegionDistrictsSM(string companyid, string teamId, int LoginEmpid, string LoginUserid, string LoginUserRole, int SelectedEmpID, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamRegionDistricts", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@LoginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("@SelectedEmpID", SelectedEmpID);

                    var dataSet = new DataSet();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataSet.Tables.Add(dataTable);
                    }
                    return dataSet.Tables.Count > 0 ? dataSet : null;
                }
            }
        }

        public static DataTable GetTeamTerritoriesSPO(string companyid, string teamId, string connectionString)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesSPO", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);

                    var dataSet = new DataSet();
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataSet.Tables.Add(dataTable);
                    }
                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }



        public class SPOEmployeeModel
        {
            public string? EmpCode { get; set; }
            public string? EmpName { get; set; }
        }
        public class DistrictModel
        {

            public string? TeamId { get; set; }
            public string? RegionId { get; set; }
            public string? DistrictId { get; set; }
            public string? DistrictName { get; set; }



        }


        public class RegionDistrictsModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? RegionID { get; set; }
            public string? DistrictId { get; set; }
            public string? District { get; set; }
            public int DID { get; set; }
            public string? PKID { get; set; }
            public bool Active { get; set; }
            public string? AllDistrictDID { get; set; }



            public string? Allocatedwef { get; set; }
            public string? Deallocatedwef { get; set; }

            public string? BUHComments { get; set; }
            public string? EntUser { get; set; }
            public string? EntUserCode { get; set; }
            public string? EntUserEmpID { get; set; }
            public string? EntUserEmpName { get; set; }

            public string? EntTerm { get; set; }
            public string? EntTermIP { get; set; }
            public string? Operation { get; set; }
            public string? UserRole { get; set; }
            public string? AllDistrict { get; set; }
            public string? LastSavedon { get; set; }
            public string? LastSavedby { get; set; }
            public string? LastSavedDate { get; set; }
            public int EmpID { get; set; }
        }


        public class RegionSMsModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? RegionID { get; set; }
            public string? SMEmpCode { get; set; }
            public string? SMEmpName { get; set; }
            public int DID { get; set; }
            public bool Active { get; set; }
            public string? Allocatedwef { get; set; }
            public string? Deallocatedwef { get; set; }


            public string? BUHComments { get; set; }

            public string? EntUser { get; set; }
            public string? EntUserCode { get; set; }

            public string? EntUserEmpID { get; set; }
            public string? EntUserEmpName { get; set; }


            public string? EntdateTime { get; set; }

            public string? EntTerm { get; set; }
            public string? EntTermIP { get; set; }
            public string? Operation { get; set; }
            public string? UserRole { get; set; }
            public string? AllSM { get; set; }
            public string? AllSMDID { get; set; }
            public string? Allallocatedwef { get; set; }
            public string? Alldeallocatedwef { get; set; }

            public string? LastSavedon { get; set; }
            public string? LastSavedby { get; set; }
            public string? LastSavedDate { get; set; }
            public int EmpID { get; set; }

        }


        public class TeamRegionDistrictModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? RegionID { get; set; }
            public string? RegionName { get; set; }
            public string? District { get; set; }
            public string? DistrictId { get; set; }

            public string? RegionAssignedto { get; set; }

            public string? ChangeDescriptionSystemGenerated { get; set; }
            public string? BUHComments { get; set; }

            public string? RequestCreatedBy { get; set; }

            public string? RequestCreatedOn { get; set; }

            public int DID { get; set; }
            public string? EntUser { get; set; }
            public string? EntTerm { get; set; }
            public string? Active { get; set; }
            public int EmpID { get; set; }



        }



        public class TeamRegionSMModel
        {
            public string? Compcode { get; set; }
            public string? Teamid { get; set; }
            public string? RegionID { get; set; }
            public string? RegionName { get; set; }

            public string? SMId { get; set; }

            public string? SM { get; set; }

            public string? Allocatedwef { get; set; }

            public string? Deallocatedwef { get; set; }
            public string? BUHComments { get; set; }

            public string? RequestCreatedBy { get; set; }

            public string? RequestCreatedOn { get; set; }

            public int DID { get; set; }
            public string? EntUser { get; set; }
            public string? EntTerm { get; set; }
            public string? Active { get; set; }
            public int EmpID { get; set; }



        }
        public class TeamBUHModel
        {
            public string? CompCode { get; set; }
            public string? EmpCode { get; set; }
            public string? EmpName { get; set; }
            public string? EmpRole { get; set; }



        }
        public class DistrictGridParams : GridParams
        {
            public string? selectedCompanyID { get; set; }

            public string? selectedTeam { get; set; }
            public int ApprovalLevel { get; set; }

            public string? UserID { get; set; }

            public string? LoginUserRole { get; set; }

            public int ProcessStatus { get; set; }
        }
        public class SaveRegionDistrictsResponse
        {
            public APIResponse Response { get; set; }
            public List<RegionDistrictsModel> TeamRegionDistrictsList { get; set; }
        }
        public class SaveRegionSMResponse
        {
            public APIResponse Response { get; set; }
            public List<RegionSMsModel> TeamRegionSMsList { get; set; }
        }
    }
}
