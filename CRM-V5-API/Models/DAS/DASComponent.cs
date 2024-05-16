using CRM_V5_API.Models.MedicalStore;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Drawing;
using System.Collections.Generic;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Product;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Microsoft.IdentityModel.Tokens;
using System.Numerics;
using System.Web.Http;
using Pipelines.Sockets.Unofficial.Arenas;
using System;
using System.Drawing.Imaging;
using static System.Net.Mime.MediaTypeNames;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.VendorQuotations;

namespace CRM_V5_API.Models.DAS
{
    public class DASComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;

        public DASComponent(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public DAS_DD_DAS CreateDAS(DAS_DD_DAS request, string role)
        {
            string storedProcedureName = "DD_SP_InsertDASProject";
            int dasId = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(storedProcedureName, con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TerritoryId", request.TerritoryId);
                cmd.Parameters.AddWithValue("@SPO_Name", request.SPO_Name);

                cmd.Parameters.AddWithValue("@DoctorName", request.CustomerDetail.Name);
                cmd.Parameters.AddWithValue("@DoctorCode", request.CustomerDetail.DoctorCode);
                cmd.Parameters.AddWithValue("@DoctorSpeciality", request.CustomerDetail.Speciality);
                cmd.Parameters.AddWithValue("@DoctorCity", request.CustomerDetail.City);
                cmd.Parameters.AddWithValue("@PendingCount", request.CustomerDetail.PendingRequestCount);
                cmd.Parameters.AddWithValue("@ApprovedCount", request.CustomerDetail.ApprovedRequestCount);

                cmd.Parameters.AddWithValue("@AcademicSpeciality", request.AcademicSpeciality);
                cmd.Parameters.AddWithValue("@PlannedExecutionDate", request.PlannedExecutionDate);
                cmd.Parameters.AddWithValue("@Honorarium", request.Honorarium);
                cmd.Parameters.AddWithValue("@NoofMonths", request.NoofMonths);
                cmd.Parameters.AddWithValue("@MonthlyInstallments", request.MonthlyInstallments);
                cmd.Parameters.AddWithValue("@TeamId", request.TeamId);

                if (request.Beneficiary == enBeneficiary.VendorHeadOffice)
                {

                    cmd.Parameters.AddWithValue("@Bankname", DBNull.Value);
                    cmd.Parameters.AddWithValue("@IBAN", DBNull.Value);
                    cmd.Parameters.AddWithValue("@TitleofAccount", DBNull.Value);
                }
                else
                {

                    if (request.PaymentMode == (int)enPaymentMode.Online)
                    {
                        cmd.Parameters.AddWithValue("@Bankname", request.Bankname);
                        cmd.Parameters.AddWithValue("@IBAN", request.IBAN);
                        cmd.Parameters.AddWithValue("@TitleofAccount", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@TitleofAccount", request.TitleofAccount);
                        cmd.Parameters.AddWithValue("@Bankname", DBNull.Value);
                        cmd.Parameters.AddWithValue("@IBAN", DBNull.Value);
                    }
                }

                cmd.Parameters.AddWithValue("@Beneficiary", request.Beneficiary);
                cmd.Parameters.AddWithValue("@PaymentMode", request.PaymentMode);

                cmd.Parameters.AddWithValue("@CreatedBy", role);

                cmd.Parameters.AddWithValue("@ProjectStatusId", (int)enProjectStatus.PendingAtDSM);
                cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                cmd.Parameters.AddWithValue("@ProjectId", request.ProjectId);

                SqlParameter dasIdParam = new SqlParameter("@DASID", SqlDbType.Int);
                dasIdParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(dasIdParam);

                cmd.ExecuteNonQuery();

                if (dasIdParam.Value != DBNull.Value)
                {
                    dasId = Convert.ToInt32(dasIdParam.Value);
                }

                if (request.Quotations.Count > 0)
                    SaveQuotations(request.Quotations, dasId);
                request.DasId = dasId;
                return request;
            }
        }

        public GET_DAS_DD_DAS GetDAS(int dasId)
        {
            GET_DAS_DD_DAS das = new GET_DAS_DD_DAS();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_GETDAS";

                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DASId", dasId);
                con.Open();
                cmd.ExecuteScalar();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    das.DasId = (int)reader["DASId"];
                    das.ProjectStatusId = (enProjectStatus)reader["ProjectStatusId"];
                    das.TerritoryId = reader["TerritoryId"].ToString()!;
                    das.TeamId = reader["TeamId"].ToString()!;
                    das.TeamName = reader["Name"].ToString()!;
                    das.SPO_Name = reader["SPO_Name"].ToString()!;
                    das.CustomerDetail = new CustomerDetail
                    {
                        CustomerName = reader["CustomerName"].ToString()!,
                        CustomerCode = reader["CustomerCode"].ToString()!,
                        Speciality = reader["CustomerSpeciality"].ToString()!,
                        City = reader["CustomerCity"].ToString()!
                    };
                    das.Honorarium = (decimal)reader["Honorarium"];
                    das.AcademicSpeciality = reader["AcademicSpeciality"].ToString()!;
                    das.Beneficiary = reader["Beneficiary"].ToString()!;
                    das.PaymentMode = reader["PaymentMode"].ToString();
                    das.CreatedOn = (DateTime)reader["CreatedOn"];
                }
                reader.Close();
            }

            return das;
        }

