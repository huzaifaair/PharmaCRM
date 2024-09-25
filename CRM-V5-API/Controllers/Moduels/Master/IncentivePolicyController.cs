using CRM_V5_API.App_Start;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using CRM_V5_API.Models.Modules.Setup;
using static CRM_V5_API.Models.Modules.Master.IncentivePolicyManagement;
using Softronic.ERP.Common;
using static StackExchange.Redis.Role;
using System.Diagnostics;
using static CRM_V5_API.Models.Modules.Master.RegionManagement;
using System.Collections.Generic;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using System;
using System.Net;
using CRM_V5_API.Models.Modules.Personal;
using CRM_V5_API.Controllers.Lookup;
using Newtonsoft.Json;
using static CRM_V5_API.Models.General.GeneralComponent;
using Microsoft.WindowsAzure.Storage.File.Protocol;
using CRM_V5_API.Service;
using CRM_V5_API.Models;

namespace CRM_V5_API.Controllers.Modules.Master
{

    [Produces("application/json")]
    [Route("api/IncentivePolicyManagement")]
    ////
    public class IncentivePolicyController : Controller
    {
        public readonly IConfiguration _configuration;

        public IncentivePolicyController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        //[HttpPost("SaveAttachmentListSPO")]
        //public IActionResult SaveAttachmentListSPO([FromBody] string AttachmentFileName)
        //{
        //    APIResponse response = new APIResponse();
        //    try
        //    {
        //        string result = "";
        //        if (IncentivePolicyManagement.Insert(_configuration.GetConnectionString("ConnectionString").ToString(), AttachmentFileName, out result))
        //        {
        //            response.IsValid = true;
        //            response.Message = result;
        //        }
        //        else
        //        {
        //            response.IsValid = false;
        //            response.Message = result;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Error");
        //    }

        //    return Json(response);
        //}


        [HttpGet("ValidateFile")]
        public IActionResult ValidateFile(string FileName, int FileSize)
        {
            string Response = string.Empty;
            if (!string.IsNullOrEmpty(FileName))
            {
                List<ValidationStatus> ObjLiValidationStatus;
                String fileExtension = Path.GetExtension(FileName).ToLower();
                String[] allowedExtensions = { ".doc", ".docx", ".pdf", ".xlsx", ".xls", ".txt", ".jpg", ".png", ".ppt", ".pptx", ".jpeg" };
                bool IsValidExtension = false;

                for (int i = 0; i < allowedExtensions.Length; i++)
                {
                    if (fileExtension == allowedExtensions[i])
                        IsValidExtension = true;
                }

                if (IsValidExtension)
                {
                    if (FileSize > ConstantVar.FileSize)
                    {

                        Response = "File size exceeded the limit of 5MB";
                        return Ok(Response);
                    }
                    else
                    {
                        Response = "Success";
                        return Ok(Response);
                    }
                }
                else
                {
                    Response = "Only documents of the following extensions can be attached: .jpg, .docx, .doc, .pdf, .ppt, .pptx, .xlsx, .xls, .png, .txt.";
                    return Ok(Response);
                }
            }
            else
            {
                Response = "File Not Found.";
                return StatusCode((int)HttpStatusCode.PreconditionFailed, Response);
            }
        }

        //Added By : DD Team
        [Service.Authorize]
        [HttpGet("ValidateFileForApp")]
        public IActionResult ValidateFileForApp(string FileNameWithPath, int FileSize)
        {
            string Response = string.Empty;
            if (!string.IsNullOrEmpty(FileNameWithPath))
            {
                List<ValidationStatus> ObjLiValidationStatus;
                String fileExtension = Path.GetExtension(FileNameWithPath).ToLower();
                String[] allowedExtensions = { ".doc", ".docx", ".pdf", ".xlsx", ".xls", ".txt", ".jpg", ".png", ".ppt", ".pptx", ".jpeg" };
                bool IsValidExtension = false;

                for (int i = 0; i < allowedExtensions.Length; i++)
                {
                    if (fileExtension == allowedExtensions[i])
                        IsValidExtension = true;
                }

                if (IsValidExtension)
                {
                    if (FileSize > ConstantVar.FileSize)
                    {
                        Response = "File size exceeded the limit of 5MB";
                        return Ok(Response);
                    }
                    else
                    {
                        Response = "Success";
                        return Ok(new
                        {
                            reponse = Response,
                            FileNameWithPath = FileNameWithPath
                        });
                    }
                }
                else
                {
                    Response = "Only documents of the following extensions can be attached: .jpg, .docx, .doc, .pdf, .ppt, .pptx, .xlsx, .xls, .png, .txt.";
                    return StatusCode(400, Response);
                }
            }
            else
            {
                Response = "File Not Found.";
                return StatusCode((int)HttpStatusCode.PreconditionFailed, Response);
            }
        }


        [HttpPost("UploadFile")]
        public async Task<string> UploadFile()
        {
            try
            {
                var httpRequest = HttpContext.Request;
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                var formCollection = await httpRequest.ReadFormAsync();
                var files = formCollection.Files;
                var postedFile = files.FirstOrDefault();
                Utilities Utilities = new Utilities(_configuration);
                string Compcode = Utilities.GetCompanyId(clientIP);

                if (postedFile != null && postedFile.Length > 0)
                {
                    string UniqueFileName = Utilities.UploadtoDrive(postedFile, Utilities.GetApplicationId(), Utilities.GetApplicationId(), Constants.IncentivePolicy, false, Compcode);
                    return UniqueFileName;
                }
                else
                {
                    return "No file uploaded";
                }
            }
            catch (Exception ex)
            {
                return "Failed";
            }
        }

