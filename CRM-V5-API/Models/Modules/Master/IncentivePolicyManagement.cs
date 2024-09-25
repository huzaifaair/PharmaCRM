using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models.Modules.Setup;
using Softronic.ERP.DbCommon;



namespace CRM_V5_API.Models.Modules.Master
{
    public class IncentivePolicyManagement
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
        public static bool SaveIncentivePolicyBrandGroupDSM(List<EmployeeModel> EmployeeList, DataTable GeneraldataTable, DataRow AuditTrail,
            string Compcode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID,string BrandGroupIds,int DeductionsEmpType,decimal DeductionPercentage,int SelectedID,string Connectionstring, out string Message)
        {
            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_SaveIncentivePolicyBrandGroupDSMSM";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Compcode", Compcode),
                            new SqlParameter("@ID", ID),
                            new SqlParameter("@EmployeeRole", EmployeeList[0].EmployeeRole),
                            new SqlParameter("@FiscalYearCode", FiscalYearCode),
                            new SqlParameter("@ExceedMonth", 0),
                            new SqlParameter("@TeamID", TeamID),
                            new SqlParameter("@BrandGroupIds", BrandGroupIds),
                            new SqlParameter("@DeductionsEmpType", DeductionsEmpType),
                            new SqlParameter("@DeductionPercentage", DeductionPercentage),
                            new SqlParameter("@SelectedID", SelectedID),
                            new SqlParameter("@EmployeeTypeCode", ""),
                            new SqlParameter("@FiscalYearFromDate", EmployeeList[0].FiscalYearFromDate),
                            new SqlParameter("@FiscalYearToDate", EmployeeList[0].FiscalYearToDate),
                            new SqlParameter("@MasterID", EmployeeList[0].MasterID),
                            new SqlParameter("@ECminimum", EmployeeList[0].ECminimum),
                            new SqlParameter("@ECmonthlyTarget", EmployeeList[0].ECmonthlyTarget),
                            new SqlParameter("@ECminimumYTD", EmployeeList[0].ECminimumYTD),
                            new SqlParameter("@ECminimumSD", EmployeeList[0].ECminimumSD),
                            new SqlParameter("@CCRupees", EmployeeList[0].CCRupees),
                            new SqlParameter("@CCmax", EmployeeList[0].CCmax),
                            new SqlParameter("@CClessthan", EmployeeList[0].CClessthan),
                            new SqlParameter("@RolePromotion", EmployeeList[0].RolePromotion),
                            new SqlParameter("@TeamIDs", EmployeeList[0].TeamIDs),
                            new SqlParameter("@EntUser", AuditTrail["EntUser"].ToString()),
                            new SqlParameter("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString()),
                            new SqlParameter("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString()),
                            new SqlParameter("@EntTerm", AuditTrail["EntTerm"].ToString()),
                            new SqlParameter("@EntTermIP", AuditTrail["EntTermIP"].ToString()),
                            new SqlParameter("@EntUserCode", AuditTrail["EntUserCode"].ToString()),
                            new SqlParameter("@AchievementXML", AchievementXML),
                            new SqlParameter("@AttachmentFileName", AttachmentFileName),
                            new SqlParameter("@CCmy3",EmployeeList[0].CCmy3),
                            new SqlParameter("@Dedbg", EmployeeList[0].Dedbg),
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
                    else if (Message.Contains("Validation"))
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
        public static bool SaveIncentivePolicyDSM(List<EmployeeModel> EmployeeList, DataTable GeneraldataTable, DataRow AuditTrail,
            string Compcode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID, string Connectionstring, out string Message)
        {
            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_SaveIncentivePolicyDSMSM";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Compcode", Compcode),
                            new SqlParameter("@ID", ID),
                            new SqlParameter("@EmployeeRole", EmployeeList[0].EmployeeRole),
                            new SqlParameter("@FiscalYearCode", FiscalYearCode),
                            new SqlParameter("@ExceedMonth", 0),
                            new SqlParameter("@TeamID", TeamID),
                            new SqlParameter("@EmployeeTypeCode", ""),
                            new SqlParameter("@FiscalYearFromDate", EmployeeList[0].FiscalYearFromDate),
                            new SqlParameter("@FiscalYearToDate", EmployeeList[0].FiscalYearToDate),
                            new SqlParameter("@MasterID", EmployeeList[0].MasterID),
                            new SqlParameter("@ECminimum", EmployeeList[0].ECminimum),
                            new SqlParameter("@ECmonthlyTarget", EmployeeList[0].ECmonthlyTarget),
                            new SqlParameter("@ECminimumYTD", EmployeeList[0].ECminimumYTD),
                            new SqlParameter("@ECminimumSD", EmployeeList[0].ECminimumSD),
                            new SqlParameter("@CCRupees", EmployeeList[0].CCRupees),
                            new SqlParameter("@CCmax", EmployeeList[0].CCmax),
                            new SqlParameter("@CClessthan", EmployeeList[0].CClessthan),
                            new SqlParameter("@RolePromotion", EmployeeList[0].RolePromotion),
                            new SqlParameter("@TeamIDs", EmployeeList[0].TeamIDs),
                            new SqlParameter("@EntUser", AuditTrail["EntUser"].ToString()),
                            new SqlParameter("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString()),
                            new SqlParameter("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString()),
                            new SqlParameter("@EntTerm", AuditTrail["EntTerm"].ToString()),
                            new SqlParameter("@EntTermIP", AuditTrail["EntTermIP"].ToString()),
                            new SqlParameter("@EntUserCode", AuditTrail["EntUserCode"].ToString()),
                            new SqlParameter("@AchievementXML", AchievementXML),
                            new SqlParameter("@AttachmentFileName", AttachmentFileName),
                            new SqlParameter("@CCmy3",EmployeeList[0].CCmy3),
                            new SqlParameter("@Dedbg", EmployeeList[0].Dedbg),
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
        public static bool SaveIncentivePolicyBrandGroupSM(List<EmployeeModelSM> EmployeeListSM, DataTable GeneraldataTable, 
            DataRow AuditTrail, string Compcode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID,
            string BrandGroupIds, int DeductionsEmpType, decimal DeductionPercentage, int SelectedID, string Connectionstring, out string Message)
        {
            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_SaveIncentivePolicyBrandGroupDSMSM";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Compcode", Compcode),
                            new SqlParameter("@ID", ID),
                            new SqlParameter("@EmployeeRole", EmployeeListSM[0].EmployeeRole),
                            new SqlParameter("@FiscalYearCode", FiscalYearCode),
                            new SqlParameter("@ExceedMonth", 0),
                            new SqlParameter("@TeamID", TeamID),
                            new SqlParameter("@BrandGroupIds", BrandGroupIds),
                            new SqlParameter("@DeductionsEmpType", DeductionsEmpType),
                            new SqlParameter("@DeductionPercentage", DeductionPercentage),
                            new SqlParameter("@SelectedID", SelectedID),
                            new SqlParameter("@EmployeeTypeCode", ""),
                            new SqlParameter("@FiscalYearFromDate", EmployeeListSM[0].FiscalYearFromDate),
                            new SqlParameter("@FiscalYearToDate", EmployeeListSM[0].FiscalYearToDate),
                            new SqlParameter("@MasterID", EmployeeListSM[0].MasterID),
                            new SqlParameter("@ECminimum", EmployeeListSM[0].ECminimum),
                            new SqlParameter("@ECmonthlyTarget", EmployeeListSM[0].ECmonthlyTarget),
                            new SqlParameter("@ECminimumYTD", EmployeeListSM[0].ECminimumYTD),
                            new SqlParameter("@ECminimumSD", EmployeeListSM[0].ECminimumSD),
                            new SqlParameter("@CCRupees", EmployeeListSM[0].CCRupees),
                            new SqlParameter("@CCmax", EmployeeListSM[0].CCmax),
                            new SqlParameter("@CClessthan", EmployeeListSM[0].CClessthan),
                            new SqlParameter("@RolePromotion", EmployeeListSM[0].RolePromotion),
                            new SqlParameter("@TeamIDs", EmployeeListSM[0].TeamIDs),
                            new SqlParameter("@EntUser", AuditTrail["EntUser"].ToString()),
                            new SqlParameter("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString()),
                            new SqlParameter("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString()),
                            new SqlParameter("@EntTerm", AuditTrail["EntTerm"].ToString()),
                            new SqlParameter("@EntTermIP", AuditTrail["EntTermIP"].ToString()),
                            new SqlParameter("@EntUserCode", AuditTrail["EntUserCode"].ToString()),
                            new SqlParameter("@AchievementXML", AchievementXML),
                            new SqlParameter("@AttachmentFileName", AttachmentFileName),
                            new SqlParameter("@CCmy3", EmployeeListSM[0].CCmy3),
                            new SqlParameter("@Dedbg", 0),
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
                    else if (Message.Contains("Validation"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else
                    {
                        oTransaction.Rollback();
                        return false;
                    }
                    //return true;
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }


        public static bool SaveIncentivePolicySM(List<EmployeeModelSM> EmployeeListSM, DataTable GeneraldataTable, DataRow AuditTrail, string Compcode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID, string Connectionstring, out string Message)
        {
            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_SaveIncentivePolicyDSMSM";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Compcode", Compcode),
                            new SqlParameter("@ID", ID),
                            new SqlParameter("@EmployeeRole", EmployeeListSM[0].EmployeeRole),
                            new SqlParameter("@FiscalYearCode", FiscalYearCode),
                            new SqlParameter("@ExceedMonth", 0),
                            new SqlParameter("@TeamID", TeamID),
                            new SqlParameter("@EmployeeTypeCode", ""),
                            new SqlParameter("@FiscalYearFromDate", EmployeeListSM[0].FiscalYearFromDate),
                            new SqlParameter("@FiscalYearToDate", EmployeeListSM[0].FiscalYearToDate),
                            new SqlParameter("@MasterID", EmployeeListSM[0].MasterID),
                            new SqlParameter("@ECminimum", EmployeeListSM[0].ECminimum),
                            new SqlParameter("@ECmonthlyTarget", EmployeeListSM[0].ECmonthlyTarget),
                            new SqlParameter("@ECminimumYTD", EmployeeListSM[0].ECminimumYTD),
                            new SqlParameter("@ECminimumSD", EmployeeListSM[0].ECminimumSD),
                            new SqlParameter("@CCRupees", EmployeeListSM[0].CCRupees),
                            new SqlParameter("@CCmax", EmployeeListSM[0].CCmax),
                            new SqlParameter("@CClessthan", EmployeeListSM[0].CClessthan),
                            new SqlParameter("@RolePromotion", EmployeeListSM[0].RolePromotion),
                            new SqlParameter("@TeamIDs", EmployeeListSM[0].TeamIDs),
                            new SqlParameter("@EntUser", AuditTrail["EntUser"].ToString()),
                            new SqlParameter("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString()),
                            new SqlParameter("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString()),
                            new SqlParameter("@EntTerm", AuditTrail["EntTerm"].ToString()),
                            new SqlParameter("@EntTermIP", AuditTrail["EntTermIP"].ToString()),
                            new SqlParameter("@EntUserCode", AuditTrail["EntUserCode"].ToString()),
                            new SqlParameter("@AchievementXML", AchievementXML),
                            new SqlParameter("@AttachmentFileName", AttachmentFileName),
                            new SqlParameter("@CCmy3", 0),
                            new SqlParameter("@Dedbg", 0),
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
        public static bool CopyIncentivePolicyData(DataRow AuditTrail, string Compcode, string FiscalYearCode, string AttachmentFileName, string FromTeamID, string ToTeamID, string Connectionstring, out string Message)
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

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_CopyIncentivePolicyData";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Compcode", Compcode),
                            new SqlParameter("@FiscalYearCode", FiscalYearCode),
                            new SqlParameter("@FromTeamID", FromTeamID),
                            new SqlParameter("@ToTeamID", ToTeamID),
                            new SqlParameter("@EntUser", AuditTrail["EntUser"].ToString()),
                            new SqlParameter("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString()),
                            new SqlParameter("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString()),
                            new SqlParameter("@EntTerm", AuditTrail["EntTerm"].ToString()),
                            new SqlParameter("@EntTermIP", AuditTrail["EntTermIP"].ToString()),
                            new SqlParameter("@EntUserCode", AuditTrail["EntUserCode"].ToString()),
                            new SqlParameter("@AttachmentFileName", AttachmentFileName),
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

        public static bool SaveIncentivePolicyBrandGroupSPO(List<EmployeeTypeModel> EmployeeTypeList, DataTable SPODiscountdataTable, DataTable GeneraldataTable,DataTable GeneraldataTableDesignation,DataRow AuditTrail, string Compcode, string EmployeeTypeCode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID,string BrandGroupIds, int DeductionsEmpType, decimal DeductionPercentage, int SelectedID, string Connectionstring, out string Message)
        {
            DataSet dsSPODiscount = new DataSet("ds");
            dsSPODiscount.Tables.Add(SPODiscountdataTable);
            dsSPODiscount.Tables[0].TableName = "tblIncentivePolicyEmployeeTypeDiscountDetailNew";
            string DiscountXML = dsSPODiscount.GetXml();

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            DataSet dsGeneralDesignation = new DataSet("ds");
            dsGeneralDesignation.Tables.Add(GeneraldataTableDesignation);
            dsGeneralDesignation.Tables[0].TableName = "tblIncentivePolicyDesignationAchievementDetailNew";
            string AchievementXMLDesignation = dsGeneralDesignation.GetXml();

            



            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_SaveIncentivePolicyBrandGroupSPO";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Compcode", Compcode),
                            new SqlParameter("@ID", ID),
                            new SqlParameter("@EmployeeRole", EmployeeTypeList[0].EmployeeRole),
                            new SqlParameter("@FiscalYearCode", FiscalYearCode),
                            new SqlParameter("@TeamID", TeamID),
                            new SqlParameter("@BrandGroupIds", BrandGroupIds),
                            new SqlParameter("@DeductionsEmpType", DeductionsEmpType),
                            new SqlParameter("@DeductionPercentage", DeductionPercentage),
                            new SqlParameter("@SelectedID", SelectedID),
                            new SqlParameter("@FiscalYearFromDate", EmployeeTypeList[0].FiscalYearFromDate),
                            new SqlParameter("@FiscalYearToDate", EmployeeTypeList[0].FiscalYearToDate),
                            new SqlParameter("@EmployeeTypeCode", EmployeeTypeCode),
                            new SqlParameter("@MasterID", EmployeeTypeList[0].MasterID),
                            new SqlParameter("@ECmpottv", EmployeeTypeList[0].ECmpottv),
                            new SqlParameter("@ECmpottb", EmployeeTypeList[0].ECmpottb),
                            new SqlParameter("@ECDays", EmployeeTypeList[0].ECDays),
                            new SqlParameter("@TCCfirstvaluetmt", EmployeeTypeList[0].TCCfirstvaluetmt),
                            new SqlParameter("@TCCsecondtvaluetmt", EmployeeTypeList[0].TCCsecondtvaluetmt),
                            new SqlParameter("@TCCvofpprate1", EmployeeTypeList[0].TCCvofpprate1),
                            new SqlParameter("@TCCmorethanpotmt", EmployeeTypeList[0].TCCmorethanpotmt),
                            new SqlParameter("@TCCvofpprate2", EmployeeTypeList[0].TCCvofpprate2),
                            new SqlParameter("@TCClessthanpotmt", EmployeeTypeList[0].TCClessthanpotmt),
                            new SqlParameter("@TCCQTAmorethanp", EmployeeTypeList[0].TCCQTAmorethanp),
                            new SqlParameter("@TCCad", EmployeeTypeList[0].TCCad),
                            new SqlParameter("@CDBeforeMonth", EmployeeTypeList[0].CDBeforeMonth),
                            new SqlParameter("@ExceedMonth", EmployeeTypeList[0].ExceedMonth),
                            new SqlParameter("@CCRupees", EmployeeTypeList[0].CCRupees),
                            new SqlParameter("@CCMaxPer", EmployeeTypeList[0].CCMaxPer),
                            new SqlParameter("@NPPExceedsMonths", EmployeeTypeList[0].NPPExceedsMonths),

                            new SqlParameter("@ECmy", EmployeeTypeList[0].ECmy),
                            new SqlParameter("@CCmy1", EmployeeTypeList[0].CCmy1),
                            new SqlParameter("@CCmy2", EmployeeTypeList[0].CCmy2),
                            new SqlParameter("@Dedbg", EmployeeTypeList[0].Dedbg),
                            new SqlParameter("@TeamIDs", EmployeeTypeList[0].TeamIDs),
                            new SqlParameter("@EntUser", AuditTrail["EntUser"].ToString()),
                            new SqlParameter("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString()),
                            new SqlParameter("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString()),
                            new SqlParameter("@EntTerm", AuditTrail["EntTerm"].ToString()),
                            new SqlParameter("@EntTermIP", AuditTrail["EntTermIP"].ToString()),
                            new SqlParameter("@EntUserCode", AuditTrail["EntUserCode"].ToString()),
                            new SqlParameter("@DiscountXML", DiscountXML),
                            new SqlParameter("@AchievementXML", AchievementXML),
                            new SqlParameter("@AchievementXMLDesignation", AchievementXMLDesignation),
                            new SqlParameter("@AttachmentFileName", AttachmentFileName),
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
                    else if (Message.Contains("Validation"))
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



        public static bool SaveIncentivePolicySPO(List<EmployeeTypeModel> EmployeeTypeList, DataTable SPODiscountdataTable, DataTable GeneraldataTable, DataRow AuditTrail, string Compcode, string EmployeeTypeCode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID, string Connectionstring, out string Message)
        {
            DataSet dsSPODiscount = new DataSet("ds");
            dsSPODiscount.Tables.Add(SPODiscountdataTable);
            dsSPODiscount.Tables[0].TableName = "tblIncentivePolicyEmployeeTypeDiscountDetailNew";
            string DiscountXML = dsSPODiscount.GetXml();

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();



            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_SaveIncentivePolicySPO";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Compcode", Compcode),
                            new SqlParameter("@ID", ID),
                            new SqlParameter("@EmployeeRole", EmployeeTypeList[0].EmployeeRole),
                            new SqlParameter("@FiscalYearCode", FiscalYearCode),
                            new SqlParameter("@TeamID", TeamID),
                            new SqlParameter("@FiscalYearFromDate", EmployeeTypeList[0].FiscalYearFromDate),
                            new SqlParameter("@FiscalYearToDate", EmployeeTypeList[0].FiscalYearToDate),
                            new SqlParameter("@EmployeeTypeCode", EmployeeTypeCode),
                            new SqlParameter("@MasterID", EmployeeTypeList[0].MasterID),
                            new SqlParameter("@ECmpottv", EmployeeTypeList[0].ECmpottv),
                            new SqlParameter("@ECmpottb", EmployeeTypeList[0].ECmpottb),
                            new SqlParameter("@ECDays", EmployeeTypeList[0].ECDays),
                            new SqlParameter("@TCCfirstvaluetmt", EmployeeTypeList[0].TCCfirstvaluetmt),
                            new SqlParameter("@TCCsecondtvaluetmt", EmployeeTypeList[0].TCCsecondtvaluetmt),
                            new SqlParameter("@TCCvofpprate1", EmployeeTypeList[0].TCCvofpprate1),
                            new SqlParameter("@TCCmorethanpotmt", EmployeeTypeList[0].TCCmorethanpotmt),
                            new SqlParameter("@TCCvofpprate2", EmployeeTypeList[0].TCCvofpprate2),
                            new SqlParameter("@TCClessthanpotmt", EmployeeTypeList[0].TCClessthanpotmt),
                            new SqlParameter("@TCCQTAmorethanp", EmployeeTypeList[0].TCCQTAmorethanp),
                            new SqlParameter("@TCCad", EmployeeTypeList[0].TCCad),
                            new SqlParameter("@CDBeforeMonth", EmployeeTypeList[0].CDBeforeMonth),
                            new SqlParameter("@ExceedMonth", EmployeeTypeList[0].ExceedMonth),
                            new SqlParameter("@CCRupees", EmployeeTypeList[0].CCRupees),
                            new SqlParameter("@CCMaxPer", EmployeeTypeList[0].CCMaxPer),
                            new SqlParameter("@NPPExceedsMonths", EmployeeTypeList[0].NPPExceedsMonths),

                            new SqlParameter("@ECmy", EmployeeTypeList[0].ECmy),
                            new SqlParameter("@CCmy1", EmployeeTypeList[0].CCmy1),
                            new SqlParameter("@CCmy2", EmployeeTypeList[0].CCmy2),
                            new SqlParameter("@Dedbg", EmployeeTypeList[0].Dedbg),
                            new SqlParameter("@TeamIDs", EmployeeTypeList[0].TeamIDs),
                            new SqlParameter("@EntUser", AuditTrail["EntUser"].ToString()),
                            new SqlParameter("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString()),
                            new SqlParameter("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString()),
                            new SqlParameter("@EntTerm", AuditTrail["EntTerm"].ToString()),
                            new SqlParameter("@EntTermIP", AuditTrail["EntTermIP"].ToString()),
                            new SqlParameter("@EntUserCode", AuditTrail["EntUserCode"].ToString()),
                            new SqlParameter("@DiscountXML", DiscountXML),
                            new SqlParameter("@AchievementXML", AchievementXML),
                            new SqlParameter("@AttachmentFileName", AttachmentFileName),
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



        public static DataTable GetDistricts(string companyid, string teamId, string RegionID, string DistrictID, string ConnectionString)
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
                    new SqlParameter("@DistrictID", DistrictID)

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
        public static DataSet GetEmployeeTypeDataBrandGroup(string companyid, string EmployeeTypeCode, string FiscalYearCode, string TeamID,int ID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetEmployeeTypeDataBrandGroup";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@FiscalYearCode", FiscalYearCode),
                    new SqlParameter("@EmployeeTypeCode", EmployeeTypeCode),
                    new SqlParameter("@TeamID", TeamID),
                    new SqlParameter("@ID", ID)
                    });
                GeneralStoredProc.Execute(GeneralDataSet, "GetEmployeeTypeData");
                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet;
                }
                else
                {
                    return null;
                }
            }
        }
        public static DataSet GetEmployeeTypeData(string companyid, string EmployeeTypeCode, string FiscalYearCode, string TeamID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetEmployeeTypeData";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@FiscalYearCode", FiscalYearCode),
                    new SqlParameter("@EmployeeTypeCode", EmployeeTypeCode),
                    new SqlParameter("@TeamID", TeamID)
                    });
                GeneralStoredProc.Execute(GeneralDataSet, "GetEmployeeTypeData");
                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet;
                }
                else
                {
                    return null;
                }
            }
        }
        public static DataTable GetTeamRegionSM(string companyid, string teamId, string RegionID, string Operation, string ConnectionString)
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
                    new SqlParameter("@Operation", Operation)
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


        public static DataSet GetTeamRegionDistrictsSM(string companyid, string teamId, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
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
                    new SqlParameter("@LoginUserRole", LoginUserRole)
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
        public static DataTable GetEmployeeDataSMGrid(DataTable GeneraldataTable, string connectionString, out string message)
        {
            message = "";
            // SqlTransaction oTransaction = null;

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(connectionString))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(connectionString);

                    objStoredProc.ProcedureName = "SP_CRM_GetEmployeeDataSMGrid";
                    //oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(new SqlParameter[]
                    {
                                new SqlParameter("@AchievementXML", AchievementXML)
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

        public static DataTable GetEmployeeDesignationData(DataTable GeneraldataTable, string connectionString, out string message)
        {
            message = "";
            // SqlTransaction oTransaction = null;

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyDesignationAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(connectionString))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(connectionString);

                    objStoredProc.ProcedureName = "SP_CRM_GetEmployeeDesignationData";
                    //oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(new SqlParameter[]
                    {
                                new SqlParameter("@AchievementXML", AchievementXML)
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


        public static DataTable GetEmployeeDataDSMGrid(DataTable GeneraldataTable, string connectionString, out string message)
        {
            message = "";
            // SqlTransaction oTransaction = null;

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(connectionString))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(connectionString);

                    objStoredProc.ProcedureName = "SP_CRM_GetEmployeeDataDSMGrid";
                    //oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(new SqlParameter[]
                    {
                                new SqlParameter("@AchievementXML", AchievementXML)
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

        public static DataTable GetEmployeeTypeDataSPOGrid(DataTable SPODiscountdataTable, string connectionString, out string message)
        {
            message = "";
            // SqlTransaction oTransaction = null;

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(SPODiscountdataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyEmployeeTypeDiscountDetailNew";
            string DiscountXml = dsGeneral.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(connectionString))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(connectionString);

                    objStoredProc.ProcedureName = "SP_CRM_GetEmployeeTypeDataSPOGrid";
                    //oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(new SqlParameter[]
                    {
                                new SqlParameter("@DiscountXML", DiscountXml)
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

        public static DataSet GetIncentivePolicyDataBrandGroup(string companyid, string FiscalYearCode, string TeamID,int ID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DsGeneral = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetIncentivePolicyDataBrandGroup";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@Compcode", companyid),
                    new SqlParameter("@FiscalYearCode", @FiscalYearCode),
                    new SqlParameter("@TeamID", TeamID),
                    new SqlParameter("@MasterID", ID)
                    });
                GeneralStoredProc.Execute(DsGeneral, "GetIncentivePolicyData");
                if (DsGeneral.Tables.Count > 0)
                {
                    return DsGeneral;
                }
                else
                {
                    return null;
                }
            }
        }
        public static DataSet GetIncentivePolicyData(string companyid, string FiscalYearCode, string TeamID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DsGeneral = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetIncentivePolicyData";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@Compcode", companyid),
                    new SqlParameter("@FiscalYearCode", @FiscalYearCode),
                    new SqlParameter("@TeamID", TeamID)
                    });
                GeneralStoredProc.Execute(DsGeneral, "GetIncentivePolicyData");
                if (DsGeneral.Tables.Count > 0)
                {
                    return DsGeneral;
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
        
        public class IncetivePolicyHeaderModel
        {
            public string? Compcode { get; set; }
            public string? EmployeeRole { get; set; }
            public string? FiscalYearCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public int ID { get; set; }
            public int ExceedMonth { get; set; }
            public string? TeamID { get; set; }
            public string? AttachmentFileName { get; set; }
            public string? AttachmentFileNameWithPath { get; set; }
            public string? BrandGroupIds { get; set; }
            public decimal DeductionsEmpType { get; set; }
            public decimal DeductionPercentage { get; set; }
            public int SelectedID { get; set; }

        }
        public class EmployeeTypeModel
        {
            public string? Compcode { get; set; }
            public string? EmployeeRole { get; set; }
            public string? FiscalYearCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public int DID { get; set; }
            public int MasterID { get; set; }

            public string? EmployeeTypeCode { get; set; }
            public decimal ECmpottv { get; set; }
            public decimal ECmpottb { get; set; }
            public int ECDays { get; set; }
            public decimal TCCfirstvaluetmt { get; set; }

            public decimal TCCsecondtvaluetmt { get; set; }
            public decimal TCCvofpprate1 { get; set; }
            public decimal TCCmorethanpotmt { get; set; }
            public decimal TCCvofpprate2 { get; set; }
            public decimal TCClessthanpotmt { get; set; }

            public decimal TCCQTAmorethanp { get; set; }
            public decimal TCCad { get; set; }
            public decimal CDBeforeMonth { get; set; }

            public int ExceedMonth { get; set; }

            public decimal CCRupees { get; set; }
            public decimal CCMaxPer { get; set; }
            public int NPPExceedsMonths { get; set; }

            public int ECmy { get; set; }
            public int CCmy1 { get; set; }
            public int CCmy2 { get; set; }

            public int Dedbg { get; set; }

            public string? TeamIDs { get; set; }

        }
        public class EmployeeModel
        {
            public string? Compcode { get; set; }
            public string? EmployeeRole { get; set; }
            public string? FiscalYearCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public int DID { get; set; }
            public int MasterID { get; set; }

            public decimal ECminimum { get; set; }
            public decimal ECmonthlyTarget { get; set; }
            public decimal ECminimumYTD { get; set; }
            public decimal ECminimumSD { get; set; }
            public decimal CCRupees { get; set; }

            public decimal CCmax { get; set; }
            public decimal CClessthan { get; set; }
            public int CCmy3 { get; set; }
            public int RolePromotion { get; set; }
            public int Dedbg { get; set; }
            public string? TeamIDs { get; set; }

        }
        public class EmployeeModelSM
        {
            public string? Compcode { get; set; }
            public string? EmployeeRole { get; set; }
            public string? FiscalYearCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public int DID { get; set; }
            public int MasterID { get; set; }

            public decimal ECminimum { get; set; }
            public decimal ECmonthlyTarget { get; set; }
            public decimal ECminimumYTD { get; set; }

            public decimal ECminimumSD { get; set; }
            public decimal CCRupees { get; set; }

            public decimal CCmax { get; set; }
            public decimal CClessthan { get; set; }
            public int CCmy3 { get; set; }

            public int RolePromotion { get; set; }
            public string? TeamIDs { get; set; }

        }
        public class EmployeeDesignationAchievementModel
        {
            public string? Compcode { get; set; }
            public string? EmployeeRole { get; set; }
            public string? FiscalYearCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public string? EmployeeTypeCode { get; set; }
            
            public int DID { get; set; }
            public int MasterID { get; set; }
            public decimal AchievementFrom { get; set; }
            public decimal AchievementTo { get; set; }
            public decimal Amount { get; set; }
            public decimal MinAchievement { get; set; }
            public int dsgid { get; set; }
            public string? dsgName { get; set; }
            
            public string? DelFlag { get; set; }



        }
        

        public class EmployeeAchievementModel
        {
            public string? Compcode { get; set; }
            public string? EmployeeRole { get; set; }
            public string? FiscalYearCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public int DID { get; set; }
            public int MasterID { get; set; }
            public decimal AchievementFrom { get; set; }
            public decimal AchievementTo { get; set; }
            public decimal Amount { get; set; }
            public decimal MinAchievement { get; set; }
            public int CCmy3 { get; set; }

            public string? CCmy3Value { get; set; }

            public string? DelFlag { get; set; }



        }
        public class EmployeeAchievementModelSPO
        {
            public string? Compcode { get; set; }
            public string? EmployeeRole { get; set; }
            public string? FiscalYearCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public int DID { get; set; }
            public int MasterID { get; set; }
            public decimal AchievementFrom { get; set; }
            public decimal AchievementTo { get; set; }
            public decimal Amount { get; set; }
            public decimal MinAchievement { get; set; }
            public string? DelFlag { get; set; }
            public int CCmy3 { get; set; }

            public string? CCmy3Value { get; set; }




        }



        public class EmployeeAchievementModelSM
        {
            public string? Compcode { get; set; }
            public string? EmployeeRole { get; set; }
            public string? FiscalYearCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public int DID { get; set; }
            public int MasterID { get; set; }
            public decimal AchievementFrom { get; set; }
            public decimal AchievementTo { get; set; }
            public decimal Amount { get; set; }
            public decimal MinAchievement { get; set; }
            public string? DelFlag { get; set; }
            public int CCmy3 { get; set; }

            

            public string? CCmy3Value { get; set; }




        }
        public class EmployeeTypeDiscountModel
        {
            public string? Compcode { get; set; }
            public string? EmployeeRole { get; set; }
            public string? FiscalYearCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public int DID { get; set; }
            public int MasterID { get; set; }

            public string? EmployeeTypeCode { get; set; }
            public decimal DiscountFrom { get; set; }
            public decimal DiscountTo { get; set; }
            public int PerPackvalueCode { get; set; }
            public string? PerPackvalue { get; set; }
            public int PriceCode { get; set; }
            public string? PriceValue { get; set; }


            public string? DelFlag { get; set; }



        }
        public class DSMEmployeeTypeData
        {
            public List<EmployeeModel> EmployeeList { get; set; }
            public List<EmployeeAchievementModel> EmployeeAchievementList { get; set; }
        }
        public class SMEmployeeTypeData
        {
            public List<EmployeeModelSM> EmployeeListSM { get; set; }
            public List<EmployeeAchievementModelSM> EmployeeAchievementListSM { get; set; }
        }

        public class SPOEmployeeTypeData
        {
            public List<EmployeeTypeModel> EmployeeTypeList { get; set; }
            public List<EmployeeTypeDiscountModel> EmployeeTypeDiscountList { get; set; }
            public List<EmployeeAchievementModelSPO> EmployeeAchievementListSPO { get; set; }
            public List<EmployeeDesignationAchievementModel> EmployeeAchievementListSPODesignation { get; set; }
        }
        public class SaveSPOEmployeeTypeDiscountDataResponse
        {
            public APIResponse Response { get; set; }
            public List<EmployeeTypeDiscountModel> EmployeeTypeDiscountList { get; set; }
        }
        public class SaveDSMEmployeeTypeDiscountDataResponse
        {
            public APIResponse Response { get; set; }
            public List<EmployeeAchievementModel> EmployeeAchievementList { get; set; }
        }
        public class SaveSMEmployeeTypeDiscountDataResponse
        {
            public APIResponse Response { get; set; }
            public List<EmployeeAchievementModelSM> EmployeeAchievementListSM { get; set; }
        }
        public class SaveSPOEmployeeDesignationAchievementListDataResponse
        {
            public APIResponse Response { get; set; }
            public List<EmployeeDesignationAchievementModel> EmployeeAchievementListSPODesignation { get; set; }
        }

        public class SaveSPOEmployeeAchievementListDataResponse
        {
            public APIResponse Response { get; set; }
            public List<EmployeeAchievementModelSPO> EmployeeAchievementListSPO { get; set; }
        }

    }
}