        public List<GET_DAS_DD_DAS_Get_Pending> GeDASbyStatus(int teamId, enDASStatus status)
        {
            List<GET_DAS_DD_DAS_Get_Pending> dasList = new List<GET_DAS_DD_DAS_Get_Pending>();
            VendorQuotationComponent vendorQuotation = new VendorQuotationComponent(_configuration);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _query = @"SELECT d.DASId, d.CreatedOn, t.TerritoryName, d.SPO_Name, d.CustomerName,d.CustomerSpeciality,d.CustomerCity ,d.AcademicSpeciality,d.Honorarium,
                                d.Beneficiary,d.PaymentMode, d.Bankname,d.IBAN,d.PlannedExecutionDate,d.TitleofAccount ,team.Name FROM DAS_DD_DASProject AS d
                                LEFT JOIN DAS_DD_Project pro ON  d.ProjectId = pro.ProjectId
                                LEFT JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId 
                                LEFT JOIN SS_Team as team ON pro.TeamId = team.TeamId WHERE d.ProjectStatusId =3";

                if (status == enDASStatus.Pending)
                {
                    _query = @"SELECT d.DASId,pro.RequestCreatedOn, d.TitleofAccount,team.Name, t.TerritoryName, pro.SPO_Name, pro.CustomerName,pro.CustomerSpeciality,pro.CustomerCity, 
                                d.AcademicSpeciality,d.Honorarium , d.Beneficiary, d.PaymentMode, d.Bankname, d.IBAN,d.TitleofAccount,d.PlannedExecutionDate,
                                v.Vendorname,v.Amount,v.IsRecommended,v.FilePath FROM DAS_DD_DASProject AS d
                                INNER JOIN DAS_DD_Project pro ON  d.ProjectId = pro.ProjectId
                                INNER JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId
                                INNER JOIN SS_Team as team ON pro.TeamId = team.TeamId
                                INNER JOIN DAS_DD_DASVendorQuotation v on d.DASId = v.DASId
                                WHERE team.TeamId = 14 AND d.ProjectStatusId = 1 ";
                    _query = string.Format(_query, (int)enProjectStatus.PendingAtSM);
                }
                else if (status == enDASStatus.Rejected)
                {
                    _query = @"SELECT d.DASId,d.TitleofAccount,team.Name, * FROM DAS_DD_DASProject AS d                   
                             LEFT JOIN DAS_DD_Project pro ON  d.ProjectId = pro.ProjectId
                             LEFT JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId
                             LEFT JOIN SS_Team as team ON pro.TeamId = team.TeamId
                    WHERE team.TeamId = @TeamId AND d.ProjectStatusId IN ({0}, {1}, {2}, {3}, {4}, {5})";
                    _query = string.Format(_query, (int)enProjectStatus.RejectBySM, (int)enProjectStatus.RejectByDSM, (int)enProjectStatus.RejectByPM,
                        (int)enProjectStatus.RejectByBUH, (int)enProjectStatus.RejectByTH, (int)enProjectStatus.RejectByTD);
                }

                using (SqlCommand cmd = new SqlCommand(_query, con))
                {
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_DAS_Get_Pending das = new GET_DAS_DD_DAS_Get_Pending();
                            das.DasId = (int)reader["DASId"];

                            object requestCreatedOnValue = reader["RequestCreatedOn"];
                            das.CreatedOn = (requestCreatedOnValue != DBNull.Value) ? (DateTime)requestCreatedOnValue : DateTime.MinValue;

                            // Handle other properties similarly
                            das.TeamId = reader["Name"].ToString()!;

                            das.TerritoryId = reader["TerritoryName"].ToString()!;
                            das.SPO_Name = reader["SPO_Name"].ToString()!;
                            das.CustomerDetail = new CustomerDetail
                            {
                                CustomerName = reader["CustomerName"].ToString()!,
                                Speciality = reader["CustomerSpeciality"].ToString()!,
                                City = reader["CustomerCity"].ToString()!
                            };

                            das.AcademicSpeciality = reader["AcademicSpeciality"].ToString()!;
                            das.Honorarium = (decimal)reader["Honorarium"];
                            das.Beneficiary = reader["Beneficiary"].ToString()!;

                            int paymentModeValue;
                            if (int.TryParse(reader["PaymentMode"].ToString(), out paymentModeValue))
                            {
                                switch (paymentModeValue)
                                {
                                    case 0:
                                        das.PaymentMode = enPaymentMode.Online.ToString();
                                        break;
                                    case 1:
                                        das.PaymentMode = enPaymentMode.Cheque.ToString();
                                        break;
                                    default:
                                        das.PaymentMode = "";
                                        break;
                                }
                            }
                            das.BankName = reader["Bankname"].ToString()!;
                            das.IBAN = reader["IBAN"].ToString()!;
                            das.TitleAccount = reader["TitleofAccount"].ToString()!;
                            das.StartTrackingFrom = (reader["PlannedExecutionDate"] != DBNull.Value) ? Convert.ToDateTime(reader["PlannedExecutionDate"]) : DateTime.MinValue;
                            dasList.Add(das);

                        }
                        foreach (var item in dasList)
                        {
                            var quotation = vendorQuotation.GetVendorQuotationsByDasId(item.DasId);
                            if (quotation.Count > 0)
                            {
                                item.Quotations = quotation.Select(x => new Quotation
                                {
                                    Vendorname = x.VenderName,
                                    Amount = x.QuotationRPs,
                                    File = x.Attacthments,
                                    IsRecommended = x.IsRecommended
                                }).ToList();
                            }
                        }
                    }
                }
            }
            return dasList;
        }

        public List<GET_DAS_DD_DAS> GeDASInMyTerritories(int teamId)
        {
            List<GET_DAS_DD_DAS> dasList = new List<GET_DAS_DD_DAS>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _query = "DD_SP_GetDASPendingInMyTerritories";

                using (SqlCommand cmd = new SqlCommand(_query, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_DAS das = new GET_DAS_DD_DAS();
                            das.DasId = (int)reader["DASId"];
                            object requestCreatedOnValue = reader["RequestCreatedOn"];
                            das.CreatedOn = requestCreatedOnValue == DBNull.Value ? DateTime.MinValue : (DateTime)requestCreatedOnValue;
                            //das.ProjectStatusId = (enProjectStatus)reader["ProjectStatusId"];
                            das.TeamId = reader["TeamName"].ToString()!;

                            das.TerritoryId = reader["TerritoryName"].ToString()!;
                            das.SPO_Name = reader["SPO_Name"].ToString()!;
                            das.CustomerDetail = new CustomerDetail
                            {
                                CustomerName = reader["CustomerName"].ToString()!,
                                Speciality = reader["CustomerSpeciality"].ToString()!,
                                City = reader["CustomerCity"].ToString()!
                            };

                            das.AcademicSpeciality = reader["AcademicSpeciality"].ToString()!;
                            das.Honorarium = (decimal)reader["Honorarium"];
                            das.Beneficiary = reader["Beneficiary"].ToString()!;
                            int paymentModeValue = (int)reader["PaymentMode"];
                            switch (paymentModeValue)
                            {
                                case 0:
                                    das.PaymentMode = enPaymentMode.Online.ToString();
                                    break;
                                case 1:
                                    das.PaymentMode = enPaymentMode.Cheque.ToString();
                                    break;
                                default:
                                    das.PaymentMode = "";
                                    break;
                            }
                            das.BankName = reader["Bankname"].ToString()!;
                            das.IBAN = reader["IBAN"].ToString()!;
                            das.TitleAccount = reader["TitleofAccount"].ToString()!;
                            das.Vendorname = reader["Vendorname"].ToString()!;
                            das.Amount = (decimal)reader["Amount"];

                            object isRecommendedValue = reader["IsRecommended"];
                            das.IsRecommended = (isRecommendedValue != DBNull.Value) ? (bool)isRecommendedValue : false;

                            dasList.Add(das);
                        }
                    }
                }
            }
            return dasList;
        }

        public GET_DAS_DD_DAS ApproveRejectDAS(string role, int dasId, bool isApproved)
        {
            GET_DAS_DD_DAS das = new GET_DAS_DD_DAS();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_UPDATEDASSTATUS";
                int ProjectStatusId = 0;

                if (isApproved)
                    ProjectStatusId = ApproveDASStatusByRole(role);
                else
                    ProjectStatusId = RejectDASStatusByRole(role);

                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DASId", dasId);
                    cmd.Parameters.AddWithValue("@ProjectStatusId", ProjectStatusId);
                    con.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            das.DasId = (int)reader["DASId"];
                            das.ProjectStatusId = (enProjectStatus)reader["ProjectStatusId"];
                            das.TerritoryId = reader["TerritoryId"].ToString()!;
                            das.TeamId = reader["TeamId"].ToString()!;
                            das.TeamName = reader["Name"].ToString()!;
                            das.SPO_Name = reader["SPO_Name"].ToString()!;
                            das.CustomerDetail = new CustomerDetail
                            {
                                CustomerName = reader["CustomerName"].ToString()!,
                                CustomerCode = reader["CustomerCode"].ToString()!,
                                Speciality = reader["CustomerSpeciality"].ToString()!,
                                City = reader["CustomerCity"].ToString()!
                            };
                            das.Honorarium = (decimal)reader["Honorarium"];
                            das.AcademicSpeciality = reader["AcademicSpeciality"].ToString()!;
                            das.Beneficiary = reader["Beneficiary"].ToString()!;
                            das.PaymentMode = reader["PaymentMode"].ToString();
                            das.CreatedOn = (DateTime)reader["CreatedOn"];
                        }
                    }
                }
            }
            return das;
        }

        public void SaveQuotations(List<Quotation> quotations, int id)
        {
            foreach (Quotation quotation in quotations)
            {
                var file = SaveImageWeb(quotation.File);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DD_SP_InsertQuotation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Vendorname", quotation.Vendorname);
                        cmd.Parameters.AddWithValue("@Amount", quotation.Amount);
                        cmd.Parameters.AddWithValue("@IsRecommended", quotation.IsRecommended);
                        cmd.Parameters.AddWithValue("@FilePath", file);
                        cmd.Parameters.AddWithValue("@DASId", id);

                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
        }

        public string SaveImage(string base64ImageData)
        {
            if (base64ImageData == null)
                return string.Empty;

            byte[] imageData = Convert.FromBase64String(base64ImageData.Split(",")[1]);

            string fileName = $"{Guid.NewGuid()}.jpeg";
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileName);

            File.WriteAllBytes(filePath, imageData);
            return filePath;
        }

        public string SaveImageWeb(string base64ImageData)
        {
            if (base64ImageData == null)
                return string.Empty;

            string mimeType = GetImageFormat(base64ImageData);
            byte[] imageData = Convert.FromBase64String(base64ImageData.Split(",")[1]);

            string fileName = $"{Guid.NewGuid()}.{mimeType}";
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileName);

            File.WriteAllBytes(filePath, imageData);
            return filePath;
        }

        static string GetImageFormat(string image)
        {
            Regex regex = new Regex(@"^data:image/([a-z]+);base64,");
            Match match = regex.Match(image);
            if (match.Success)
            {
                return match.Groups[1].Value;
            }
            else
            {
                return null;
            }
        }

        public static string ImageToBase64(string imagePath)
        {
            if (File.Exists(imagePath))
            {
                byte[] imageBytes = File.ReadAllBytes(imagePath);
                string fileName = imagePath.Split("\\")[8];
                fileName = fileName.Split(".")[1];

                string extention = $"data:image/{fileName};base64,";
                string base64String = Convert.ToBase64String(imageBytes);

                return extention + base64String;
            }
            else
            {
                return "";
            }

        }


        public int ApproveDASStatusByRole(string role)
        {
            role = role.ToLower();
            if (role == "sm")
                return (int)enProjectStatus.PendingAtDSM;
            else if (role == "dsm")
                return (int)enProjectStatus.PendingAtPM;
            else if (role == "pm")
                return (int)enProjectStatus.PendingAtBUH;
            else if (role == "buh")
                return (int)enProjectStatus.PendingAtTH;
            else if (role == "th")
                return (int)enProjectStatus.PendingAtTD;
            else if (role == "td")
                return (int)enProjectStatus.Approved;
            else
                return 0;
        }

        public int RejectDASStatusByRole(string role)
        {
            role = role.ToLower();
            if (role == "sm")
                return (int)enProjectStatus.RejectBySM;
            else if (role == "dsm")
                return (int)enProjectStatus.RejectByDSM;
            else if (role == "pm")
                return (int)enProjectStatus.RejectByPM;
            else if (role == "buh")
                return (int)enProjectStatus.RejectByBUH;
            else if (role == "th")
                return (int)enProjectStatus.RejectByTH;
            else if (role == "td")
                return (int)enProjectStatus.RejectByTD;
            else
                return 0;
        }

        public int PendingDASStatusByRole(string role)
        {
            role = role.ToLower();
            if (role == "sm")
                return (int)enProjectStatus.PendingAtSM;
            else if (role == "dsm")
                return (int)enProjectStatus.PendingAtDSM;
            else if (role == "pm")
                return (int)enProjectStatus.PendingAtPM;
            else if (role == "buh")
                return (int)enProjectStatus.PendingAtBUH;
            else if (role == "th")
                return (int)enProjectStatus.PendingAtTH;
            else if (role == "td")
                return (int)enProjectStatus.PendingAtTD;
            else
                return 0;
        }

        public List<GET_DAS_DD_FilterDAS> GetFilterationDAS(int filterstatus, string CreaterRole)
        {
            List<GET_DAS_DD_FilterDAS> dasList = new List<GET_DAS_DD_FilterDAS>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "Get_DAS_SP_ForWEB";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@enDasFilter", filterstatus);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_FilterDAS das = new GET_DAS_DD_FilterDAS();
                            das.DASID = (int)reader["DasId"];
                            das.ProjectId = (int)reader["ProjectId"];
                            das.CreatedOn = reader.IsDBNull(reader.GetOrdinal("CreatedOn")) ? DateTime.Parse("01/01/1999") : (DateTime)reader["CreatedOn"];
                            //das.TeamShare = reader.IsDBNull(reader.GetOrdinal("TeamShare")) ? "" : reader["TeamShare"].ToString()!;
                            das.ApprovalStatus = (enProjectStatus)reader["ApprovalStatus"];
                            das.CreatedRole = reader["CreatedRole"].ToString()!;
                            das.CreatedBy = reader["CreatedBy"].ToString()!;
                            das.CreaterEmployeeStatus = reader["CreaterEmployeeStatus"].ToString()!;
                            das.TerritoryName = reader["Territory"].ToString()!;
                            das.Team = reader["Team"].ToString()!;
                            das.Doctor = reader["Doctor"].ToString()!;
                            das.City = reader["City"].ToString()!;
                            das.AcademicService = reader["AcademicService"].ToString()!;
                            das.NoOfInstallement = (int)reader["NoOfInstallement"];
                            das.MonthlyInstallments = (decimal)reader["MonthlyInstallments"];
                            das.DASDuration = (int)reader["DASDuration"];
                            das.Honorarium = (decimal)reader["Honorarium"];
                            das.LastApprovedBy = reader["LastApprovedBy"].ToString()!;
                            das.LastApprovedOn = reader.IsDBNull(reader.GetOrdinal("LastApprovedOn")) ? DateTime.Parse("01/01/1999") : (DateTime)reader["LastApprovedOn"];
                            das.products = new List<Products>();
                            das.ProductSales = new List<ProductSales>();
                            string productId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? "" : reader.GetString(reader.GetOrdinal("ProductId"));
                            Products product = das.products.FirstOrDefault(p => p.ProductId == productId);
                            if (product == null)
                            {
                                product = new Products
                                {
                                    ProductId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? "" : reader.GetString(reader.GetOrdinal("ProductId")),
                                    Product = reader.IsDBNull(reader.GetOrdinal("Product")) ? "" : reader.GetString(reader.GetOrdinal("Product")),
                                };
                                das.products.Add(product);
                                das.ProductSales.AddRange(GetUnitsAndRate(product.ProductId));
                            }
                            das.AvgSalesperMonthMonths = decimal.Round(das.ProductSales.Sum(i => i.Rate) / 6);
                            das.AvgSales6Months = das.AvgSalesperMonthMonths * 6;
                            if ((int)das.ApprovalStatus == PendingDASStatusByRole(CreaterRole))
                            {
                                if (!dasList.Any(i => i.DASID == das.DASID))
                                {
                                    dasList.Add(das);
                                }
                                else if (dasList.Any(i => i.DASID == das.DASID && !i.products.Any(i => i.ProductId == productId)))
                                {
                                    dasList.Find(i => i.DASID == das.DASID && !i.products.Any(i => i.ProductId == productId))?.products.AddRange(das.products);
                                }
                            }
                        }
                    }
                    reader.Close();
                }
            }

            return dasList;
        }

        public List<GET_DAS_DD_FilterDAS> DasApprovedOrReject(List<ApprovedOrRejectForWeb> approvedOrRejectForWeb)
        {
            List<GET_DAS_DD_FilterDAS> dasList = new List<GET_DAS_DD_FilterDAS>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                int ProjectStatusId;
                string _sp = "ApprovedOrReject_DAS_SP_ForWEB";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (var item in approvedOrRejectForWeb)
                {
                    cmd.Parameters.AddWithValue("@DasId", item.DasId);
                    cmd.Parameters.AddWithValue("@EmpId", item.EmpId);
                    if (item.IsApproved)
                    {
                        ProjectStatusId = ApproveDASStatusByRole(item.CreaterRole);
                    }
                    else
                    {
                        ProjectStatusId = RejectDASStatusByRole(item.CreaterRole);
                    }
                    cmd.Parameters.AddWithValue("@ProjectStatus", ProjectStatusId);
                    cmd.Parameters.AddWithValue("@EmpRole", item.CreaterRole);
                    con.Open();
                    int id = Convert.ToInt32(cmd.ExecuteScalar());
                }
                dasList = GetFilterationDAS(approvedOrRejectForWeb[0].enDASFilter, approvedOrRejectForWeb[0].CreaterRole);

            }
            return dasList;
        }
        public List<GET_DAS_DD_UserWise> DasUserWiseApprovedOrReject(DD_DAS_Filters_ApprovedOrReject dD_DAS_Filters_ApprovedOrReject)
        {
            List<GET_DAS_DD_UserWise> dasList = new List<GET_DAS_DD_UserWise>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string ProjectStatusIds = "";
                string _sp = "Get_UserWiseDAS_SP_ForWEB";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", dD_DAS_Filters_ApprovedOrReject.EmpId);
                if (dD_DAS_Filters_ApprovedOrReject.ApprovalStatus == "All")
                {
                    var AccProjectStatusId = ApproveDASStatusByRole(dD_DAS_Filters_ApprovedOrReject.CreaterRole);
                    var RejProjectStatusId = RejectDASStatusByRole(dD_DAS_Filters_ApprovedOrReject.CreaterRole);
                    ProjectStatusIds = AccProjectStatusId.ToString() + "," + RejProjectStatusId.ToString();
                }
                else if (dD_DAS_Filters_ApprovedOrReject.ApprovalStatus == "Approved")
                {
                    var AccProjectStatusId = ApproveDASStatusByRole(dD_DAS_Filters_ApprovedOrReject.CreaterRole);
                    ProjectStatusIds = AccProjectStatusId.ToString();
                }
                else
                {
                    var RejProjectStatusId = RejectDASStatusByRole(dD_DAS_Filters_ApprovedOrReject.CreaterRole);
                    ProjectStatusIds = RejProjectStatusId.ToString();
                }
                cmd.Parameters.AddWithValue("@ProjectStatusIds", ProjectStatusIds);
                cmd.Parameters.AddWithValue("@FromDate", dD_DAS_Filters_ApprovedOrReject.FromDate);
                cmd.Parameters.AddWithValue("@ToDate", dD_DAS_Filters_ApprovedOrReject.ToDate);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_UserWise das = new GET_DAS_DD_UserWise();
                            das.DASID = (int)reader["DASId"];
                            das.CreatedOn = reader.IsDBNull(reader.GetOrdinal("CreatedOn")) ? DateTime.Parse("01/01/1999") : (DateTime)reader["CreatedOn"];
                            das.CreatedBy = reader["CreatedBy"].ToString()!;
                            //das.TeamShare = reader.IsDBNull(reader.GetOrdinal("TeamShare")) ? "" : reader["TeamShare"].ToString()!;
                            das.CreaterEmployeeStatus = reader["CreaterEmployeeStatus"].ToString()!;
                            das.ApprovalStatus = (enProjectStatus)reader["ApprovalStatus"];
                            das.CreatedRole = reader["CreatedRole"].ToString()!;
                            das.Territory = reader["Territory"].ToString()!;
                            das.Team = reader["Team"].ToString()!;
                            das.Doctor = reader["Doctor"].ToString()!;
                            das.DoctorId = reader["DoctorId"].ToString()!;
                            das.City = reader["City"].ToString()!;
                            das.AcademicService = reader["AcademicService"].ToString()!;
                            das.NoOfInstallement = (int)reader["NoOfInstallement"];
                            das.MonthlyInstallments = (decimal)reader["MonthlyInstallments"];
                            das.DASDuration = (int)reader["DASDuration"];
                            das.Honorarium = (decimal)reader["Honorarium"];
                            das.TerritoryId = reader["TerritoryId"].ToString()!;
                            das.TeamId = reader["TeamId"].ToString()!;
                            das.products = new List<Products>();
                            das.ProductSales = new List<ProductSales>();
                            das.LastApprovedBy = reader["LastApprovedBy"].ToString()!;
                            das.LastApprovedOn = reader.IsDBNull(reader.GetOrdinal("LastApprovedOn")) ? DateTime.Parse("01/01/1999") : (DateTime)reader["LastApprovedOn"];

                            string productId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? "" : reader.GetString(reader.GetOrdinal("ProductId"));
                            Products product = das.products.FirstOrDefault(p => p.ProductId == productId);
                            if (product == null)
                            {
                                product = new Products
                                {
                                    ProductId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? "" : reader.GetString(reader.GetOrdinal("ProductId")),
                                    Product = reader.IsDBNull(reader.GetOrdinal("Product")) ? "" : reader.GetString(reader.GetOrdinal("Product")),
                                };
                                das.products.Add(product);
                                das.ProductSales.AddRange(GetUnitsAndRate(product.ProductId));
                            }
                            das.AvgSalesperMonthMonths = decimal.Round(das.ProductSales.Sum(i => i.Rate) / 6);
                            das.AvgSales6Months = das.AvgSalesperMonthMonths * 6;
                            if (!dasList.Any(i => i.DASID == das.DASID))
                            {
                                dasList.Add(das);
                            }
                            else if (dasList.Any(i => i.DASID == das.DASID && !i.products.Any(i => i.ProductId == productId)))
                            {
                                dasList.Find(i => i.DASID == das.DASID && !i.products.Any(i => i.ProductId == productId))?.products.AddRange(das.products);
                            }
                        }
                    }
                    reader.Close();
                }
            }
            if (!string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.Team) && !dD_DAS_Filters_ApprovedOrReject.Team.Equals("All"))
            {
                dasList = dasList.Where(i => i.TeamId == dD_DAS_Filters_ApprovedOrReject.Team).ToList();
            }
            if (!string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.TerritoryId) && !dD_DAS_Filters_ApprovedOrReject.TerritoryId.Equals("All"))
            {
                dasList = dasList.Where(i => i.TerritoryId == dD_DAS_Filters_ApprovedOrReject.TerritoryId).ToList();
            }
            if (!string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.CustomerCode))
            {
                dasList = dasList.Where(i => i.DoctorId == dD_DAS_Filters_ApprovedOrReject.CustomerCode).ToList();
            }
            if (!string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.HonoriumAmount) && !string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.HonoriumAmountInRs))
            {
                if (dD_DAS_Filters_ApprovedOrReject.HonoriumAmount == "Greater Than")
                {
                    dasList = dasList.Where(i => i.Honorarium > Convert.ToDecimal(dD_DAS_Filters_ApprovedOrReject.HonoriumAmountInRs)).ToList();
                }
                else
                {
                    dasList = dasList.Where(i => i.Honorarium < Convert.ToDecimal(dD_DAS_Filters_ApprovedOrReject.HonoriumAmountInRs)).ToList();
                }
            }
            return dasList;
        }


        public List<ProductSales> GetUnitsAndRate(string ProductId)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            List<ProductSales> productList = new List<ProductSales>();
            ProductSales prod = new ProductSales();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string GetProductDataSP = "DD_SP_GetRateAndUnits";

                using (SqlCommand cmd = new SqlCommand(GetProductDataSP, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@productId", ProductId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductSales productData = new ProductSales();
                            productData.Units = reader.IsDBNull(reader.GetOrdinal("Units")) ? 0 : Convert.ToDecimal(reader["Units"]);
                            productData.Rate = reader.IsDBNull(reader.GetOrdinal("Rate")) ? 0 : Convert.ToDecimal(reader["Rate"]);
                            productData.Months = reader.IsDBNull(reader.GetOrdinal("Month")) ? 0 : Convert.ToInt32(reader["Month"]);
                            productData.Year = reader.IsDBNull(reader.GetOrdinal("Year")) ? 0 : Convert.ToInt32(reader["Year"]);
                            productData.ProductId = ProductId;
                            productList.Add(productData);
                        }
                    }

                }
            }
            return productList;


        }

        public List<string> GetBankNames()
        {
            List<string> bankNames = new List<string>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "SELECT BankName FROM DAS_DD_BankData";

                SqlCommand cmd = new SqlCommand(_sp, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string bankName = reader["BankName"].ToString();
                    bankNames.Add(bankName);
                }
                reader.Close();
            }
            return bankNames;
        }

        public EDIT_DAS_DD_DAS EditDas(int DasId, [FromBody] EDIT_DAS_DD_DAS editRequest)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            EDIT_DAS_DD_DAS editDas = new EDIT_DAS_DD_DAS();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    string updateProject = "DD_SP_UpdateDAS";

                    SqlCommand cmd = new SqlCommand(updateProject, con, transaction);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DASId", DasId);
                    cmd.Parameters.AddWithValue("@AcademicSpeciality", editRequest.AcademicSpeciality);
                    cmd.Parameters.AddWithValue("@PlannedExecutionDate", editRequest.PlannedExecutionDate);
                    cmd.Parameters.AddWithValue("@Honorarium", editRequest.Honorarium);
                    cmd.Parameters.AddWithValue("@MonthlyInstallments", DBNull.Value);
                    cmd.Parameters.AddWithValue("@PaymentMode", editRequest.PaymentMode);
                    cmd.Parameters.AddWithValue("@Beneficiary", editRequest.Beneficiary);

                    if (editRequest.Beneficiary == enBeneficiary.VendorHeadOffice)
                    {
                        cmd.Parameters.AddWithValue("@Bankname", DBNull.Value);
                        cmd.Parameters.AddWithValue("@IBAN", DBNull.Value);
                        cmd.Parameters.AddWithValue("@TitleofAccount", DBNull.Value);
                    }
                    else
                    {
                        if (editRequest.PaymentMode == (int)enPaymentMode.Online)
                        {
                            cmd.Parameters.AddWithValue("@Bankname", editRequest.Bankname);
                            cmd.Parameters.AddWithValue("@IBAN", editRequest.IBAN);
                            cmd.Parameters.AddWithValue("@TitleofAccount", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@TitleofAccount", editRequest.TitleofAccount);
                            cmd.Parameters.AddWithValue("@Bankname", DBNull.Value);
                            cmd.Parameters.AddWithValue("@IBAN", DBNull.Value);
                        }
                    }

                    if (editRequest.Quotations.Count() > 0)
                        SaveQuotations(editRequest.Quotations, DasId);


                    cmd.ExecuteNonQuery();


                    transaction.Commit();
                    editRequest.DasId = DasId;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw;
                }
            }
            return editRequest;
        }


        public bool AcceptRejectDAS(int DasId, int status)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string updateQuery = "UPDATE DAS_DD_DASProject SET ProjectStatusId = @ProjectStatusId WHERE DASId =@DASId";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(updateQuery, con);

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ProjectStatusId", status);
                cmd.Parameters.AddWithValue("@DASId", DasId);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                    return true;
                return false;
            }
        }


    }

    public class DAS_DD_DAS
    {
        public string TerritoryId { get; set; } = string.Empty;
        public string SPO_Name { get; set; } = string.Empty;
        public CustomerDetailForWeb CustomerDetail { get; set; }
        public string AcademicSpeciality { get; set; } = string.Empty;
        public DateTime PlannedExecutionDate { get; set; }
        public decimal Honorarium { get; set; }
        public int NoofMonths { get; set; }
        public decimal MonthlyInstallments { get; set; }
        public enBeneficiary Beneficiary { get; set; }
        public enPaymentMode? PaymentMode { get; set; }
        public string Bankname { get; set; } = string.Empty;
        public string IBAN { get; set; } = string.Empty;
        public string TitleofAccount { get; set; } = string.Empty;
        public List<Quotation> Quotations { get; set; }
        public int ProjectId { get; set; }
        public DateTime CreatedOn { get; set; }
        public int DasId { get; set; }
        public int TeamId { get; set; }
    }

    public class GET_DAS_DD_DAS
    {
        public string TerritoryId { get; set; } = string.Empty;
        public string TeamId { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string SPO_Name { get; set; } = string.Empty;
        public CustomerDetail CustomerDetail { get; set; }
        public string AcademicSpeciality { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public decimal Honorarium { get; set; }
        public string Beneficiary { get; set; } = string.Empty;
        public string PaymentMode { get; set; }
        public enProjectStatus ProjectStatusId { get; set; }
        public int DasId { get; set; }
        public string TitleAccount { get; set; }
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public DateTime StartTrackingFrom { get; set; }
        public DateTime ApprovedOn { get; set; }
        public string Vendorname { get; set; }
        public decimal Amount { get; set; }
        public bool IsRecommended { get; set; }
        public string File { get; set; }
    }


    public class GET_DAS_DD_DAS_Get_Pending
    {
        public string TerritoryId { get; set; } = string.Empty;
        public string TeamId { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string SPO_Name { get; set; } = string.Empty;
        public CustomerDetail CustomerDetail { get; set; }
        public string AcademicSpeciality { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public decimal Honorarium { get; set; }
        public string Beneficiary { get; set; } = string.Empty;
        public string PaymentMode { get; set; }
        public enProjectStatus ProjectStatusId { get; set; }
        public int DasId { get; set; }
        public string TitleAccount { get; set; }
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public DateTime StartTrackingFrom { get; set; }
        public DateTime ApprovedOn { get; set; }
        public List<Quotation> Quotations { get; set; }
    }

    public class GET_DAS_DD_FilterDAS
    {
        public int DASID { get; set; }
        public int ProjectId { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string TeamShare { get; set; } = string.Empty;
        public string CreaterEmployeeStatus { get; set; }
        public enProjectStatus ApprovalStatus { get; set; }
        public string CreatedRole { get; set; } = string.Empty;
        public string TerritoryName { get; set; } = string.Empty;
        public string Team { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public string City { get; set; }
        public string AcademicService { get; set; } = string.Empty;
        public int NoOfInstallement { get; set; }
        public decimal MonthlyInstallments { get; set; }
        public List<ProductSales> ProductSales { get; set; }
        public int DASDuration { get; set; }
        public List<Products> products { get; set; }
        public decimal Honorarium { get; set; }
        public decimal? AvgSales6Months { get; set; }
        public decimal? AvgSalesperMonthMonths { get; set; }
        public decimal? SalesTargetPerMonth { get; set; } = 0;
        public string LastApprovedBy { get; set; }
        public DateTime LastApprovedOn { get; set; }
    }

    public class GET_DAS_DD_UserWise
    {
        public int DASID { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public enProjectStatus ApprovalStatus { get; set; }
        public string TeamShare { get; set; } = string.Empty;
        public string CreatedRole { get; set; } = string.Empty;
        public string Territory { get; set; } = string.Empty;
        public string CreaterEmployeeStatus { get; set; }
        public string Team { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string City { get; set; }
        public string AcademicService { get; set; } = string.Empty;
        public int NoOfInstallement { get; set; }
        public decimal MonthlyInstallments { get; set; }
        public int DASDuration { get; set; }
        public List<Products> products { get; set; }
        public decimal Honorarium { get; set; }
        public List<ProductSales> ProductSales { get; set; }
        public decimal? AvgSales6Months { get; set; }
        public decimal? AvgSalesperMonthMonths { get; set; }
        public string TeamId { get; set; }
        public string TerritoryId { get; set; }
        public decimal? SalesTargetPerMonth { get; set; } = 0;
        public string LastApprovedBy { get; set; }
        public DateTime LastApprovedOn { get; set; }
    }
    public class Quotation
    {
        public int Id { get; set; }
        public string Vendorname { get; set; }
        public decimal Amount { get; set; }
        public bool IsRecommended { get; set; }
        public string File { get; set; }
        public int DasId { get; set; }
        public string LastSavedBy { get; set; }
        public DateTime LastSavedOn { get; set; }
    }
    public class ApprovedOrRejectForWeb
    {
        public int EmpId { get; set; }
        public int DasId { get; set; }
        public bool IsApproved { get; set; }
        public int enDASFilter { get; set; }
        public string CreaterRole { get; set; } = "sm";

    }
    public class ProductSales
    {
        public string ProductId { get; set; }
        public decimal Units { get; set; }
        public decimal Rate { get; set; }
        public int Months { get; set; }
        public int Year { get; set; }
        public decimal? LastSixMnthAvgRate { get; set; }
        public decimal? LastSixMnthAvgUnit { get; set; }
    }
    public class Products
    {
        public string ProductId { get; set; }
        public string Product { get; set; }
    }
    public class BankList
    {
        public string BankName { get; set; }
    }
    public class DD_DAS_Filters_ApprovedOrReject
    {
        public int EmpId { get; set; }
        public string CreaterRole { get; set; } = "sm";
        public string ApprovalStatus { get; set; } = "All";
        public string Team { get; set; } = "All";
        public string TerritoryId { get; set; } = "All";
        public string HonoriumAmount { get; set; } = string.Empty;
        public string HonoriumAmountInRs { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string CustomerCode { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;


    }

    public class EDIT_DAS_DD_DAS
    {
        public int DasId { get; set; }
        public string AcademicSpeciality { get; set; }
        public DateTime PlannedExecutionDate { get; set; }
        public decimal Honorarium { get; set; }
        public decimal MonthlyInstallments { get; set; }
        public enBeneficiary Beneficiary { get; set; }
        public enPaymentMode? PaymentMode { get; set; }
        public string Bankname { get; set; } = string.Empty;
        public string IBAN { get; set; } = string.Empty;
        public string TitleofAccount { get; set; } = string.Empty;
        public List<Quotation> Quotations { get; set; }

    }


}