        //added by DD Team:
        [Service.Authorize]
        [HttpPost("UploadFileForApp")]
        public async Task<IActionResult> UploadFileForApp(IFormFile file)
        {
            try
            {
                LogHelper.Info("In UploadFileForApp");
                if (file != null && file.Length > 0)
                {
                    Utilities utilities = new Utilities(_configuration);
                    string uniqueFileName = await Task.Run(() => utilities.UploadtoDriveForApp(file, "", "", Constants.IncentivePolicy, false, "001"));
                    LogHelper.Info("uniqueFileName : " + uniqueFileName);
                    return Ok(uniqueFileName); 
                }
                else
                {
                    return BadRequest("No file uploaded");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to upload file");
            }
        }

        [HttpGet("GetIncentivePolicyDataBrandGroup/{companyId}/{FiscalYearCode}/{TeamID}/{ID}")]
        public IActionResult GetIncentivePolicyDataBrandGroup(string companyId, string FiscalYearCode, string TeamID,int ID)
        {
            PharmaCRMCommonMethods PharmaCRMCommonMethods = new PharmaCRMCommonMethods(_configuration);
            DataSet IncentivePolicyData = IncentivePolicyManagement.GetIncentivePolicyDataBrandGroup(companyId, FiscalYearCode, TeamID, ID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IncentivePolicyManagement.EmployeeModel> EmployeeList = new List<IncentivePolicyManagement.EmployeeModel>();
            List<EmployeeModelSM> EmployeeListSM = new List<EmployeeModelSM>();
            List<IncetivePolicyHeaderModel> IncetivePolicyHeaderList = new List<IncetivePolicyHeaderModel>();
            List<EmployeeAchievementModel> EmployeeAchievementList = new List<EmployeeAchievementModel>();

            List<EmployeeAchievementModelSM> EmployeeAchievementListSM = new List<EmployeeAchievementModelSM>();

            if (IncentivePolicyData.Tables.Count > 0) // Ensure there are at least two tables
            {
                DataTable IncetivePolicyHeader = IncentivePolicyData.Tables[0];
                DataTable Employee = IncentivePolicyData.Tables[1];
                DataTable EmployeeAchievement = IncentivePolicyData.Tables[2];
                DataTable EmployeeSM = IncentivePolicyData.Tables[3];
                DataTable EmployeeAchievementSM = IncentivePolicyData.Tables[4];


                if (IncetivePolicyHeader.Rows.Count > 0)
                {
                    for (int i = 0; i < IncetivePolicyHeader.Rows.Count; i++)
                    {
                        IncetivePolicyHeaderModel ObjIncetivePolicyHeader = new IncetivePolicyHeaderModel();
                        ObjIncetivePolicyHeader.Compcode = Convert.ToString(IncetivePolicyHeader.Rows[i]["Compcode"]);
                        ObjIncetivePolicyHeader.FiscalYearCode = Convert.ToString(IncetivePolicyHeader.Rows[i]["FiscalYearCode"]);
                        ObjIncetivePolicyHeader.FiscalYearFromDate = Convert.ToString(IncetivePolicyHeader.Rows[i]["FiscalYearFromDate"]);
                        ObjIncetivePolicyHeader.FiscalYearToDate = Convert.ToString(IncetivePolicyHeader.Rows[i]["FiscalYearToDate"]);
                        ObjIncetivePolicyHeader.ID = Convert.ToInt32(IncetivePolicyHeader.Rows[i]["ID"]);
                        ObjIncetivePolicyHeader.ExceedMonth = 0;
                        ObjIncetivePolicyHeader.TeamID = Convert.ToString(IncetivePolicyHeader.Rows[i]["TeamID"]);

                        ObjIncetivePolicyHeader.SelectedID = Convert.ToInt32(IncetivePolicyHeader.Rows[i]["SelectedID"]);
                        ObjIncetivePolicyHeader.DeductionsEmpType = Convert.ToInt32(IncetivePolicyHeader.Rows[i]["DeductionsEmpType"]);
                        ObjIncetivePolicyHeader.DeductionPercentage = Convert.ToDecimal(IncetivePolicyHeader.Rows[i]["DeductionPercentage"]);
                        ObjIncetivePolicyHeader.BrandGroupIds = Convert.ToString(IncetivePolicyHeader.Rows[i]["BrandGroupIds"]);


                        ObjIncetivePolicyHeader.AttachmentFileName = Convert.ToString(IncetivePolicyHeader.Rows[i]["AttachmentFileName"]);
                        ObjIncetivePolicyHeader.AttachmentFileNameWithPath = PharmaCRMCommonMethods.GetAttachmentFileNameWithPath(ObjIncetivePolicyHeader.AttachmentFileName, companyId, Constants.IncentivePolicyManagementSetups);
                        IncetivePolicyHeaderList.Add(ObjIncetivePolicyHeader);

                    }

                    for (int i = 0; i < Employee.Rows.Count; i++)
                    {
                        IncentivePolicyManagement.EmployeeModel ObjEmployee = new IncentivePolicyManagement.EmployeeModel();
                        ObjEmployee.Compcode = Convert.ToString(Employee.Rows[i]["Compcode"]);
                        ObjEmployee.EmployeeRole = Convert.ToString(Employee.Rows[i]["EmployeeRole"]);
                        ObjEmployee.FiscalYearCode = Convert.ToString(Employee.Rows[i]["FiscalYearCode"]);
                        ObjEmployee.FiscalYearFromDate = Convert.ToString(Employee.Rows[i]["FiscalYearFromDate"]);
                        ObjEmployee.FiscalYearToDate = Convert.ToString(Employee.Rows[i]["FiscalYearToDate"]);
                        ObjEmployee.MasterID = Convert.ToInt32(Employee.Rows[i]["MasterID"]);
                        ObjEmployee.ECminimum = Convert.ToDecimal(Employee.Rows[i]["ECminimum"]);
                        ObjEmployee.ECmonthlyTarget = Convert.ToDecimal(Employee.Rows[i]["ECmonthlyTarget"]);
                        ObjEmployee.ECminimumYTD = Convert.ToDecimal(Employee.Rows[i]["ECminimumYTD"]);
                        ObjEmployee.ECminimumSD = Convert.ToDecimal(Employee.Rows[i]["ECminimumSD"]);
                        ObjEmployee.CCRupees = Convert.ToDecimal(Employee.Rows[i]["CCRupees"]);
                        ObjEmployee.CCmax = Convert.ToDecimal(Employee.Rows[i]["CCmax"]);
                        ObjEmployee.CClessthan = Convert.ToDecimal(Employee.Rows[i]["CClessthan"]);
                        ObjEmployee.DID = Convert.ToInt32(Employee.Rows[i]["DID"]);
                        ObjEmployee.Dedbg = Convert.ToInt32(Employee.Rows[i]["Dedbg"]);
                        ObjEmployee.CCmy3 = Convert.ToInt32(Employee.Rows[i]["CCmy3"]);
                        ObjEmployee.RolePromotion = Convert.ToInt32(Employee.Rows[i]["RolePromotion"]);
                        ObjEmployee.TeamIDs = Convert.ToString(Employee.Rows[i]["TeamIDs"]);
                        EmployeeList.Add(ObjEmployee);

                    }
                    if (EmployeeAchievement.Rows.Count > 0)
                    {
                        for (int i = 0; i < EmployeeAchievement.Rows.Count; i++)
                        {
                            EmployeeAchievementModel ObjEmployeeAchievement = new EmployeeAchievementModel();
                            ObjEmployeeAchievement.Compcode = Convert.ToString(EmployeeAchievement.Rows[i]["Compcode"]);
                            ObjEmployeeAchievement.EmployeeRole = Convert.ToString(EmployeeAchievement.Rows[i]["EmployeeRole"]);
                            ObjEmployeeAchievement.FiscalYearCode = Convert.ToString(EmployeeAchievement.Rows[i]["FiscalYearCode"]);
                            ObjEmployeeAchievement.FiscalYearFromDate = Convert.ToString(EmployeeAchievement.Rows[i]["FiscalYearFromDate"]);
                            ObjEmployeeAchievement.FiscalYearToDate = Convert.ToString(EmployeeAchievement.Rows[i]["FiscalYearToDate"]);
                            ObjEmployeeAchievement.AchievementFrom = Convert.ToDecimal(EmployeeAchievement.Rows[i]["AchievementFrom"]);
                            ObjEmployeeAchievement.AchievementTo = Convert.ToDecimal(EmployeeAchievement.Rows[i]["AchievementTo"]);
                            ObjEmployeeAchievement.Amount = Convert.ToDecimal(EmployeeAchievement.Rows[i]["Amount"]);
                            ObjEmployeeAchievement.MinAchievement = Convert.ToDecimal(EmployeeAchievement.Rows[i]["MinAchievement"]);
                            ObjEmployeeAchievement.CCmy3 = Convert.ToInt32(EmployeeAchievement.Rows[i]["CCmy3"]);
                            ObjEmployeeAchievement.CCmy3Value = Convert.ToString(EmployeeAchievement.Rows[i]["CCmy3Value"]);
                            ObjEmployeeAchievement.DID = Convert.ToInt32(EmployeeAchievement.Rows[i]["DID"]);
                            ObjEmployeeAchievement.MasterID = Convert.ToInt32(EmployeeAchievement.Rows[i]["MasterID"]);
                            ObjEmployeeAchievement.DelFlag = Convert.ToString(EmployeeAchievement.Rows[i]["DelFlag"]);
                            EmployeeAchievementList.Add(ObjEmployeeAchievement);



                        }

                    }
                    if (EmployeeSM.Rows.Count > 0)
                    {
                        for (int i = 0; i < EmployeeSM.Rows.Count; i++)
                        {
                            EmployeeModelSM ObjEmployeeSM = new EmployeeModelSM();
                            ObjEmployeeSM.Compcode = Convert.ToString(EmployeeSM.Rows[i]["Compcode"]);
                            ObjEmployeeSM.EmployeeRole = Convert.ToString(EmployeeSM.Rows[i]["EmployeeRole"]);
                            ObjEmployeeSM.FiscalYearCode = Convert.ToString(EmployeeSM.Rows[i]["FiscalYearCode"]);
                            ObjEmployeeSM.FiscalYearFromDate = Convert.ToString(EmployeeSM.Rows[i]["FiscalYearFromDate"]);
                            ObjEmployeeSM.FiscalYearToDate = Convert.ToString(EmployeeSM.Rows[i]["FiscalYearToDate"]);
                            ObjEmployeeSM.MasterID = Convert.ToInt32(EmployeeSM.Rows[i]["MasterID"]);
                            ObjEmployeeSM.ECminimum = Convert.ToDecimal(EmployeeSM.Rows[i]["ECminimum"]);
                            ObjEmployeeSM.ECmonthlyTarget = Convert.ToDecimal(EmployeeSM.Rows[i]["ECmonthlyTarget"]);
                            ObjEmployeeSM.ECminimumYTD = Convert.ToDecimal(EmployeeSM.Rows[i]["ECminimumYTD"]);
                            ObjEmployeeSM.ECminimumSD = Convert.ToDecimal(EmployeeSM.Rows[i]["ECminimumSD"]);
                            ObjEmployeeSM.CCRupees = Convert.ToDecimal(EmployeeSM.Rows[i]["CCRupees"]);
                            ObjEmployeeSM.CCmax = Convert.ToDecimal(EmployeeSM.Rows[i]["CCmax"]);
                            ObjEmployeeSM.CClessthan = Convert.ToDecimal(EmployeeSM.Rows[i]["CClessthan"]);
                            ObjEmployeeSM.DID = Convert.ToInt32(EmployeeSM.Rows[i]["DID"]);
                            ObjEmployeeSM.TeamIDs = Convert.ToString(EmployeeSM.Rows[i]["TeamIDs"]);
                            ObjEmployeeSM.CCmy3 = Convert.ToInt32(EmployeeSM.Rows[i]["CCmy3"]);
                            ObjEmployeeSM.RolePromotion = Convert.ToInt32(EmployeeSM.Rows[i]["RolePromotion"]);
                            EmployeeListSM.Add(ObjEmployeeSM);

                        }
                        if (EmployeeAchievementSM.Rows.Count > 0)
                        {
                            for (int i = 0; i < EmployeeAchievementSM.Rows.Count; i++)
                            {
                                EmployeeAchievementModelSM ObjEmployeeAchievementSM = new EmployeeAchievementModelSM();
                                ObjEmployeeAchievementSM.Compcode = Convert.ToString(EmployeeAchievementSM.Rows[i]["Compcode"]);
                                ObjEmployeeAchievementSM.EmployeeRole = Convert.ToString(EmployeeAchievementSM.Rows[i]["EmployeeRole"]);
                                ObjEmployeeAchievementSM.FiscalYearCode = Convert.ToString(EmployeeAchievementSM.Rows[i]["FiscalYearCode"]);
                                ObjEmployeeAchievementSM.FiscalYearFromDate = Convert.ToString(EmployeeAchievementSM.Rows[i]["FiscalYearFromDate"]);
                                ObjEmployeeAchievementSM.FiscalYearToDate = Convert.ToString(EmployeeAchievementSM.Rows[i]["FiscalYearToDate"]);
                                ObjEmployeeAchievementSM.AchievementFrom = Convert.ToDecimal(EmployeeAchievementSM.Rows[i]["AchievementFrom"]);
                                ObjEmployeeAchievementSM.AchievementTo = Convert.ToDecimal(EmployeeAchievementSM.Rows[i]["AchievementTo"]);
                                ObjEmployeeAchievementSM.Amount = Convert.ToDecimal(EmployeeAchievementSM.Rows[i]["Amount"]);
                                ObjEmployeeAchievementSM.MinAchievement = Convert.ToDecimal(EmployeeAchievementSM.Rows[i]["MinAchievement"]);

                                ObjEmployeeAchievementSM.CCmy3 = Convert.ToInt32(EmployeeAchievementSM.Rows[i]["CCmy3"]);
                                ObjEmployeeAchievementSM.CCmy3Value = Convert.ToString(EmployeeAchievementSM.Rows[i]["CCmy3Value"]);
                                ObjEmployeeAchievementSM.DID = Convert.ToInt32(EmployeeAchievementSM.Rows[i]["DID"]);
                                ObjEmployeeAchievementSM.MasterID = Convert.ToInt32(EmployeeAchievementSM.Rows[i]["MasterID"]);
                                ObjEmployeeAchievementSM.DelFlag = Convert.ToString(EmployeeAchievementSM.Rows[i]["DelFlag"]);
                                EmployeeAchievementListSM.Add(ObjEmployeeAchievementSM);
                            }

                        }


                    }
                    if (EmployeeList.Count > 0 && EmployeeAchievementList.Count >= 0)
                    {

                        return Ok(new { IncetivePolicyHeaderList, EmployeeList, EmployeeAchievementList, EmployeeListSM, EmployeeAchievementListSM });
                    }
                    else
                    {
                        return Ok(new { IncetivePolicyHeaderList, EmployeeList, EmployeeAchievementList, EmployeeListSM, EmployeeAchievementListSM });
                    }

                }
                else
                    return Ok(new { IncetivePolicyHeaderList, EmployeeList, EmployeeAchievementList, EmployeeListSM, EmployeeAchievementListSM });


            }
            else
            {
                return NotFound(new APIResponse { StatusCode = 100, Message = "Insufficient data tables found" });
            }
        }



        [HttpGet("GetIncentivePolicyData/{companyId}/{FiscalYearCode}/{TeamID}")]
        public IActionResult GetIncentivePolicyData(string companyId, string FiscalYearCode, string TeamID)
        {
            PharmaCRMCommonMethods PharmaCRMCommonMethods = new PharmaCRMCommonMethods(_configuration);
            DataSet IncentivePolicyData = IncentivePolicyManagement.GetIncentivePolicyData(companyId, FiscalYearCode, TeamID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IncentivePolicyManagement.EmployeeModel> EmployeeList = new List<IncentivePolicyManagement.EmployeeModel>();
            List<EmployeeModelSM> EmployeeListSM = new List<EmployeeModelSM>();
            List<IncetivePolicyHeaderModel> IncetivePolicyHeaderList = new List<IncetivePolicyHeaderModel>();
            List<EmployeeAchievementModel> EmployeeAchievementList = new List<EmployeeAchievementModel>();

            List<EmployeeAchievementModelSM> EmployeeAchievementListSM = new List<EmployeeAchievementModelSM>();

            if (IncentivePolicyData.Tables.Count > 0) // Ensure there are at least two tables
            {
                DataTable IncetivePolicyHeader = IncentivePolicyData.Tables[0];
                DataTable Employee = IncentivePolicyData.Tables[1];
                DataTable EmployeeAchievement = IncentivePolicyData.Tables[2];
                DataTable EmployeeSM = IncentivePolicyData.Tables[3];
                DataTable EmployeeAchievementSM = IncentivePolicyData.Tables[4];


                if (IncetivePolicyHeader.Rows.Count > 0)
                {
                    for (int i = 0; i < IncetivePolicyHeader.Rows.Count; i++)
                    {
                        IncetivePolicyHeaderModel ObjIncetivePolicyHeader = new IncetivePolicyHeaderModel();
                        ObjIncetivePolicyHeader.Compcode = Convert.ToString(IncetivePolicyHeader.Rows[i]["Compcode"]);
                        ObjIncetivePolicyHeader.FiscalYearCode = Convert.ToString(IncetivePolicyHeader.Rows[i]["FiscalYearCode"]);
                        ObjIncetivePolicyHeader.FiscalYearFromDate = Convert.ToString(IncetivePolicyHeader.Rows[i]["FiscalYearFromDate"]);
                        ObjIncetivePolicyHeader.FiscalYearToDate = Convert.ToString(IncetivePolicyHeader.Rows[i]["FiscalYearToDate"]);
                        ObjIncetivePolicyHeader.ID = Convert.ToInt32(IncetivePolicyHeader.Rows[i]["ID"]);
                        ObjIncetivePolicyHeader.ExceedMonth = 0;
                        ObjIncetivePolicyHeader.TeamID = Convert.ToString(IncetivePolicyHeader.Rows[i]["TeamID"]);
                        ObjIncetivePolicyHeader.AttachmentFileName = Convert.ToString(IncetivePolicyHeader.Rows[i]["AttachmentFileName"]);
                        ObjIncetivePolicyHeader.AttachmentFileNameWithPath = PharmaCRMCommonMethods.GetAttachmentFileNameWithPath(ObjIncetivePolicyHeader.AttachmentFileName, companyId, Constants.IncentivePolicyManagementSetups);
                        IncetivePolicyHeaderList.Add(ObjIncetivePolicyHeader);

                    }

                    for (int i = 0; i < Employee.Rows.Count; i++)
                    {
                        IncentivePolicyManagement.EmployeeModel ObjEmployee = new IncentivePolicyManagement.EmployeeModel();
                        ObjEmployee.Compcode = Convert.ToString(Employee.Rows[i]["Compcode"]);
                        ObjEmployee.EmployeeRole = Convert.ToString(Employee.Rows[i]["EmployeeRole"]);
                        ObjEmployee.FiscalYearCode = Convert.ToString(Employee.Rows[i]["FiscalYearCode"]);
                        ObjEmployee.FiscalYearFromDate = Convert.ToString(Employee.Rows[i]["FiscalYearFromDate"]);
                        ObjEmployee.FiscalYearToDate = Convert.ToString(Employee.Rows[i]["FiscalYearToDate"]);
                        ObjEmployee.MasterID = Convert.ToInt32(Employee.Rows[i]["MasterID"]);
                        ObjEmployee.ECminimum = Convert.ToDecimal(Employee.Rows[i]["ECminimum"]);
                        ObjEmployee.ECmonthlyTarget = Convert.ToDecimal(Employee.Rows[i]["ECmonthlyTarget"]);
                        ObjEmployee.ECminimumYTD = Convert.ToDecimal(Employee.Rows[i]["ECminimumYTD"]);
                        ObjEmployee.ECminimumSD = Convert.ToDecimal(Employee.Rows[i]["ECminimumSD"]);
                        ObjEmployee.CCRupees = Convert.ToDecimal(Employee.Rows[i]["CCRupees"]);
                        ObjEmployee.CCmax = Convert.ToDecimal(Employee.Rows[i]["CCmax"]);
                        ObjEmployee.CClessthan = Convert.ToDecimal(Employee.Rows[i]["CClessthan"]);
                        ObjEmployee.DID = Convert.ToInt32(Employee.Rows[i]["DID"]);
                        ObjEmployee.Dedbg = Convert.ToInt32(Employee.Rows[i]["Dedbg"]);
                        ObjEmployee.RolePromotion = Convert.ToInt32(Employee.Rows[i]["RolePromotion"]);
                        ObjEmployee.TeamIDs = Convert.ToString(Employee.Rows[i]["TeamIDs"]);
                        EmployeeList.Add(ObjEmployee);

                    }
                    if (EmployeeAchievement.Rows.Count > 0)
                    {
                        for (int i = 0; i < EmployeeAchievement.Rows.Count; i++)
                        {
                            EmployeeAchievementModel ObjEmployeeAchievement = new EmployeeAchievementModel();
                            ObjEmployeeAchievement.Compcode = Convert.ToString(EmployeeAchievement.Rows[i]["Compcode"]);
                            ObjEmployeeAchievement.EmployeeRole = Convert.ToString(EmployeeAchievement.Rows[i]["EmployeeRole"]);
                            ObjEmployeeAchievement.FiscalYearCode = Convert.ToString(EmployeeAchievement.Rows[i]["FiscalYearCode"]);
                            ObjEmployeeAchievement.FiscalYearFromDate = Convert.ToString(EmployeeAchievement.Rows[i]["FiscalYearFromDate"]);
                            ObjEmployeeAchievement.FiscalYearToDate = Convert.ToString(EmployeeAchievement.Rows[i]["FiscalYearToDate"]);
                            ObjEmployeeAchievement.AchievementFrom = Convert.ToDecimal(EmployeeAchievement.Rows[i]["AchievementFrom"]);
                            ObjEmployeeAchievement.AchievementTo = Convert.ToDecimal(EmployeeAchievement.Rows[i]["AchievementTo"]);
                            ObjEmployeeAchievement.Amount = Convert.ToDecimal(EmployeeAchievement.Rows[i]["Amount"]);
                            ObjEmployeeAchievement.MinAchievement = Convert.ToDecimal(EmployeeAchievement.Rows[i]["MinAchievement"]);
                            ObjEmployeeAchievement.CCmy3 = Convert.ToInt32(EmployeeAchievement.Rows[i]["CCmy3"]);
                            ObjEmployeeAchievement.CCmy3Value = Convert.ToString(EmployeeAchievement.Rows[i]["CCmy3Value"]);
                            ObjEmployeeAchievement.DID = Convert.ToInt32(EmployeeAchievement.Rows[i]["DID"]);
                            ObjEmployeeAchievement.MasterID = Convert.ToInt32(EmployeeAchievement.Rows[i]["MasterID"]);
                            ObjEmployeeAchievement.DelFlag = Convert.ToString(EmployeeAchievement.Rows[i]["DelFlag"]);
                            EmployeeAchievementList.Add(ObjEmployeeAchievement);



                        }

                    }
                    if (EmployeeSM.Rows.Count > 0)
                    {
                        for (int i = 0; i < EmployeeSM.Rows.Count; i++)
                        {
                            EmployeeModelSM ObjEmployeeSM = new EmployeeModelSM();
                            ObjEmployeeSM.Compcode = Convert.ToString(EmployeeSM.Rows[i]["Compcode"]);
                            ObjEmployeeSM.EmployeeRole = Convert.ToString(EmployeeSM.Rows[i]["EmployeeRole"]);
                            ObjEmployeeSM.FiscalYearCode = Convert.ToString(EmployeeSM.Rows[i]["FiscalYearCode"]);
                            ObjEmployeeSM.FiscalYearFromDate = Convert.ToString(EmployeeSM.Rows[i]["FiscalYearFromDate"]);
                            ObjEmployeeSM.FiscalYearToDate = Convert.ToString(EmployeeSM.Rows[i]["FiscalYearToDate"]);
                            ObjEmployeeSM.MasterID = Convert.ToInt32(EmployeeSM.Rows[i]["MasterID"]);
                            ObjEmployeeSM.ECminimum = Convert.ToDecimal(EmployeeSM.Rows[i]["ECminimum"]);
                            ObjEmployeeSM.ECmonthlyTarget = Convert.ToDecimal(EmployeeSM.Rows[i]["ECmonthlyTarget"]);
                            ObjEmployeeSM.ECminimumYTD = Convert.ToDecimal(EmployeeSM.Rows[i]["ECminimumYTD"]);
                            ObjEmployeeSM.ECminimumSD = Convert.ToDecimal(EmployeeSM.Rows[i]["ECminimumSD"]);
                            ObjEmployeeSM.CCRupees = Convert.ToDecimal(EmployeeSM.Rows[i]["CCRupees"]);
                            ObjEmployeeSM.CCmax = Convert.ToDecimal(EmployeeSM.Rows[i]["CCmax"]);
                            ObjEmployeeSM.CClessthan = Convert.ToDecimal(EmployeeSM.Rows[i]["CClessthan"]);
                            ObjEmployeeSM.DID = Convert.ToInt32(EmployeeSM.Rows[i]["DID"]);
                            ObjEmployeeSM.TeamIDs = Convert.ToString(EmployeeSM.Rows[i]["TeamIDs"]);
                            ObjEmployeeSM.RolePromotion = Convert.ToInt32(EmployeeSM.Rows[i]["RolePromotion"]);
                            ObjEmployeeSM.CCmy3 = Convert.ToInt32(EmployeeSM.Rows[i]["CCmy3"]);
                            EmployeeListSM.Add(ObjEmployeeSM);

                        }
                        if (EmployeeAchievementSM.Rows.Count > 0)
                        {
                            for (int i = 0; i < EmployeeAchievementSM.Rows.Count; i++)
                            {
                                EmployeeAchievementModelSM ObjEmployeeAchievementSM = new EmployeeAchievementModelSM();
                                ObjEmployeeAchievementSM.Compcode = Convert.ToString(EmployeeAchievementSM.Rows[i]["Compcode"]);
                                ObjEmployeeAchievementSM.EmployeeRole = Convert.ToString(EmployeeAchievementSM.Rows[i]["EmployeeRole"]);
                                ObjEmployeeAchievementSM.FiscalYearCode = Convert.ToString(EmployeeAchievementSM.Rows[i]["FiscalYearCode"]);
                                ObjEmployeeAchievementSM.FiscalYearFromDate = Convert.ToString(EmployeeAchievementSM.Rows[i]["FiscalYearFromDate"]);
                                ObjEmployeeAchievementSM.FiscalYearToDate = Convert.ToString(EmployeeAchievementSM.Rows[i]["FiscalYearToDate"]);
                                ObjEmployeeAchievementSM.AchievementFrom = Convert.ToDecimal(EmployeeAchievementSM.Rows[i]["AchievementFrom"]);
                                ObjEmployeeAchievementSM.AchievementTo = Convert.ToDecimal(EmployeeAchievementSM.Rows[i]["AchievementTo"]);
                                ObjEmployeeAchievementSM.Amount = Convert.ToDecimal(EmployeeAchievementSM.Rows[i]["Amount"]);
                                ObjEmployeeAchievementSM.MinAchievement = Convert.ToDecimal(EmployeeAchievementSM.Rows[i]["MinAchievement"]);

                                ObjEmployeeAchievementSM.CCmy3 = Convert.ToInt32(EmployeeAchievementSM.Rows[i]["CCmy3"]);
                                ObjEmployeeAchievementSM.CCmy3Value = Convert.ToString(EmployeeAchievementSM.Rows[i]["CCmy3Value"]);
                                ObjEmployeeAchievementSM.DID = Convert.ToInt32(EmployeeAchievementSM.Rows[i]["DID"]);
                                ObjEmployeeAchievementSM.MasterID = Convert.ToInt32(EmployeeAchievementSM.Rows[i]["MasterID"]);
                                ObjEmployeeAchievementSM.DelFlag = Convert.ToString(EmployeeAchievementSM.Rows[i]["DelFlag"]);
                                EmployeeAchievementListSM.Add(ObjEmployeeAchievementSM);
                            }

                        }


                    }
                    if (EmployeeList.Count > 0 && EmployeeAchievementList.Count >= 0)
                    {

                        return Ok(new { IncetivePolicyHeaderList, EmployeeList, EmployeeAchievementList, EmployeeListSM, EmployeeAchievementListSM });
                    }
                    else
                    {
                        return Ok(new { IncetivePolicyHeaderList, EmployeeList, EmployeeAchievementList, EmployeeListSM, EmployeeAchievementListSM });
                    }

                }
                else
                    return Ok(new { IncetivePolicyHeaderList, EmployeeList, EmployeeAchievementList, EmployeeListSM, EmployeeAchievementListSM });


            }
            else
            {
                return NotFound(new APIResponse { StatusCode = 100, Message = "Insufficient data tables found" });
            }
        }

        [HttpPost("RetriveUploadedFile")]
        public IActionResult RetriveUploadedFile(string FileNameWithPath)
        {
            try
            {
                string fileName = Path.GetFileName(FileNameWithPath);

                string filePath = FileNameWithPath;
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(fileBytes)
                };
                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentLength = fileBytes.Length;

                return new FileStreamResult(new MemoryStream(fileBytes), "application/octet-stream")
                {
                    FileDownloadName = fileName
                };
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Description : \"" + ex.Message + "\"");
            }
        }

        //Added By : DD Team
        [Service.Authorize]
        [HttpPost("RetriveUploadedFileForApp")]
        public IActionResult RetriveUploadedFileForApp(string FileNameWithPath)
        {
            try
            {
                string fileName = Path.GetFileName(FileNameWithPath);

                string filePath = FileNameWithPath;
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(fileBytes)
                };
                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentLength = fileBytes.Length;

                return new FileStreamResult(new MemoryStream(fileBytes), "application/octet-stream")
                {
                    FileDownloadName = fileName
                };
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Description : \"" + ex.Message + "\"");
            }
        }



