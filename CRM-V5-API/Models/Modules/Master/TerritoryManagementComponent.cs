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
            //   int recordsAffected = 0;
            //    SqlTransaction oTransaction = null;

            DataSet dsTerritorySPOs = new DataSet("ds");
            dsTerritorySPOs.Tables.Add(TerritorySPOs);
            dsTerritorySPOs.Tables[0].TableName = "tblTerritorySPODetailNew";
            string DetailXML = dsTerritorySPOs.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                    objStoredProc.CommandTimeout = 0;

                    objStoredProc.ProcedureName = "SP_CRM_TeamTerritorySPOs_Insert";
                    objStoredProc.CommandTimeout = 0;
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

                // oTransaction.Rollback();
                return new DataTable();
            }
        }
        

        public static DataTable SaveTerritorySPOsReplica(DataTable TerritorySPOs, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            //   int recordsAffected = 0;
            //    SqlTransaction oTransaction = null;

            DataSet dsTerritorySPOs = new DataSet("ds");
            dsTerritorySPOs.Tables.Add(TerritorySPOs);
            dsTerritorySPOs.Tables[0].TableName = "tblTerritorySPODetailNew";
            string DetailXML = dsTerritorySPOs.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                        objStoredProc.CommandTimeout = 0;

                    objStoredProc.ProcedureName = "SP_CRM_TeamTerritorySPOs_InsertReplica";
                    objStoredProc.CommandTimeout = 0;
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

                // oTransaction.Rollback();
                return new DataTable();
            }
        }
        public static DataTable SaveTerritoryBricks(DataTable TerritoryBricks, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            // int recordsAffected = 0;
            //  SqlTransaction oTransaction = null;

            DataSet dsTerritoryBricks = new DataSet("ds");
            dsTerritoryBricks.Tables.Add(TerritoryBricks);
            dsTerritoryBricks.Tables[0].TableName = "tblTerritoryBricksDetailNew";
            string DetailXML = dsTerritoryBricks.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                        objStoredProc.CommandTimeout = 0;

                    //objStoredProc.ProcedureName = "SP_CRM_TeamTerritoryBricks_Insert";
                    objStoredProc.ProcedureName = "SP_CRM_TeamTerritortBricks_Insert";
                    objStoredProc.CommandTimeout = 0;
                    //   oTransaction = objStoredProc.BeginTransaction();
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

                //oTransaction.Rollback();
                return new DataTable();
            }
        }
        
        public static DataTable SaveTerritoryBricksReplica(DataTable TerritoryBricks, string Operation, int Approvallevel, string Connectionstring, out string Message)
        {
            Message = "";
            // int recordsAffected = 0;
            //  SqlTransaction oTransaction = null;

            DataSet dsTerritoryBricks = new DataSet("ds");
            dsTerritoryBricks.Tables.Add(TerritoryBricks);
            dsTerritoryBricks.Tables[0].TableName = "tblTerritoryBricksDetailNew";
            string DetailXML = dsTerritoryBricks.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                        objStoredProc.CommandTimeout = 0;

                    //objStoredProc.ProcedureName = "SP_CRM_TeamTerritoryBricks_Insert";
                    objStoredProc.ProcedureName = "SP_CRM_TeamTerritortBricks_InsertReplica";
                    //   oTransaction = objStoredProc.BeginTransaction();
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

                //oTransaction.Rollback();
                return new DataTable();
            }
        }
        public static DataTable GetTerritoryManagementStatus(string CompCode, string teamId, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorsDataSet = new DataSet();
                billsStoredProc.ProcedureName = "SP_CRM_TerritoryManagementPending";
                billsStoredProc.CommandTimeout = 0;
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@Compcode", CompCode)
                    });
                billsStoredProc.Execute(DistributorsDataSet, "Teams");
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


        public static DataTable GetDistributor(string companyid, string teamId, string TerritoryID, string DistributorID, int SelectedEmpID,string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorsDataSet = new DataSet();
                billsStoredProc.ProcedureName = "Sp_PharmaCRM_GetDistributor";
                billsStoredProc.CommandTimeout = 0;
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@teamId", teamId),
                    new SqlParameter("@TerritoryID", TerritoryID),
                    new SqlParameter("@DistributorID", DistributorID),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                billsStoredProc.Execute(DistributorsDataSet, "Teams");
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
        public static DataTable GetDistributorBricks(string companyId, string TeamId, string TerritoryID, string DistributorID, string BrickID,int SelectedEmpID,string ConnectionString)
        {
            using (SqlStoredProcedure DistributorBricksStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (DistributorBricksStoredProc.Connection == null)
                    DistributorBricksStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorBricks = new DataSet();
                DistributorBricksStoredProc.ProcedureName = "Sp_PharmaCRM_GetBricks";
                DistributorBricksStoredProc.CommandTimeout = 0;
                DistributorBricksStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyId),
                    new SqlParameter("@TeamId", TeamId),
                    new SqlParameter("@TerritoryID", TerritoryID),
                    new SqlParameter("@DistributorID", DistributorID),
                    new SqlParameter("@BrickID", BrickID),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    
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
        public static DataTable GetTeamTerritoriesBricksReplica(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel,int SelectedEmpID,string ConnectionString)
        {
            using (SqlStoredProcedure TeamTerritoriesBricksStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (TeamTerritoriesBricksStoredProc.Connection == null)
                    TeamTerritoriesBricksStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamTerritoriesBricks = new DataSet();
                //TeamTerritoriesBricksStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoriesBricks";
                TeamTerritoriesBricksStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoryBrickReplica";
                TeamTerritoriesBricksStoredProc.CommandTimeout = 0;
                TeamTerritoriesBricksStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@TerritoryID", TerritoryID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@ApprovalLevel", ApprovalLevel),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                TeamTerritoriesBricksStoredProc.Execute(TeamTerritoriesBricks, "TeamTerritoriesBricks");
                if (TeamTerritoriesBricks.Tables.Count > 0)
                {
                    return TeamTerritoriesBricks.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }
        
        public static DataTable GetTeamTerritoriesBricks(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel,int @SelectedEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure TeamTerritoriesBricksStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (TeamTerritoriesBricksStoredProc.Connection == null)
                    TeamTerritoriesBricksStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamTerritoriesBricks = new DataSet();
                //TeamTerritoriesBricksStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoriesBricks";
                TeamTerritoriesBricksStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoryBrick";
                TeamTerritoriesBricksStoredProc.CommandTimeout = 0;
                TeamTerritoriesBricksStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@TerritoryID", TerritoryID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@ApprovalLevel", ApprovalLevel),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                TeamTerritoriesBricksStoredProc.Execute(TeamTerritoriesBricks, "TeamTerritoriesBricks");
                if (TeamTerritoriesBricks.Tables.Count > 0)
                {
                    return TeamTerritoriesBricks.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }
        public static DataTable GetTeamTerritoriesSPOsReplica(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel,int SelectedEmpID,string ConnectionString)
        {
            using (SqlStoredProcedure TeamTerritoriesSPOsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (TeamTerritoriesSPOsStoredProc.Connection == null)
                    TeamTerritoriesSPOsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamTerritoriesSPOs = new DataSet();
                TeamTerritoriesSPOsStoredProc.CommandTimeout = 0;
                TeamTerritoriesSPOsStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritorySPOReplica";
                TeamTerritoriesSPOsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@TerritoryID", TerritoryID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@ApprovalLevel", ApprovalLevel),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                TeamTerritoriesSPOsStoredProc.Execute(TeamTerritoriesSPOs, "TeamTerritoriesSPOs");
                if (TeamTerritoriesSPOs.Tables.Count > 0)
                {
                    return TeamTerritoriesSPOs.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }
        
        public static DataTable GetTeamTerritoriesSPOs(string companyid, string teamId, string TerritoryID, string Operation, int ApprovalLevel,int SelectedEmpID,string ConnectionString)
        {
            using (SqlStoredProcedure TeamTerritoriesSPOsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (TeamTerritoriesSPOsStoredProc.Connection == null)
                    TeamTerritoriesSPOsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamTerritoriesSPOs = new DataSet();
                
                TeamTerritoriesSPOsStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritorySPO";
                TeamTerritoriesSPOsStoredProc.CommandTimeout = 0;
                TeamTerritoriesSPOsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@TerritoryID", TerritoryID),
                    new SqlParameter("@Operation", Operation),
                    new SqlParameter("@ApprovalLevel", ApprovalLevel),
                    new SqlParameter("@SelectedEmpID", SelectedEmpID)
                    });
                TeamTerritoriesSPOsStoredProc.Execute(TeamTerritoriesSPOs, "TeamTerritoriesSPOs");
                if (TeamTerritoriesSPOs.Tables.Count > 0)
                {
                    return TeamTerritoriesSPOs.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }
        public static DataTable GetTeamBricksWithoutSharing(string companyid, int teamId, string TerritoryID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DSGeneral = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetBrickWithMultipleTerritory";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@teamId", teamId),
                    new SqlParameter("@TerritoryID", TerritoryID)
                    });
                GeneralStoredProc.Execute(DSGeneral, "GetTeamBricksWithoutSharing");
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
        public static DataTable GetTeamTerritoryDSMReplica(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DSGeneral = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDSMReplica";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@LoginUserid", LoginUserid),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                GeneralStoredProc.Execute(DSGeneral, "GetTeamTerritoryDSM");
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

        public static DataTable GetTeamTerritoryDSM(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DSGeneral = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamDSM";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@LoginUserid", LoginUserid),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                GeneralStoredProc.Execute(DSGeneral, "GetTeamTerritoryDSM");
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
        public static DataTable GetTeamTerritoriesSPOsParentReplica(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoriesSPOsParentReplica";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmployee", SelectedEmployee)

                    });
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
        
        public static DataTable GetTeamTerritoriesSPOsParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoriesSPOsParent";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmployee", SelectedEmployee)

                    });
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
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamBricksWithoutSharingOnly";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    });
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


        public static DataSet GetTeamBricksWithoutSharing(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamBricksWithoutSharing";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    });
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
        public static DataTable GetTeamTerritoriesBricksParentReplica(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoriesBricksParentReplica";
                GeneralStoredProc.CommandTimeout = 0;
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    });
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

        

        public static DataTable GetTeamTerritoriesBricksParent(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoriesBricksParent";
                GeneralStoredProc.CommandTimeout = 0;
                //billsStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritories";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    });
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
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritoryBricks";
                //billsStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeamTerritories";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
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
        public static bool UpdateApprovalStatusTerritorySPO(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsTerritoryBrick = new DataSet("ds");
            dsTerritoryBrick.Tables.Add(TerritoryBrick);
            dsTerritoryBrick.Tables[0].TableName = "tblTerritorySPOmasterNew";
            string DetailXML = dsTerritoryBrick.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                        objStoredProc.CommandTimeout = 0;

                    objStoredProc.ProcedureName = "SP_CRM_TeamTerritorySPO_Update";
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
        public static bool UpdateApprovalStatusTerritorySPOReplica(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsTerritoryBrick = new DataSet("ds");
            dsTerritoryBrick.Tables.Add(TerritoryBrick);
            dsTerritoryBrick.Tables[0].TableName = "tblTerritorySPOmasterNew";
            string DetailXML = dsTerritoryBrick.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                        objStoredProc.CommandTimeout = 0;

                    objStoredProc.ProcedureName = "SP_CRM_TeamTerritorySPO_UpdateReplica";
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
        public static bool UpdateApprovalStatusTerritoryBrick(DataTable TerritoryBrick, string Text, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            DataSet dsTerritoryBrick = new DataSet("ds");
            dsTerritoryBrick.Tables.Add(TerritoryBrick);
            dsTerritoryBrick.Tables[0].TableName = "tblTerritoryBrickmasterNew";
            string DetailXML = dsTerritoryBrick.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);
                        objStoredProc.CommandTimeout = 0;

                    objStoredProc.ProcedureName = "SP_CRM_TeamTerritoryBrick_Update";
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
                    //oTransaction.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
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
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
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
                    //oTransaction.Commit();
                    return true;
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
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
             new SqlParameter("@TeamId", teamId),
             new SqlParameter("@LoginEmpid", LoginEmpid),
             new SqlParameter("@Approvallevel", Approvallevel),
             new SqlParameter("@UserID", UserID),
             new SqlParameter("@LoginUserRole", LoginUserRole),
             new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    });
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
                    new SqlParameter[] {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId),
                new SqlParameter("@LoginEmpid", LoginEmpid),
                new SqlParameter("@Approvallevel", Approvallevel),
                new SqlParameter("@UserID", UserID),
                new SqlParameter("@LoginUserRole", LoginUserRole),
                new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    });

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
                    new SqlParameter[] {
                new SqlParameter("@companyid", companyid),
                new SqlParameter("@TeamId", teamId),
                new SqlParameter("@LoginEmpid", LoginEmpid),
                new SqlParameter("@Approvallevel", Approvallevel),
                new SqlParameter("@UserID", UserID),
                new SqlParameter("@LoginUserRole", LoginUserRole),
                new SqlParameter("@SelectedEmployee", SelectedEmployee)
                    });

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


        public List<TerritoryList> GetTerritoryByUsingEmployeeId(string EmpId, string connectionString , string TerritoryId)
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
            return TL;
        }
        private void MoveTerritoryToFirst(List<TerritoryList> territories, string id)
        {
            // Find the territory with the specified ID
            var territory = territories.FirstOrDefault(t => t.TerritoryID == id);

            // Check if the territory with the specified ID exists
            if (territory != null)
            {
                // Remove the territory from its current position
                territories.Remove(territory);

                // Insert the territory at the beginning of the list
                territories.Insert(0, territory);
            }
        }
        public GetSPOByTerritoryId GetSPODetailsByTerritoryId(string territoryId, string connectionString)
        {
            GetSPOByTerritoryId spoData = new GetSPOByTerritoryId();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string SP_GetSPODetails = "DD_SP_GETSPODETAILS_USING_TERRITORYID";
                SqlCommand cmd = new SqlCommand(SP_GetSPODetails, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TerritoryId", territoryId);

                con.Open();
                SqlDataReader SPODetailsReader = cmd.ExecuteReader();

                if (SPODetailsReader.Read())
                {
                    spoData.TerritoryId = SPODetailsReader.TryGetValue<string>("TerritoryID");
                    spoData.SPOEmpCode = SPODetailsReader.TryGetValue<string>("SPOEmpCode");
                    spoData.SPOId = SPODetailsReader.TryGetValue<string>("AllSPOID");
                    spoData.SPOName = SPODetailsReader.TryGetValue<string>("AllSPO");
                }

                SPODetailsReader.Close();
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

                    
                    AddDetailDataWithHeader(ws, table, 5, companyName, EntUser, EntTerm);

                  

                    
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


                    AddDetailDataWithHeaderForBricks(ws, table, 5, companyName, EntUser, EntTerm);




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


                    AddDetailDataWithHeaderWithoutSharingAllocation(ws, table, 5, companyName, EntUser, EntTerm);




                    return pck.GetAsByteArray();
                }
            }



        }



        public static void AddDetailDataWithHeaderForBricks(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Unallocated Bricks";
            worksheet.Cells["C1"].Value = "UserID";
            worksheet.Cells["D1"].Value = EntUser;
            worksheet.Cells["C2"].Value = "Terminal";
            worksheet.Cells["D2"].Value = EntTerm;
            worksheet.Cells["C3"].Value = "Print Date:";
            worksheet.Cells["D3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev3.ReportLabel(worksheet, 1, 1, 1, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 2, 1, 2, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 3, 1, 3, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 4, 1, 4, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 1, 6, 1, 6);
            ExcelReportStylev3.ReportLabel(worksheet, 2, 6, 2, 6);
            ExcelReportStylev3.ReportLabel(worksheet, 3, 6, 3, 6);


            ExcelReportStylev3.ReportValue(worksheet, 1, 2, 1, 2);
            ExcelReportStylev3.ReportValue(worksheet, 2, 2, 2, 2);
            ExcelReportStylev3.ReportValue(worksheet, 3, 2, 3, 2);
            ExcelReportStylev3.ReportValue(worksheet, 4, 2, 4, 2);
            ExcelReportStylev3.ReportValue(worksheet, 1, 7, 1, 7);
            ExcelReportStylev3.ReportValue(worksheet, 2, 7, 2, 7);
            ExcelReportStylev3.ReportValue(worksheet, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;

            using (ExcelRange rng = worksheet.Cells[4 + 1, 1, dataStartRow + TerritoryDT.Rows.Count - 1, TerritoryDT.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFitColumns();
            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;


                if (columnName == "CountBrickID")
                {
                    continue;
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                colPos++;
            }



            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < TerritoryDT.Rows.Count; i++)
            {
                int colDataPos = 1;
                for (int j = 0; j < TerritoryDT.Columns.Count; j++)
                {

                    if (TerritoryDT.Columns[j].ColumnName == "CountBrickID")
                    {
                        continue;
                    }

                    worksheet.Cells[rowPos, colDataPos].Value = TerritoryDT.Rows[i][j];
                    worksheet.Cells[rowPos, colDataPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, colDataPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, colDataPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, colDataPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    colDataPos++;
                }
                rowPos++;
            }


            worksheet.Cells.AutoFitColumns();


            using (ExcelRange rng = worksheet.Cells[rowPos, 1, rowPos + 1000, TerritoryDT.Columns.Count])
            {
                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }

        public static void AddDetailDataWithHeaderWithoutSharingAllocation(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Share Bircks without Share Allocation";
            worksheet.Cells["C1"].Value = "UserID";
            worksheet.Cells["D1"].Value = EntUser;
            worksheet.Cells["C2"].Value = "Terminal";
            worksheet.Cells["D2"].Value = EntTerm;
            worksheet.Cells["C3"].Value = "Print Date:";
            worksheet.Cells["D3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev3.ReportLabel(worksheet, 1, 1, 1, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 2, 1, 2, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 3, 1, 3, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 4, 1, 4, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 1, 6, 1, 6);
            ExcelReportStylev3.ReportLabel(worksheet, 2, 6, 2, 6);
            ExcelReportStylev3.ReportLabel(worksheet, 3, 6, 3, 6);


            ExcelReportStylev3.ReportValue(worksheet, 1, 2, 1, 2);
            ExcelReportStylev3.ReportValue(worksheet, 2, 2, 2, 2);
            ExcelReportStylev3.ReportValue(worksheet, 3, 2, 3, 2);
            ExcelReportStylev3.ReportValue(worksheet, 4, 2, 4, 2);
            ExcelReportStylev3.ReportValue(worksheet, 1, 7, 1, 7);
            ExcelReportStylev3.ReportValue(worksheet, 2, 7, 2, 7);
            ExcelReportStylev3.ReportValue(worksheet, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;

            using (ExcelRange rng = worksheet.Cells[4 + 1, 1, dataStartRow + TerritoryDT.Rows.Count - 1, TerritoryDT.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;
            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                colPos++;
            }



            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < TerritoryDT.Rows.Count; i++)
            {
            
                for (int j = 0; j < TerritoryDT.Columns.Count; j++)
                {

                    worksheet.Cells[rowPos, j + 1].Value = TerritoryDT.Rows[i][j];
                    worksheet.Cells[rowPos, j + 1].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, j + 1].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, j + 1].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, j + 1].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                }
                rowPos++;
            }


            worksheet.Cells.AutoFitColumns();


            using (ExcelRange rng = worksheet.Cells[rowPos, 1, rowPos + 1000, TerritoryDT.Columns.Count])
            {
                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }


        public static void AddDetailDataWithHeader(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Territory Management Status";
            worksheet.Cells["F1"].Value = "UserID";
            worksheet.Cells["G1"].Value = EntUser;
            worksheet.Cells["F2"].Value = "Terminal";
            worksheet.Cells["G2"].Value = EntTerm;
            worksheet.Cells["F3"].Value = "Print Date:";
            worksheet.Cells["G3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            // Style for header cells
            ExcelReportStylev2.ReportLabel(worksheet, 1, 1, 1, 1);
            ExcelReportStylev2.ReportLabel(worksheet, 2, 1, 2, 1);
            ExcelReportStylev2.ReportLabel(worksheet, 3, 1, 3, 1);
            ExcelReportStylev2.ReportLabel(worksheet, 4, 1, 4, 1);
            ExcelReportStylev2.ReportLabel(worksheet, 1, 6, 1, 6);
            ExcelReportStylev2.ReportLabel(worksheet, 2, 6, 2, 6);
            ExcelReportStylev2.ReportLabel(worksheet, 3, 6, 3, 6);

           
            ExcelReportStylev2.ReportValue(worksheet, 1, 2, 1, 2);
            ExcelReportStylev2.ReportValue(worksheet, 2, 2, 2, 2);
            ExcelReportStylev2.ReportValue(worksheet, 3, 2, 3, 2);
            ExcelReportStylev2.ReportValue(worksheet, 4, 2, 4, 2);
            ExcelReportStylev2.ReportValue(worksheet, 1, 7, 1, 7);
            ExcelReportStylev2.ReportValue(worksheet, 2, 7, 2, 7);
            ExcelReportStylev2.ReportValue(worksheet, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;

            using (ExcelRange rng = worksheet.Cells[4 + 1, 1, dataStartRow + TerritoryDT.Rows.Count - 1, TerritoryDT.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev2.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev2.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev2.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;
            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;

                worksheet.Cells[dtheaderRowCount + 2, i + colPos].Value = columnName;
                worksheet.Cells[dtheaderRowCount + 2, i + colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, i + colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, i + colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, i + colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            }

           
            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < TerritoryDT.Rows.Count; i++)
            {
                for (int j = 0; j < TerritoryDT.Columns.Count; j++)
                {
                    worksheet.Cells[rowPos, j + 1].Value = TerritoryDT.Rows[i][j];
                    
                    worksheet.Cells[rowPos, j + 1].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, j + 1].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, j + 1].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, j + 1].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                }
                rowPos++;
            }

            
            worksheet.Cells.AutoFitColumns();

            
            using (ExcelRange rng = worksheet.Cells[rowPos, 1, rowPos + 1000, TerritoryDT.Columns.Count])
            {
                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }
        public static class ExcelReportStylev2
        {


            public static void ReportHeaderPanelBackground(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
                    rng.Style.Font.Size = 8;
                }
            }

            public static void ReportLabel(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportValue(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportDataHeader(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.Font.Size = 8;  
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.WrapText = true;  
                }

                
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, FromColumn + 8])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    rng.Style.Font.Color.SetColor(Color.White);
                }
            }


            public static void ReportData(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                }


            }




        }

        public static class ExcelReportStylev3
        {


            public static void ReportHeaderPanelBackground(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
                    rng.Style.Font.Size = 8;
                }
            }

            public static void ReportLabel(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportValue(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportDataHeader(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.WrapText = true;
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    rng.Style.Font.Color.SetColor(Color.White);
                }
               
            }


            public static void ReportData(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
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
