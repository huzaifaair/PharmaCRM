using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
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
            // SqlTransaction oTransaction = null;

            DataSet dsRegionSMs = new DataSet("ds");
            dsRegionSMs.Tables.Add(RegionSMs);
            dsRegionSMs.Tables[0].TableName = "tblDistrictDSMDetailNew";
            string DetailXML = dsRegionSMs.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SP_CRM_TeamDistrictDSMs_InsertReplica";
                    objStoredProc.CommandTimeout = 0;
                    // oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@DetailXML", DetailXML),
                            new SqlParameter("@Approvallevel", Approvallevel),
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

                //oTransaction.Rollback();
                return new DataTable();
            }
        }



        public static DataTable SaveTeamDistrictDSMs(DataTable RegionSMs, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            // SqlTransaction oTransaction = null;

            DataSet dsRegionSMs = new DataSet("ds");
            dsRegionSMs.Tables.Add(RegionSMs);
            dsRegionSMs.Tables[0].TableName = "tblDistrictDSMDetailNew";
            string DetailXML = dsRegionSMs.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SP_CRM_TeamDistrictDSMs_Insert";
                    objStoredProc.CommandTimeout = 0;

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@DetailXML", DetailXML),
                            new SqlParameter("@Approvallevel", Approvallevel),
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

                //oTransaction.Rollback();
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
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                    objStoredProc.CommandTimeout = 0;
                    objStoredProc.ProcedureName = "SP_CRM_TeamDistrictTerritories_InsertReplica";
                    // oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Approvallevel", Approvallevel),
                            new SqlParameter("@Operation", Operation),
                            new SqlParameter("@DetailXML", DetailXML)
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




                }
            }
            catch (Exception ex)
            {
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
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                    objStoredProc.CommandTimeout = 0;
                    objStoredProc.ProcedureName = "SP_CRM_TeamDistrictTerritories_Insert";
                    // oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Approvallevel", Approvallevel),
                            new SqlParameter("@Operation", Operation),
                            new SqlParameter("@DetailXML", DetailXML)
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



                    
                }
            }
            catch (Exception ex)
            {
                return new DataTable();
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



        public static DataTable GetTerritories(string companyid, string teamId, string DistrictID, string TerritoryID,int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (objStoredProc.Connection == null)
                    objStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TerritoriesDataSet = new DataSet();
                objStoredProc.ProcedureName = "Sp_PharmaCRM_GetTerritories";
                objStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@DistrictID", DistrictID),
                    new SqlParameter("@TerritoryID", TerritoryID),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)

            });
                objStoredProc.Execute(TerritoriesDataSet, "TerritoriesData");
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
        public static DataTable GetTeamDistrictTerritoriesReplica(string companyid, string teamId, string DistrictID, string Operation, int ApprovalLevel,int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);
                GeneralStoredProc.CommandTimeout = 0;
                DataSet GeneralDSD = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDistrictTerritoryReplica";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@DistrictID", DistrictID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@ApprovalLevel", ApprovalLevel),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    
                    });
                GeneralStoredProc.Execute(GeneralDSD, "TeamRegionDistricts");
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


        public static DataTable GetTeamDistrictTerritories(string companyid, string teamId, string DistrictID, string Operation, int ApprovalLevel,int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);
                GeneralStoredProc.CommandTimeout = 0;

                DataSet GeneralDSD = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDistrictTerritory";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@DistrictID", DistrictID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@ApprovalLevel", ApprovalLevel),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                GeneralStoredProc.Execute(GeneralDSD, "TeamRegionDistricts");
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
        public static DataTable GetTeamDistrictDSMReplica(string companyid, string teamId, string DistrictID, string Operation, int ApprovalLevel, int SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);
                GeneralStoredProc.CommandTimeout = 0;
                DataSet GetTeamDistrictDSM = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDistrictDSMReplica";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@DistrictID", DistrictID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@ApprovalLevel", ApprovalLevel),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                GeneralStoredProc.Execute(GetTeamDistrictDSM, "GetTeamDistrictDSM");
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
        
        public static DataTable GetTeamDistrictDSM(string companyid, string teamId, string DistrictID, string Operation, int ApprovalLevel,int SelectedEmpID,string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);
                GeneralStoredProc.CommandTimeout = 0;
                DataSet GetTeamDistrictDSM = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDistrictDSM";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@DistrictID", DistrictID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@ApprovalLevel", ApprovalLevel),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                GeneralStoredProc.Execute(GetTeamDistrictDSM, "GetTeamDistrictDSM");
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
        public static DataSet GetTeamDistrictTerritoriesReplica(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmpID, string ConnectionString)
        {
            
            
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);
                GeneralStoredProc.CommandTimeout = 0;
                DataSet GetTeamDistrictTerritories = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDistrictTerritoriesReplica";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                GeneralStoredProc.Execute(GetTeamDistrictTerritories, "GetTeamDistrictTerritories");
                if (GetTeamDistrictTerritories.Tables.Count > 0)
                {
                    return GetTeamDistrictTerritories;
                }
                else
                {
                    return null;
                }
            }
        }



        public static DataSet GetTeamDistrictTerritories(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);
                GeneralStoredProc.CommandTimeout = 0;
                DataSet GetTeamDistrictTerritories = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDistrictTerritories";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                GeneralStoredProc.Execute(GetTeamDistrictTerritories, "GetTeamDistrictTerritories");
                if (GetTeamDistrictTerritories.Tables.Count > 0)
                {
                    return GetTeamDistrictTerritories;
                }
                else
                {
                    return null;
                }
            }
        }
        public static DataTable GetTeamDistrictRequestCreation(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);
                GeneralStoredProc.CommandTimeout = 0;
                DataSet DSGeneral = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDistrictRequestCreation";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@LoginUserid", LoginUserid),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                GeneralStoredProc.Execute(DSGeneral, "GetTeamDistrictSM");
                if (DSGeneral.Tables.Count > 0)
                {
                    return DSGeneral.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }


        
        public static DataTable GetTeamDistrictSM(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);
                GeneralStoredProc.CommandTimeout = 0;
                DataSet DSGeneral = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDistrictSM";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@LoginUserid", LoginUserid),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                GeneralStoredProc.Execute(DSGeneral, "GetTeamDistrictSM");
                if (DSGeneral.Tables.Count > 0)
                {
                    return DSGeneral.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }
        public static bool UpdateApprovalStatusDistrictDSMReplica(DataTable DistrictTerritory, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsDistrictTerritory = new DataSet("ds");
            dsDistrictTerritory.Tables.Add(DistrictTerritory);
            dsDistrictTerritory.Tables[0].TableName = "tblDistrictDSMmasterNew";
            string DetailXML = dsDistrictTerritory.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                    objStoredProc.CommandTimeout = 0;
                    objStoredProc.ProcedureName = "SP_CRM_TeamDistrictDSM_UpdateReplica";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Text", Text),
                            new SqlParameter("@DetailXML", DetailXML),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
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



        public static bool UpdateApprovalStatusDistrictDSM(DataTable DistrictTerritory, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsDistrictTerritory = new DataSet("ds");
            dsDistrictTerritory.Tables.Add(DistrictTerritory);
            dsDistrictTerritory.Tables[0].TableName = "tblDistrictDSMmasterNew";
            string DetailXML = dsDistrictTerritory.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                    objStoredProc.CommandTimeout = 0;

                    objStoredProc.ProcedureName = "SP_CRM_TeamDistrictDSM_Update";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Text", Text),
                            new SqlParameter("@DetailXML", DetailXML),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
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
        public static bool UpdateApprovalStatusDistrictTerritoryReplica(DataTable DistrictTerritory, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsDistrictTerritory = new DataSet("ds");
            dsDistrictTerritory.Tables.Add(DistrictTerritory);
            dsDistrictTerritory.Tables[0].TableName = "tblDistrictTerritoriesmasterNew";
            string DetailXML = dsDistrictTerritory.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                    objStoredProc.CommandTimeout = 0;
                    objStoredProc.ProcedureName = "SP_CRM_TeamDistrictTerritory_UpdateReplicaCopy";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Text", Text),
                            new SqlParameter("@DetailXML", DetailXML),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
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
        

        public static bool UpdateApprovalStatusDistrictTerritory(DataTable DistrictTerritory, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsDistrictTerritory = new DataSet("ds");
            dsDistrictTerritory.Tables.Add(DistrictTerritory);
            dsDistrictTerritory.Tables[0].TableName = "tblDistrictTerritoriesmasterNew";
            string DetailXML = dsDistrictTerritory.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                    objStoredProc.CommandTimeout = 0;
                    objStoredProc.ProcedureName = "SP_CRM_TeamDistrictTerritory_Update";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Text", Text),
                            new SqlParameter("@DetailXML", DetailXML),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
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
