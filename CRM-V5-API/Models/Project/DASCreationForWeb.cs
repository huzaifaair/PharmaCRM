using CRM_V5_API.Models.Product;
using static CRM_V5_API.Models.Project.ProjectComponent;
using System.Net;
using CRM_V5_API.Models.MedicalStore;

namespace CRM_V5_API.Models.Project
{
    public class DASCreationForWeb
    {
        public List<Team> Teams { get; set; }
        public string TerritoryId { get; set; }
        public string SPO_Name { get; set; }
        public CustomerDetails CustomerDetail { get; set; } 
        public int DasDuration { get; set; }
        public List<VendorQuotation> vendorQuotations { get; set; }
        public List<AcademicService> AcademicServices { get; set; }
        public List<Benificiary> Benificiaries { get; set; }
        public List<ProjectMedicalStore> MedicalStores { get; set; }
        public List<ProjectProduct> Products { get; set; }
        public List<ProjectTeam> SharedTeams { get; set; }
        public DateTime RequestCreatedOn { get; set; }
        public int ProjectStatusId { get; set; }     
        public int ProjectId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ApprovedOn { get; set; }
        public string ApprovedBy { get; set; }
    }

    public class VendorQuotation
    {
        public string VenderName { get; set; }
        public decimal QuotationRPs { get; set; }
        public string Attacthments { get; set; }
        public bool IsRecommended { get; set; }
    }

    public class Benificiary
    {
        public string BeneficiaryName { get; set; }
        public string PaymentMode { get; set; }
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public string TitleOfAccount { get; set; }

    }
    public class AcademicService
    {
        public string AcademicSpeciality { get; set; }
        public decimal HonorariumAmount { get; set; }    
        public decimal MonthlyInstallments { get; set; }
        public int noOfMonths { get; set; }
        public DateTime PlannedExecutionDate { get; set; }
    }



}