        [HttpPost("TeamLookupSearch")]
        public async Task<ActionResult<List<object>>> TeamLookupSearch([FromBody] object value, string FiscalYearCode, int employeeType, string TeamID, string EmpId = "")
        {
            try
            {

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                dynamic serializeObject = JsonConvert.DeserializeObject<LookupSearchModel>(value.ToString());

                //string CompanyID = serializeObject.CompanyID.ToString();
                Utilities Utilities = new Utilities(_configuration);
                string LoginCompanyId = Utilities.GetCompanyId(clientIP);

                string ColumnsToHide = "";

                string WhereClause = " 1=1 ";

                List<object> list = new List<object>();

                await Task.Run(() =>
                {
                    LookupController obj = new LookupController(_configuration);
                    list = obj.GetSearchQuery(serializeObject.search, serializeObject.fieldName, WhereClause, "PharmaCRM_fn_GetTeamLookupIncentivePolicy(" + LoginCompanyId + ",'" + FiscalYearCode + "'," + employeeType + ",'" + TeamID + "','" + EmpId + "')"
                             , ColumnsToHide
                             , "TeamId", "RolesConfigured", "TeamName", "LastSavedon", "LastSavedBy"
                             , "Compcode"
                            );
                });

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }
        [HttpPost("TeamLookupSearchBrandGroup")]
        public async Task<ActionResult<List<object>>> TeamLookupSearchBrandGroup([FromBody] object value, string FiscalYearCode, int employeeType, string TeamID, string EmpId = "")
        {
            try
            {

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                dynamic serializeObject = JsonConvert.DeserializeObject<LookupSearchModel>(value.ToString());

                //string CompanyID = serializeObject.CompanyID.ToString();
                Utilities Utilities = new Utilities(_configuration);
                string LoginCompanyId = Utilities.GetCompanyId(clientIP);

                string ColumnsToHide = "";

                string WhereClause = " 1=1 ";

                List<object> list = new List<object>();

                await Task.Run(() =>
                {
                    LookupController obj = new LookupController(_configuration);
                    list = obj.GetSearchQuery(serializeObject.search, serializeObject.fieldName, WhereClause, "PharmaCRM_fn_GetTeamLookupIncentivePolicyBrandGroup(" + LoginCompanyId + ",'" + FiscalYearCode + "'," + employeeType + ",'" + TeamID + "','" + EmpId + "')"
                             , ColumnsToHide
                             , "TeamId", "BrandGroup", "RolesConfigured", "TeamName", "LastSavedon", "LastSavedBy"
                             , "Compcode","MasterID"
                            );
                });

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }
        [HttpPost("TeamLookup")]
        public async Task<ActionResult<List<object>>> TeamLookup([FromBody] object value, string FiscalYearCode, int employeeType, string TeamID, string EmpId = "")
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                dynamic serializeObject = JsonConvert.DeserializeObject<dynamic>(value.ToString());

                Utilities Utilities = new Utilities(_configuration);
                string LoginCompanyId = Utilities.GetCompanyId(clientIP);

                List<object> list = new List<object>();

                await Task.Run(() =>
                {

                    LookupController obj = new LookupController(_configuration);
                    list = obj.GetLookupQuery("1=1", "PharmaCRM_fn_GetTeamLookupIncentivePolicy(" + LoginCompanyId + ",'" + FiscalYearCode + "'," + employeeType + ",'" + TeamID + "','" + EmpId + "')"
                          , "TeamId", "RolesConfigured", "TeamName", "LastSavedon", "LastSavedBy"
                          , "Compcode"
                          );
                });

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }

        [HttpPost("TeamLookupBrandGroup")]
        public async Task<ActionResult<List<object>>> TeamLookupBrandGroup([FromBody] object value, string FiscalYearCode, int employeeType, string TeamID, string EmpId = "")
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                dynamic serializeObject = JsonConvert.DeserializeObject<dynamic>(value.ToString());

                Utilities Utilities = new Utilities(_configuration);
                string LoginCompanyId = Utilities.GetCompanyId(clientIP);

                List<object> list = new List<object>();

                await Task.Run(() =>
                {

                    LookupController obj = new LookupController(_configuration);
                    list = obj.GetLookupQuery("1=1", "PharmaCRM_fn_GetTeamLookupIncentivePolicyBrandGroup(" + LoginCompanyId + ",'" + FiscalYearCode + "'," + employeeType + ",'" + TeamID + "','" + EmpId + "')"
                          , "TeamId", "BrandGroup", "RolesConfigured", "TeamName", "LastSavedon", "LastSavedBy"
                          , "Compcode","MasterID"
                          );
                });

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }


