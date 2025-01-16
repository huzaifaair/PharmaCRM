using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models.Modules.Setup;
using Npgsql;
using NpgsqlTypes;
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
   string Compcode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID, string BrandGroupIds,
   int DeductionsEmpType, decimal DeductionPercentage, int SelectedID, string Connectionstring, out string Message)
        {
            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_SaveIncentivePolicyBrandGroupDSMSM", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        cmd.Parameters.AddWithValue("@Compcode", Compcode);
                        cmd.Parameters.AddWithValue("@ID", ID);
                        cmd.Parameters.AddWithValue("@EmployeeRole", EmployeeList[0].EmployeeRole);
                        cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                        cmd.Parameters.AddWithValue("@ExceedMonth", 0);
                        cmd.Parameters.AddWithValue("@TeamID", TeamID);
                        cmd.Parameters.AddWithValue("@BrandGroupIds", BrandGroupIds);
                        cmd.Parameters.AddWithValue("@DeductionsEmpType", DeductionsEmpType);
                        cmd.Parameters.AddWithValue("@DeductionPercentage", DeductionPercentage);
                        cmd.Parameters.AddWithValue("@SelectedID", SelectedID);
                        cmd.Parameters.AddWithValue("@EmployeeTypeCode", "");
                        cmd.Parameters.AddWithValue("@FiscalYearFromDate", EmployeeList[0].FiscalYearFromDate);
                        cmd.Parameters.AddWithValue("@FiscalYearToDate", EmployeeList[0].FiscalYearToDate);
                        cmd.Parameters.AddWithValue("@MasterID", EmployeeList[0].MasterID);
                        cmd.Parameters.AddWithValue("@ECminimum", EmployeeList[0].ECminimum);
                        cmd.Parameters.AddWithValue("@ECmonthlyTarget", EmployeeList[0].ECmonthlyTarget);
                        cmd.Parameters.AddWithValue("@ECminimumYTD", EmployeeList[0].ECminimumYTD);
                        cmd.Parameters.AddWithValue("@ECminimumSD", EmployeeList[0].ECminimumSD);
                        cmd.Parameters.AddWithValue("@CCRupees", EmployeeList[0].CCRupees);
                        cmd.Parameters.AddWithValue("@CCmax", EmployeeList[0].CCmax);
                        cmd.Parameters.AddWithValue("@CClessthan", EmployeeList[0].CClessthan);
                        cmd.Parameters.AddWithValue("@RolePromotion", EmployeeList[0].RolePromotion);
                        cmd.Parameters.AddWithValue("@TeamIDs", EmployeeList[0].TeamIDs);
                        cmd.Parameters.AddWithValue("@EntUser", AuditTrail["EntUser"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString());
                        cmd.Parameters.AddWithValue("@EntTerm", AuditTrail["EntTerm"].ToString());
                        cmd.Parameters.AddWithValue("@EntTermIP", AuditTrail["EntTermIP"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserCode", AuditTrail["EntUserCode"].ToString());
                        cmd.Parameters.AddWithValue("@AchievementXML", AchievementXML);
                        cmd.Parameters.AddWithValue("@AttachmentFileName", AttachmentFileName);
                        cmd.Parameters.AddWithValue("@CCmy3", EmployeeList[0].CCmy3);
                        cmd.Parameters.AddWithValue("@Dedbg", EmployeeList[0].Dedbg);

                        // Output parameter
                        NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Text) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(messageParam);

                        oTransaction = conn.BeginTransaction();
                        cmd.Transaction = oTransaction;
                        cmd.ExecuteNonQuery(); // Execute the stored procedure

                        Message = messageParam.Value.ToString().Trim();

                        if (Message.Contains("Successful") || Message.Contains("Validation"))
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




        public static bool SaveIncentivePolicyDSM(List<EmployeeModel> EmployeeList, DataTable GeneraldataTable, DataRow AuditTrail,
        string Compcode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID, string Connectionstring, out string Message)
        {
            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_SaveIncentivePolicyDSMSM", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        cmd.Parameters.AddWithValue("@Compcode", Compcode);
                        cmd.Parameters.AddWithValue("@ID", ID);
                        cmd.Parameters.AddWithValue("@EmployeeRole", EmployeeList[0].EmployeeRole);
                        cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                        cmd.Parameters.AddWithValue("@ExceedMonth", 0);
                        cmd.Parameters.AddWithValue("@TeamID", TeamID);
                        cmd.Parameters.AddWithValue("@EmployeeTypeCode", "");
                        cmd.Parameters.AddWithValue("@FiscalYearFromDate", EmployeeList[0].FiscalYearFromDate);
                        cmd.Parameters.AddWithValue("@FiscalYearToDate", EmployeeList[0].FiscalYearToDate);
                        cmd.Parameters.AddWithValue("@MasterID", EmployeeList[0].MasterID);
                        cmd.Parameters.AddWithValue("@ECminimum", EmployeeList[0].ECminimum);
                        cmd.Parameters.AddWithValue("@ECmonthlyTarget", EmployeeList[0].ECmonthlyTarget);
                        cmd.Parameters.AddWithValue("@ECminimumYTD", EmployeeList[0].ECminimumYTD);
                        cmd.Parameters.AddWithValue("@ECminimumSD", EmployeeList[0].ECminimumSD);
                        cmd.Parameters.AddWithValue("@CCRupees", EmployeeList[0].CCRupees);
                        cmd.Parameters.AddWithValue("@CCmax", EmployeeList[0].CCmax);
                        cmd.Parameters.AddWithValue("@CClessthan", EmployeeList[0].CClessthan);
                        cmd.Parameters.AddWithValue("@RolePromotion", EmployeeList[0].RolePromotion);
                        cmd.Parameters.AddWithValue("@TeamIDs", EmployeeList[0].TeamIDs);
                        cmd.Parameters.AddWithValue("@EntUser", AuditTrail["EntUser"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString());
                        cmd.Parameters.AddWithValue("@EntTerm", AuditTrail["EntTerm"].ToString());
                        cmd.Parameters.AddWithValue("@EntTermIP", AuditTrail["EntTermIP"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserCode", AuditTrail["EntUserCode"].ToString());
                        cmd.Parameters.AddWithValue("@AchievementXML", AchievementXML);
                        cmd.Parameters.AddWithValue("@AttachmentFileName", AttachmentFileName);
                        cmd.Parameters.AddWithValue("@CCmy3", EmployeeList[0].CCmy3);
                        cmd.Parameters.AddWithValue("@Dedbg", EmployeeList[0].Dedbg);

                        // Output parameter
                        NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Text) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(messageParam);

                        oTransaction = conn.BeginTransaction();
                        cmd.Transaction = oTransaction;
                        cmd.ExecuteNonQuery(); // Execute the stored procedure

                        Message = messageParam.Value.ToString().Trim();
                        oTransaction.Commit();
                        return true;
                    }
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
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_SaveIncentivePolicyBrandGroupDSMSM", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        cmd.Parameters.AddWithValue("@Compcode", Compcode);
                        cmd.Parameters.AddWithValue("@ID", ID);
                        cmd.Parameters.AddWithValue("@EmployeeRole", EmployeeListSM[0].EmployeeRole);
                        cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                        cmd.Parameters.AddWithValue("@ExceedMonth", 0);
                        cmd.Parameters.AddWithValue("@TeamID", TeamID);
                        cmd.Parameters.AddWithValue("@BrandGroupIds", BrandGroupIds);
                        cmd.Parameters.AddWithValue("@DeductionsEmpType", DeductionsEmpType);
                        cmd.Parameters.AddWithValue("@DeductionPercentage", DeductionPercentage);
                        cmd.Parameters.AddWithValue("@SelectedID", SelectedID);
                        cmd.Parameters.AddWithValue("@EmployeeTypeCode", "");
                        cmd.Parameters.AddWithValue("@FiscalYearFromDate", EmployeeListSM[0].FiscalYearFromDate);
                        cmd.Parameters.AddWithValue("@FiscalYearToDate", EmployeeListSM[0].FiscalYearToDate);
                        cmd.Parameters.AddWithValue("@MasterID", EmployeeListSM[0].MasterID);
                        cmd.Parameters.AddWithValue("@ECminimum", EmployeeListSM[0].ECminimum);
                        cmd.Parameters.AddWithValue("@ECmonthlyTarget", EmployeeListSM[0].ECmonthlyTarget);
                        cmd.Parameters.AddWithValue("@ECminimumYTD", EmployeeListSM[0].ECminimumYTD);
                        cmd.Parameters.AddWithValue("@ECminimumSD", EmployeeListSM[0].ECminimumSD);
                        cmd.Parameters.AddWithValue("@CCRupees", EmployeeListSM[0].CCRupees);
                        cmd.Parameters.AddWithValue("@CCmax", EmployeeListSM[0].CCmax);
                        cmd.Parameters.AddWithValue("@CClessthan", EmployeeListSM[0].CClessthan);
                        cmd.Parameters.AddWithValue("@RolePromotion", EmployeeListSM[0].RolePromotion);
                        cmd.Parameters.AddWithValue("@TeamIDs", EmployeeListSM[0].TeamIDs);
                        cmd.Parameters.AddWithValue("@EntUser", AuditTrail["EntUser"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString());
                        cmd.Parameters.AddWithValue("@EntTerm", AuditTrail["EntTerm"].ToString());
                        cmd.Parameters.AddWithValue("@EntTermIP", AuditTrail["EntTermIP"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserCode", AuditTrail["EntUserCode"].ToString());
                        cmd.Parameters.AddWithValue("@AchievementXML", AchievementXML);
                        cmd.Parameters.AddWithValue("@AttachmentFileName", AttachmentFileName);
                        cmd.Parameters.AddWithValue("@CCmy3", EmployeeListSM[0].CCmy3);
                        cmd.Parameters.AddWithValue("@Dedbg", 0);

                        // Output parameter
                        NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Text) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(messageParam);

                        oTransaction = conn.BeginTransaction();
                        cmd.Transaction = oTransaction;
                        cmd.ExecuteNonQuery();

                        Message = messageParam.Value.ToString().Trim();

                        if (Message.Contains("Successful") || Message.Contains("Validation"))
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




        public static bool SaveIncentivePolicySM(List<EmployeeModelSM> EmployeeListSM, DataTable GeneraldataTable, DataRow AuditTrail, string Compcode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID, string Connectionstring, out string Message)
        {
            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable);
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(Connectionstring))
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_SaveIncentivePolicyDSMSM", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        cmd.Parameters.AddWithValue("@Compcode", Compcode);
                        cmd.Parameters.AddWithValue("@ID", ID);
                        cmd.Parameters.AddWithValue("@EmployeeRole", EmployeeListSM[0].EmployeeRole);
                        cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                        cmd.Parameters.AddWithValue("@ExceedMonth", 0);
                        cmd.Parameters.AddWithValue("@TeamID", TeamID);
                        cmd.Parameters.AddWithValue("@EmployeeTypeCode", "");
                        cmd.Parameters.AddWithValue("@FiscalYearFromDate", EmployeeListSM[0].FiscalYearFromDate);
                        cmd.Parameters.AddWithValue("@FiscalYearToDate", EmployeeListSM[0].FiscalYearToDate);
                        cmd.Parameters.AddWithValue("@MasterID", EmployeeListSM[0].MasterID);
                        cmd.Parameters.AddWithValue("@ECminimum", EmployeeListSM[0].ECminimum);
                        cmd.Parameters.AddWithValue("@ECmonthlyTarget", EmployeeListSM[0].ECmonthlyTarget);
                        cmd.Parameters.AddWithValue("@ECminimumYTD", EmployeeListSM[0].ECminimumYTD);
                        cmd.Parameters.AddWithValue("@ECminimumSD", EmployeeListSM[0].ECminimumSD);
                        cmd.Parameters.AddWithValue("@CCRupees", EmployeeListSM[0].CCRupees);
                        cmd.Parameters.AddWithValue("@CCmax", EmployeeListSM[0].CCmax);
                        cmd.Parameters.AddWithValue("@CClessthan", EmployeeListSM[0].CClessthan);
                        cmd.Parameters.AddWithValue("@RolePromotion", EmployeeListSM[0].RolePromotion);
                        cmd.Parameters.AddWithValue("@TeamIDs", EmployeeListSM[0].TeamIDs);
                        cmd.Parameters.AddWithValue("@EntUser", AuditTrail["EntUser"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString());
                        cmd.Parameters.AddWithValue("@EntTerm", AuditTrail["EntTerm"].ToString());
                        cmd.Parameters.AddWithValue("@EntTermIP", AuditTrail["EntTermIP"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserCode", AuditTrail["EntUserCode"].ToString());
                        cmd.Parameters.AddWithValue("@AchievementXML", AchievementXML);
                        cmd.Parameters.AddWithValue("@AttachmentFileName", AttachmentFileName);
                        cmd.Parameters.AddWithValue("@CCmy3", 0);
                        cmd.Parameters.AddWithValue("@Dedbg", 0);

                        // Output parameter
                        NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Text) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(messageParam);

                        oTransaction = conn.BeginTransaction();
                        cmd.Transaction = oTransaction;
                        cmd.ExecuteNonQuery();

                        Message = messageParam.Value.ToString().Trim();
                        oTransaction.Commit();
                        return true;
                    }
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
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (var objConnection = new NpgsqlConnection(Connectionstring))
                {
                    objConnection.Open();
                    using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_CopyIncentivePolicyData", objConnection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Compcode", Compcode);
                        cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                        cmd.Parameters.AddWithValue("@FromTeamID", FromTeamID);
                        cmd.Parameters.AddWithValue("@ToTeamID", ToTeamID);
                        cmd.Parameters.AddWithValue("@EntUser", AuditTrail["EntUser"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString());
                        cmd.Parameters.AddWithValue("@EntTerm", AuditTrail["EntTerm"].ToString());
                        cmd.Parameters.AddWithValue("@EntTermIP", AuditTrail["EntTermIP"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserCode", AuditTrail["EntUserCode"].ToString());
                        cmd.Parameters.AddWithValue("@AttachmentFileName", AttachmentFileName);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000);
                        messageParam.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(messageParam);

                        oTransaction = objConnection.BeginTransaction();
                        cmd.Transaction = oTransaction;

                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();

                        oTransaction.Commit();

                        return true;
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

        public static bool SaveIncentivePolicyBrandGroupSPO(List<EmployeeTypeModel> EmployeeTypeList, DataTable SPODiscountdataTable, DataTable GeneraldataTable, DataTable GeneraldataTableDesignation, DataRow AuditTrail, string Compcode, string EmployeeTypeCode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID, string BrandGroupIds, int DeductionsEmpType, decimal DeductionPercentage, int SelectedID, string Connectionstring, out string Message)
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
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (var objConnection = new NpgsqlConnection(Connectionstring))
                {
                    objConnection.Open();
                    using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_SaveIncentivePolicyBrandGroupSPO", objConnection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Compcode", Compcode);
                        cmd.Parameters.AddWithValue("@ID", ID);
                        cmd.Parameters.AddWithValue("@EmployeeRole", EmployeeTypeList[0].EmployeeRole);
                        cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                        cmd.Parameters.AddWithValue("@TeamID", TeamID);
                        cmd.Parameters.AddWithValue("@BrandGroupIds", BrandGroupIds);
                        cmd.Parameters.AddWithValue("@DeductionsEmpType", DeductionsEmpType);
                        cmd.Parameters.AddWithValue("@DeductionPercentage", DeductionPercentage);
                        cmd.Parameters.AddWithValue("@SelectedID", SelectedID);
                        cmd.Parameters.AddWithValue("@FiscalYearFromDate", EmployeeTypeList[0].FiscalYearFromDate);
                        cmd.Parameters.AddWithValue("@FiscalYearToDate", EmployeeTypeList[0].FiscalYearToDate);
                        cmd.Parameters.AddWithValue("@EmployeeTypeCode", EmployeeTypeCode);
                        cmd.Parameters.AddWithValue("@MasterID", EmployeeTypeList[0].MasterID);
                        cmd.Parameters.AddWithValue("@ECmpottv", EmployeeTypeList[0].ECmpottv);
                        cmd.Parameters.AddWithValue("@ECmpottb", EmployeeTypeList[0].ECmpottb);
                        cmd.Parameters.AddWithValue("@ECDays", EmployeeTypeList[0].ECDays);
                        cmd.Parameters.AddWithValue("@TCCfirstvaluetmt", EmployeeTypeList[0].TCCfirstvaluetmt);
                        cmd.Parameters.AddWithValue("@TCCsecondtvaluetmt", EmployeeTypeList[0].TCCsecondtvaluetmt);
                        cmd.Parameters.AddWithValue("@TCCvofpprate1", EmployeeTypeList[0].TCCvofpprate1);
                        cmd.Parameters.AddWithValue("@TCCmorethanpotmt", EmployeeTypeList[0].TCCmorethanpotmt);
                        cmd.Parameters.AddWithValue("@TCCvofpprate2", EmployeeTypeList[0].TCCvofpprate2);
                        cmd.Parameters.AddWithValue("@TCClessthanpotmt", EmployeeTypeList[0].TCClessthanpotmt);
                        cmd.Parameters.AddWithValue("@TCCQTAmorethanp", EmployeeTypeList[0].TCCQTAmorethanp);
                        cmd.Parameters.AddWithValue("@TCCad", EmployeeTypeList[0].TCCad);
                        cmd.Parameters.AddWithValue("@CDBeforeMonth", EmployeeTypeList[0].CDBeforeMonth);
                        cmd.Parameters.AddWithValue("@ExceedMonth", EmployeeTypeList[0].ExceedMonth);
                        cmd.Parameters.AddWithValue("@CCRupees", EmployeeTypeList[0].CCRupees);
                        cmd.Parameters.AddWithValue("@CCMaxPer", EmployeeTypeList[0].CCMaxPer);
                        cmd.Parameters.AddWithValue("@NPPExceedsMonths", EmployeeTypeList[0].NPPExceedsMonths);
                        cmd.Parameters.AddWithValue("@ECmy", EmployeeTypeList[0].ECmy);
                        cmd.Parameters.AddWithValue("@CCmy1", EmployeeTypeList[0].CCmy1);
                        cmd.Parameters.AddWithValue("@CCmy2", EmployeeTypeList[0].CCmy2);
                        cmd.Parameters.AddWithValue("@Dedbg", EmployeeTypeList[0].Dedbg);
                        cmd.Parameters.AddWithValue("@TeamIDs", EmployeeTypeList[0].TeamIDs);
                        cmd.Parameters.AddWithValue("@EntUser", AuditTrail["EntUser"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString());
                        cmd.Parameters.AddWithValue("@EntTerm", AuditTrail["EntTerm"].ToString());
                        cmd.Parameters.AddWithValue("@EntTermIP", AuditTrail["EntTermIP"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserCode", AuditTrail["EntUserCode"].ToString());
                        cmd.Parameters.AddWithValue("@DiscountXML", DiscountXML);
                        cmd.Parameters.AddWithValue("@AchievementXML", AchievementXML);
                        cmd.Parameters.AddWithValue("@AchievementXMLDesignation", AchievementXMLDesignation);
                        cmd.Parameters.AddWithValue("@AttachmentFileName", AttachmentFileName);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000);
                        messageParam.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(messageParam);

                        oTransaction = objConnection.BeginTransaction();
                        cmd.Transaction = oTransaction;

                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();

                        if (Message.Contains("Successful") || Message.Contains("Validation"))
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
                oTransaction?.Rollback();
                Message = ex.Message;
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
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (var objConnection = new NpgsqlConnection(Connectionstring))
                {
                    objConnection.Open();
                    using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_SaveIncentivePolicySPO", objConnection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Compcode", Compcode);
                        cmd.Parameters.AddWithValue("@ID", ID);
                        cmd.Parameters.AddWithValue("@EmployeeRole", EmployeeTypeList[0].EmployeeRole);
                        cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                        cmd.Parameters.AddWithValue("@TeamID", TeamID);
                        cmd.Parameters.AddWithValue("@FiscalYearFromDate", EmployeeTypeList[0].FiscalYearFromDate);
                        cmd.Parameters.AddWithValue("@FiscalYearToDate", EmployeeTypeList[0].FiscalYearToDate);
                        cmd.Parameters.AddWithValue("@EmployeeTypeCode", EmployeeTypeCode);
                        cmd.Parameters.AddWithValue("@MasterID", EmployeeTypeList[0].MasterID);
                        cmd.Parameters.AddWithValue("@ECmpottv", EmployeeTypeList[0].ECmpottv);
                        cmd.Parameters.AddWithValue("@ECmpottb", EmployeeTypeList[0].ECmpottb);
                        cmd.Parameters.AddWithValue("@ECDays", EmployeeTypeList[0].ECDays);
                        cmd.Parameters.AddWithValue("@TCCfirstvaluetmt", EmployeeTypeList[0].TCCfirstvaluetmt);
                        cmd.Parameters.AddWithValue("@TCCsecondtvaluetmt", EmployeeTypeList[0].TCCsecondtvaluetmt);
                        cmd.Parameters.AddWithValue("@TCCvofpprate1", EmployeeTypeList[0].TCCvofpprate1);
                        cmd.Parameters.AddWithValue("@TCCmorethanpotmt", EmployeeTypeList[0].TCCmorethanpotmt);
                        cmd.Parameters.AddWithValue("@TCCvofpprate2", EmployeeTypeList[0].TCCvofpprate2);
                        cmd.Parameters.AddWithValue("@TCClessthanpotmt", EmployeeTypeList[0].TCClessthanpotmt);
                        cmd.Parameters.AddWithValue("@TCCQTAmorethanp", EmployeeTypeList[0].TCCQTAmorethanp);
                        cmd.Parameters.AddWithValue("@TCCad", EmployeeTypeList[0].TCCad);
                        cmd.Parameters.AddWithValue("@CDBeforeMonth", EmployeeTypeList[0].CDBeforeMonth);
                        cmd.Parameters.AddWithValue("@ExceedMonth", EmployeeTypeList[0].ExceedMonth);
                        cmd.Parameters.AddWithValue("@CCRupees", EmployeeTypeList[0].CCRupees);
                        cmd.Parameters.AddWithValue("@CCMaxPer", EmployeeTypeList[0].CCMaxPer);
                        cmd.Parameters.AddWithValue("@NPPExceedsMonths", EmployeeTypeList[0].NPPExceedsMonths);
                        cmd.Parameters.AddWithValue("@ECmy", EmployeeTypeList[0].ECmy);
                        cmd.Parameters.AddWithValue("@CCmy1", EmployeeTypeList[0].CCmy1);
                        cmd.Parameters.AddWithValue("@CCmy2", EmployeeTypeList[0].CCmy2);
                        cmd.Parameters.AddWithValue("@Dedbg", EmployeeTypeList[0].Dedbg);
                        cmd.Parameters.AddWithValue("@TeamIDs", EmployeeTypeList[0].TeamIDs);
                        cmd.Parameters.AddWithValue("@EntUser", AuditTrail["EntUser"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpID", AuditTrail["EntUserEmpID"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserEmpName", AuditTrail["EntUserEmpName"].ToString());
                        cmd.Parameters.AddWithValue("@EntTerm", AuditTrail["EntTerm"].ToString());
                        cmd.Parameters.AddWithValue("@EntTermIP", AuditTrail["EntTermIP"].ToString());
                        cmd.Parameters.AddWithValue("@EntUserCode", AuditTrail["EntUserCode"].ToString());
                        cmd.Parameters.AddWithValue("@DiscountXML", DiscountXML);
                        cmd.Parameters.AddWithValue("@AchievementXML", AchievementXML);
                        cmd.Parameters.AddWithValue("@AttachmentFileName", AttachmentFileName);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000);
                        messageParam.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(messageParam);

                        oTransaction = objConnection.BeginTransaction();
                        cmd.Transaction = oTransaction;

                        cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();
                        oTransaction.Commit();

                        return true;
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

        public static bool UpdateApprovalStatusRegionSM(DataTable RegionSM, string Connectionstring, out string Message)
        {
            Message = "";
            NpgsqlTransaction oTransaction = null;

            DataSet dsRegionSM = new DataSet("ds");
            dsRegionSM.Tables.Add(RegionSM);
            dsRegionSM.Tables[0].TableName = "tblRegionSMmasterNew";
            string DetailXML = dsRegionSM.GetXml();

            try
            {
                using (var objConnection = new NpgsqlConnection(Connectionstring))
                {
                    objConnection.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_TeamRegionSMs_InsertUpdate", objConnection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@DetailXML", DetailXML);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000);
                        messageParam.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(messageParam);

                        oTransaction = objConnection.BeginTransaction();
                        cmd.Transaction = oTransaction;

                        cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();
                        oTransaction.Commit();

                        return true;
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


        public static bool UpdateApprovalStatusRegionDistricts(DataTable RegionDistricts, string Connectionstring, out string Message)
        {
            Message = "";
            NpgsqlTransaction oTransaction = null;

            DataSet dsRegionDistricts = new DataSet("ds");
            dsRegionDistricts.Tables.Add(RegionDistricts);
            dsRegionDistricts.Tables[0].TableName = "tblRegionDistrictmasterNew";
            string DetailXML = dsRegionDistricts.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_TeamRegionDistricts_InsertUpdate", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@DetailXML", DetailXML);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(messageParam);

                        oTransaction = connection.BeginTransaction();
                        cmd.Transaction = oTransaction;

                        cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();
                        oTransaction.Commit();

                        return true;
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



        public static bool DeleteRegionSMs(int DID, string EntUser, string EntTerm, string Connectionstring, out string Message)
        {
            Message = "";
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_DeleteRegionSMs", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@DID", DID);
                        cmd.Parameters.AddWithValue("@EntUser", EntUser);
                        cmd.Parameters.AddWithValue("@EntTerm", EntTerm);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(messageParam);

                        oTransaction = connection.BeginTransaction();
                        cmd.Transaction = oTransaction;

                        cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();
                        oTransaction.Commit();

                        return true;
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


        public static bool DeleteRegionDistricts(int DID, string EntUser, string EntTerm, string Connectionstring, out string Message)
        {
            Message = "";
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_DeleteRegionDistricts", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@DID", DID);
                        cmd.Parameters.AddWithValue("@EntUser", EntUser);
                        cmd.Parameters.AddWithValue("@EntTerm", EntTerm);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlDbType.Varchar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(messageParam);

                        oTransaction = connection.BeginTransaction();
                        cmd.Transaction = oTransaction;

                        cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();
                        oTransaction.Commit();

                        return true;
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



        public static DataTable SaveRegionDistricts(DataTable RegionDistricts, string Operation, string Connectionstring, out string Message)
        {
            Message = "";
            DataSet dsRegionDistricts = new DataSet("ds");
            dsRegionDistricts.Tables.Add(RegionDistricts);
            dsRegionDistricts.Tables[0].TableName = "tblRegionDistrictDetailNew";
            string DetailXML = dsRegionDistricts.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_TeamRegionDistricts_Insert", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Operation", Operation);
                        cmd.Parameters.AddWithValue("@DetailXML", DetailXML);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet result = new DataSet();
                            adapter.Fill(result);

                            if (result.Tables.Count > 0)
                            {
                                return result.Tables[0];
                            }
                            else
                            {
                                Message = "No data returned.";
                                return new DataTable();
                            }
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
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetSPOEmployees", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet SPOEmployeesDataSet = new DataSet();
                        adapter.Fill(SPOEmployeesDataSet);

                        return SPOEmployeesDataSet.Tables.Count > 0 ? SPOEmployeesDataSet.Tables[0] : null;
                    }
                }
            }
        }


        public static DataTable GetDistricts(string companyid, string teamId, string RegionID, string DistrictID, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetDistricts", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@RegionID", RegionID);
                    cmd.Parameters.AddWithValue("@DistrictID", DistrictID);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet DistributorsDataSet = new DataSet();
                        adapter.Fill(DistributorsDataSet);

                        return DistributorsDataSet.Tables.Count > 0 ? DistributorsDataSet.Tables[0] : null;
                    }
                }
            }
        }

        public static DataTable GetDistributorBricks(string companyid, string distributorid, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetDistributorBricks", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@distributorid", distributorid);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet DistributorBricks = new DataSet();
                        adapter.Fill(DistributorBricks);

                        return DistributorBricks.Tables.Count > 0 ? DistributorBricks.Tables[0] : null;
                    }
                }
            }
        }


        public static DataSet GetEmployeeTypeDataBrandGroup(string companyid, string EmployeeTypeCode, string FiscalYearCode, string TeamID, int ID, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetEmployeeTypeDataBrandGroup", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                    cmd.Parameters.AddWithValue("@EmployeeTypeCode", EmployeeTypeCode);
                    cmd.Parameters.AddWithValue("@TeamID", TeamID);
                    cmd.Parameters.AddWithValue("@ID", ID);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GeneralDataSet = new DataSet();
                        adapter.Fill(GeneralDataSet);

                        return GeneralDataSet.Tables.Count > 0 ? GeneralDataSet : null;
                    }
                }
            }
        }


        public static DataSet GetEmployeeTypeData(string companyid, string EmployeeTypeCode, string FiscalYearCode, string TeamID, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetEmployeeTypeData", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                    cmd.Parameters.AddWithValue("@EmployeeTypeCode", EmployeeTypeCode);
                    cmd.Parameters.AddWithValue("@TeamID", TeamID);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GeneralDataSet = new DataSet();
                        adapter.Fill(GeneralDataSet);

                        return GeneralDataSet.Tables.Count > 0 ? GeneralDataSet : null;
                    }
                }
            }
        }


        public static DataTable GetTeamRegionSM(string companyid, string teamId, string RegionID, string Operation, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamRegionSM", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@RegionID", RegionID);
                    cmd.Parameters.AddWithValue("@Operation", Operation);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet TeamRegionSM = new DataSet();
                        adapter.Fill(TeamRegionSM);

                        return TeamRegionSM.Tables.Count > 0 ? TeamRegionSM.Tables[0] : null;
                    }
                }
            }
        }



        public static DataTable GetTeamRegionDistricts(string companyid, string teamId, int Approvallevel, string UserID, string LoginUserRole, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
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

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GetTeamRegionDistricts = new DataSet();
                        adapter.Fill(GetTeamRegionDistricts);

                        return GetTeamRegionDistricts.Tables.Count > 0 ? GetTeamRegionDistricts.Tables[0] : null;
                    }
                }
            }
        }

        public static int GetTeamRegionDistrictCount(string companyid, string teamId, int Approvallevel, string UserID, string LoginUserRole, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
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

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GetTeamRegionDistricts = new DataSet();
                        adapter.Fill(GetTeamRegionDistricts);

                        return GetTeamRegionDistricts.Tables.Count > 0
                            ? Convert.ToInt32(GetTeamRegionDistricts.Tables[0].Rows[0][0])
                            : 0;
                    }
                }
            }
        }

        public static DataTable GetTeamRegionBUH(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamRegionBUH", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@LoginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GetTeamRegionBUH = new DataSet();
                        adapter.Fill(GetTeamRegionBUH);

                        return GetTeamRegionBUH.Tables.Count > 0 ? GetTeamRegionBUH.Tables[0] : null;
                    }
                }
            }
        }

        public static DataSet GetTeamRegionDistrictsSM(string companyid, string teamId, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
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

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GetTeamRegionDistricts = new DataSet();
                        adapter.Fill(GetTeamRegionDistricts);

                        return GetTeamRegionDistricts.Tables.Count > 0 ? GetTeamRegionDistricts : null;
                    }
                }
            }
        }

        public static DataTable GetEmployeeDataSMGrid(DataTable GeneraldataTable, string connectionString, out string message)
        {
            message = string.Empty;

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable.Copy());
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_GetEmployeeDataSMGrid", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AchievementXML", AchievementXML);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            adapter.Fill(savedData);

                            return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                message = ex.Message;
                return new DataTable();
            }
        }









        public static DataTable GetEmployeeDesignationData(DataTable GeneraldataTable, string connectionString, out string message)
        {
            message = string.Empty;

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable.Copy());
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyDesignationAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_GetEmployeeDesignationData", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AchievementXML", AchievementXML);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            adapter.Fill(savedData);

                            return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                message = ex.Message;
                return new DataTable();
            }
        }

        public static DataTable GetEmployeeDataDSMGrid(DataTable GeneraldataTable, string connectionString, out string message)
        {
            message = string.Empty;

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(GeneraldataTable.Copy());
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyAchievementDetailNew";
            string AchievementXML = dsGeneral.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_GetEmployeeDataDSMGrid", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AchievementXML", AchievementXML);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            adapter.Fill(savedData);

                            return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                message = ex.Message;
                return new DataTable();
            }
        }

        public static DataTable GetEmployeeTypeDataSPOGrid(DataTable SPODiscountdataTable, string connectionString, out string message)
        {
            message = string.Empty;

            DataSet dsGeneral = new DataSet("ds");
            dsGeneral.Tables.Add(SPODiscountdataTable.Copy());
            dsGeneral.Tables[0].TableName = "tblIncentivePolicyEmployeeTypeDiscountDetailNew";
            string DiscountXml = dsGeneral.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("SP_CRM_GetEmployeeTypeDataSPOGrid", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DiscountXML", DiscountXml);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet savedData = new DataSet();
                            adapter.Fill(savedData);

                            return savedData.Tables.Count > 0 ? savedData.Tables[0] : new DataTable();
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                message = ex.Message;
                return new DataTable();
            }
        }

        public static DataSet GetIncentivePolicyDataBrandGroup(string companyid, string FiscalYearCode, string TeamID, int ID, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetIncentivePolicyDataBrandGroup", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Compcode", companyid);
                    cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                    cmd.Parameters.AddWithValue("@TeamID", TeamID);
                    cmd.Parameters.AddWithValue("@MasterID", ID);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet DsGeneral = new DataSet();
                        adapter.Fill(DsGeneral);

                        return DsGeneral.Tables.Count > 0 ? DsGeneral : null;
                    }
                }
            }
        }

        public static DataSet GetIncentivePolicyData(string companyid, string FiscalYearCode, string TeamID, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetIncentivePolicyData", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Compcode", companyid);
                    cmd.Parameters.AddWithValue("@FiscalYearCode", FiscalYearCode);
                    cmd.Parameters.AddWithValue("@TeamID", TeamID);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet DsGeneral = new DataSet();
                        adapter.Fill(DsGeneral);

                        return DsGeneral.Tables.Count > 0 ? DsGeneral : null;
                    }
                }
            }
        }

        public static DataTable GetTeamTerritoriesSPO(string companyid, string teamId, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeamTerritoriesSPO", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet TeamTerritories = new DataSet();
                        adapter.Fill(TeamTerritories);

                        return TeamTerritories.Tables.Count > 0 ? TeamTerritories.Tables[0] : null;
                    }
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
