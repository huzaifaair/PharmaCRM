using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models.Modules.Setup;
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

        public static DataTable SaveRegionSMs(DataTable RegionSMs, string Operation, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsRegionSMs = new DataSet("ds");
            dsRegionSMs.Tables.Add(RegionSMs);
            dsRegionSMs.Tables[0].TableName = "tblRegionSMDetailNew";
            string DetailXML = dsRegionSMs.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                    objStoredProc.CommandTimeout = 0;
                    objStoredProc.ProcedureName = "SP_CRM_TeamRegionSMs_Insert";
                    //  oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@DetailXML", DetailXML),
                            new SqlParameter("@Operation", Operation)
                         }
                    );

                    if (1 == 1)
                    {
                        // If rows were affected, retrieve data (if needed)
                        DataSet savedData = new DataSet();
                        objStoredProc.Execute(savedData, "SavedData");

                        return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                    }
                    else
                    {
                        // Handle the case where no rows were affected
                        return new DataTable();
                    }



                    //SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    //paramDepartment.Direction = ParameterDirection.Output;
                    //recordsAffected = objStoredProc.Execute();
                    //Message = paramDepartment.Value.ToString().Trim();
                    //oTransaction.Commit();
                    //return true;
                }
            }
            catch (Exception ex)
            {

                // oTransaction.Rollback();
                return new DataTable();
            }
        }
        public static bool UpdateApprovalStatusRegionSM(DataTable RegionSM, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsRegionSM = new DataSet("ds");
            dsRegionSM.Tables.Add(RegionSM);
            dsRegionSM.Tables[0].TableName = "tblRegionSMmasterNew";
            string DetailXML = dsRegionSM.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SP_CRM_TeamRegionSMs_InsertUpdate";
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


        public static bool UpdateApprovalStatusRegionDistricts(DataTable RegionDistricts, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsRegionDistricts = new DataSet("ds");
            dsRegionDistricts.Tables.Add(RegionDistricts);
            dsRegionDistricts.Tables[0].TableName = "tblRegionDistrictmasterNew";
            string DetailXML = dsRegionDistricts.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SP_CRM_TeamRegionDistricts_InsertUpdate";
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
        public static bool DeleteRegionSMs(int DID, string EntUser, string EntTerm, string Connectionstring, out string Message)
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

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_DeleteRegionSMs";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@DID", DID),
                            new SqlParameter("@EntUser", EntUser),
                            new SqlParameter("@EntTerm", EntTerm),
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


        public static bool DeleteRegionDistricts(int DID, string EntUser, string EntTerm, string Connectionstring, out string Message)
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

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_DeleteRegionDistricts";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@DID", DID),
                            new SqlParameter("@EntUser", EntUser),
                            new SqlParameter("@EntTerm", EntTerm),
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
        public static DataTable SaveRegionDistricts(DataTable regionDistricts, string operation, string connectionString, out string message)
        {
            message = "";
            // SqlTransaction oTransaction = null;

            DataSet dsRegionDistricts = new DataSet("ds");
            dsRegionDistricts.Tables.Add(regionDistricts);
            dsRegionDistricts.Tables[0].TableName = "tblRegionDistrictDetailNew";
            string detailXml = dsRegionDistricts.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(connectionString))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(connectionString);
                    objStoredProc.CommandTimeout = 0;

                    objStoredProc.ProcedureName = "SP_CRM_TeamRegionDistricts_Insert";
                    //oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(new SqlParameter[]
                    {
                                new SqlParameter("@Operation", operation),
                                new SqlParameter("@DetailXML", detailXml)
                    });

                    // recordsAffected = objStoredProc.Execute();
                    //oTransaction.Commit();

                    if (1 == 1)
                    {
                        // If rows were affected, retrieve data (if needed)
                        DataSet savedData = new DataSet();
                        objStoredProc.Execute(savedData, "SavedData");

                        return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                    }
                    else
                    {
                        // Handle the case where no rows were affected
                        return new DataTable();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Handle specific SQL exceptions or log them
                //oTransaction?.Rollback();
                return new DataTable(); // or null, depending on your preference
            }
        }


        public static DataTable GetSPOEmployees(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure SPOEmployeesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOEmployeesStoredProc.Connection == null)
                    SPOEmployeesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet SPOEmployeesDataSet = new DataSet();
                SPOEmployeesStoredProc.ProcedureName = "Sp_PharmaCRM_GetSPOEmployees";
                SPOEmployeesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid)
                    });
                SPOEmployeesStoredProc.Execute(SPOEmployeesDataSet, "SPOEmployees");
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



        public static DataTable GetDistricts(string companyid, string teamId, string RegionID, string DistrictID,int SelectedEmpID,string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (objStoredProc.Connection == null)
                    objStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorsDataSet = new DataSet();
                objStoredProc.ProcedureName = "Sp_PharmaCRM_GetDistricts";
                objStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@RegionID", RegionID),
                    new SqlParameter("@DistrictID", DistrictID),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)

            });
                objStoredProc.Execute(DistributorsDataSet, "Teams");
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
        public static DataTable GetDistributorBricks(string companyid, string distributorid, string ConnectionString)
        {
            using (SqlStoredProcedure DistributorBricksStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (DistributorBricksStoredProc.Connection == null)
                    DistributorBricksStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorBricks = new DataSet();
                DistributorBricksStoredProc.ProcedureName = "Sp_PharmaCRM_GetDistributorBricks";
                DistributorBricksStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@distributorid", distributorid)
                    });
                DistributorBricksStoredProc.Execute(DistributorBricks, "DistributorBricks");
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
        public static DataTable GetTeamRegionDistricts(string companyid, string teamId, string RegionID, string Operation,int SelectedEmpID,string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamRegionDistricts = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamRegionDistrict";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@RegionID", RegionID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                GeneralStoredProc.Execute(TeamRegionDistricts, "TeamRegionDistricts");
                if (TeamRegionDistricts.Tables.Count > 0)
                {
                    return TeamRegionDistricts.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }
        public static DataTable GetTeamRegionSM(string companyid, string teamId, string RegionID, string Operation,int SelectedEmpID,string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamRegionSM = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamRegionSM";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@RegionID", RegionID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                GeneralStoredProc.Execute(TeamRegionSM, "GetTeamRegionSM");
                if (TeamRegionSM.Tables.Count > 0)
                {
                    return TeamRegionSM.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetTeamRegionDistricts(string companyid, string teamId, int Approvallevel, string UserID, string LoginUserRole, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GetTeamRegionDistricts = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamRegionDistrictData";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                GeneralStoredProc.Execute(GetTeamRegionDistricts, "GetTeamRegionDistricts");
                if (GetTeamRegionDistricts.Tables.Count > 0)
                {
                    return GetTeamRegionDistricts.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }
        public static int GetTeamRegionDistrictCount(string companyid, string teamId, int Approvallevel, string UserID, string LoginUserRole, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GetTeamRegionDistricts = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamRegionDistrictDataCount";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                GeneralStoredProc.Execute(GetTeamRegionDistricts, "GetTeamRegionDistricts");
                if (GetTeamRegionDistricts.Tables.Count > 0)
                {
                    return Convert.ToInt32(GetTeamRegionDistricts.Tables[0].Rows[0]);
                }
                else
                {
                    return 0;
                }
            }
        }

        public static DataTable GetTeamRegionBUH(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GetTeamRegionBUH = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamRegionBUH";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@LoginUserid", LoginUserid),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                GeneralStoredProc.Execute(GetTeamRegionBUH, "GetTeamRegionBUH");
                if (GetTeamRegionBUH.Tables.Count > 0)
                {
                    return GetTeamRegionBUH.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }


        public static DataSet GetTeamRegionDistrictsSM(string companyid, string teamId, int LoginEmpid, string LoginUserid, string LoginUserRole,int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GetTeamRegionDistricts = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamRegionDistricts";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@LoginUserid", LoginUserid),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    
                    });
                GeneralStoredProc.Execute(GetTeamRegionDistricts, "GetTeamRegionDistricts");
                if (GetTeamRegionDistricts.Tables.Count > 0)
                {
                    return GetTeamRegionDistricts;
                }
                else
                {
                    return null;
                }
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
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId)
                    });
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