        [HttpPost("SaveIncentivePolicySM")]
        public IActionResult SaveIncentivePolicySM([FromBody] SMEmployeeTypeData SMEmployeeTypeData, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";

            if (SMEmployeeTypeData == null)
            {
                return BadRequest("No data received.");
            }
            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            DataRow newRow = dataTable.NewRow();
            newRow["Compcode"] = Compcode;
            newRow["EntUser"] = EntUser;
            newRow["EntTerm"] = EntTerm;
            newRow["EntTermIP"] = EntTermIP;
            newRow["EntUserCode"] = EntUserCode;
            newRow["EntUserEmpName"] = EntUserEmpName;
            newRow["UserRole"] = UserRole;
            newRow["EntUserEmpID"] = EntUserEmpID;
            dataTable.Rows.Add(newRow);


            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            GeneraldataTable.Columns.Add("CCmy3", typeof(int));

            GeneraldataTable.Columns.Add("EntUser", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpID", typeof(string));
            GeneraldataTable.Columns.Add("EntTerm", typeof(string));
            GeneraldataTable.Columns.Add("EntTermIP", typeof(string));
            GeneraldataTable.Columns.Add("EntUserCode", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpName", typeof(string));

            // Add rows to the DataTable

            foreach (var EmployeeAchievement in SMEmployeeTypeData.EmployeeAchievementListSM)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["CCmy3"] = EmployeeAchievement.CCmy3;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName;
                row["EntUserEmpID"] = EntUserEmpID;
                GeneraldataTable.Rows.Add(row);
            }
            bool Status = IncentivePolicyManagement.SaveIncentivePolicySM(SMEmployeeTypeData.EmployeeListSM, GeneraldataTable, dataTable.Rows[0], Compcode, FiscalYearCode, AttachmentFileName, ID, TeamID, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok(new { Response = response });

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new { Response = response });

            }


        }
        [HttpPost("SaveIncentivePolicyBrandGroupSM")]
        public IActionResult SaveIncentivePolicyBrandGroupSM([FromBody] SMEmployeeTypeData SMEmployeeTypeData, string FiscalYearCode, 
            string AttachmentFileName, int ID, string TeamID, string BrandGroupIds, int DeductionsEmpType, decimal DeductionPercentage, int SelectedID)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";

            if (SMEmployeeTypeData == null)
            {
                return BadRequest("No data received.");
            }
            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            DataRow newRow = dataTable.NewRow();
            newRow["Compcode"] = Compcode;
            newRow["EntUser"] = EntUser;
            newRow["EntTerm"] = EntTerm;
            newRow["EntTermIP"] = EntTermIP;
            newRow["EntUserCode"] = EntUserCode;
            newRow["EntUserEmpName"] = EntUserEmpName;
            newRow["UserRole"] = UserRole;
            newRow["EntUserEmpID"] = EntUserEmpID;
            dataTable.Rows.Add(newRow);


            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            GeneraldataTable.Columns.Add("CCmy3", typeof(int));

            GeneraldataTable.Columns.Add("EntUser", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpID", typeof(string));
            GeneraldataTable.Columns.Add("EntTerm", typeof(string));
            GeneraldataTable.Columns.Add("EntTermIP", typeof(string));
            GeneraldataTable.Columns.Add("EntUserCode", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpName", typeof(string));

            // Add rows to the DataTable

            foreach (var EmployeeAchievement in SMEmployeeTypeData.EmployeeAchievementListSM)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["CCmy3"] = EmployeeAchievement.CCmy3;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName;
                row["EntUserEmpID"] = EntUserEmpID;
                GeneraldataTable.Rows.Add(row);
            }
            bool Status = IncentivePolicyManagement.SaveIncentivePolicyBrandGroupSM(SMEmployeeTypeData.EmployeeListSM, GeneraldataTable, dataTable.Rows[0], Compcode, FiscalYearCode, AttachmentFileName, ID, TeamID, BrandGroupIds, DeductionsEmpType, DeductionPercentage, SelectedID, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok(new { Response = response });

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new { Response = response });

            }


        }

        [HttpPost("SaveIncentivePolicyBrandGroupDSM")]
        public IActionResult SaveIncentivePolicyBrandGroupDSM([FromBody] DSMEmployeeTypeData DSMEmployeeTypeData, string FiscalYearCode,
        string AttachmentFileName, int ID, string TeamID, string BrandGroupIds, int DeductionsEmpType, decimal DeductionPercentage, int SelectedID)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";

            if (DSMEmployeeTypeData == null)
            {
                return BadRequest("No data received.");
            }
            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            DataRow newRow = dataTable.NewRow();
            newRow["Compcode"] = Compcode;
            newRow["EntUser"] = EntUser;
            newRow["EntTerm"] = EntTerm;
            newRow["EntTermIP"] = EntTermIP;
            newRow["EntUserCode"] = EntUserCode;
            newRow["EntUserEmpName"] = EntUserEmpName;
            newRow["UserRole"] = UserRole;
            newRow["EntUserEmpID"] = EntUserEmpID;
            dataTable.Rows.Add(newRow);


            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            GeneraldataTable.Columns.Add("CCmy3", typeof(int));
            GeneraldataTable.Columns.Add("EntUser", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpID", typeof(string));
            GeneraldataTable.Columns.Add("EntTerm", typeof(string));
            GeneraldataTable.Columns.Add("EntTermIP", typeof(string));
            GeneraldataTable.Columns.Add("EntUserCode", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpName", typeof(string));

            // Add rows to the DataTable

            foreach (var EmployeeAchievement in DSMEmployeeTypeData.EmployeeAchievementList)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                row["CCmy3"] = EmployeeAchievement.CCmy3;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName;
                row["EntUserEmpID"] = EntUserEmpID;
                GeneraldataTable.Rows.Add(row);
            }
            bool Status = IncentivePolicyManagement.SaveIncentivePolicyBrandGroupDSM(DSMEmployeeTypeData.EmployeeList, GeneraldataTable, dataTable.Rows[0], Compcode, FiscalYearCode, AttachmentFileName, ID, TeamID, BrandGroupIds, DeductionsEmpType, DeductionPercentage, SelectedID, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok(new { Response = response });

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new { Response = response });

            }


        }



        [HttpPost("SaveIncentivePolicyDSM")]
        public IActionResult SaveIncentivePolicyDSM([FromBody] DSMEmployeeTypeData DSMEmployeeTypeData, string FiscalYearCode, 
        string AttachmentFileName, int ID, string TeamID)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";

            if (DSMEmployeeTypeData == null)
            {
                return BadRequest("No data received.");
            }
            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            DataRow newRow = dataTable.NewRow();
            newRow["Compcode"] = Compcode;
            newRow["EntUser"] = EntUser;
            newRow["EntTerm"] = EntTerm;
            newRow["EntTermIP"] = EntTermIP;
            newRow["EntUserCode"] = EntUserCode;
            newRow["EntUserEmpName"] = EntUserEmpName;
            newRow["UserRole"] = UserRole;
            newRow["EntUserEmpID"] = EntUserEmpID;
            dataTable.Rows.Add(newRow);


            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            GeneraldataTable.Columns.Add("CCmy3", typeof(int));
            GeneraldataTable.Columns.Add("EntUser", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpID", typeof(string));
            GeneraldataTable.Columns.Add("EntTerm", typeof(string));
            GeneraldataTable.Columns.Add("EntTermIP", typeof(string));
            GeneraldataTable.Columns.Add("EntUserCode", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpName", typeof(string));

            // Add rows to the DataTable

            foreach (var EmployeeAchievement in DSMEmployeeTypeData.EmployeeAchievementList)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                row["CCmy3"] = EmployeeAchievement.CCmy3;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName;
                row["EntUserEmpID"] = EntUserEmpID;
                GeneraldataTable.Rows.Add(row);
            }
            bool Status = IncentivePolicyManagement.SaveIncentivePolicyDSM(DSMEmployeeTypeData.EmployeeList, GeneraldataTable, dataTable.Rows[0], Compcode, FiscalYearCode, AttachmentFileName, ID, TeamID, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok(new { Response = response });

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new { Response = response });

            }


        }

        [HttpPost("CopyIncentivePolicyData")]
        public IActionResult CopyIncentivePolicyData(string FiscalYearCode,
        string AttachmentFileName, string FromTeamID, string ToTeamID)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);


            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            DataRow newRow = dataTable.NewRow();
            newRow["Compcode"] = Compcode;
            newRow["EntUser"] = EntUser;
            newRow["EntTerm"] = EntTerm;
            newRow["EntTermIP"] = EntTermIP;
            newRow["EntUserCode"] = EntUserCode;
            newRow["EntUserEmpName"] = EntUserEmpName;
            newRow["UserRole"] = UserRole;
            newRow["EntUserEmpID"] = EntUserEmpID;
            dataTable.Rows.Add(newRow);



            bool Status = IncentivePolicyManagement.CopyIncentivePolicyData(dataTable.Rows[0], Compcode, FiscalYearCode, AttachmentFileName, FromTeamID, ToTeamID, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok(new { Response = response });

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new { Response = response });

            }


        }

        [HttpPost("SaveIncentivePolicyBrandGroupSPO")]
        public IActionResult SaveIncentivePolicyBrandGroupSPO([FromBody] SPOEmployeeTypeData SPOEmployeeTypeData,
            string EmployeeTypeCode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID, string BrandGroupIds, int DeductionsEmpType, decimal DeductionPercentage, int SelectedID)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";

            if (SPOEmployeeTypeData == null)
            {
                return BadRequest("No data received.");
            }
            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            DataRow newRow = dataTable.NewRow();
            newRow["Compcode"] = Compcode;
            newRow["EntUser"] = EntUser;
            newRow["EntTerm"] = EntTerm;
            newRow["EntTermIP"] = EntTermIP;
            newRow["EntUserCode"] = EntUserCode;
            newRow["EntUserEmpName"] = EntUserEmpName;
            newRow["UserRole"] = UserRole;
            newRow["EntUserEmpID"] = EntUserEmpID;
            dataTable.Rows.Add(newRow);


            DataTable SPODiscountdataTable = new DataTable();

            // Add columns to DataTable
            SPODiscountdataTable.Columns.Add("Compcode", typeof(string));
            SPODiscountdataTable.Columns.Add("EmployeeRole", typeof(string));
            SPODiscountdataTable.Columns.Add("FiscalYearCode", typeof(string));
            SPODiscountdataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            SPODiscountdataTable.Columns.Add("DID", typeof(int));
            SPODiscountdataTable.Columns.Add("MasterID", typeof(int));
            SPODiscountdataTable.Columns.Add("FiscalYearToDate", typeof(string));
            SPODiscountdataTable.Columns.Add("EmployeeTypeCode", typeof(string));
            SPODiscountdataTable.Columns.Add("DiscountFrom", typeof(decimal));
            SPODiscountdataTable.Columns.Add("DelFlag", typeof(string));
            SPODiscountdataTable.Columns.Add("DiscountTo", typeof(decimal));
            SPODiscountdataTable.Columns.Add("PerPackvalueCode", typeof(int));
            SPODiscountdataTable.Columns.Add("PriceCode", typeof(int));
            SPODiscountdataTable.Columns.Add("EntUser", typeof(string));
            SPODiscountdataTable.Columns.Add("EntUserEmpID", typeof(string));
            SPODiscountdataTable.Columns.Add("EntTerm", typeof(string));
            SPODiscountdataTable.Columns.Add("EntTermIP", typeof(string));
            SPODiscountdataTable.Columns.Add("EntUserCode", typeof(string));
            SPODiscountdataTable.Columns.Add("EntUserEmpName", typeof(string));

            // Add rows to the DataTable

            foreach (var EmployeeTypeDiscount in SPOEmployeeTypeData.EmployeeTypeDiscountList)
            {
                DataRow row = SPODiscountdataTable.NewRow();
                row["Compcode"] = EmployeeTypeDiscount.Compcode;
                row["EmployeeRole"] = EmployeeTypeDiscount.EmployeeRole;
                row["FiscalYearCode"] = EmployeeTypeDiscount.FiscalYearCode;
                row["EmployeeTypeCode"] = EmployeeTypeDiscount.EmployeeTypeCode;
                row["FiscalYearFromDate"] = EmployeeTypeDiscount.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeTypeDiscount.FiscalYearToDate;
                row["DID"] = EmployeeTypeDiscount.DID;
                row["MasterID"] = EmployeeTypeDiscount.MasterID;
                row["DiscountFrom"] = EmployeeTypeDiscount.DiscountFrom;
                row["DiscountTo"] = EmployeeTypeDiscount.DiscountTo;
                row["PerPackvalueCode"] = EmployeeTypeDiscount.PerPackvalueCode;
                row["PriceCode"] = EmployeeTypeDiscount.PriceCode;
                row["DelFlag"] = EmployeeTypeDiscount.DelFlag;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName;
                row["EntUserEmpID"] = EntUserEmpID;
                SPODiscountdataTable.Rows.Add(row);
            }


            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            GeneraldataTable.Columns.Add("CCmy3", typeof(int));
            GeneraldataTable.Columns.Add("EntUser", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpID", typeof(string));
            GeneraldataTable.Columns.Add("EntTerm", typeof(string));
            GeneraldataTable.Columns.Add("EntTermIP", typeof(string));
            GeneraldataTable.Columns.Add("EntUserCode", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpName", typeof(string));

            // Add rows to the DataTable

            foreach (var EmployeeAchievement in SPOEmployeeTypeData.EmployeeAchievementListSPO)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                row["CCmy3"] = EmployeeAchievement.CCmy3;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName;
                row["EntUserEmpID"] = EntUserEmpID;
                GeneraldataTable.Rows.Add(row);
            }


            DataTable GeneraldataTableDesignation = new DataTable();

            // Add columns to DataTable
            GeneraldataTableDesignation.Columns.Add("Compcode", typeof(string));
            GeneraldataTableDesignation.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTableDesignation.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTableDesignation.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTableDesignation.Columns.Add("DID", typeof(int));
            GeneraldataTableDesignation.Columns.Add("MasterID", typeof(int));
            GeneraldataTableDesignation.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTableDesignation.Columns.Add("EmployeeTypeCode", typeof(string));
            GeneraldataTableDesignation.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTableDesignation.Columns.Add("DelFlag", typeof(string));
            GeneraldataTableDesignation.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTableDesignation.Columns.Add("Amount", typeof(decimal));
            GeneraldataTableDesignation.Columns.Add("MinAchievement", typeof(decimal));
            GeneraldataTableDesignation.Columns.Add("dsgid", typeof(int));
            GeneraldataTableDesignation.Columns.Add("EntUser", typeof(string));
            GeneraldataTableDesignation.Columns.Add("EntUserEmpID", typeof(string));
            GeneraldataTableDesignation.Columns.Add("EntTerm", typeof(string));
            GeneraldataTableDesignation.Columns.Add("EntTermIP", typeof(string));
            GeneraldataTableDesignation.Columns.Add("EntUserCode", typeof(string));
            GeneraldataTableDesignation.Columns.Add("EntUserEmpName", typeof(string));

            // Add rows to the DataTable

            foreach (var EmployeeAchievement in SPOEmployeeTypeData.EmployeeAchievementListSPODesignation)
            {
                DataRow row = GeneraldataTableDesignation.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["EmployeeTypeCode"] = EmployeeAchievement.EmployeeTypeCode;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                row["dsgid"] = EmployeeAchievement.dsgid;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName;
                row["EntUserEmpID"] = EntUserEmpID;
                GeneraldataTableDesignation.Rows.Add(row);
            }


            bool Status = IncentivePolicyManagement.SaveIncentivePolicyBrandGroupSPO(SPOEmployeeTypeData.EmployeeTypeList, SPODiscountdataTable, GeneraldataTable, GeneraldataTableDesignation,dataTable.Rows[0], Compcode, EmployeeTypeCode, FiscalYearCode, AttachmentFileName, ID, TeamID, BrandGroupIds, DeductionsEmpType, DeductionPercentage, SelectedID, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok(new { Response = response });

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new { Response = response });

            }


        }



        [HttpPost("SaveIncentivePolicySPO")]
        public IActionResult SaveIncentivePolicySPO([FromBody] SPOEmployeeTypeData SPOEmployeeTypeData,
            string EmployeeTypeCode, string FiscalYearCode, string AttachmentFileName, int ID, string TeamID)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";

            if (SPOEmployeeTypeData == null)
            {
                return BadRequest("No data received.");
            }
            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            DataRow newRow = dataTable.NewRow();
            newRow["Compcode"] = Compcode;
            newRow["EntUser"] = EntUser;
            newRow["EntTerm"] = EntTerm;
            newRow["EntTermIP"] = EntTermIP;
            newRow["EntUserCode"] = EntUserCode;
            newRow["EntUserEmpName"] = EntUserEmpName;
            newRow["UserRole"] = UserRole;
            newRow["EntUserEmpID"] = EntUserEmpID;
            dataTable.Rows.Add(newRow);


            DataTable SPODiscountdataTable = new DataTable();

            // Add columns to DataTable
            SPODiscountdataTable.Columns.Add("Compcode", typeof(string));
            SPODiscountdataTable.Columns.Add("EmployeeRole", typeof(string));
            SPODiscountdataTable.Columns.Add("FiscalYearCode", typeof(string));
            SPODiscountdataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            SPODiscountdataTable.Columns.Add("DID", typeof(int));
            SPODiscountdataTable.Columns.Add("MasterID", typeof(int));
            SPODiscountdataTable.Columns.Add("FiscalYearToDate", typeof(string));
            SPODiscountdataTable.Columns.Add("EmployeeTypeCode", typeof(string));
            SPODiscountdataTable.Columns.Add("DiscountFrom", typeof(decimal));
            SPODiscountdataTable.Columns.Add("DelFlag", typeof(string));
            SPODiscountdataTable.Columns.Add("DiscountTo", typeof(decimal));
            SPODiscountdataTable.Columns.Add("PerPackvalueCode", typeof(int));
            SPODiscountdataTable.Columns.Add("PriceCode", typeof(int));
            SPODiscountdataTable.Columns.Add("EntUser", typeof(string));
            SPODiscountdataTable.Columns.Add("EntUserEmpID", typeof(string));
            SPODiscountdataTable.Columns.Add("EntTerm", typeof(string));
            SPODiscountdataTable.Columns.Add("EntTermIP", typeof(string));
            SPODiscountdataTable.Columns.Add("EntUserCode", typeof(string));
            SPODiscountdataTable.Columns.Add("EntUserEmpName", typeof(string));

            // Add rows to the DataTable

            foreach (var EmployeeTypeDiscount in SPOEmployeeTypeData.EmployeeTypeDiscountList)
            {
                DataRow row = SPODiscountdataTable.NewRow();
                row["Compcode"] = EmployeeTypeDiscount.Compcode;
                row["EmployeeRole"] = EmployeeTypeDiscount.EmployeeRole;
                row["FiscalYearCode"] = EmployeeTypeDiscount.FiscalYearCode;
                row["EmployeeTypeCode"] = EmployeeTypeDiscount.EmployeeTypeCode;
                row["FiscalYearFromDate"] = EmployeeTypeDiscount.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeTypeDiscount.FiscalYearToDate;
                row["DID"] = EmployeeTypeDiscount.DID;
                row["MasterID"] = EmployeeTypeDiscount.MasterID;
                row["DiscountFrom"] = EmployeeTypeDiscount.DiscountFrom;
                row["DiscountTo"] = EmployeeTypeDiscount.DiscountTo;
                row["PerPackvalueCode"] = EmployeeTypeDiscount.PerPackvalueCode;
                row["PriceCode"] = EmployeeTypeDiscount.PriceCode;
                row["DelFlag"] = EmployeeTypeDiscount.DelFlag;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName;
                row["EntUserEmpID"] = EntUserEmpID;
                SPODiscountdataTable.Rows.Add(row);
            }


            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            GeneraldataTable.Columns.Add("CCmy3", typeof(int));
            GeneraldataTable.Columns.Add("EntUser", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpID", typeof(string));
            GeneraldataTable.Columns.Add("EntTerm", typeof(string));
            GeneraldataTable.Columns.Add("EntTermIP", typeof(string));
            GeneraldataTable.Columns.Add("EntUserCode", typeof(string));
            GeneraldataTable.Columns.Add("EntUserEmpName", typeof(string));

            // Add rows to the DataTable

            foreach (var EmployeeAchievement in SPOEmployeeTypeData.EmployeeAchievementListSPO)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                row["CCmy3"] = EmployeeAchievement.CCmy3;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName;
                row["EntUserEmpID"] = EntUserEmpID;
                GeneraldataTable.Rows.Add(row);
            }
            bool Status = IncentivePolicyManagement.SaveIncentivePolicySPO(SPOEmployeeTypeData.EmployeeTypeList, SPODiscountdataTable,GeneraldataTable,dataTable.Rows[0], Compcode, EmployeeTypeCode, FiscalYearCode, AttachmentFileName, ID, TeamID, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok(new { Response = response });

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new { Response = response });

            }


        }
        [HttpPost("GetEmployeeDataSPODesignationGrid")]
        public IActionResult GetEmployeeDataSPODesignationGrid([FromBody] List<EmployeeDesignationAchievementModel> EmployeeAchievementListSPODesignation)
        {
            string Message = "";
            APIResponse response = new APIResponse();
            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeTypeCode", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("dsgid", typeof(int));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            foreach (var EmployeeAchievement in EmployeeAchievementListSPODesignation)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["EmployeeTypeCode"] = EmployeeAchievement.EmployeeTypeCode;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["dsgid"] = EmployeeAchievement.dsgid;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                GeneraldataTable.Rows.Add(row);
            }

            DataTable EmployeeAchievements = IncentivePolicyManagement.GetEmployeeDesignationData(GeneraldataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            EmployeeAchievementListSPODesignation = new List<EmployeeDesignationAchievementModel>();

            if (EmployeeAchievements.Rows.Count >= 0)
            {

                for (int i = 0; i < EmployeeAchievements.Rows.Count; i++)
                {
                    EmployeeDesignationAchievementModel ObjEmployeeAchievementListSPODesignation = new EmployeeDesignationAchievementModel();
                    ObjEmployeeAchievementListSPODesignation.Compcode = Convert.ToString(EmployeeAchievements.Rows[i]["Compcode"]);
                    ObjEmployeeAchievementListSPODesignation.EmployeeRole = Convert.ToString(EmployeeAchievements.Rows[i]["EmployeeRole"]);
                    ObjEmployeeAchievementListSPODesignation.FiscalYearCode = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearCode"]);
                    ObjEmployeeAchievementListSPODesignation.FiscalYearFromDate = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearFromDate"]);
                    ObjEmployeeAchievementListSPODesignation.FiscalYearToDate = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearToDate"]);
                    ObjEmployeeAchievementListSPODesignation.EmployeeTypeCode = Convert.ToString(EmployeeAchievements.Rows[i]["EmployeeTypeCode"]);
                    ObjEmployeeAchievementListSPODesignation.AchievementFrom = Convert.ToDecimal(EmployeeAchievements.Rows[i]["AchievementFrom"]);
                    ObjEmployeeAchievementListSPODesignation.AchievementTo = Convert.ToDecimal(EmployeeAchievements.Rows[i]["AchievementTo"]);
                    ObjEmployeeAchievementListSPODesignation.DID = Convert.ToInt32(EmployeeAchievements.Rows[i]["DID"]);
                    ObjEmployeeAchievementListSPODesignation.MasterID = Convert.ToInt32(EmployeeAchievements.Rows[i]["MasterID"]);
                    ObjEmployeeAchievementListSPODesignation.Amount = Convert.ToDecimal(EmployeeAchievements.Rows[i]["Amount"]);
                    ObjEmployeeAchievementListSPODesignation.DelFlag = Convert.ToString(EmployeeAchievements.Rows[i]["DelFlag"]);
                    ObjEmployeeAchievementListSPODesignation.dsgid = Convert.ToInt32(EmployeeAchievements.Rows[i]["dsgid"]);
                    ObjEmployeeAchievementListSPODesignation.dsgName = Convert.ToString(EmployeeAchievements.Rows[i]["dsgName"]);
                    ObjEmployeeAchievementListSPODesignation.MinAchievement = Convert.ToDecimal(EmployeeAchievements.Rows[i]["MinAchievement"]);
                    EmployeeAchievementListSPODesignation.Add(ObjEmployeeAchievementListSPODesignation);

                }
                response.IsValid = true;
                response.Message = "Successfull";
                return Ok(new SaveSPOEmployeeDesignationAchievementListDataResponse { Response = response, EmployeeAchievementListSPODesignation = EmployeeAchievementListSPODesignation });
            }
            return Ok(EmployeeAchievementListSPODesignation);
        }


        [HttpPost("GetEmployeeDataSPOGrid")]
        public IActionResult GetEmployeeDataSPOGrid([FromBody] List<EmployeeAchievementModelSPO> EmployeeAchievementListSPO)
        {
            string Message = "";
            APIResponse response = new APIResponse();
            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("CCmy3", typeof(int));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            foreach (var EmployeeAchievement in EmployeeAchievementListSPO)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["CCmy3"] = EmployeeAchievement.CCmy3;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                GeneraldataTable.Rows.Add(row);
            }

            DataTable EmployeeAchievements = IncentivePolicyManagement.GetEmployeeDataDSMGrid(GeneraldataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            EmployeeAchievementListSPO = new List<EmployeeAchievementModelSPO>();

            if (EmployeeAchievements.Rows.Count >= 0)
            {

                for (int i = 0; i < EmployeeAchievements.Rows.Count; i++)
                {
                    EmployeeAchievementModelSPO ObjEmployeeAchievementModelSPO = new EmployeeAchievementModelSPO();
                    ObjEmployeeAchievementModelSPO.Compcode = Convert.ToString(EmployeeAchievements.Rows[i]["Compcode"]);
                    ObjEmployeeAchievementModelSPO.EmployeeRole = Convert.ToString(EmployeeAchievements.Rows[i]["EmployeeRole"]);
                    ObjEmployeeAchievementModelSPO.FiscalYearCode = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearCode"]);
                    ObjEmployeeAchievementModelSPO.FiscalYearFromDate = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearFromDate"]);
                    ObjEmployeeAchievementModelSPO.FiscalYearToDate = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearToDate"]);
                    ObjEmployeeAchievementModelSPO.AchievementFrom = Convert.ToDecimal(EmployeeAchievements.Rows[i]["AchievementFrom"]);
                    ObjEmployeeAchievementModelSPO.AchievementTo = Convert.ToDecimal(EmployeeAchievements.Rows[i]["AchievementTo"]);
                    ObjEmployeeAchievementModelSPO.DID = Convert.ToInt32(EmployeeAchievements.Rows[i]["DID"]);
                    ObjEmployeeAchievementModelSPO.MasterID = Convert.ToInt32(EmployeeAchievements.Rows[i]["MasterID"]);
                    ObjEmployeeAchievementModelSPO.Amount = Convert.ToDecimal(EmployeeAchievements.Rows[i]["Amount"]);
                    ObjEmployeeAchievementModelSPO.DelFlag = Convert.ToString(EmployeeAchievements.Rows[i]["DelFlag"]);
                    ObjEmployeeAchievementModelSPO.CCmy3 = Convert.ToInt32(EmployeeAchievements.Rows[i]["CCmy3"]);
                    ObjEmployeeAchievementModelSPO.CCmy3Value = Convert.ToString(EmployeeAchievements.Rows[i]["CCmy3Value"]);
                    ObjEmployeeAchievementModelSPO.MinAchievement = Convert.ToDecimal(EmployeeAchievements.Rows[i]["MinAchievement"]);
                    EmployeeAchievementListSPO.Add(ObjEmployeeAchievementModelSPO);

                }
                response.IsValid = true;
                response.Message = "Successfull";
                return Ok(new SaveSPOEmployeeAchievementListDataResponse { Response = response, EmployeeAchievementListSPO = EmployeeAchievementListSPO });
            }
            return Ok(EmployeeAchievementListSPO);
        }



        [HttpPost("GetEmployeeDataSMGrid")]
        public IActionResult GetEmployeeDataSMGrid([FromBody] List<EmployeeAchievementModelSM> EmployeeAchievementListSM)
        {
            string Message = "";
            APIResponse response = new APIResponse();
            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("CCmy3", typeof(int));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            foreach (var EmployeeAchievement in EmployeeAchievementListSM)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["Amount"] = EmployeeAchievement.Amount;
                row["CCmy3"] = EmployeeAchievement.CCmy3;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                GeneraldataTable.Rows.Add(row);
            }

            DataTable EmployeeAchievements = IncentivePolicyManagement.GetEmployeeDataDSMGrid(GeneraldataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            EmployeeAchievementListSM = new List<EmployeeAchievementModelSM>();

            if (EmployeeAchievements.Rows.Count >= 0)
            {

                for (int i = 0; i < EmployeeAchievements.Rows.Count; i++)
                {
                    EmployeeAchievementModelSM ObjEmployeeAchievementModelSM = new EmployeeAchievementModelSM();
                    ObjEmployeeAchievementModelSM.Compcode = Convert.ToString(EmployeeAchievements.Rows[i]["Compcode"]);
                    ObjEmployeeAchievementModelSM.EmployeeRole = Convert.ToString(EmployeeAchievements.Rows[i]["EmployeeRole"]);
                    ObjEmployeeAchievementModelSM.FiscalYearCode = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearCode"]);
                    ObjEmployeeAchievementModelSM.FiscalYearFromDate = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearFromDate"]);
                    ObjEmployeeAchievementModelSM.FiscalYearToDate = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearToDate"]);
                    ObjEmployeeAchievementModelSM.AchievementFrom = Convert.ToDecimal(EmployeeAchievements.Rows[i]["AchievementFrom"]);
                    ObjEmployeeAchievementModelSM.AchievementTo = Convert.ToDecimal(EmployeeAchievements.Rows[i]["AchievementTo"]);
                    ObjEmployeeAchievementModelSM.DID = Convert.ToInt32(EmployeeAchievements.Rows[i]["DID"]);
                    ObjEmployeeAchievementModelSM.MasterID = Convert.ToInt32(EmployeeAchievements.Rows[i]["MasterID"]);
                    ObjEmployeeAchievementModelSM.Amount = Convert.ToDecimal(EmployeeAchievements.Rows[i]["Amount"]);
                    ObjEmployeeAchievementModelSM.DelFlag = Convert.ToString(EmployeeAchievements.Rows[i]["DelFlag"]);
                    ObjEmployeeAchievementModelSM.CCmy3 = Convert.ToInt32(EmployeeAchievements.Rows[i]["CCmy3"]);
                    ObjEmployeeAchievementModelSM.CCmy3Value = Convert.ToString(EmployeeAchievements.Rows[i]["CCmy3Value"]);
                    ObjEmployeeAchievementModelSM.MinAchievement = Convert.ToDecimal(EmployeeAchievements.Rows[i]["MinAchievement"]);
                    EmployeeAchievementListSM.Add(ObjEmployeeAchievementModelSM);

                }
                response.IsValid = true;
                response.Message = "Successfull";
                return Ok(new SaveSMEmployeeTypeDiscountDataResponse { Response = response, EmployeeAchievementListSM = EmployeeAchievementListSM });
            }
            return Ok(EmployeeAchievementListSM);
        }


        [HttpPost("GetEmployeeDataDSMGrid")]
        public IActionResult GetEmployeeDataDSMGrid([FromBody] List<EmployeeAchievementModel> EmployeeAchievementList)
        {
            string Message = "";
            APIResponse response = new APIResponse();
            DataTable GeneraldataTable = new DataTable();

            // Add columns to DataTable
            GeneraldataTable.Columns.Add("Compcode", typeof(string));
            GeneraldataTable.Columns.Add("EmployeeRole", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearCode", typeof(string));
            GeneraldataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            GeneraldataTable.Columns.Add("DID", typeof(int));
            GeneraldataTable.Columns.Add("MasterID", typeof(int));
            GeneraldataTable.Columns.Add("FiscalYearToDate", typeof(string));
            GeneraldataTable.Columns.Add("AchievementFrom", typeof(decimal));
            GeneraldataTable.Columns.Add("AchievementTo", typeof(decimal));
            GeneraldataTable.Columns.Add("CCmy3", typeof(int));


            GeneraldataTable.Columns.Add("Amount", typeof(decimal));
            GeneraldataTable.Columns.Add("DelFlag", typeof(string));
            GeneraldataTable.Columns.Add("MinAchievement", typeof(decimal));
            foreach (var EmployeeAchievement in EmployeeAchievementList)
            {
                DataRow row = GeneraldataTable.NewRow();
                row["Compcode"] = EmployeeAchievement.Compcode;
                row["EmployeeRole"] = EmployeeAchievement.EmployeeRole;
                row["FiscalYearCode"] = EmployeeAchievement.FiscalYearCode;
                row["FiscalYearFromDate"] = EmployeeAchievement.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeAchievement.FiscalYearToDate;
                row["DID"] = EmployeeAchievement.DID;
                row["MasterID"] = EmployeeAchievement.MasterID;
                row["AchievementFrom"] = EmployeeAchievement.AchievementFrom;
                row["AchievementTo"] = EmployeeAchievement.AchievementTo;
                row["CCmy3"] = EmployeeAchievement.CCmy3;
                row["Amount"] = EmployeeAchievement.Amount;
                row["DelFlag"] = EmployeeAchievement.DelFlag;
                row["MinAchievement"] = EmployeeAchievement.MinAchievement;
                GeneraldataTable.Rows.Add(row);
            }

            DataTable EmployeeAchievements = IncentivePolicyManagement.GetEmployeeDataDSMGrid(GeneraldataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            EmployeeAchievementList = new List<EmployeeAchievementModel>();

            if (EmployeeAchievements.Rows.Count >= 0)
            {

                for (int i = 0; i < EmployeeAchievements.Rows.Count; i++)
                {
                    EmployeeAchievementModel ObjEmployeeAchievementModel = new EmployeeAchievementModel();
                    ObjEmployeeAchievementModel.Compcode = Convert.ToString(EmployeeAchievements.Rows[i]["Compcode"]);
                    ObjEmployeeAchievementModel.EmployeeRole = Convert.ToString(EmployeeAchievements.Rows[i]["EmployeeRole"]);
                    ObjEmployeeAchievementModel.FiscalYearCode = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearCode"]);
                    ObjEmployeeAchievementModel.FiscalYearFromDate = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearFromDate"]);
                    ObjEmployeeAchievementModel.FiscalYearToDate = Convert.ToString(EmployeeAchievements.Rows[i]["FiscalYearToDate"]);
                    ObjEmployeeAchievementModel.AchievementFrom = Convert.ToDecimal(EmployeeAchievements.Rows[i]["AchievementFrom"]);
                    ObjEmployeeAchievementModel.AchievementTo = Convert.ToDecimal(EmployeeAchievements.Rows[i]["AchievementTo"]);
                    ObjEmployeeAchievementModel.DID = Convert.ToInt32(EmployeeAchievements.Rows[i]["DID"]);
                    ObjEmployeeAchievementModel.MasterID = Convert.ToInt32(EmployeeAchievements.Rows[i]["MasterID"]);
                    ObjEmployeeAchievementModel.Amount = Convert.ToDecimal(EmployeeAchievements.Rows[i]["Amount"]);
                    ObjEmployeeAchievementModel.DelFlag = Convert.ToString(EmployeeAchievements.Rows[i]["DelFlag"]);
                    ObjEmployeeAchievementModel.MinAchievement = Convert.ToDecimal(EmployeeAchievements.Rows[i]["MinAchievement"]);

                    ObjEmployeeAchievementModel.CCmy3 = Convert.ToInt32(EmployeeAchievements.Rows[i]["CCmy3"]);
                    ObjEmployeeAchievementModel.CCmy3Value = Convert.ToString(EmployeeAchievements.Rows[i]["CCmy3Value"]);


                    EmployeeAchievementList.Add(ObjEmployeeAchievementModel);

                }
                response.IsValid = true;
                response.Message = "Successfull";
                return Ok(new SaveDSMEmployeeTypeDiscountDataResponse { Response = response, EmployeeAchievementList = EmployeeAchievementList });
            }
            return Ok(EmployeeAchievementList);
        }




        [HttpPost("GetEmployeeTypeDataSPOGrid")]
        public IActionResult GetEmployeeTypeDataSPOGrid([FromBody] List<EmployeeTypeDiscountModel> EmployeeTypeDiscountList)
        {
            string Message = "";
            APIResponse response = new APIResponse();
            DataTable SPODiscountdataTable = new DataTable();

            // Add columns to DataTable
            SPODiscountdataTable.Columns.Add("Compcode", typeof(string));
            SPODiscountdataTable.Columns.Add("EmployeeRole", typeof(string));
            SPODiscountdataTable.Columns.Add("FiscalYearCode", typeof(string));
            SPODiscountdataTable.Columns.Add("FiscalYearFromDate", typeof(string));
            SPODiscountdataTable.Columns.Add("DID", typeof(int));
            SPODiscountdataTable.Columns.Add("MasterID", typeof(int));
            SPODiscountdataTable.Columns.Add("FiscalYearToDate", typeof(string));
            SPODiscountdataTable.Columns.Add("EmployeeTypeCode", typeof(string));
            SPODiscountdataTable.Columns.Add("DiscountFrom", typeof(decimal));
            SPODiscountdataTable.Columns.Add("DiscountTo", typeof(decimal));
            SPODiscountdataTable.Columns.Add("PerPackvalue", typeof(string));
            SPODiscountdataTable.Columns.Add("PerPackvalueCode", typeof(decimal));
            SPODiscountdataTable.Columns.Add("PriceValue", typeof(string));
            SPODiscountdataTable.Columns.Add("PriceCode", typeof(decimal));
            foreach (var EmployeeTypeDiscount in EmployeeTypeDiscountList)
            {
                DataRow row = SPODiscountdataTable.NewRow();
                row["Compcode"] = EmployeeTypeDiscount.Compcode;
                row["EmployeeRole"] = EmployeeTypeDiscount.EmployeeRole;
                row["FiscalYearCode"] = EmployeeTypeDiscount.FiscalYearCode;
                row["EmployeeTypeCode"] = EmployeeTypeDiscount.EmployeeTypeCode;
                row["FiscalYearFromDate"] = EmployeeTypeDiscount.FiscalYearFromDate;
                row["FiscalYearToDate"] = EmployeeTypeDiscount.FiscalYearToDate;
                row["DID"] = EmployeeTypeDiscount.DID;
                row["MasterID"] = EmployeeTypeDiscount.MasterID;
                row["DiscountFrom"] = EmployeeTypeDiscount.DiscountFrom;
                row["DiscountTo"] = EmployeeTypeDiscount.DiscountTo;
                row["PerPackvalueCode"] = EmployeeTypeDiscount.PerPackvalueCode;
                row["PriceCode"] = EmployeeTypeDiscount.PriceCode;
                SPODiscountdataTable.Rows.Add(row);
            }

            DataTable EmployeeTypeDiscounts = IncentivePolicyManagement.GetEmployeeTypeDataSPOGrid(SPODiscountdataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            EmployeeTypeDiscountList = new List<EmployeeTypeDiscountModel>();

            if (EmployeeTypeDiscounts.Rows.Count >= 0)
            {

                for (int i = 0; i < EmployeeTypeDiscounts.Rows.Count; i++)
                {
                    EmployeeTypeDiscountModel OBjEmployeeTypeDiscount = new EmployeeTypeDiscountModel();
                    OBjEmployeeTypeDiscount.Compcode = Convert.ToString(EmployeeTypeDiscounts.Rows[i]["Compcode"]);
                    OBjEmployeeTypeDiscount.EmployeeRole = Convert.ToString(EmployeeTypeDiscounts.Rows[i]["EmployeeRole"]);
                    OBjEmployeeTypeDiscount.FiscalYearCode = Convert.ToString(EmployeeTypeDiscounts.Rows[i]["FiscalYearCode"]);
                    OBjEmployeeTypeDiscount.EmployeeTypeCode = Convert.ToString(EmployeeTypeDiscounts.Rows[i]["EmployeeTypeCode"]);
                    OBjEmployeeTypeDiscount.FiscalYearFromDate = Convert.ToString(EmployeeTypeDiscounts.Rows[i]["FiscalYearFromDate"]);
                    OBjEmployeeTypeDiscount.FiscalYearToDate = Convert.ToString(EmployeeTypeDiscounts.Rows[i]["FiscalYearToDate"]);
                    OBjEmployeeTypeDiscount.DiscountFrom = Convert.ToDecimal(EmployeeTypeDiscounts.Rows[i]["DiscountFrom"]);
                    OBjEmployeeTypeDiscount.DiscountTo = Convert.ToDecimal(EmployeeTypeDiscounts.Rows[i]["DiscountTo"]);
                    OBjEmployeeTypeDiscount.DID = Convert.ToInt32(EmployeeTypeDiscounts.Rows[i]["DID"]);
                    OBjEmployeeTypeDiscount.MasterID = Convert.ToInt32(EmployeeTypeDiscounts.Rows[i]["MasterID"]);
                    OBjEmployeeTypeDiscount.PerPackvalueCode = Convert.ToInt32(EmployeeTypeDiscounts.Rows[i]["PerPackvalueCode"]);
                    OBjEmployeeTypeDiscount.PerPackvalue = Convert.ToString(EmployeeTypeDiscounts.Rows[i]["PerPackvalue"]);

                    OBjEmployeeTypeDiscount.PriceCode = Convert.ToInt32(EmployeeTypeDiscounts.Rows[i]["PriceCode"]);
                    OBjEmployeeTypeDiscount.PriceValue = Convert.ToString(EmployeeTypeDiscounts.Rows[i]["PriceValue"]);

                    EmployeeTypeDiscountList.Add(OBjEmployeeTypeDiscount);

                }
                response.IsValid = true;
                response.Message = "Successfull";
                return Ok(new SaveSPOEmployeeTypeDiscountDataResponse { Response = response, EmployeeTypeDiscountList = EmployeeTypeDiscountList });
            }
            return Ok(EmployeeTypeDiscountList);
        }
        [HttpGet("GetEmployeeTypeDataBrandGroup/{companyId}/{EmployeeTypeCode}/{FiscalYearCode}/{TeamID}/{ID}")]
        public IActionResult GetEmployeeTypeDataBrandGroup(string companyId, string EmployeeTypeCode, string FiscalYearCode, string TeamID,int ID)
        {

            DataSet EmployeeTypeData = IncentivePolicyManagement.GetEmployeeTypeDataBrandGroup(companyId, EmployeeTypeCode, FiscalYearCode, TeamID, ID,_configuration.GetConnectionString("ConnectionString").ToString());
            List<EmployeeTypeModel> EmployeeTypeList = new List<EmployeeTypeModel>();
            List<EmployeeTypeDiscountModel> EmployeeTypeDiscountList = new List<EmployeeTypeDiscountModel>();

            List<EmployeeAchievementModelSPO> EmployeeAchievementListSPO = new List<EmployeeAchievementModelSPO>();
            List<EmployeeDesignationAchievementModel> EmployeeAchievementListSPODesignation = new List<EmployeeDesignationAchievementModel>();

            if (EmployeeTypeData.Tables.Count >= 4)
            {
                DataTable EmployeeType = EmployeeTypeData.Tables[0];
                DataTable EmployeeDiscountType = EmployeeTypeData.Tables[1];
                DataTable EmployeeAchievementListSPOData = EmployeeTypeData.Tables[2];
                DataTable EmployeeAchievementListSPODesignationData = EmployeeTypeData.Tables[3];
                if (EmployeeType.Rows.Count > 0)
                {
                    for (int i = 0; i < EmployeeType.Rows.Count; i++)
                    {
                        EmployeeTypeModel ObjEmployeeTypeModel = new EmployeeTypeModel();
                        ObjEmployeeTypeModel.Compcode = Convert.ToString(EmployeeType.Rows[i]["Compcode"]);
                        ObjEmployeeTypeModel.EmployeeRole = Convert.ToString(EmployeeType.Rows[i]["EmployeeRole"]);
                        ObjEmployeeTypeModel.FiscalYearCode = Convert.ToString(EmployeeType.Rows[i]["FiscalYearCode"]);
                        ObjEmployeeTypeModel.FiscalYearFromDate = Convert.ToString(EmployeeType.Rows[i]["FiscalYearFromDate"]);
                        ObjEmployeeTypeModel.FiscalYearToDate = Convert.ToString(EmployeeType.Rows[i]["FiscalYearToDate"]);
                        ObjEmployeeTypeModel.DID = Convert.ToInt32(EmployeeType.Rows[i]["DID"]);
                        ObjEmployeeTypeModel.MasterID = Convert.ToInt32(EmployeeType.Rows[i]["MasterID"]);
                        ObjEmployeeTypeModel.EmployeeTypeCode = Convert.ToString(EmployeeType.Rows[i]["EmployeeTypeCode"]);
                        ObjEmployeeTypeModel.ECmpottv = Convert.ToDecimal(EmployeeType.Rows[i]["ECmpottv"]);
                        ObjEmployeeTypeModel.ECmpottb = Convert.ToDecimal(EmployeeType.Rows[i]["ECmpottb"]);
                        ObjEmployeeTypeModel.ECDays = Convert.ToInt32(EmployeeType.Rows[i]["ECDays"]);
                        ObjEmployeeTypeModel.TCCfirstvaluetmt = Convert.ToDecimal(EmployeeType.Rows[i]["TCCfirstvaluetmt"]);
                        ObjEmployeeTypeModel.TCCsecondtvaluetmt = Convert.ToDecimal(EmployeeType.Rows[i]["TCCsecondtvaluetmt"]);
                        ObjEmployeeTypeModel.TCCvofpprate1 = Convert.ToDecimal(EmployeeType.Rows[i]["TCCvofpprate1"]);
                        ObjEmployeeTypeModel.TCCmorethanpotmt = Convert.ToDecimal(EmployeeType.Rows[i]["TCCmorethanpotmt"]);
                        ObjEmployeeTypeModel.TCCvofpprate2 = Convert.ToDecimal(EmployeeType.Rows[i]["TCCvofpprate2"]);
                        ObjEmployeeTypeModel.TCClessthanpotmt = Convert.ToDecimal(EmployeeType.Rows[i]["TCClessthanpotmt"]);
                        ObjEmployeeTypeModel.TCCQTAmorethanp = Convert.ToDecimal(EmployeeType.Rows[i]["TCCQTAmorethanp"]);
                        ObjEmployeeTypeModel.TCCad = Convert.ToDecimal(EmployeeType.Rows[i]["TCCad"]);
                        ObjEmployeeTypeModel.CDBeforeMonth = Convert.ToInt32(EmployeeType.Rows[i]["CDBeforeMonth"]);
                        ObjEmployeeTypeModel.ExceedMonth = Convert.ToInt32(EmployeeType.Rows[i]["ExceedMonth"]);
                        ObjEmployeeTypeModel.CCRupees = Convert.ToDecimal(EmployeeType.Rows[i]["CCRupees"]);
                        ObjEmployeeTypeModel.CCMaxPer = Convert.ToDecimal(EmployeeType.Rows[i]["CCMaxPer"]);
                        ObjEmployeeTypeModel.NPPExceedsMonths = Convert.ToInt32(EmployeeType.Rows[i]["NPPExceedsMonths"]);
                        ObjEmployeeTypeModel.NPPExceedsMonths = Convert.ToInt32(EmployeeType.Rows[i]["NPPExceedsMonths"]);
                        ObjEmployeeTypeModel.ECmy = Convert.ToInt32(EmployeeType.Rows[i]["ECmy"]);
                        ObjEmployeeTypeModel.CCmy1 = Convert.ToInt32(EmployeeType.Rows[i]["CCmy1"]);
                        ObjEmployeeTypeModel.CCmy2 = Convert.ToInt32(EmployeeType.Rows[i]["CCmy2"]);
                        ObjEmployeeTypeModel.Dedbg = Convert.ToInt32(EmployeeType.Rows[i]["Dedbg"]);
                        ObjEmployeeTypeModel.TeamIDs = Convert.ToString(EmployeeType.Rows[i]["TeamIDs"]);
                        EmployeeTypeList.Add(ObjEmployeeTypeModel);

                    }
                }
                if (EmployeeDiscountType.Rows.Count > 0)
                {
                    for (int i = 0; i < EmployeeDiscountType.Rows.Count; i++)
                    {
                        EmployeeTypeDiscountModel ObjEmployeeTypeDiscountModel = new EmployeeTypeDiscountModel();
                        ObjEmployeeTypeDiscountModel.Compcode = Convert.ToString(EmployeeDiscountType.Rows[i]["Compcode"]);
                        ObjEmployeeTypeDiscountModel.EmployeeRole = Convert.ToString(EmployeeDiscountType.Rows[i]["EmployeeRole"]);
                        ObjEmployeeTypeDiscountModel.FiscalYearCode = Convert.ToString(EmployeeDiscountType.Rows[i]["FiscalYearCode"]);
                        ObjEmployeeTypeDiscountModel.FiscalYearFromDate = Convert.ToString(EmployeeDiscountType.Rows[i]["FiscalYearFromDate"]);
                        ObjEmployeeTypeDiscountModel.FiscalYearToDate = Convert.ToString(EmployeeDiscountType.Rows[i]["FiscalYearToDate"]);
                        ObjEmployeeTypeDiscountModel.DID = Convert.ToInt32(EmployeeDiscountType.Rows[i]["DID"]);
                        ObjEmployeeTypeDiscountModel.MasterID = Convert.ToInt32(EmployeeDiscountType.Rows[i]["MasterID"]);
                        ObjEmployeeTypeDiscountModel.EmployeeTypeCode = Convert.ToString(EmployeeDiscountType.Rows[i]["EmployeeTypeCode"]);
                        ObjEmployeeTypeDiscountModel.DiscountFrom = Convert.ToDecimal(EmployeeDiscountType.Rows[i]["DiscountFrom"]);
                        ObjEmployeeTypeDiscountModel.DiscountTo = Convert.ToDecimal(EmployeeDiscountType.Rows[i]["DiscountTo"]);
                        ObjEmployeeTypeDiscountModel.PerPackvalueCode = Convert.ToInt16(EmployeeDiscountType.Rows[i]["PerPackvalueCode"]);
                        ObjEmployeeTypeDiscountModel.PerPackvalue = Convert.ToString(EmployeeDiscountType.Rows[i]["PerPackvalue"]);
                        ObjEmployeeTypeDiscountModel.PriceCode = Convert.ToInt16(EmployeeDiscountType.Rows[i]["PriceCode"]);
                        ObjEmployeeTypeDiscountModel.PriceValue = Convert.ToString(EmployeeDiscountType.Rows[i]["PriceValue"]);
                        EmployeeTypeDiscountList.Add(ObjEmployeeTypeDiscountModel);

                    }
                }
                if (EmployeeAchievementListSPOData.Rows.Count > 0)
                {
                    for (int i = 0; i < EmployeeAchievementListSPOData.Rows.Count; i++)
                    {
                        EmployeeAchievementModelSPO ObjEmployeeAchievementModelSPO = new EmployeeAchievementModelSPO();
                        ObjEmployeeAchievementModelSPO.Compcode = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["Compcode"]);
                        ObjEmployeeAchievementModelSPO.EmployeeRole = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["EmployeeRole"]);
                        ObjEmployeeAchievementModelSPO.FiscalYearCode = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["FiscalYearCode"]);
                        ObjEmployeeAchievementModelSPO.FiscalYearFromDate = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["FiscalYearFromDate"]);
                        ObjEmployeeAchievementModelSPO.FiscalYearToDate = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["FiscalYearToDate"]);
                        ObjEmployeeAchievementModelSPO.AchievementFrom = Convert.ToDecimal(EmployeeAchievementListSPOData.Rows[i]["AchievementFrom"]);
                        ObjEmployeeAchievementModelSPO.AchievementTo = Convert.ToDecimal(EmployeeAchievementListSPOData.Rows[i]["AchievementTo"]);
                        ObjEmployeeAchievementModelSPO.DID = Convert.ToInt32(EmployeeAchievementListSPOData.Rows[i]["DID"]);
                        ObjEmployeeAchievementModelSPO.MasterID = Convert.ToInt32(EmployeeAchievementListSPOData.Rows[i]["MasterID"]);
                        ObjEmployeeAchievementModelSPO.Amount = Convert.ToDecimal(EmployeeAchievementListSPOData.Rows[i]["Amount"]);
                        ObjEmployeeAchievementModelSPO.DelFlag = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["DelFlag"]);
                        ObjEmployeeAchievementModelSPO.MinAchievement = Convert.ToDecimal(EmployeeAchievementListSPOData.Rows[i]["MinAchievement"]);
                        ObjEmployeeAchievementModelSPO.CCmy3 = Convert.ToInt32(EmployeeAchievementListSPOData.Rows[i]["CCmy3"]);
                        ObjEmployeeAchievementModelSPO.CCmy3Value = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["CCmy3Value"]);
                        EmployeeAchievementListSPO.Add(ObjEmployeeAchievementModelSPO);

                    }
                }
                if (EmployeeAchievementListSPODesignationData.Rows.Count > 0)
                {
                    for (int i = 0; i < EmployeeAchievementListSPODesignationData.Rows.Count; i++)
                    {
                        EmployeeDesignationAchievementModel ObjEmployeeAchievementModelSPODesignation = new EmployeeDesignationAchievementModel();
                        ObjEmployeeAchievementModelSPODesignation.Compcode = Convert.ToString(EmployeeAchievementListSPODesignationData.Rows[i]["Compcode"]);
                        ObjEmployeeAchievementModelSPODesignation.EmployeeRole = Convert.ToString(EmployeeAchievementListSPODesignationData.Rows[i]["EmployeeRole"]);
                        ObjEmployeeAchievementModelSPODesignation.FiscalYearCode = Convert.ToString(EmployeeAchievementListSPODesignationData.Rows[i]["FiscalYearCode"]);
                        ObjEmployeeAchievementModelSPODesignation.FiscalYearFromDate = Convert.ToString(EmployeeAchievementListSPODesignationData.Rows[i]["FiscalYearFromDate"]);
                        ObjEmployeeAchievementModelSPODesignation.FiscalYearToDate = Convert.ToString(EmployeeAchievementListSPODesignationData.Rows[i]["FiscalYearToDate"]);
                        ObjEmployeeAchievementModelSPODesignation.EmployeeTypeCode = Convert.ToString(EmployeeAchievementListSPODesignationData.Rows[i]["EmployeeTypeCode"]);
                        ObjEmployeeAchievementModelSPODesignation.AchievementFrom = Convert.ToDecimal(EmployeeAchievementListSPODesignationData.Rows[i]["AchievementFrom"]);
                        ObjEmployeeAchievementModelSPODesignation.AchievementTo = Convert.ToDecimal(EmployeeAchievementListSPODesignationData.Rows[i]["AchievementTo"]);
                        ObjEmployeeAchievementModelSPODesignation.DID = Convert.ToInt32(EmployeeAchievementListSPODesignationData.Rows[i]["DID"]);
                        ObjEmployeeAchievementModelSPODesignation.MasterID = Convert.ToInt32(EmployeeAchievementListSPODesignationData.Rows[i]["MasterID"]);
                        ObjEmployeeAchievementModelSPODesignation.Amount = Convert.ToDecimal(EmployeeAchievementListSPODesignationData.Rows[i]["Amount"]);
                        ObjEmployeeAchievementModelSPODesignation.DelFlag = Convert.ToString(EmployeeAchievementListSPODesignationData.Rows[i]["DelFlag"]);
                        ObjEmployeeAchievementModelSPODesignation.MinAchievement = Convert.ToDecimal(EmployeeAchievementListSPODesignationData.Rows[i]["MinAchievement"]);
                        ObjEmployeeAchievementModelSPODesignation.dsgid = Convert.ToInt32(EmployeeAchievementListSPODesignationData.Rows[i]["dsgid"]);
                        ObjEmployeeAchievementModelSPODesignation.dsgName = Convert.ToString(EmployeeAchievementListSPODesignationData.Rows[i]["dsgName"]);
                        EmployeeAchievementListSPODesignation.Add(ObjEmployeeAchievementModelSPODesignation);

                    }
                }
                if (EmployeeTypeList.Count > 0 && EmployeeTypeDiscountList.Count > 0 && EmployeeAchievementListSPO.Count > 0 && EmployeeAchievementListSPODesignation.Count > 0)
                {

                    return Ok(new { EmployeeTypeList, EmployeeTypeDiscountList, EmployeeAchievementListSPO, EmployeeAchievementListSPODesignation });
                }
                else
                {
                    return Ok(new { EmployeeTypeList, EmployeeTypeDiscountList, EmployeeAchievementListSPO, EmployeeAchievementListSPODesignation });
                }
            }
            else
            {
                return NotFound(new APIResponse { StatusCode = 100, Message = "Insufficient data tables found" });
            }



        }


        [HttpGet("GetEmployeeTypeData/{companyId}/{EmployeeTypeCode}/{FiscalYearCode}/{TeamID}")]
        public IActionResult GetEmployeeTypeData(string companyId, string EmployeeTypeCode, string FiscalYearCode, string TeamID)
        {

            DataSet EmployeeTypeData = IncentivePolicyManagement.GetEmployeeTypeData(companyId, EmployeeTypeCode, FiscalYearCode, TeamID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<EmployeeTypeModel> EmployeeTypeList = new List<EmployeeTypeModel>();
            List<EmployeeTypeDiscountModel> EmployeeTypeDiscountList = new List<EmployeeTypeDiscountModel>();
            
            List<EmployeeAchievementModelSPO> EmployeeAchievementListSPO = new List<EmployeeAchievementModelSPO>();

            if (EmployeeTypeData.Tables.Count >= 3)
            {
                DataTable EmployeeType = EmployeeTypeData.Tables[0];
                DataTable EmployeeDiscountType = EmployeeTypeData.Tables[1];
                DataTable EmployeeAchievementListSPOData = EmployeeTypeData.Tables[2];
                if (EmployeeType.Rows.Count > 0)
                {
                    for (int i = 0; i < EmployeeType.Rows.Count; i++)
                    {
                        EmployeeTypeModel ObjEmployeeTypeModel = new EmployeeTypeModel();
                        ObjEmployeeTypeModel.Compcode = Convert.ToString(EmployeeType.Rows[i]["Compcode"]);
                        ObjEmployeeTypeModel.EmployeeRole = Convert.ToString(EmployeeType.Rows[i]["EmployeeRole"]);
                        ObjEmployeeTypeModel.FiscalYearCode = Convert.ToString(EmployeeType.Rows[i]["FiscalYearCode"]);
                        ObjEmployeeTypeModel.FiscalYearFromDate = Convert.ToString(EmployeeType.Rows[i]["FiscalYearFromDate"]);
                        ObjEmployeeTypeModel.FiscalYearToDate = Convert.ToString(EmployeeType.Rows[i]["FiscalYearToDate"]);
                        ObjEmployeeTypeModel.DID = Convert.ToInt32(EmployeeType.Rows[i]["DID"]);
                        ObjEmployeeTypeModel.MasterID = Convert.ToInt32(EmployeeType.Rows[i]["MasterID"]);
                        ObjEmployeeTypeModel.EmployeeTypeCode = Convert.ToString(EmployeeType.Rows[i]["EmployeeTypeCode"]);
                        ObjEmployeeTypeModel.ECmpottv = Convert.ToDecimal(EmployeeType.Rows[i]["ECmpottv"]);
                        ObjEmployeeTypeModel.ECmpottb = Convert.ToDecimal(EmployeeType.Rows[i]["ECmpottb"]);
                        ObjEmployeeTypeModel.ECDays = Convert.ToInt32(EmployeeType.Rows[i]["ECDays"]);
                        ObjEmployeeTypeModel.TCCfirstvaluetmt = Convert.ToDecimal(EmployeeType.Rows[i]["TCCfirstvaluetmt"]);
                        ObjEmployeeTypeModel.TCCsecondtvaluetmt = Convert.ToDecimal(EmployeeType.Rows[i]["TCCsecondtvaluetmt"]);
                        ObjEmployeeTypeModel.TCCvofpprate1 = Convert.ToDecimal(EmployeeType.Rows[i]["TCCvofpprate1"]);
                        ObjEmployeeTypeModel.TCCmorethanpotmt = Convert.ToDecimal(EmployeeType.Rows[i]["TCCmorethanpotmt"]);
                        ObjEmployeeTypeModel.TCCvofpprate2 = Convert.ToDecimal(EmployeeType.Rows[i]["TCCvofpprate2"]);
                        ObjEmployeeTypeModel.TCClessthanpotmt = Convert.ToDecimal(EmployeeType.Rows[i]["TCClessthanpotmt"]);
                        ObjEmployeeTypeModel.TCCQTAmorethanp = Convert.ToDecimal(EmployeeType.Rows[i]["TCCQTAmorethanp"]);
                        ObjEmployeeTypeModel.TCCad = Convert.ToDecimal(EmployeeType.Rows[i]["TCCad"]);
                        ObjEmployeeTypeModel.CDBeforeMonth = Convert.ToInt32(EmployeeType.Rows[i]["CDBeforeMonth"]);
                        ObjEmployeeTypeModel.ExceedMonth = Convert.ToInt32(EmployeeType.Rows[i]["ExceedMonth"]);
                        ObjEmployeeTypeModel.CCRupees = Convert.ToDecimal(EmployeeType.Rows[i]["CCRupees"]);
                        ObjEmployeeTypeModel.CCMaxPer = Convert.ToDecimal(EmployeeType.Rows[i]["CCMaxPer"]);
                        ObjEmployeeTypeModel.NPPExceedsMonths = Convert.ToInt32(EmployeeType.Rows[i]["NPPExceedsMonths"]);
                        ObjEmployeeTypeModel.NPPExceedsMonths = Convert.ToInt32(EmployeeType.Rows[i]["NPPExceedsMonths"]);
                        ObjEmployeeTypeModel.ECmy = Convert.ToInt32(EmployeeType.Rows[i]["ECmy"]);
                        ObjEmployeeTypeModel.CCmy1 = Convert.ToInt32(EmployeeType.Rows[i]["CCmy1"]);
                        ObjEmployeeTypeModel.CCmy2 = Convert.ToInt32(EmployeeType.Rows[i]["CCmy2"]);
                        ObjEmployeeTypeModel.Dedbg = Convert.ToInt32(EmployeeType.Rows[i]["Dedbg"]);
                        ObjEmployeeTypeModel.TeamIDs = Convert.ToString(EmployeeType.Rows[i]["TeamIDs"]);
                        EmployeeTypeList.Add(ObjEmployeeTypeModel);

                    }
                }
                if (EmployeeDiscountType.Rows.Count > 0)
                {
                    for (int i = 0; i < EmployeeDiscountType.Rows.Count; i++)
                    {
                        EmployeeTypeDiscountModel ObjEmployeeTypeDiscountModel = new EmployeeTypeDiscountModel();
                        ObjEmployeeTypeDiscountModel.Compcode = Convert.ToString(EmployeeDiscountType.Rows[i]["Compcode"]);
                        ObjEmployeeTypeDiscountModel.EmployeeRole = Convert.ToString(EmployeeDiscountType.Rows[i]["EmployeeRole"]);
                        ObjEmployeeTypeDiscountModel.FiscalYearCode = Convert.ToString(EmployeeDiscountType.Rows[i]["FiscalYearCode"]);
                        ObjEmployeeTypeDiscountModel.FiscalYearFromDate = Convert.ToString(EmployeeDiscountType.Rows[i]["FiscalYearFromDate"]);
                        ObjEmployeeTypeDiscountModel.FiscalYearToDate = Convert.ToString(EmployeeDiscountType.Rows[i]["FiscalYearToDate"]);
                        ObjEmployeeTypeDiscountModel.DID = Convert.ToInt32(EmployeeDiscountType.Rows[i]["DID"]);
                        ObjEmployeeTypeDiscountModel.MasterID = Convert.ToInt32(EmployeeDiscountType.Rows[i]["MasterID"]);
                        ObjEmployeeTypeDiscountModel.EmployeeTypeCode = Convert.ToString(EmployeeDiscountType.Rows[i]["EmployeeTypeCode"]);
                        ObjEmployeeTypeDiscountModel.DiscountFrom = Convert.ToDecimal(EmployeeDiscountType.Rows[i]["DiscountFrom"]);
                        ObjEmployeeTypeDiscountModel.DiscountTo = Convert.ToDecimal(EmployeeDiscountType.Rows[i]["DiscountTo"]);
                        ObjEmployeeTypeDiscountModel.PerPackvalueCode = Convert.ToInt16(EmployeeDiscountType.Rows[i]["PerPackvalueCode"]);
                        ObjEmployeeTypeDiscountModel.PerPackvalue = Convert.ToString(EmployeeDiscountType.Rows[i]["PerPackvalue"]);
                        ObjEmployeeTypeDiscountModel.PriceCode = Convert.ToInt16(EmployeeDiscountType.Rows[i]["PriceCode"]);
                        ObjEmployeeTypeDiscountModel.PriceValue = Convert.ToString(EmployeeDiscountType.Rows[i]["PriceValue"]);
                        EmployeeTypeDiscountList.Add(ObjEmployeeTypeDiscountModel);

                    }
                }
                if (EmployeeAchievementListSPOData.Rows.Count > 0)
                {
                    for (int i = 0; i < EmployeeAchievementListSPOData.Rows.Count; i++)
                    {
                        EmployeeAchievementModelSPO ObjEmployeeAchievementModelSPO = new EmployeeAchievementModelSPO();
                        ObjEmployeeAchievementModelSPO.Compcode = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["Compcode"]);
                        ObjEmployeeAchievementModelSPO.EmployeeRole = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["EmployeeRole"]);
                        ObjEmployeeAchievementModelSPO.FiscalYearCode = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["FiscalYearCode"]);
                        ObjEmployeeAchievementModelSPO.FiscalYearFromDate = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["FiscalYearFromDate"]);
                        ObjEmployeeAchievementModelSPO.FiscalYearToDate = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["FiscalYearToDate"]);
                        ObjEmployeeAchievementModelSPO.AchievementFrom = Convert.ToDecimal(EmployeeAchievementListSPOData.Rows[i]["AchievementFrom"]);
                        ObjEmployeeAchievementModelSPO.AchievementTo = Convert.ToDecimal(EmployeeAchievementListSPOData.Rows[i]["AchievementTo"]);
                        ObjEmployeeAchievementModelSPO.DID = Convert.ToInt32(EmployeeAchievementListSPOData.Rows[i]["DID"]);
                        ObjEmployeeAchievementModelSPO.MasterID = Convert.ToInt32(EmployeeAchievementListSPOData.Rows[i]["MasterID"]);
                        ObjEmployeeAchievementModelSPO.Amount = Convert.ToDecimal(EmployeeAchievementListSPOData.Rows[i]["Amount"]);
                        ObjEmployeeAchievementModelSPO.DelFlag = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["DelFlag"]);
                        ObjEmployeeAchievementModelSPO.MinAchievement = Convert.ToDecimal(EmployeeAchievementListSPOData.Rows[i]["MinAchievement"]);
                        ObjEmployeeAchievementModelSPO.CCmy3 = Convert.ToInt32(EmployeeAchievementListSPOData.Rows[i]["CCmy3"]);
                        ObjEmployeeAchievementModelSPO.CCmy3Value = Convert.ToString(EmployeeAchievementListSPOData.Rows[i]["CCmy3Value"]);
                        EmployeeAchievementListSPO.Add(ObjEmployeeAchievementModelSPO);

                    }
                }
                if (EmployeeTypeList.Count > 0 && EmployeeTypeDiscountList.Count > 0 && EmployeeAchievementListSPO.Count > 0)
                {

                    return Ok(new { EmployeeTypeList, EmployeeTypeDiscountList, EmployeeAchievementListSPO });
                }
                else
                {
                    return Ok(new { EmployeeTypeList, EmployeeTypeDiscountList, EmployeeAchievementListSPO });
                }
            }
            else
            {
                return NotFound(new APIResponse { StatusCode = 100, Message = "Insufficient data tables found" });
            }



        }

    }
}